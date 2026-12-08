using FrooxEngine;
using Elements.Core;

namespace HeadlessTweaks.Webhooks;

public enum WebhookEvents
{
    EngineStart,
    [Obsolete("Use EngineStart instead")]
    HeadlessStart = EngineStart,

    EngineStop,
    [Obsolete("Use EngineStop instead")]
    HeadlessStop = EngineStop,

    WorldCreated,
    WorldSaved,
    WorldDestroyed,
    WorldCrashed,

    UserJoin,
    UserLeft,
}

public static class WebhookEventExtensions {
    static readonly Dictionary<WebhookEvents, uint> DefaultColors = new(){
        { WebhookEvents.EngineStart, RadiantUI_Constants.Hero.CYAN.ToColorCode() },
        { WebhookEvents.EngineStop, RadiantUI_Constants.Hero.RED.ToColorCode() },
        { WebhookEvents.WorldCreated, RadiantUI_Constants.Hero.CYAN.ToColorCode() },
        { WebhookEvents.WorldSaved, RadiantUI_Constants.Hero.YELLOW.ToColorCode() },
        { WebhookEvents.WorldDestroyed, RadiantUI_Constants.Hero.ORANGE.ToColorCode() },
        { WebhookEvents.WorldCrashed, RadiantUI_Constants.Hero.RED.ToColorCode() },
        { WebhookEvents.UserJoin, RadiantUI_Constants.Hero.GREEN.ToColorCode() },
        { WebhookEvents.UserLeft, RadiantUI_Constants.Hero.RED.ToColorCode() },
    };

    public static uint GetColor(this WebhookEvents value)
    {
        if (HeadlessTweaks.WebhookEventColors.TryGetValue(value, out var color)) return color.ToColorCode();
        
        return DefaultColors[value];
    }

    public static bool IsEnabled(this WebhookEvents value)
    {
        if (HeadlessTweaks.WebhookEnabledEvents.TryGetValue(value, out var enabled)) return enabled; 
        return true;
    }

    public static uint ToColorCode(this colorX value) {
        byte byteR = (byte)MathX.Clamp((int)(value.r * 255f), 0, 256);
		byte byteG = (byte)MathX.Clamp((int)(value.g * 255f), 0, 256);
		byte byteB = (byte)MathX.Clamp((int)(value.b * 255f), 0, 256);

        return ((uint)byteR << 16) | ((uint)byteG << 8) | (uint)byteB;
    }
}
