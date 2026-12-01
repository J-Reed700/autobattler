using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>
/// A deck card's gear: whether the card can carry any, as the run's rule for the card's kind says, and the items it
/// carries, in the order they were equipped.
/// </summary>
public sealed record RunCardGearSnapshot(bool CanCarryItems, IReadOnlyList<ItemDefId> EquippedItemIds);
