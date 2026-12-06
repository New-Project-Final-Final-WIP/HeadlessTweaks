using System.Collections.Generic;
using Elements.Core;
using ResoniteModLoader;

namespace HeadlessTweaks;

partial class HeadlessTweaks {
    /// TODO: These should be removed after a reasonable amount of time for people to have had their configurations updated

    [AutoRegisterConfigKey]
    private static readonly ModConfigurationKey<string> _oldDiscordWebhookID = new("DiscordWebhookID");
    [AutoRegisterConfigKey]
    private static readonly ModConfigurationKey<string> _oldDiscordWebhookKey = new("DiscordWebhookKey");
    [AutoRegisterConfigKey]
    private static readonly ModConfigurationKey<string> _oldDiscordWebhookUsername = new("DiscordWebhookUsername");
    [AutoRegisterConfigKey]
    private static readonly ModConfigurationKey<string> _oldDiscordWebhookAvatar = new("DiscordWebhookAvatar");
    [AutoRegisterConfigKey]
    private static readonly ModConfigurationKey<ulong?> _oldDiscordWebhookThreadID = new("DiscordWebhookThreadID");

    [AutoRegisterConfigKey]
    private static readonly ModConfigurationKey<bool> _oldUseDiscordWebhook = new("UseDiscordWebhook");
    [AutoRegisterConfigKey]
    private static readonly ModConfigurationKey<Dictionary<Webhooks.WebhookEvents, bool>> _oldDiscordWebhookEnabledEvents = new("DiscordWebhookEnabledEvents");
    [AutoRegisterConfigKey]
    private static readonly ModConfigurationKey<Dictionary<Webhooks.WebhookEvents, colorX>> _oldDiscordWebhookEventColors = new("DiscordWebhookEventColors");
    [AutoRegisterConfigKey]
    private static readonly ModConfigurationKey<bool> _oldDiscordLinkToSession = new("DiscordLinkToSession");

    /// <summary>
    /// Set <paramref name="newKey"/> from <paramref name="oldKey"/> and unset <paramref name="oldKey"/>
    /// </summary>
    private static void TransferKeyValue(ModConfigurationKey oldKey, ModConfigurationKey newKey) {
        if(Config.TryGetValue(oldKey, out object value)) {
            Config.Set(newKey, value);
            Config.Unset(oldKey);
        }
    }

    /// <summary>
    /// Handle translating the old configuration keys to their new ones
    /// </summary>
    private static void HandleOldKeys() {
        TransferKeyValue(_oldUseDiscordWebhook, UseWebhooks);
        TransferKeyValue(_oldDiscordWebhookEnabledEvents, _webhookEnabledEvents);
        TransferKeyValue(_oldDiscordWebhookEventColors, _webhookEventColors);
        TransferKeyValue(_oldDiscordLinkToSession, WebhookLinkToSession);

        if (Config.TryGetValue(_oldDiscordWebhookID, out string oldId) && Config.TryGetValue(_oldDiscordWebhookKey, out string oldKey))
        {
            Config.TryGetValue(_oldDiscordWebhookUsername, out string oldUsername);
            Config.TryGetValue(_oldDiscordWebhookAvatar, out string oldAvatar);
            Config.TryGetValue(_oldDiscordWebhookThreadID, out ulong? oldThreadId);

            Webhooks.WebhookDefinition def = new () {
                Url = "https://discord.com/api/webhooks/" + oldId + "/" + oldKey,
                Username = oldUsername,
                Avatar = oldAvatar,
                ThreadID = oldThreadId
            };

            WebhookDefinitions[0] = def;
            
            Config.Unset(_oldDiscordWebhookID);
            Config.Unset(_oldDiscordWebhookKey);
            Config.Unset(_oldDiscordWebhookUsername);
            Config.Unset(_oldDiscordWebhookAvatar);
            Config.Unset(_oldDiscordWebhookThreadID);
        }
    }
}