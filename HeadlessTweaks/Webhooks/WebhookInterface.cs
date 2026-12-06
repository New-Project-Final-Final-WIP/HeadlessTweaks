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
    public static async Task PostWebhook(string content = null, WebhookEmbed[] embeds = null) {
        // We require either content or embeds to be defined
        if(content == null && embeds == null) {
            HeadlessTweaks.Error("No content or embeds!");
            return;
        }

        foreach(var definition in HeadlessTweaks.WebhookDefinitions.Value) {
            if(definition.Disabled) continue;

            // Skip on bad url
            if(!Uri.IsWellFormedUriString(definition.Url, UriKind.RelativeOrAbsolute)) {
                HeadlessTweaks.Warn("Bad formatted webhook url!");
                continue;
            }

            // Append the query strings to the uri
            UriBuilder uriBuilder = new(definition.Url);
            var parameters = HttpUtility.ParseQueryString(uriBuilder.Query);
            if(definition.ThreadID != null) {
                parameters["thread_id"] = definition.ThreadID.ToString();
            }
            uriBuilder.Query = parameters.ToString();

            // if the avatarUrl is empty, use the current user's avatar
            string avatarUrl = definition.Avatar;
            if (string.IsNullOrWhiteSpace(avatarUrl))
            {
                avatarUrl = Engine.Current.Cloud?.CurrentUser?.Profile?.IconUrl;
            }

            // Serialize the webhook message
            string body = JsonSerializer.Serialize(new WebhookMessage(content, GetNameOrDefault(definition.Username), GetAvatarOrDefault(avatarUrl), embeds));
            
            // Create a post request for the webhook
            using HttpRequestMessage request = new(HttpMethod.Post, uriBuilder.Uri) {
                Content = new StringContent(body, Encoding.UTF8, "application/json")
            };
            
            // TODO: Handle rate limits
            //      https://docs.discord.com/developers/topics/rate-limits
            //      https://docs.fluxer.com/topics/rate-limits/
            //      x-ratelimit-bucket, x-ratelimit-limit, x-ratelimit-remaining, 
            //      x-ratelimit-reset - Unix seconds for bucket reset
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
    public static void SendStartEmbed(Engine engine, string action, uint color) 
        => SendEmbed(string.Format(action, Engine.CurrentVersion, engine.LocalUserName), color);

    public static async void SendWorldEmbed(World world, string action, uint color, bool linkToSession = false)
        => await PostWebhook(embeds: [BuildSessionEmbed(world, action, "{0} [{1}] {2}", color, linkToSession: linkToSession)]);
    
    public static async void SendUserEmbed(User user, string action, uint color, string userNameOverride = null, string userIdOverride = null, World world = null)
    {
        var cloud = Engine.Current.Cloud;
        string userName = userNameOverride ?? user.UserName;
        string userId = userIdOverride ?? user.UserID;

        SkyFrost.Base.User cloudUser = (await cloud.Users.GetUser(userId).ConfigureAwait(false))?.Entity;
        SkyFrost.Base.UserProfile profile = cloudUser?.Profile;

        string userIcon = GetAvatarOrDefault(profile?.IconUrl);

        string userUri = null;
        if (!string.IsNullOrWhiteSpace(userId)) userUri = cloud.ApiEndpoint + "/users/" + userId;

        // Build Embed
        WebhookEmbed embed = BuildSessionEmbed(world ?? user.World, action, "{2} {0} [{1}]", color, author: new(
            name: userName, 
            icon_url: userIcon,
            url: userUri
            ));

        await PostWebhook(embeds: [embed]);
    }

    private static string GetNameOrDefault(string username) {
        // if the username is empty, use the default username
        if (string.IsNullOrWhiteSpace(username))
        {
            username = Engine.Current.LocalUserName;
        }
        return username;
    }
    private static string GetAvatarOrDefault(string avatarUrl) {
        Uri.TryCreate(avatarUrl, UriKind.Absolute, out Uri uri);

        if(uri == null) uri = OfficialAssets.Graphics.Thumbnails.AnonymousHeadset;
        

        if (Engine.Current.Cloud.Assets.IsValidDBUri(uri))
        { // Convert from SkyFrost database uri to Https if needed
            uri = Engine.Current.Cloud.Assets.DBToHttp(uri, SkyFrost.Base.DB_Endpoint.Default);
        }
        avatarUrl = uri.ToString();
        return avatarUrl;
    }

    private static WebhookEmbed BuildSessionEmbed(World world, string action, string format, uint color, bool linkToSession = false, WebhookEmbedAuthor? author = null) {
        string SessionName = world.RawName;
        
        var mappings = HeadlessTweaks.SessionIdToName.Value;
        if (mappings.TryGetValue(world.SessionId, out string value))
        {
            SessionName = value;
        }
        
        string description = string.Format(format, SessionName, world.HostUser.UserName, action);

        if (linkToSession && HeadlessTweaks.WebhookLinkToSession.Value) {
            description += $"\n-# [Join Session](<{Engine.Current.Cloud.ApiEndpoint + "/open/session/" + world.SessionId}>)";
        }
        
        return new(
            description: description,
            color: color, 
            author: author
            );
    }
}
