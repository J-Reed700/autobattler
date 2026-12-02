namespace AstralBreach.Domain.Content;

/// <summary>What an item gives its bearer for the rest of a battle besides stats; the default gives nothing.</summary>
/// <param name="ThornsDamage">The Thorns the item adds to its bearer's.</param>
/// <param name="ExecuteThresholdPercent">The share of an enemy's max HP, from 0 to 1, below which the bearer's hits finish it.</param>
public readonly record struct ItemPassives(int ThornsDamage = 0, double ExecuteThresholdPercent = 0.0);
