using System.Collections.Immutable;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// Opens an Astral Forge Camp by rolling distinct Ascension tributes deterministically from those the run can pay, so
/// every Forge Camp presents varied steep payment choices and never offers one the run has no asset for.
/// </summary>
internal static class ForgeStock
{
    private const ulong ForgeSalt = 0x3C6EF372FE94F82BUL;

    /// <summary>
    /// The order the roll draws from, which fixes what a seed rolls. A kind missing here is never offered, so every
    /// <see cref="ForgeAscensionTributeKind"/> is listed.
    /// </summary>
    internal static readonly ImmutableArray<ForgeAscensionTributeKind> RollOrder =
    [
        ForgeAscensionTributeKind.AstralBullion,
        ForgeAscensionTributeKind.BloodTithe,
        ForgeAscensionTributeKind.UnitCannibalize,
        ForgeAscensionTributeKind.TacticalLiquidation,
        ForgeAscensionTributeKind.OverclockedPurge,
        ForgeAscensionTributeKind.GearSmelt,
        ForgeAscensionTributeKind.RelicOffering
    ];

    public static (RunState State, RunRoom Room) Open(RunState state, RunContent content)
    {
        (RunState stepped, DeterministicRng rng) = state.Step(ForgeSalt);
        List<ForgeAscensionTributeKind> pool = [.. RollOrder.Where(kind => ForgeSacrificeRules.CanBePaid(kind, stepped, content))];
        int offerCount = Math.Min(ForgeCampState.TributeOfferCount, pool.Count);
        var chosen = new List<ForgeAscensionTributeKind>(offerCount);
        for (int i = 0; i < offerCount; i++)
        {
            int pick = rng.NextInt(pool.Count);
            chosen.Add(pool[pick]);
            pool.RemoveAt(pick);
        }

        return (stepped, new ForgeRoom(new ForgeCampState(chosen)));
    }
}
