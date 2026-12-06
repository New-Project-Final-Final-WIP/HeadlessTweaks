using System.Collections.Generic;
using ResoniteModLoader;

namespace HeadlessTweaks;

public partial class HeadlessTweaks {

    /// <summary>
    /// Disables the interactive commandline.
    /// </summary>
    [AutoRegisterConfigKey]
    public static readonly ModConfigurationKey<bool> DisableInteractivePrompt = new(
        "DisableInteractivePrompt",
        "Disables interactive console command behavior. Useful if you have no direct stdin access to your executable (i.e. systemd/Windows service). Requires a restart to take effect",
        () => false);


    [AutoRegisterConfigKey]
    private static readonly ModConfigurationKey<Dictionary<string, PermissionLevel>> _permissionLevels = new("PermissionLevels", "General permission levels for each user", () => []);
    
    // Collection Proxies
    /// <summary>
    /// A dictionary of the a given user id to their configured <see cref="PermissionLevel"/>
    /// </summary>
    public static Dictionary<string, PermissionLevel> PermissionLevels { get => EnsureCollectionKey(_permissionLevels); }    
}