using System.Collections.Generic;
using ResoniteModLoader;
using Elements.Core;

namespace HeadlessTweaks;

public partial class HeadlessTweaks {
    
    /// <summary>
    /// Are webhooks enabled
    /// </summary>
    [AutoRegisterConfigKey]
    public static readonly ModConfigurationKey<bool> UseWebhooks = new("UseWebhooks", "Use Discord/Fluxer webhooks", () => false);
    
    /// <summary>
    /// Should the session link be added to webhook messages for a session starting
    /// </summary>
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
    
    [AutoRegisterConfigKey]
    private static readonly ModConfigurationKey<Dictionary<string, string>> _sessionIdToName = new("SessionIdToName", "Assign specific session names to session IDs when sending webhooks", () => []);
    
    // Collection Proxies
    /// <summary>
    /// Configured enabled state overrides for <see cref="Webhooks.WebhookEvents"/>
    /// </summary>
    public static Dictionary<Webhooks.WebhookEvents, bool> WebhookEnabledEvents { get => EnsureCollectionKey(_webhookEnabledEvents); }
    /// <summary>
    /// Configured color overrides for <see cref="Webhooks.WebhookEvents"/>
    /// </summary>
    public static Dictionary<Webhooks.WebhookEvents, colorX> WebhookEventColors { get => EnsureCollectionKey(_webhookEventColors); }
    /// <summary>
    /// Configured webhook destinations
    /// </summary>
    public static List<Webhooks.WebhookDefinition> WebhookDefinitions { get => EnsureCollectionKey(_webhookDefinitions); }
    /// <summary>
    /// Configured names for specific session ids
    /// </summary>
    public static Dictionary<string, string> SessionIdToName { get => EnsureCollectionKey(_sessionIdToName); }
}