using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Reports;

/// <summary>How the reports name a battle mode.</summary>
internal static class ModeLabel
{
    public static string Of(BattleModeKind mode) => mode switch
    {
        BattleModeKind.TacticalClash => "Tactical",
        BattleModeKind.RealtimeBlitz => "Blitz",
        _ => throw new ArgumentOutOfRangeException(nameof(mode), mode, "The balance reports label only tactical and blitz battles.")
    };
}
