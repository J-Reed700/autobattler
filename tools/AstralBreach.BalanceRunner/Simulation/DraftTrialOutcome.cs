namespace AstralBreach.BalanceRunner.Simulation;

/// <summary>How far one drafted run got through the campaign.</summary>
internal sealed record DraftTrialOutcome(
    int FightsCleared,
    int FightsSimulated,
    double FinalHpPercent,
    long TotalUnattributedDot);
