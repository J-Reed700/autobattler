namespace AstralBreach.Application.Snapshots;

/// <summary>What a card's upgrade would make it: the upgrade <paramref name="Level"/> it reaches and its Energy cost there.</summary>
public sealed record CardUpgradeSnapshot(int Level, EnergyCostSnapshot Cost);
