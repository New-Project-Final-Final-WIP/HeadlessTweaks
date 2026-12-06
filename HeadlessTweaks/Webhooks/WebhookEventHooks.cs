using FrooxEngine;
using HarmonyLib;
using Renderite.Shared;

namespace HeadlessTweaks.Webhooks;

public class WebhookEventHooks {
    public static void Init(Harmony harmony)
    {
        if (!HeadlessTweaks.UseWebhooks.Value) return;

        var startSession = typeof(World).GetMethod("StartSession");
        var saveWorld = typeof(World).GetMethod("SaveWorld");

        var startPostfix = typeof(WebhookEventPatches).GetMethod(nameof(WebhookEventPatches.StartSessionPostfix));
        var savePostfix = typeof(WebhookEventPatches).GetMethod(nameof(WebhookEventPatches.SaveWorldPostfix));

        harmony.Patch(startSession, postfix: new HarmonyMethod(method: startPostfix));
        harmony.Patch(saveWorld, postfix: new HarmonyMethod(method: savePostfix));
        Engine.Current.OnShutdown += HeadlessShutdown;

        Engine.Current.RunPostInit(() => {
            HeadlessStartup();
            Engine.Current.WorldManager.WorldFailed += WorldCrashed;
        });
    }

    [HarmonyPatch(typeof(World))]
    sealed class WebhookEventPatches
    {
        [HarmonyPostfix]
        [HarmonyPatch("SaveWorld")]
        public static void SaveWorldPostfix(World __instance)
        {
            WorldSaved(__instance);
            return;
        }

        [HarmonyPostfix]
        [HarmonyPatch("StartSession")]
        public static void StartSessionPostfix(ref World __result)
        {
            World world = __result;
            __result.UserJoined += UserJoined;
            __result.UserLeft += user => UserLeft(user, world);
            __result.WorldDestroyed += WorldDestroyed;
            return;
        }
    }

    public static void WorldCreated(World world)
    {
        if (!WebhookEvents.WorldCreated.IsEnabled()) return;
        WebhookInterface.SendWorldEmbed(world, "Started", WebhookEvents.WorldCreated.GetColor(), true);
        return;
    }
    public static void WorldSaved(World world)
    {
        if (!WebhookEvents.WorldSaved.IsEnabled()) return;
        WebhookInterface.SendWorldEmbed(world, "Saved", WebhookEvents.WorldSaved.GetColor());
        return;
    }
    public static void WorldDestroyed(World world)
    {
        if (!WebhookEvents.WorldDestroyed.IsEnabled()) return;
        WebhookInterface.SendWorldEmbed(world, "Closing", WebhookEvents.WorldDestroyed.GetColor());
        return;
    }
    public static void WorldCrashed(World world)
    {
        if (!WebhookEvents.WorldCrashed.IsEnabled()) return;
        WebhookInterface.SendWorldEmbed(world, "World Crashed", WebhookEvents.WorldCrashed.GetColor());
        return;
    }
    public static void UserJoined(User user)
    {
        if (user.IsHost)
        {
            // World.WorldRunning is too early for any world name
            // But getting the headless' session name requires too much jank due to the weird time it sets the name for startup sessions
            WorldCreated(user.World);
            if (user.HeadDevice == HeadOutputDevice.Headless) return;
        }
        if (!WebhookEvents.UserJoin.IsEnabled()) return;
        WebhookInterface.SendUserEmbed(user, "Joined", WebhookEvents.UserJoin.GetColor());
    }
    public static void UserLeft(User user, World world)
    {
        if (!WebhookEvents.UserLeft.IsEnabled()) return;
        WebhookInterface.SendUserEmbed(user, "Left", WebhookEvents.UserLeft.GetColor(), world: world);
    }
    public static void HeadlessStartup()
    {
        if (!WebhookEvents.EngineStart.IsEnabled()) return;
        WebhookInterface.SendStartEmbed(Engine.Current, "Headless [{1}] started with version {0}", WebhookEvents.EngineStart.GetColor());
    }
    public static void HeadlessShutdown()
    {
        if (!WebhookEvents.EngineStop.IsEnabled()) return;
        WebhookInterface.SendStartEmbed(Engine.Current, "Shutting down Headless [{1}]", WebhookEvents.EngineStop.GetColor());
    }
}