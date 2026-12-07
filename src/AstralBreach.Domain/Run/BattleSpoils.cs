using System.Collections.Immutable;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run.Picking;

namespace AstralBreach.Domain.Run;

/// <summary>
/// The spoils of a won skirmish or elite: its Salvage, paid at once, and a reward to claim from. The reward offers
/// cards, which can drop upgraded, and may add an item; an elite adds a relic and may add a hero trophy. An apex
/// battle (see <see cref="MapNode.IsApex"/>) leads with a heroic card when one can be, and both its relic and item can
/// be claimed.
/// </summary>
internal static class BattleSpoils
{
    private const ulong RewardSalt = 0x243F6A8885A308D3UL;
    private const int CardChoiceCount = 3;
    private const double EliteCosmeticChance = 0.80;

    /// <summary>Before <see cref="ItemEveryWinFromAct"/>, an ordinary battle drops an item on the first win and then on each one this many wins after the last.</summary>
    private const int AlternateWins = 2;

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
        ImmutableArray<int> upgradeLevels = UpgradeLevels(cards.Cards.Length, SectorModifierRules.For(node.Modifier), stepped.ActNumber, rng);
        ImmutableArray<int> startingTiers = StartingTiers(cards.Cards, stepped.ActNumber, rng);
        RelicDefId? relic = elite ? EliteRelic(stepped, content, rng, apex) : null;
        ItemDefId? item = ItemDrop(stepped, content, node, rng);
        CosmeticDefId? cosmetic = elite ? EliteTrophy(stepped, content, rng, apex, ownedCosmeticIds) : null;
        var reward = new BattleRewardState(
            SalvageReward: salvage,
            CardDraft: new CardDraft([.. cards.Cards.Select(static card => card.Id)], upgradeLevels, startingTiers, Claimed: false),
            MajorSpoils: new MajorSpoils(relic, RelicClaimed: false, item, ItemClaimed: false, AllowBoth: apex),
            CosmeticReward: cosmetic);
        return (stepped with { Offers = cards.History }).In(new RewardRoom(reward));
    }

    /// <summary>A Flux Surge sector upgrades every card; elsewhere the chance of each grows with the act.</summary>
    private static ImmutableArray<int> UpgradeLevels(int cardCount, SectorModifierRule sector, int actNumber, DeterministicRng rng)
    {
        double chance = sector.UpgradesEveryRewardCard ? 1.0 : CardUpgradeOdds.ForReward(actNumber);
        ImmutableArray<int>.Builder levels = ImmutableArray.CreateBuilder<int>(cardCount);
        for (int i = 0; i < cardCount; i++)
        {
            bool upgraded = chance >= 1.0 || (chance > 0.0 && rng.NextDouble() < chance);
            levels.Add(upgraded ? CardUpgradeLevel.Upgraded : 0);
        }

        return levels.MoveToImmutable();
    }

    private static ImmutableArray<int> StartingTiers(ImmutableArray<CardDefinition> cards, int actNumber, DeterministicRng rng)
    {
        double veteranChance = CardStartingTierOdds.ForReward(actNumber);
        ImmutableArray<int>.Builder tiers = ImmutableArray.CreateBuilder<int>(cards.Length);
        foreach (CardDefinition card in cards)
        {
            tiers.Add(CardStartingTierOdds.RollForUnit(RunCardKinds.CanAscend(card), veteranChance, rng));
        }

        return tiers.MoveToImmutable();
    }

    private static RelicDefId? EliteRelic(RunState state, RunContent content, DeterministicRng rng, bool apex)
    {
        bool preferRare = state.ActNumber >= RarerDropsFromAct || apex;
        List<RelicDefinition> relics = RunPickers.UnownedRelics(state, content).Pick(count: 1, rng, preferRare);
        return relics.Count > 0 ? relics[0].Id : null;
    }

    /// <summary>
    /// An elite or a sector that guarantees an item always drops one, leaning rare, and an apex one leans mythic. Other
    /// battles drop one on alternate wins, and on every win late in the run.
    /// </summary>
    private static ItemDefId? ItemDrop(RunState state, RunContent content, MapNode node, DeterministicRng rng)
    {
        ItemDraw? draw = content.ItemPool.IsEmpty ? null : ItemDrawFor(state, node);
        return draw is null ? null : ItemPicker.PickWeighted(content.ItemPool, rng, draw).Id;
    }

    private static ItemDraw? ItemDrawFor(RunState state, MapNode node)
    {
        int actNumber = state.ActNumber;
        if (node.NodeType == MapNodeType.Elite || SectorModifierRules.For(node.Modifier).GuaranteesItem)
        {
            return new ItemDraw(node.IsApex ? DropLean.Mythic : DropLean.Rare, actNumber);
        }

        bool drops = state.Progress.BattlesWon % AlternateWins == 1 || actNumber >= ItemEveryWinFromAct;
        return drops ? new ItemDraw(DropLean.Ordinary, actNumber) : null;
    }

    /// <summary>An elite's hero trophy is cosmetic, so it comes on top of the other spoils and never competes with the relic or the gear.</summary>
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
