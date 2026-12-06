namespace AstralBreach.Application.Snapshots;

/// <summary>Performance inputs used to construct a completed expedition record in tests and fixtures.</summary>
public sealed record RunPerformanceInput(
    int RemainingHp,
    int MaxHp,
    int FinalSalvage,
    int DeckSize,
    int UpgradedCards,
    int EnchantedCards,
    int EquippedGearCount);
