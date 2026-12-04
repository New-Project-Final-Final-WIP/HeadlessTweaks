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

    private static void TransferKeyValue(ModConfigurationKey oldKey, ModConfigurationKey newKey) {
        if(config.TryGetValue(oldKey, out object value)) {
            config.Set(newKey, value);
            config.Unset(oldKey);
        }
    }

    partial void HandleOldKeys() {
        TransferKeyValue(_oldUseDiscordWebhook, UseWebhooks);
        TransferKeyValue(_oldDiscordWebhookEnabledEvents, WebhookEnabledEvents);
        TransferKeyValue(_oldDiscordWebhookEventColors, WebhookEventColors);
        TransferKeyValue(_oldDiscordLinkToSession, WebhookLinkToSession);

        if (config.TryGetValue(_oldDiscordWebhookID, out string oldId) && config.TryGetValue(_oldDiscordWebhookKey, out string oldKey))
        {
            config.TryGetValue(_oldDiscordWebhookUsername, out string oldUsername);
            config.TryGetValue(_oldDiscordWebhookAvatar, out string oldAvatar);
            config.TryGetValue(_oldDiscordWebhookThreadID, out ulong? oldThreadId);

            Webhooks.WebhookDefinition def = new () {
                Url = "https://discord.com/api/webhooks/" + oldId + "/" + oldKey,
                Username = oldUsername,
                Avatar = oldAvatar,
                ThreadId = oldThreadId
            };

            var list = WebhookDefinitions.Value;
            list[0] = def;
            WebhookDefinitions.SetValue(list);
            
            config.Unset(_oldDiscordWebhookID);
            config.Unset(_oldDiscordWebhookKey);
            config.Unset(_oldDiscordWebhookUsername);
            config.Unset(_oldDiscordWebhookAvatar);
            config.Unset(_oldDiscordWebhookThreadID);
        }
    }
}