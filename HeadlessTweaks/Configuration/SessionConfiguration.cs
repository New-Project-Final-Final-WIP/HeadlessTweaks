using System.Collections.Generic;
using ResoniteModLoader;
using SkyFrost.Base;

namespace HeadlessTweaks;

public partial class HeadlessTweaks {

    // Default session access level for new sessions
    [AutoRegisterConfigKey]
    public static readonly ModConfigurationKey<SessionAccessLevel> DefaultSessionAccessLevel = new("DefaultSessionAccessLevel", "Default Session Access Level", () => SessionAccessLevel.ContactsPlus);

    // Default session hidden status for new sessions
    [AutoRegisterConfigKey]
    public static readonly ModConfigurationKey<bool> DefaultSessionHidden = new("DefaultSessionHidden", "Default Session Hidden", () => true);

    // Disable autosave if no one is in world
    [AutoRegisterConfigKey]
    public static readonly ModConfigurationKey<bool> SmartAutosaveEnabled = new("SmartAutosave", "Disable autosave if there are no users in current world", () => false);

    [AutoRegisterConfigKey]
    public static readonly ModConfigurationKey<bool> AutoHandleInviteRequests = new("AutoHandleInviteRequests", "Allow headless tweaks automatically handle direct invite requests based on the same rules as reqInvite", () => true);



    [AutoRegisterConfigKey]
    private static readonly ModConfigurationKey<List<string>> _autoInviteOptOutList = new("AutoInviteOptOut", "Auto Invite Opt Out", () => [], internalAccessOnly: true);

    [AutoRegisterConfigKey]
    private static readonly ModConfigurationKey<Dictionary<string, string>> _worldRoster = new("WorldRoster", "World Roster", () => []);

    // Collection Proxies
    public static List<string> AutoInviteOptOutList { get => EnsureCollectionKey(_autoInviteOptOutList); }
    public static Dictionary<string, string> WorldRoster { get => EnsureCollectionKey(_worldRoster); }
}