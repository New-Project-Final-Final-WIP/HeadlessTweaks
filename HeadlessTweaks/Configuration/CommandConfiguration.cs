using System.Collections.Generic;
using ResoniteModLoader;

namespace HeadlessTweaks;

public partial class HeadlessTweaks {

    [AutoRegisterConfigKey]
    public static readonly ModConfigurationKey<Dictionary<string, PermissionLevel>> PermissionLevels = new("PermissionLevels", "Permission Levels", () => []);

    // secondary alpha for lists in messages float
    [AutoRegisterConfigKey]
    public static readonly ModConfigurationKey<float?> AlternateListAlpha = new("AlternateListAlpha", "Alternate List Alpha", () => 0.4f);

}