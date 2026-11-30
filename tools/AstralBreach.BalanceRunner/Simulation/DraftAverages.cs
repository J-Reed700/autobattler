namespace AstralBreach.BalanceRunner.Simulation;

/// <summary>What a commander's drafted runs averaged: how far they got and what they ended with.</summary>
internal sealed record DraftAverages(
    double Act1ClearPercent,
    double Act2ClearPercent,
    double FullClearPercent,
    double AvgFightsCleared,
    double AvgHpRemainingPercent,
    double AvgUnattributedDotPerFight);
