using System.Collections.Generic;
using ResoniteModLoader;
using SkyFrost.Base;

namespace HeadlessTweaks;

public partial class HeadlessTweaks {

    /// <summary>
    /// The default <see cref="SessionAccessLevel"/> to start new sessions as
    /// </summary>
    [AutoRegisterConfigKey]
    public static readonly ModConfigurationKey<SessionAccessLevel> DefaultSessionAccessLevel = new("DefaultSessionAccessLevel", "The session access level to start new sessions as unless otherwise set", () => SessionAccessLevel.ContactsPlus);

    /// <summary>
    /// Should new sessions default to hidden
    /// </summary>
    [AutoRegisterConfigKey]
    public static readonly ModConfigurationKey<bool> DefaultSessionHidden = new("DefaultSessionHidden", "Default new sessions to be marked as hidden unless otherwise set", () => true);

    /// <summary>
    /// Should headless tweaks disable autosave if no one is in world
    /// </summary>
    [AutoRegisterConfigKey]
    public static readonly ModConfigurationKey<bool> SmartAutosaveEnabled = new("SmartAutosave", "Disable autosave if there are no users in current world", () => false);

    /// <summary>
    /// Should headless tweaks automatically handle invite requests
    /// </summary>
    [AutoRegisterConfigKey]
    public static readonly ModConfigurationKey<bool> AutoHandleInviteRequests = new("AutoHandleInviteRequests", "Allow headless tweaks automatically handle direct invite requests based on the same rules as reqInvite", () => true);



    [AutoRegisterConfigKey]
    private static readonly ModConfigurationKey<List<string>> _autoInviteOptOutList = new("AutoInviteOptOut", "List of user ids of users who have opted out of auto invites", () => [], internalAccessOnly: true);

    [AutoRegisterConfigKey]
    private static readonly ModConfigurationKey<Dictionary<string, string>> _worldRoster = new("WorldRoster", "World Roster, set of configured aliases to world urls as shortcuts when starting sessions", () => []);

    // Collection Proxies

    /// <summary>
    /// List of user ids to skip when sending auto invites
    /// </summary>
    public static List<string> AutoInviteOptOutList { get => EnsureCollectionKey(_autoInviteOptOutList); }
    /// <summary>
    /// Set of configured aliases to world urls
    /// </summary>
    public static Dictionary<string, string> WorldRoster { get => EnsureCollectionKey(_worldRoster); }
}