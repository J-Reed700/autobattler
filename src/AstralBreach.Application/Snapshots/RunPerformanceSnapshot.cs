namespace AstralBreach.Application.Snapshots;

/// <summary>Final hull, Salvage, and deck forging figures for a finished expedition.</summary>
public sealed record RunPerformanceSnapshot(
    RunHullSnapshot Hull,
    int FinalSalvage,
    int DeckSize,
    int UpgradedCards,
    int EnchantedCards,
    int EquippedGearCount);
