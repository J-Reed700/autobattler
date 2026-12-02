using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Presentation;

/// <summary>What every screen calls a battle mode: its name and its badge.</summary>
public static class BattleModeText
{
    /// <summary>The mode's name, e.g. "Tactical Clash".</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="mode"/> is not a defined mode.</exception>
    public static string Name(BattleModeKind mode) => mode switch
    {
        BattleModeKind.TacticalClash => "Tactical Clash",
        BattleModeKind.RealtimeBlitz => "Real-Time Blitz",
        _ => throw new ArgumentOutOfRangeException(nameof(mode), mode, "Not a battle mode.")
    };

    /// <summary>The mode's name in capitals, e.g. "TACTICAL CLASH".</summary>
    public static string NameCaps(BattleModeKind mode) => Name(mode).ToUpperInvariant();

    /// <summary>The mode's short badge, e.g. "CLASH".</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="mode"/> is not a defined mode.</exception>
    public static string Badge(BattleModeKind mode) => mode switch
    {
        BattleModeKind.TacticalClash => "CLASH",
        BattleModeKind.RealtimeBlitz => "BLITZ",
        _ => throw new ArgumentOutOfRangeException(nameof(mode), mode, "Not a battle mode.")
    };

    /// <summary>The top bar's mode reading, e.g. "MODE: CLASH".</summary>
    public static string TopBarReading(BattleModeKind mode) => $"MODE: {Badge(mode)}";
}
