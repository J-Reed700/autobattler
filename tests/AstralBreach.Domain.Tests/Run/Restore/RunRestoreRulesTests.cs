using System.Collections.Immutable;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run.Restore;

/// <summary>
/// The states the rule tests break must restore unbroken, or a case would pass on a rule other than its own; and every
/// state at a rule's boundary that play produces must restore too, or a rule drawn a step too tight would refuse real
/// saves. The rule tests are one class per rule type: RunProgressRulesTests, RunDeckRulesTests and so on.
/// </summary>
public sealed class RunRestoreRulesTests
{
    /// <summary>States <see cref="RunPlayer"/> plays to, each restored on the map it was played on.</summary>
    private static readonly ImmutableArray<(string Name, Func<(RunMemento Memento, ActMap Map)> State)> PlayedStates =
    [
        ("started", static () => (RestoreFixture.Started(), RestoreFixture.Map)),
        ("started at the deepest breach depth", static () => (RestoreFixture.StartedAt(BreachDepthModifiers.MaxBreachDepth), RestoreFixture.Map)),
        ("started at the lowest max HP", static () => (RestoreFixture.StartedFrail(), RestoreFixture.Map)),
        ("in battle", static () => (RestoreFixture.InBattle(), RestoreFixture.Map)),
        ("in battle on an elite", static () => (RestoreFixture.InBattleOnElite(), RestoreFixture.Map)),
        ("at a reward", static () => (RestoreFixture.AtReward(), RestoreFixture.Map)),
        ("at an elite's reward", static () => (RestoreFixture.AtEliteReward(), RestoreFixture.Map)),
        ("at an apex reward with both its relic and its item claimed", static () => (RestoreFixture.AtApexReward(), RestoreFixture.Map)),
        ("at the forge", static () => (RestoreFixture.AtForge(), RestoreFixture.Map)),
        ("at the Void Market", static () => (RestoreFixture.AtShop(), RestoreFixture.Map)),
        ("at the Void Market after a reroll", static () => (RestoreFixture.AtShopRerolled(), RestoreFixture.Map)),
        ("at a shrine", static () => (RestoreFixture.AtShrine(), RestoreFixture.Map)),
        ("at a vault", static () => (RestoreFixture.AtVault(), RestoreFixture.Map)),
        ("at an armory", static () => (RestoreFixture.AtArmory(), RestoreFixture.Map)),
        ("back on the map", static () => (RestoreFixture.BackOnTheMap(), RestoreFixture.Map)),
        ("on the boss with gear and an enchantment", static () => (RestoreFixture.OnTheBoss(), RestoreFixture.Map)),
        ("at the act transition", static () => (RestoreFixture.AtTransition(), RestoreFixture.Map)),
        ("at the act transition with its relic claimed", static () => (RestoreFixture.AtTransitionRelicClaimed(), RestoreFixture.Map)),
        ("at the transition into the last act", RestoreFixture.AtTransitionIntoLastAct),
        ("on the last act's boss", RestoreFixture.OnTheLastBoss)
    ];

