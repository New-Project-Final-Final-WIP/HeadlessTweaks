using HarmonyLib;
using ResoniteModLoader;

namespace HeadlessTweaks
{
    public partial class HeadlessTweaks : ResoniteMod
    {
        public override string Name => "HeadlessTweaks";
        public override string Author => "New_Project_Final_Final_WIP";
        public override string Version => "2.2.2";
        public override string Link => "https://github.com/New-Project-Final-Final-WIP/HeadlessTweaks";

        public static ModConfiguration config;

        partial void HandleOldKeys();

        public override void OnEngineInit()
        {
            config = GetConfiguration();
            // Initialize default values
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
