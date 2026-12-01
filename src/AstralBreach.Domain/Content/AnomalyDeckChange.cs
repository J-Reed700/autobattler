namespace AstralBreach.Domain.Content;

/// <summary>What an anomaly choice changes about the run's deck; the default changes nothing.</summary>
/// <param name="GrantRandomCard">Whether the choice adds a random card to the deck.</param>
/// <param name="UpgradeRandomCard">Whether the choice upgrades a random card in the deck.</param>
/// <param name="RemoveRandomCard">Whether the choice removes a random card from the deck.</param>
public readonly record struct AnomalyDeckChange(
    bool GrantRandomCard = false,
    bool UpgradeRandomCard = false,
    bool RemoveRandomCard = false);
