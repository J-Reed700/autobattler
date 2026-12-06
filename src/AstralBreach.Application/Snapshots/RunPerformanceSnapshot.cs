namespace AstralBreach.Application.Snapshots;

/// <summary>Final hull, Salvage, and deck forging figures for a finished expedition.</summary>
public sealed record RunPerformanceSnapshot(
    int RemainingHp,
    int MaxHp,
    int FinalSalvage,
    int DeckSize,
    int UpgradedCards,
    int EnchantedCards,
    int EquippedGearCount);
