using System.Collections.Generic;
using ResoniteModLoader;

namespace HeadlessTweaks;

public partial class HeadlessTweaks {

    // secondary alpha for lists in messages float
    [AutoRegisterConfigKey]
    public static readonly ModConfigurationKey<float?> AlternateListAlpha = new("AlternateListAlpha", "Alternate List Alpha", () => 0.4f);



    [AutoRegisterConfigKey]
    private static readonly ModConfigurationKey<Dictionary<string, PermissionLevel>> _permissionLevels = new("PermissionLevels", "Permission Levels", () => []);
    
    // Collection Proxies
    public static Dictionary<string, PermissionLevel> PermissionLevels { get => EnsureCollectionKey(_permissionLevels); }
}