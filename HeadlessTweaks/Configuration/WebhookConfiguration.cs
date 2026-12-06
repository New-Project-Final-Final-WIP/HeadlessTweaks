using System.Collections.Generic;
using ResoniteModLoader;
using Elements.Core;

namespace HeadlessTweaks;

public partial class HeadlessTweaks {
    [AutoRegisterConfigKey]
    public static readonly ModConfigurationKey<bool> UseWebhooks = new("UseWebhooks", "Use Discord/Fluxer webhooks", () => false);
    
    [AutoRegisterConfigKey]
    public static readonly ModConfigurationKey<bool> WebhookLinkToSession = new("WebhookLinkToSession", "Add a link to open the session in the webhook session started message", () => true);



    [AutoRegisterConfigKey]
    private static readonly ModConfigurationKey<Dictionary<Webhooks.WebhookEvents, bool>> _webhookEnabledEvents = new("WebhookEnabledEvents", "Enabled webhook events", () => new()
    {
        { Webhooks.WebhookEvents.EngineStart, false },
    });
    
    [AutoRegisterConfigKey]
    private static readonly ModConfigurationKey<Dictionary<Webhooks.WebhookEvents, colorX>> _webhookEventColors = new("WebhookEventColors", "Webhook event colors", () => []);

    [AutoRegisterConfigKey]
    private static readonly ModConfigurationKey<List<Webhooks.WebhookDefinition>> _webhookDefinitions = new("Webhooks", "Webhook configurations", computeDefault: () => [
        new () {Url = "https://discord.com/api/webhooks/{ID}/{KEY}"}
    ]);
    
    // Rename sessions in webhook
    // SessionIds to Name
    [AutoRegisterConfigKey]
    private static readonly ModConfigurationKey<Dictionary<string, string>> _sessionIdToName = new("SessionIdToName", "Assign specific session names to session IDs when sending webhooks", () => []);
    
    // Collection Proxies
    public static Dictionary<Webhooks.WebhookEvents, bool> WebhookEnabledEvents { get => EnsureCollectionKey(_webhookEnabledEvents); }
    public static Dictionary<Webhooks.WebhookEvents, colorX> WebhookEventColors { get => EnsureCollectionKey(_webhookEventColors); }
    public static List<Webhooks.WebhookDefinition> WebhookDefinitions { get => EnsureCollectionKey(_webhookDefinitions); }
    public static Dictionary<string, string> SessionIdToName { get => EnsureCollectionKey(_sessionIdToName); }
}