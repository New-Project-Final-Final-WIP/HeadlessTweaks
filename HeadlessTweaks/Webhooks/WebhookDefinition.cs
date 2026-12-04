namespace HeadlessTweaks.Webhooks;

public struct WebhookDefinition {
    public WebhookDefinition() {}

    public bool Disabled { get; set; } = false;
    public string Url { get; set; }
    public string Username { get; set; }
    public string Avatar { get; set; }
    public ulong? ThreadID { get; set; }
}