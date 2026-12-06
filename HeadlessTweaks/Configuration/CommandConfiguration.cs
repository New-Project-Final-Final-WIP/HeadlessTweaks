using System.Collections.Generic;
using ResoniteModLoader;

namespace HeadlessTweaks;

public partial class HeadlessTweaks {

    /// <summary>
    /// The alpha to use for alternating list items sent in command messages
    /// </summary>
    [AutoRegisterConfigKey]
    public static readonly ModConfigurationKey<float?> AlternateListAlpha = new("AlternateListAlpha", "The alpha to use for alternating list items sent in command messages", () => 0.4f);
}