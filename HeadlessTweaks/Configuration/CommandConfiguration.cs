using System.Collections.Generic;
using ResoniteModLoader;

namespace HeadlessTweaks;

public partial class HeadlessTweaks {

    /// <summary>
    /// The alpha to use for alternating list items sent in command messages
    /// </summary>
    [AutoRegisterConfigKey]
    public static readonly ModConfigurationKey<float?> AlternateListAlpha = new("AlternateListAlpha", "The alpha to use for alternating list items sent in command messages", () => 0.4f);



    [AutoRegisterConfigKey]
    private static readonly ModConfigurationKey<Dictionary<string, PermissionLevel>> _permissionLevels = new("PermissionLevels", "General permission levels for each user", () => []);
    
    // Collection Proxies
    /// <summary>
    /// A dictionary of the a given user id to their configured <see cref="PermissionLevel"/>
    /// </summary>
    public static Dictionary<string, PermissionLevel> PermissionLevels { get => EnsureCollectionKey(_permissionLevels); }
}