using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>A new run starts with one common item, rolled from the run seed so a seed always starts the same.</summary>
internal static class StartingStash
{
    private const ulong SeedSalt = 0x7777UL;

    public static List<ItemDefId> Roll(ulong seed, IReadOnlyList<ItemDefinition> itemPool)
    {
        var commonItems = itemPool
            .Where(i => i.Rarity == ItemRarity.Common)
            .OrderBy(i => i.Id.Value, StringComparer.Ordinal)
            .ToList();
        return commonItems.Count > 0
            ? [commonItems[new DeterministicRng(seed ^ SeedSalt).NextInt(commonItems.Count)].Id]
            : [];
    }
}
