using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Combat.Abilities.Execution;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using static AstralBreach.Domain.Tests.Combat.ExpansionContent;

namespace AstralBreach.Domain.Tests.Combat;

public sealed class EmbersAndForgingTests
{
    private readonly ExpansionFixture _fixture = new();

    private static readonly HexCoord EnemyHex = HexCoord.FromOffset(6, 3);

    [Fact]
    public void ACardCostingStarsIsBlockedWithoutEnoughAndChangesNothing()
    {
        (BattleAggregate battle, _, CardInstance spendCard, Unit enemy) = StarScenario();
        int enemyHpBefore = enemy.CurrentHp;
        Assert.Equal(0, battle.Embers);

        // Insufficient Stars (need 2, have 0) -> play is blocked and Energy/Hand remain intact.
        double energyBeforeReject = battle.Energy;
        CardPlayOutcome rejected = new CardPlayService(new EffectExecutor()).PlayCard(battle, spendCard.Id, EnemyHex);

        Assert.False(rejected.Succeeded);
        Assert.Equal(BattleCommandError.NotEnoughEmber, rejected.Error);
        Assert.Equal(0, battle.Embers);
        Assert.Equal(energyBeforeReject, battle.Energy, precision: 6);
        Assert.Contains(spendCard, battle.Deck.Hand);
        Assert.Equal(enemyHpBefore, enemy.CurrentHp);
    }

    [Fact]
    public void ACardGrantingStarsAwardsThem()
    {
        (BattleAggregate battle, CardInstance hoardCard, _, _) = StarScenario();

        CardPlayOutcome hoardRes = new CardPlayService(new EffectExecutor()).PlayCard(battle, hoardCard.Id, null);

        Assert.True(hoardRes.Succeeded);
        Assert.Equal(2, battle.Embers);
    }

    [Fact]
    public void StarsPersistAcrossCommandPhasesWhileEnergyResets()
    {
        (BattleAggregate battle, CardInstance hoardCard, _, _) = StarScenario();
        new CardPlayService(new EffectExecutor()).PlayCard(battle, hoardCard.Id, null);

        // Transition through Clash Pulse into next Command Phase -> Stars MUST persist (while Energy resets).
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        battle.EndClashPulse();

        Assert.Equal(BattlePhase.Command, battle.Phase);
        Assert.Equal(2, battle.Embers);
        Assert.Equal(BattleAggregate.BaseCommandEnergy, battle.Energy, precision: 6);
    }

    [Fact]
    public void ACardCostingStarsDeductsThemAndDealsItsDamageOnceTheyAreEarned()
    {
        (BattleAggregate battle, CardInstance hoardCard, CardInstance spendCard, Unit enemy) = StarScenario();
        int enemyHpBefore = enemy.CurrentHp;
        var cardPlay = new CardPlayService(new EffectExecutor());
        cardPlay.PlayCard(battle, hoardCard.Id, null);
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        battle.EndClashPulse();

        // Find spendCard in hand (deck only has 2 cards, draw count is 5 -> always in hand).
        Assert.Contains(spendCard, battle.Deck.Hand);

        // Playing spendCard succeeds, deducts 2 Stars, and deals 25 Flux damage.
        CardPlayOutcome spendRes = cardPlay.PlayCard(battle, spendCard.Id, EnemyHex);
        Assert.True(spendRes.Succeeded);
        Assert.Equal(0, battle.Embers);
        Assert.Equal(enemyHpBefore - 25, enemy.CurrentHp);
    }

    [Fact]
    public void AFirstForgeDeploysTheConstructWithItsShield()
    {
        (BattleAggregate battle, CardInstance[] forges) = ForgeScenario();

        // 1st play (Colossus absent): deploys forge_colossus_construct with 18 Shield, Tier 1, ForgeCount == 0.
        PlayForge(battle, forges[0]);

        Assert.Equal(1, battle.Embers);
        Unit colossus = Colossus(battle);
        Assert.Equal(1, colossus.Tier);
        Assert.Equal(0, colossus.ForgeCount);
        Assert.Equal(18, colossus.Shield);
    }

    [Fact]
    public void ASecondForgeBuffsTheExistingConstructWithoutPromotingIt()
    {
        (BattleAggregate battle, CardInstance[] forges) = ForgeScenario();
        PlayForge(battle, forges[0]);
        Unit colossus = Colossus(battle);
        int baseAtk = colossus.Stats.Offense.Attack;
        int baseMaxHp = colossus.Stats.MaxHp;

        // 2nd play (1st forge on existing): buffs +5 ATK, +10 MaxHP, +18 Shield, ForgeCount == 1, still Tier 1.
        PlayForge(battle, forges[1]);

        Assert.Equal(2, battle.Embers);
        Assert.Equal(1, colossus.Tier);
        Assert.Equal(1, colossus.ForgeCount);
        Assert.Equal(baseAtk + 5, colossus.Stats.Offense.Attack);
        Assert.Equal(baseMaxHp + 10, colossus.Stats.MaxHp);
        Assert.Equal(36, colossus.Shield);
    }

