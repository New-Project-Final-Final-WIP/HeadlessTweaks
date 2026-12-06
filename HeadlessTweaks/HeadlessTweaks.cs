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

        public static ModConfiguration Config { get; private set;}

        public override void OnEngineInit()
        {
            Config = GetConfiguration();
            // Translate old configuration keys to new ones
            HandleOldKeys();
            
            Warn("Equality Check 1: ", AutoInviteOptOutList == AutoInviteOptOutList, AutoInviteOptOutList.GetType(), _autoInviteOptOutList.HasValue());

            Config.Save(true);
            Harmony harmony = new("page.newweb.HeadlessTweaks");

            if (UseWebhooks.Value)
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
    

        partial void HandleOldKeys();

        /// <summary>
        /// Ensure all collection based configuration keys are set to a value
        /// </summary>
        /// <remarks>
        /// This is to work around an issue with collection based config keys<br/>
        ///
        /// The issue is that when getting <c>ModConfigurationKey&lt;T&gt;.Value</c>,
        /// the default value it returns is not stored once generated. <br/>
        /// Meaning if you have a collection based compute default, if the value is not set,
        /// a new collection object is returned every time
        /// </remarks>
        private static T EnsureCollectionKey<T>(ModConfigurationKey<T> key) {
            if(!key.HasValue() && key.TryComputeDefaultTyped(out T value))
            {
                key.Value = value;
            }
            return key.Value;
        }
    }
}
