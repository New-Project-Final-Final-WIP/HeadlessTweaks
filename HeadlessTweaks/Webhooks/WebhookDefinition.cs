namespace HeadlessTweaks.Webhooks;

public struct WebhookDefinition {
    public WebhookDefinition() {}

    public bool IsEnabled { get; set; } = true;
    public string Id { get; set; }
    public string Key { get; set; }
    public string Username { get; set; }
    public string Avatar { get; set; }
    public ulong? ThreadId { get; set; }
}