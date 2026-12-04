using System.Collections.Generic;
using ResoniteModLoader;
using Elements.Core;

namespace HeadlessTweaks;

public partial class HeadlessTweaks {
    [AutoRegisterConfigKey]
    public static readonly ModConfigurationKey<bool> UseWebhooks = new("UseWebhooks", "Use Discord/Fluxer webhooks", () => false);

    [AutoRegisterConfigKey]
    public static readonly ModConfigurationKey<Dictionary<Webhooks.WebhookEvents, bool>> WebhookEnabledEvents = new("WebhookEnabledEvents", "Enabled webhook events", () => new()
    {
        { Webhooks.WebhookEvents.EngineStart, false },
    });
    
    [AutoRegisterConfigKey]
    public static readonly ModConfigurationKey<Dictionary<Webhooks.WebhookEvents, colorX>> WebhookEventColors = new("WebhookEventColors", "Webhook event colors", () => []);

    [AutoRegisterConfigKey]
    public static readonly ModConfigurationKey<bool> WebhookLinkToSession = new("WebhookLinkToSession", "Add a link to open the session in the webhook session started message", () => true);

    [AutoRegisterConfigKey]
    public static readonly ModConfigurationKey<List<Webhooks.WebhookDefinition>> WebhookDefinitions = new("Webhooks", "Webhook configurations", computeDefault: () => [
        new () {Url = "https://discord.com/api/webhooks/{ID}/{KEY}"}
    ]);

    
    // Rename sessions in webhook
    // SessionIds to Name
    [AutoRegisterConfigKey]
    public static readonly ModConfigurationKey<Dictionary<string, string>> SessionIdToName = new("SessionIdToName", "SessionIdToName", () => []);
}