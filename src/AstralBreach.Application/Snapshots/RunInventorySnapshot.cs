using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>
/// What the run owns (Salvage, deck, relics and unequipped gear) and the limits the run's rules put on it: the
/// smallest deck it may purge down to, and how many items one unit can wear.
/// </summary>
public sealed record RunInventorySnapshot(
    int Salvage,
    IReadOnlyList<RunCardSnapshot> Deck,
    IReadOnlyList<RelicDefinition> Relics,
    IReadOnlyList<ItemDefId> ItemStash,
    int MinimumDeckSize,
    int MaxItemsPerUnit);
