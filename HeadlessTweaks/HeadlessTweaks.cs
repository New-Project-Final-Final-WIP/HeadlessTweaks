using HarmonyLib;
using ResoniteModLoader;

namespace HeadlessTweaks
{
    public partial class HeadlessTweaks : ResoniteMod
    {
        public override string Name => PluginMetadata.NAME;
        public override string Author => PluginMetadata.AUTHORS;
        public override string Version => PluginMetadata.VERSION;
        public override string Link => PluginMetadata.REPOSITORY_URL;

        public static ModConfiguration Config { get; private set;}

        public override void OnEngineInit()
        {
            Config = GetConfiguration();
            // Translate old configuration keys to new ones
            HandleOldKeys();
            Config.Save(true);

            
            Harmony harmony = new(PluginMetadata.GUID);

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
            DisableInteractiveCommandLine.Init(harmony);
        }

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
