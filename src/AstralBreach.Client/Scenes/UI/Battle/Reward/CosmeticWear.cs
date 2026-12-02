using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Battle.Reward;

/// <summary>Whether a commander wears a cosmetic, which decides whether the reward's showcase offers to put it on or take it off.</summary>
internal static class CosmeticWear
{
    /// <summary>Whether <paramref name="commander"/> wears <paramref name="cosmetic"/> in its slot, as <paramref name="cosmetics"/> has it.</summary>
    public static bool IsWorn(HeroCosmeticsSnapshot cosmetics, CommanderDefId commander, HeroCosmeticDefinition cosmetic) =>
        cosmetics.EquippedFor(commander).TryGetValue(cosmetic.Slot, out CosmeticDefId worn) && worn == cosmetic.Id;
}
