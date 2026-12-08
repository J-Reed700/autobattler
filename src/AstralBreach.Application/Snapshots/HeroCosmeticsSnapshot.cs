using System.Collections.Frozen;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>
/// The Hero cosmetics the player has unlocked, the unlocked cosmetic each commander wears in each slot (a commander
/// who wears none is absent), and each commander's active resonant faction set when present.
/// </summary>
public sealed record HeroCosmeticsSnapshot(
    IReadOnlySet<CosmeticDefId> UnlockedIds,
    IReadOnlyDictionary<CommanderDefId, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>> EquippedByCommander,
    IReadOnlyDictionary<CommanderDefId, ActiveCosmeticSetSnapshot> ActiveSetsByCommander)
{
    /// <summary>A player who owns no cosmetics.</summary>
    public static HeroCosmeticsSnapshot Empty { get; } = new(
        FrozenSet<CosmeticDefId>.Empty,
        FrozenDictionary<CommanderDefId, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>>.Empty,
        FrozenDictionary<CommanderDefId, ActiveCosmeticSetSnapshot>.Empty);

    public bool IsUnlocked(CosmeticDefId cosmeticId) => UnlockedIds.Contains(cosmeticId);

    /// <summary>The cosmetic <paramref name="commanderId"/> wears in each slot; empty when they wear none.</summary>
    public IReadOnlyDictionary<CosmeticSlot, CosmeticDefId> EquippedFor(CommanderDefId commanderId) =>
        EquippedByCommander.GetValueOrDefault(commanderId) ?? FrozenDictionary<CosmeticSlot, CosmeticDefId>.Empty;

    /// <summary>The cosmetic <paramref name="commanderId"/> wears in <paramref name="slot"/>, or null when that slot is bare.</summary>
    public CosmeticDefId? EquippedIn(CommanderDefId commanderId, CosmeticSlot slot) =>
        EquippedFor(commanderId).TryGetValue(slot, out CosmeticDefId worn) ? worn : null;

    /// <summary>Whether <paramref name="commanderId"/> currently wears <paramref name="cosmetic"/> in its slot.</summary>
    public bool IsWorn(CommanderDefId commanderId, HeroCosmeticDefinition cosmetic)
    {
        ArgumentNullException.ThrowIfNull(cosmetic);
        return EquippedIn(commanderId, cosmetic.Slot) == cosmetic.Id;
    }

    /// <summary>The active resonant faction set <paramref name="commanderId"/> wears, or null when none has resonance.</summary>
    public ActiveCosmeticSetSnapshot? ActiveSetFor(CommanderDefId commanderId) =>
        ActiveSetsByCommander.GetValueOrDefault(commanderId);
}
