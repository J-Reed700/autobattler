namespace AstralBreach.Application.Snapshots;

/// <summary>
/// What the forge can do to a deck card: what its upgrade would make it (null once it can take none), and whether an
/// enchantment can be bound to it, replacing any it holds, as the run's rule for the card's kind says.
/// </summary>
public sealed record RunCardForgeSnapshot(CardUpgradeSnapshot? Upgrade, bool CanTakeEnchantment);
