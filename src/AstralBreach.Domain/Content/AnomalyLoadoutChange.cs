namespace AstralBreach.Domain.Content;

/// <summary>What an anomaly choice adds to the run's relics and stash; the default adds nothing.</summary>
/// <param name="GrantRandomRelic">Whether the choice grants a random relic.</param>
/// <param name="GrantRandomItem">Whether the choice adds a random item to the stash.</param>
public readonly record struct AnomalyLoadoutChange(bool GrantRandomRelic = false, bool GrantRandomItem = false);
