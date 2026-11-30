using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>A new run starts with one common item, rolled from the run seed so a seed always starts the same.</summary>
internal static class StartingStash
{
    private const ulong SeedSalt = 0x7777UL;

    /// <param name="seed">The run's seed.</param>
    /// <param name="content">The run's content, whose item pool is in <see cref="ContentOrder"/>, so the roll doesn't depend on load order.</param>
    public static List<ItemDefId> Roll(ulong seed, RunContent content)
    {
        var commonItems = content.ItemPool.Where(static item => item.Rarity == ItemRarity.Common).ToList();
        return commonItems.Count > 0
            ? [commonItems[new DeterministicRng(seed ^ SeedSalt).NextInt(commonItems.Count)].Id]
            : [];
    }
}
