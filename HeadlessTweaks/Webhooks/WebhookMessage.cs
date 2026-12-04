using System.Text.Json.Serialization;

namespace HeadlessTweaks.Webhooks;

// https://docs.discord.com/developers/resources/webhook#execute-webhook
// https://docs.fluxer.com/http-api/webhooks/#webhook-message-body
public readonly struct WebhookMessage(string content = null, string username = null, string avatar_url = null, WebhookEmbed[] embeds = null)
{
    // The message content - Optional
    [JsonPropertyName("content")]
    public string Content { get; } = content;

    // A name for this message (1-80 characters) - Optional
    [JsonPropertyName("username")]
    public string Username { get; } = username;

    // An http or https avatar URL for this message only, skipped when it can't be fetched - Optional
    [JsonPropertyName("avatar_url")]
    public string AvatarUrl { get; } = avatar_url;

    // Up to 10 embeds - Optional
    [JsonPropertyName("embeds")]
    public readonly WebhookEmbed[] Embeds { get; } = embeds;
}

// https://docs.discord.com/developers/resources/message#embed-object
// https://docs.fluxer.com/http-api/messages/#rich-embed-object
public readonly struct WebhookEmbed(string description, uint? color = null, WebhookEmbedAuthor? author = null) {
    // The description (1-4,096 characters) - Optional
	[JsonPropertyName("description")]
    public string Description { get; } = description;

    // The integer color code - Optional
	[JsonPropertyName("color")]
    public uint? Color { get; } = color;

    // The author - Optional
	[JsonPropertyName("author")]
    public WebhookEmbedAuthor? Author { get; } = author;
}

// https://docs.discord.com/developers/resources/message#embed-object-embed-author-structure
// https://docs.fluxer.com/http-api/messages/#embed-author-input-object
public readonly struct WebhookEmbedAuthor(string name, string url = null, string icon_url = null) {
    // The author name - Required
	[JsonPropertyName("name")]
    public string Name { get; } = name;
    // The author link - Optional
	[JsonPropertyName("url")]
    public string Url { get; } = url;
    // The icon URL - Optional
	[JsonPropertyName("icon_url")]
    public string IconUrl { get; } = icon_url;
}