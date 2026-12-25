using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Presentation;

/// <summary>Toggles between the run's battle modes.</summary>
internal static class BattleModeToggle
{
    public static BattleModeKind Next(BattleModeKind current) => current switch
    {
        BattleModeKind.TacticalClash => BattleModeKind.RealtimeBlitz,
        BattleModeKind.RealtimeBlitz => BattleModeKind.TacticalClash,
        _ => throw new ArgumentOutOfRangeException(nameof(current), current, "Unsupported battle mode.")
    };
}
