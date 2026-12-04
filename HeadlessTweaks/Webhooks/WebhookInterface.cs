using FrooxEngine;
using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Text.Json;
using System.Text;


namespace HeadlessTweaks.Webhooks;

public static class WebhookInterface
{
    public static string DiscordWebhookName
    {
        get
        {
            var username = HeadlessTweaks.config.GetValue(HeadlessTweaks.DiscordWebhookUsername);

            // if the username is empty, use the default username
            if (string.IsNullOrWhiteSpace(username))
            {
                username = Engine.Current.LocalUserName;
            }
            return username;
        }
    }
    
    public static string DiscordWebhookAvatar
    {
        get
        {
            var avatarUrl = HeadlessTweaks.config.GetValue(HeadlessTweaks.DiscordWebhookAvatar);

            // if the avatarUrl is empty, use the default avatarUrl
            if (string.IsNullOrWhiteSpace(avatarUrl))
            {
                avatarUrl = Engine.Current.Cloud?.CurrentUser?.Profile?.IconUrl;
            }

            Uri.TryCreate(avatarUrl, UriKind.Absolute, out Uri uri);

            if(uri == null) uri = OfficialAssets.Graphics.Thumbnails.AnonymousHeadset;
            

            if (Engine.Current.Cloud.Assets.IsValidDBUri(uri))
            { // Convert from NeosDB to Https if needed
                uri = Engine.Current.Cloud.Assets.DBToHttp(uri, SkyFrost.Base.DB_Endpoint.Default);
            }
            avatarUrl = uri.ToString();
            return avatarUrl;
        }
    }



    public static async Task PostWebhook(string content = null, string username = null, string avatarUrl = null, WebhookEmbed[] embeds = null) {
        if(content == null && embeds == null) {
            content = "null";
        }

        ulong? threadId = HeadlessTweaks.config.GetValue(HeadlessTweaks.DiscordWebhookThreadID);
        string uri = "https://discord.com/api/webhooks/" + HeadlessTweaks.config.GetValue(HeadlessTweaks.DiscordWebhookID) + "/" + HeadlessTweaks.config.GetValue(HeadlessTweaks.DiscordWebhookKey);
        if(threadId != null) {
            uri += "?thread_id=" + threadId;
        }

        string body = JsonSerializer.Serialize(new WebhookMessage(content, username, avatarUrl, embeds));

        using HttpRequestMessage request = new(HttpMethod.Post, uri) {
            Content = new StringContent(body, Encoding.UTF8, "application/json")
        };
        
        try {
            using HttpResponseMessage response = await Engine.Current.Cloud.SafeHttpClient.SendAsync(request);
        } catch (Exception e) {
            ResoniteModLoader.ResoniteMod.Error(e.ToString());
        }
    }


    /* General Webhooks */
    public static async void SendEmbed(string message, Elements.Core.colorX color) => SendEmbed(message, color.ToColorCode());
    public static async void SendEmbed(string message, uint color) => await PostWebhook(username: DiscordWebhookName, avatarUrl: DiscordWebhookAvatar, embeds: [new(message, color)]);


    /* Specialized Embeds */
    public static void SendStartEmbed(Engine engine, string action, uint color)
    {
        SendEmbed(string.Format(action, Engine.CurrentVersion, engine.LocalUserName), color);
    }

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

        if (linkToSession && HeadlessTweaks.DiscordLinkToSession.GetValue()) {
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


        string userIcon = null;// = cloudUser?.Profile?.IconUrl;

        if (userIconUri != null && cloud.Assets.IsValidDBUri(userIconUri))
        { // Convert from NeosDB to Https if needed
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
            await PostWebhook(username: DiscordWebhookName, avatarUrl: DiscordWebhookAvatar, embeds: [embed]);
        }
        catch (Exception e)
        {
            HeadlessTweaks.Error(e.ToString());
        }
    }
}
