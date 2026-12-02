using System.Collections.Immutable;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run.Picking;

namespace AstralBreach.Domain.Run;

/// <summary>
/// The spoils of a won skirmish or elite: its Salvage, paid at once, and a reward to claim from. The reward offers
/// cards, which can drop upgraded, and may add an item; an elite adds a relic and may add a hero trophy. A battle in
/// an Overclocked sector is an apex battle: its first card is heroic when one can be, and both its relic and item can
/// be claimed.
/// </summary>
internal static class BattleSpoils
{
    private const ulong RewardSalt = 0x243F6A8885A308D3UL;
    private const int CardChoiceCount = 3;
    private const double EliteCosmeticChance = 0.80;

    /// <summary>From this act on, relic and trophy drops lean rarer.</summary>
    private const int RarerDropsFromAct = 2;

    /// <summary>From this act on, every won battle drops an item, not just every other one.</summary>
    private const int ItemEveryWinFromAct = 3;

    public static RunState Award(RunState state, RunContent content, MapNode node, IReadOnlySet<CosmeticDefId> ownedCosmeticIds)
    {
        int salvage = BattleSalvage.ForBattle(node, state.ActNumber);
        (RunState stepped, DeterministicRng rng) = state.Earning(salvage).Step(RewardSalt);
        bool elite = node.NodeType == MapNodeType.Elite;
        bool apex = node.IsApex;
        CardPicks cards = RewardCardPicks.Pick(
            RunPickers.CardOffers(stepped, rng),
            content.CardPool,
            new RewardCardDraw(CardChoiceCount, EliteOdds: elite, HeroicFirst: apex, TracksPity: true));
        ImmutableArray<int> upgradeLevels = UpgradeLevels(cards.Cards.Length, node.Modifier, stepped.ActNumber, rng);
        RelicDefId? relic = elite ? EliteRelic(stepped, content, rng, apex) : null;
        ItemDefId? item = ItemDrop(stepped, content, node, rng);
        CosmeticDefId? cosmetic = elite ? EliteTrophy(stepped, content, rng, apex, ownedCosmeticIds) : null;
        var reward = new BattleRewardState(
            SalvageReward: salvage,
            CardChoices: [.. cards.Cards.Select(static card => card.Id)],
            RelicReward: relic,
            CardClaimed: false,
            RelicClaimed: false,
            ItemReward: item,
            ItemClaimed: false,
            CardUpgradeLevels: upgradeLevels,
            AllowBothMajorSpoils: apex,
            CosmeticReward: cosmetic,
            CosmeticClaimed: false);
        return (stepped with { Offers = cards.History }).In(new RewardRoom(reward));
    }

    /// <summary>A Flux Surge sector upgrades every card; elsewhere the chance of each grows with the act.</summary>
    private static ImmutableArray<int> UpgradeLevels(int cardCount, SectorModifier modifier, int actNumber, DeterministicRng rng)
    {
        double chance = modifier == SectorModifier.FluxSurge ? 1.0 : UpgradeChance(actNumber);
        ImmutableArray<int>.Builder levels = ImmutableArray.CreateBuilder<int>(cardCount);
        for (int i = 0; i < cardCount; i++)
        {
            bool upgraded = chance >= 1.0 || (chance > 0.0 && rng.NextDouble() < chance);
            levels.Add(upgraded ? CardInstance.UpgradedLevel : 0);
        }

        return levels.MoveToImmutable();
    }

    /// <summary>The chance a reward card comes upgraded outside a Flux Surge sector, by act: none in act 1, then growing with the act.</summary>
    private static double UpgradeChance(int actNumber) => actNumber switch
    {
        1 => 0.0,
        2 => 0.25,
        _ => 0.50
    };

    private static RelicDefId? EliteRelic(RunState state, RunContent content, DeterministicRng rng, bool apex)
    {
        bool preferRare = state.ActNumber >= RarerDropsFromAct || apex;
        List<RelicDefinition> relics = RunPickers.UnownedRelics(state, content).Pick(count: 1, rng, preferRare);
        return relics.Count > 0 ? relics[0].Id : null;
    }

    /// <summary>
    /// An elite or a Bounty Signal sector always drops an item, leaning rare, and an apex one leans mythic. Other battles
    /// drop one on every odd-numbered win, and on every win late in the run.
    /// </summary>
    private static ItemDefId? ItemDrop(RunState state, RunContent content, MapNode node, DeterministicRng rng)
    {
        int actNumber = state.ActNumber;
        ItemDraw? draw = content.ItemPool.IsEmpty ? null
            : node.NodeType == MapNodeType.Elite || node.Modifier == SectorModifier.BountySignal
                ? new ItemDraw(AlwaysPreferHighRarity: true, actNumber, BoostMythic: node.IsApex)
                : state.Progress.BattlesWon % 2 == 1 || actNumber >= ItemEveryWinFromAct
                    ? new ItemDraw(AlwaysPreferHighRarity: false, actNumber, BoostMythic: false)
                    : null;
        return draw is null ? null : ItemPicker.PickWeighted(content.ItemPool, rng, draw).Id;
    }

    // Elite battles roll a strictly cosmetic hero trophy ON TOP OF normal spoils (never competes with Relic or Gear).
    private static CosmeticDefId? EliteTrophy(
        RunState state, RunContent content, DeterministicRng rng, bool apex, IReadOnlySet<CosmeticDefId> ownedCosmeticIds)
    {
        if (content.CosmeticPool.IsEmpty || !(apex || rng.NextDouble() < EliteCosmeticChance))
        {
            return null;
        }

        bool preferMythic = state.ActNumber >= RarerDropsFromAct || apex;
        return CosmeticDropPicker.Pick(content.CosmeticPool, ownedCosmeticIds, rng, preferMythic, isBoss: false);
    }
}