    [Fact]
    public void AThirdForgeAutoPromotesTheConstructToTierTwo()
    {
        (BattleAggregate battle, CardInstance[] forges) = ForgeScenario();
        PlayForge(battle, forges[0]);
        PlayForge(battle, forges[1]);
        Unit colossus = Colossus(battle);

        // 3rd play (2nd forge on existing): buffs and auto-promotes Colossus to Tier 2!
        PlayForge(battle, forges[2]);

        Assert.Equal(3, battle.Embers);
        Assert.Equal(2, colossus.ForgeCount);
        Assert.Equal(2, colossus.Tier);
        Assert.Contains(
            _fixture.Events.Events.OfType<UnitPromotedEvent>(),
            e => e.UnitId == colossus.Id && e.NewTier == 2);
    }

    [Fact]
    public void AnEnemyForgeBuildsNoConstructWhereThePlayersForgeBuildsOne()
    {
        BattleAggregate battle = _fixture.CreateBattle([]);
        Unit enemy = battle.GetAliveUnits(Faction.Enemy)[0];
        ForgeConstructStep[] forge = [new ForgeConstructStep(ForgeColossusDefId, AttackBonus: 5, MaxHpBonus: 10, ShieldBonus: 18)];
        var executor = new EffectExecutor();

        executor.Execute(forge, new EffectContext(battle, enemy, Faction.Enemy, null, null, SourceHex: null, XValue: 0));

        Assert.DoesNotContain(battle.GetAliveUnits(Faction.Player), static u => u.Definition.Id == ForgeColossusDefId);
        Assert.DoesNotContain(battle.GetAliveUnits(Faction.Enemy), static u => u.Definition.Id == ForgeColossusDefId);

        executor.Execute(forge, new EffectContext(battle, battle.PlayerCommander, Faction.Player, null, null, SourceHex: null, XValue: 0));

        Assert.Contains(battle.GetAliveUnits(Faction.Player), static u => u.Definition.Id == ForgeColossusDefId);
    }

    private (BattleAggregate Battle, CardInstance Hoard, CardInstance Spend, Unit Enemy) StarScenario()
    {
        var starGrantCardDef = new CardDefinition(
            new CardDefId("card_test_hoard"),
            "Celestial Hoard",
            "Gain 2 Stars.",
            FactionTag.Neutral,
            new CardCost(Energy: 0),
            new CardPlay(CardType.Order, CardTargetRule.None, EmbersGranted: 2));

        var starSpendCardDef = new CardDefinition(
            new CardDefId("card_test_star_strike"),
            "Star Strike",
            "Spend 2 Stars to deal 25 Flux damage.",
            FactionTag.Neutral,
            new CardCost(Energy: 1, Ember: 2),
            new CardPlay(CardType.Order, CardTargetRule.AnyEnemy, OrderEffects: [TestSteps.DamageTarget(25)]));

        var hoardCard = CardInstance.Unmodified(new CardInstanceId(1), starGrantCardDef);
        var spendCard = CardInstance.Unmodified(new CardInstanceId(2), starSpendCardDef);

        BattleAggregate battle = _fixture.CreateBattle([hoardCard, spendCard]);
        battle.BeginCommandPhase();
        Unit enemy = battle.GetUnit(battle.Grid.GetOccupant(EnemyHex)!.Value)!;
        return (battle, hoardCard, spendCard, enemy);
    }

    private (BattleAggregate Battle, CardInstance[] Forges) ForgeScenario()
    {
        var forgeCardDef = new CardDefinition(
            new CardDefId("card_test_stoke"),
            "Stoke the Forge",
            "Forge Colossus and gain 1 Star.",
            FactionTag.Neutral,
            new CardCost(Energy: 1),
            new CardPlay(
                CardType.Order,
                CardTargetRule.None,
                OrderEffects: [new ForgeConstructStep(new UnitDefId("forge_colossus_construct"), 5, 10, 18)],
                EmbersGranted: 1));

        CardInstance[] forges = Enumerable.Range(1, 3).Select(id => CardInstance.Unmodified(new CardInstanceId(id), forgeCardDef)).ToArray();
        BattleAggregate battle = _fixture.CreateBattle(forges);
        battle.BeginCommandPhase();
        return (battle, forges);
    }

    private static void PlayForge(BattleAggregate battle, CardInstance forge) =>
        Assert.True(new CardPlayService(new EffectExecutor()).PlayCard(battle, forge.Id, null).Succeeded);

    private static Unit Colossus(BattleAggregate battle) =>
        Assert.Single(battle.GetAliveUnits(Faction.Player), u => u.Definition.Id == ForgeColossusDefId);
}
