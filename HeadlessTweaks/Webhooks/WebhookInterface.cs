using FrooxEngine;
using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Text.Json;
using System.Text;
using System.Web;


namespace HeadlessTweaks.Webhooks;

public static class WebhookInterface
{
    private static string GetNameOrDefault(string username) {
        // if the username is empty, use the default username
        if (string.IsNullOrWhiteSpace(username))
        {
            username = Engine.Current.LocalUserName;
        }
        return username;
    }
    private static string GetAvatarOrDefault(string avatarUrl) {
        // if the avatarUrl is empty, use the default avatarUrl
        if (string.IsNullOrWhiteSpace(avatarUrl))
        {
            avatarUrl = Engine.Current.Cloud?.CurrentUser?.Profile?.IconUrl;
        }

        Uri.TryCreate(avatarUrl, UriKind.Absolute, out Uri uri);

        if(uri == null) uri = OfficialAssets.Graphics.Thumbnails.AnonymousHeadset;
        

        if (Engine.Current.Cloud.Assets.IsValidDBUri(uri))
        { // Convert from SkyFrost database uri to Https if needed
            uri = Engine.Current.Cloud.Assets.DBToHttp(uri, SkyFrost.Base.DB_Endpoint.Default);
        }
        avatarUrl = uri.ToString();
        return avatarUrl;
    }

    public static async Task PostWebhook(string content = null, WebhookEmbed[] embeds = null) {
        // We require either content or embeds to be defined
        if(content == null && embeds == null) {
            HeadlessTweaks.Error("No content or embeds!");
            return;
        }

        foreach(var definition in HeadlessTweaks.WebhookDefinitions.Value) {
            if(!definition.IsEnabled) continue;

            // Skip on bad url
            if(!Uri.IsWellFormedUriString(definition.Url, UriKind.RelativeOrAbsolute)) {
                HeadlessTweaks.Warn("Bad formatted webhook url!");
                continue;
            }

            // Append the query strings to the uri
            UriBuilder uriBuilder = new(definition.Url);
            var parameters = HttpUtility.ParseQueryString(uriBuilder.Query);
            if(definition.ThreadId != null) {
                parameters["thread_id"] = definition.ThreadId.ToString();
            }
            uriBuilder.Query = parameters.ToString();

            // Serialize the webhook message
            string body = JsonSerializer.Serialize(new WebhookMessage(content, GetNameOrDefault(definition.Username), GetAvatarOrDefault(definition.Avatar), embeds));
            
            // Create a post request for the webhook
            using HttpRequestMessage request = new(HttpMethod.Post, uriBuilder.Uri) {
                Content = new StringContent(body, Encoding.UTF8, "application/json")
            };
            
            // Send off the request
            try {
                using HttpResponseMessage response = await Engine.Current.Cloud.SafeHttpClient.SendAsync(request);
                // Throw an error if we did not get a success
                response.EnsureSuccessStatusCode();
            } catch (HttpRequestException e) {
                ResoniteModLoader.ResoniteMod.Error(e.ToString());
            }
        }
    }


    /* General Webhooks */
    public static async void SendEmbed(string message, Elements.Core.colorX color) => SendEmbed(message, color.ToColorCode());
    public static async void SendEmbed(string message, uint color) => await PostWebhook(embeds: [new(message, color)]);


    /* Specialized Embeds */
    public static void SendStartEmbed(Engine engine, string action, uint color) => SendEmbed(string.Format(action, Engine.CurrentVersion, engine.LocalUserName), color);

    public static void SendWorldEmbed(World world, string action, uint color, bool linkToSession = false)
    {
        string SessionName = world.RawName;
        // TODO Make this configurable 
        var mappings = HeadlessTweaks.SessionIdToName.GetValue();
        if (mappings.TryGetValue(world.SessionId, out string value))
        {
            SessionName = value;
        }

        string message = string.Format("{0} [{1}] {2}", SessionName, world.HostUser.UserName, action);

        if (linkToSession && HeadlessTweaks.WebhookLinkToSession.GetValue()) {
            message += $"\n-# [Join Session](<{Engine.Current.Cloud.ApiEndpoint + "/open/session/" + world.SessionId}>)";
        }

        SendEmbed(message, color);
    }
    
    public static async void SendUserEmbed(User user, string action, uint color, string userNameOverride = null, string userIdOverride = null)
    {
        var cloud = Engine.Current.Cloud;
        string userName = userNameOverride ?? user.UserName;
        string userId = userIdOverride ?? user.UserID;

        string SessionName = user.World.RawName;

        var mappings = HeadlessTweaks.SessionIdToName.GetValue();
        if (mappings.TryGetValue(user.World.SessionId, out string value))
        {
            SessionName = value;
        }
        
        SkyFrost.Base.User cloudUser = (await cloud.Users.GetUser(userId).ConfigureAwait(false))?.Entity;
        SkyFrost.Base.UserProfile profile = cloudUser?.Profile;


        Uri.TryCreate(profile?.IconUrl, UriKind.Absolute, out Uri userIconUri);
        if (userIconUri == null)
        {
            userIconUri = OfficialAssets.Graphics.Thumbnails.AnonymousHeadset;
        }


        string userIcon = null;

        if (userIconUri != null && cloud.Assets.IsValidDBUri(userIconUri))
        { // Convert from SkyFrost database uri to Https if needed
            userIcon = cloud.Assets.DBToHttp(userIconUri, SkyFrost.Base.DB_Endpoint.Default).AbsoluteUri;
        }

        string userUri = null;
        if (!string.IsNullOrWhiteSpace(userId)) userUri = cloud.ApiEndpoint + "/users/" + userId;

        // Build Embed
        WebhookEmbedAuthor embedAuthor = new(
            name: userName, 
            icon_url: userIcon, 
            url: userUri
            );

        WebhookEmbed embed = new(
            description: string.Format("{2} {0} [{1}]", SessionName, user.World.HostUser.UserName, action), 
            color: color, 
            author: embedAuthor
            );

        try
        {
            await PostWebhook(embeds: [embed]);
        }
        catch (Exception e)
        {
            HeadlessTweaks.Error(e.ToString());
        }
    }
}
