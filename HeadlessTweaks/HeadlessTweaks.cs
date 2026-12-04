using HarmonyLib;
using ResoniteModLoader;
using System.Collections.Generic;
using SkyFrost.Base;

namespace HeadlessTweaks
{
    public partial class HeadlessTweaks : ResoniteMod
    {
        public override string Name => "HeadlessTweaks";
        public override string Author => "New_Project_Final_Final_WIP";
        public override string Version => "2.2.2";
        public override string Link => "https://github.com/New-Project-Final-Final-WIP/HeadlessTweaks";

        public static ModConfiguration config;

        [AutoRegisterConfigKey]
        public static readonly ModConfigurationKey<List<string>> AutoInviteOptOutList = new("AutoInviteOptOut", "Auto Invite Opt Out", () => [], internalAccessOnly: true);

        [AutoRegisterConfigKey]
        public static readonly ModConfigurationKey<Dictionary<string, PermissionLevel>> PermissionLevels = new("PermissionLevels", "Permission Levels", () => []);

        [AutoRegisterConfigKey]
        public static readonly ModConfigurationKey<Dictionary<string, string>> WorldRoster = new("WorldRoster", "World Roster", () => []);

        // Rename sessions in webhook
        // SessionIds to Name
        [AutoRegisterConfigKey]
        public static readonly ModConfigurationKey<Dictionary<string, string>> SessionIdToName = new("SessionIdToName", "SessionIdToName", () => []);
            
        // Default session access level for new sessions
        [AutoRegisterConfigKey]
        public static readonly ModConfigurationKey<SessionAccessLevel> DefaultSessionAccessLevel = new("DefaultSessionAccessLevel", "Default Session Access Level", () => SessionAccessLevel.ContactsPlus);

        // Default session hidden status for new sessions
        [AutoRegisterConfigKey]
        public static readonly ModConfigurationKey<bool> DefaultSessionHidden = new("DefaultSessionHidden", "Default Session Hidden", () => true);

        // secondary alpha for lists in messages float
        [AutoRegisterConfigKey]
        public static readonly ModConfigurationKey<float?> AlternateListAlpha = new("AlternateListAlpha", "Alternate List Alpha", () => 0.4f);

        // Disable autosave if no one is in world
        [AutoRegisterConfigKey]
        public static readonly ModConfigurationKey<bool> SmartAutosaveEnabled = new("SmartAutosave", "Disable autosave if there are no users in current world", () => false);

        [AutoRegisterConfigKey]
        public static readonly ModConfigurationKey<bool> AutoHandleInviteRequests = new("AutoHandleInviteRequests", "Allow headless tweaks automatically handle direct invite requests based on the same rules as reqInvite", () => true);

        partial void HandleOldKeys();

        public override void OnEngineInit()
        {
            config = GetConfiguration();
            // Initialize default values)
            HandleOldKeys();

            config.Save(true);
            Harmony harmony = new("page.newweb.HeadlessTweaks");

            if (config.GetValue(UseWebhooks))
            {
                Webhooks.WebhookEventHooks.Init(harmony);
            }

            // If we are not loaded by a headless client skip the rest
            if (!ModLoader.IsHeadless) 
            {
                Warn("Headless Not Detected! Skipping headless specific modules");
                return;
            }

            NewHeadlessCommands.Init(harmony);
            MessageCommands.Init();
            AutoInviteOptOut.Init(harmony);
            SmartAutosave.Init(harmony);
        }
    }
}