    /// <summary>
    /// Played states moved to the edge of a rule: each value is one play produces, by a clamp or by playing on, that a
    /// short seeded run doesn't happen to reach.
    /// </summary>
    private static readonly ImmutableArray<(string Name, Func<RunMemento> Memento)> BoundaryStates =
    [
        ("at 1 HP", static () => RestoreFixture.Started() with { CurrentHp = 1 }),
        ("every Salvage spent", static () => RestoreFixture.Started() with { Salvage = 0 }),
        ("rare pity at its cap", static () => RestoreFixture.Started() with { RarePityOffset = RunAggregate.MaxRarePityOffset }),
        ("deck at its smallest", static () => RestoreFixture.Started() with { Deck = [.. RestoreFixture.Started().Deck.Take(RunAggregate.MinimumDeckSize)] }),
        ("offer history full", static () => RestoreFixture.Started() with
        {
            RecentlyOfferedCardIds = [.. Enumerable.Range(0, RunAggregate.MaxRecentOfferedCards).Select(static i => new CardDefId($"card_offered_{i}"))]
        }),
        ("Void Market at its lowest prices", static () => RestoreFixture.AtShop(static shop => shop with
        {
            Cards = [.. shop.Cards.Select(static offer => offer with { Price = RunAggregate.MinimumShopPrice })],
            Relics = [.. shop.Relics.Select(static offer => offer with { Price = RunAggregate.MinimumShopPrice })],
            Items = [.. shop.Items.Select(static offer => offer with { Price = RunAggregate.MinimumShopPrice })],
            CardRemovalPrice = RunAggregate.MinimumShopPrice,
            RerollPrice = RunAggregate.MinimumShopPrice
        })),
        ("reward of no Salvage", static () => RestoreFixture.AtReward(static reward => reward with { SalvageReward = 0 })),
        ("vault of no Salvage", static () => RestoreFixture.AtVault() with { ActiveVault = RestoreFixture.Vault with { SalvageOffer = 0 } }),
        ("transition awarding nothing", static () => RestoreFixture.AtTransition(static transition => transition with
        {
            SalvageAwarded = 0,
            HpRestored = 0,
            MaxHpBonus = 0
        }))
    ];

    public static TheoryData<string> PlayedStateNames() => new(PlayedStates.Select(static state => state.Name));

    public static TheoryData<string> BoundaryStateNames() => new(BoundaryStates.Select(static state => state.Name));

    [Theory]
    [MemberData(nameof(PlayedStateNames))]
    public void APlayedStateRestores(string stateName)
    {
        (RunMemento memento, ActMap map) = PlayedStates.Single(state => state.Name == stateName).State();

        RunAggregate restored = RestoreFixture.Restore(memento, map);

        Assert.Equivalent(memento, restored.ToMemento(), strict: true);
    }

    [Theory]
    [MemberData(nameof(BoundaryStateNames))]
    public void AStateAtARulesBoundaryRestores(string stateName)
    {
        RunMemento memento = BoundaryStates.Single(state => state.Name == stateName).Memento();

        RunAggregate restored = RestoreFixture.Restore(memento, RestoreFixture.Map);

        Assert.Equivalent(memento, restored.ToMemento(), strict: true);
    }

    /// <summary>The played states reach what they are named for, so the acceptance above covers what it claims.</summary>
    [Fact]
    public void ThePlayedStatesReachWhatTheyAreNamedFor()
    {
        Assert.Equal(RunAggregate.MinimumMaxHp, RestoreFixture.StartedFrail().MaxHp);
        Assert.Equal(BreachDepthModifiers.MaxBreachDepth, RestoreFixture.StartedAt(BreachDepthModifiers.MaxBreachDepth).BreachDepth);
        Assert.Equal(MapNodeType.Elite, RestoreFixture.Map.GetNode(RestoreFixture.InBattleOnElite().CurrentNodeId!.Value).NodeType);
        Assert.True(RestoreFixture.AtApexReward().PendingReward is { RelicClaimed: true, ItemClaimed: true, AllowBothMajorSpoils: true });
        Assert.True(RestoreFixture.AtEliteReward().PendingReward is { RelicReward: not null, ItemReward: not null, AllowBothMajorSpoils: false });
        Assert.Equal(1, RestoreFixture.AtShopRerolled().ActiveShop!.RerollCount);
        Assert.Contains(RestoreFixture.AtShop().ActiveShop!.Cards, static offer => offer.IsExotic);
        RunMemento geared = RestoreFixture.OnTheBoss();
        Assert.Equal(RunAggregate.MaxItemsPerUnit, geared.CommanderEquippedItemIds.Count);
        Assert.Contains(geared.Deck, static card => card.EquippedItemIds.Count == RunAggregate.MaxItemsPerUnit && card.EnchantmentId is not null);
        ActTransitionState intoLastAct = RestoreFixture.AtTransitionIntoLastAct().Memento.PendingActTransition!;
        Assert.Equal((2, RunAggregate.TotalActs), (intoLastAct.CompletedActNumber, intoLastAct.NextActNumber));
        Assert.Equal(RunAggregate.TotalActs, RestoreFixture.OnTheLastBoss().Memento.ActNumber);
    }
}
