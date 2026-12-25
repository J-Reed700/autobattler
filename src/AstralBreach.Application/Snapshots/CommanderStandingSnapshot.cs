using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>Lifetime standing and career telemetry for one commander in the roster.</summary>
public sealed record CommanderStandingSnapshot(
    CommanderDefId CommanderId,
    string CommanderName,
    int Runs,
    int Victories,
    CommanderDepthRecordSnapshot Depths,
    CommanderScoreBestSnapshot Best,
    CommanderCombatTotalsSnapshot Combat)
{
    public int WinRatePercent => WinRate.Percent(Victories, Runs);
}
