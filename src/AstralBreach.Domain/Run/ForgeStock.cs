using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// Opens an Astral Forge Camp by rolling distinct Ascension tribute options deterministically from the player's
/// eligible pool, so every Forge Camp presents varied steep payment choices and never offers an impossible asset class.
/// </summary>
internal static class ForgeStock
{
    private const ulong ForgeSalt = 0x3C6EF372FE94F82BUL;

    public static (RunState State, RunRoom Room) Open(RunState state, RunContent content)
    {
        (RunState stepped, DeterministicRng rng) = state.Step(ForgeSalt);
        List<ForgeAscensionTributeKind> pool = EligibleTributes(stepped, content);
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

    private static List<ForgeAscensionTributeKind> EligibleTributes(RunState state, RunContent content)
    {
        var pool = new List<ForgeAscensionTributeKind>
        {
            ForgeAscensionTributeKind.AstralBullion,
            ForgeAscensionTributeKind.BloodTithe
        };

        if (state.Deck.CanLoseCard)
        {
            AddCardSacrificeTributes(pool, state.Deck, content);
        }

        if (ForgeAscensionRules.EligibleGearTargets(state.Deck.Cards, state.Loadout.ItemStash, state.Loadout.CommanderItems).Count > 0)
        {
            pool.Add(ForgeAscensionTributeKind.GearSmelt);
        }

        if (ForgeAscensionRules.EligibleRelics(state.Loadout.Relics).Count > 0)
        {
            pool.Add(ForgeAscensionTributeKind.RelicOffering);
        }

        return pool;
    }

    private static void AddCardSacrificeTributes(List<ForgeAscensionTributeKind> pool, RunDeck deck, RunContent content)
    {
        int unitCount = 0;
        int nonUnitCount = 0;
        int upgradedCount = 0;
        foreach (RunCardEntry card in deck.Cards)
        {
            if (content.Cards[card.CardDefId].Play.CardType == CardType.Unit)
            {
                unitCount++;
            }
            else
            {
                nonUnitCount++;
            }

            if (card.UpgradeLevel >= Content.CardUpgradeLevel.Upgraded)
            {
                upgradedCount++;
            }
        }

        if (unitCount >= 2)
        {
            pool.Add(ForgeAscensionTributeKind.UnitCannibalize);
        }

        if (nonUnitCount >= 1)
        {
            pool.Add(ForgeAscensionTributeKind.TacticalLiquidation);
        }

        if (HasEligibleOverclockedSacrifice(deck, content, upgradedCount))
        {
            pool.Add(ForgeAscensionTributeKind.OverclockedPurge);
        }
    }

    private static bool HasEligibleOverclockedSacrifice(RunDeck deck, RunContent content, int upgradedCount) =>
        upgradedCount >= 2 || (upgradedCount == 1 && deck.Cards.Any(card =>
            card.CanAscend(content.Cards[card.CardDefId]) && card.UpgradeLevel < Content.CardUpgradeLevel.Upgraded));
}
