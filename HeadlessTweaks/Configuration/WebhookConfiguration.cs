using System.Collections.Generic;
using ResoniteModLoader;
using Elements.Core;

namespace HeadlessTweaks;

public partial class HeadlessTweaks {
    [AutoRegisterConfigKey]
    public static readonly ModConfigurationKey<bool> UseWebhooks = new("UseWebhooks", "Use Discord/Fluxer Webhook", () => false);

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
        new () {Id = "ID GOES HERE", Key = "KEY GOES HERE"}
    ]);
}