namespace AstralBreach.Application.Rules;

/// <summary>Build mastery point weights for relics, forged cards, equipped gear, and leftover Salvage.</summary>
public sealed record ScoreMasteryFigures(
    int PerRelic,
    int PerUpgradedCard,
    int PerEnchantedCard,
    int PerEquippedGear,
    int SalvagePerPoint);
