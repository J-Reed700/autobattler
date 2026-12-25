using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Battle.Modes;
using AstralBreach.Domain.Battle.Setup;
using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Combat.Policies;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;
using AstralBreach.Domain.Tests.Combat;

namespace AstralBreach.Domain.Tests.Battle;

public sealed class BattleValidationAndJudgeTests
{
    private static readonly CardInstanceId CardId = new(1);

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    public void BattleCommanderRejectsStartingHpBelowOne(int startingHp)
    {
        UnitDefinition cmd = new UnitDefinitionBuilder().OfClass(UnitClass.Commander).Build();

        Assert.Throws<ArgumentOutOfRangeException>(() => new BattleCommander(cmd, startingHp, RunMaxHp: null, Items: []));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void BattleSectorRejectsActNumberBelowOne(int actNumber)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new BattleSector(actNumber, FloorIndex: 0, BreachDepth: 0, SectorModifier.None));
    }

    [Fact]
    public void DomainTriggerListenerRejectsOwnerScopeWithoutOwnerId()
    {
        var reaction = new TriggerReaction(
            DomainEventKinds.For<UnitDiedEvent>(),
            TriggerPriority.Augment,
            TriggerScope.Owner,
            [],
            AfterActivations: 1,
            FireOnce: false);

        Assert.Throws<ArgumentException>(() =>
            new DomainTriggerListener(new MiniCombatContext(), new EffectExecutor(), reaction, ownerUnitId: null, Faction.Player));
    }

    [Fact]
    public void RealtimeBlitzNoOpsRejectNullBattle()
    {
        var mode = new RealtimeBlitzModeController(
            new CardPlayService(new EffectExecutor()),
            new CombatTickService(new TargetingPolicyResolver(), new MovementPolicyResolver(new AStarHexPathfinder()), new EffectExecutor()),
            BattleAggregate.DefaultPulseDurationTicks);
        var hex = HexCoord.FromOffset(0, 0);

        Assert.Throws<ArgumentNullException>(() => mode.CanMoveCommanderTo(null!, hex));
        Assert.Throws<ArgumentNullException>(() => mode.TryMoveCommander(null!, hex));
        Assert.Throws<ArgumentNullException>(() => mode.CanRepositionUnitTo(null!, new UnitId(1), hex));
        Assert.Throws<ArgumentNullException>(() => mode.TryRepositionUnit(null!, new UnitId(1), hex));
        Assert.Throws<ArgumentNullException>(() => mode.CanStartClashPulse(null!));
        Assert.Throws<ArgumentNullException>(() => mode.StartClashPulse(null!));
    }

    [Fact]
    public void CardCostJudgeFollowsPrecedenceAndResourceRefusalIgnoresHealth()
    {
        CardDefinition bloodOrder = new(
            new CardDefId("card_blood"),
            "Blood",
            "d",
            FactionTag.Neutral,
            new CardCost(Energy: 2, Ember: 1),
            new CardPlay(CardType.Order, CardTargetRule.None, OrderEffects: [new PayCommanderHealthStep(5)]));
        var instance = CardInstance.Unmodified(CardId, bloodOrder);
        BattleAggregate battle = TestBattles.AgainstOneEnemy(EncounterTier.Skirmish, [instance], breachDepth: 0, commanderStartingHp: 5);

        battle.EnterRealtimeMode(1);
        Assert.Equal(BattleCommandError.NotEnoughEnergy, CardCostJudge.RefusalFor(instance, battle));

        battle.AddEnergy(1);
        Assert.Equal(BattleCommandError.NotEnoughEmber, CardCostJudge.RefusalFor(instance, battle));

        battle.AddEmbers(1);
        Assert.Equal(BattleCommandError.None, CardCostJudge.ResourceRefusalFor(instance, battle));
        Assert.Equal(BattleCommandError.CommanderHpTooLow, CardCostJudge.RefusalFor(instance, battle));

        CardDefinition xCard = bloodOrder with { Cost = new CardCost(Energy: 0, IsXCost: true) };
        BattleAggregate emptyEnergy = TestBattles.AgainstOneEnemy(EncounterTier.Skirmish, [], breachDepth: 0);
        emptyEnergy.EnterRealtimeMode(0);
        Assert.Equal(BattleCommandError.XCostNeedsEnergy, CardCostJudge.RefusalFor(CardInstance.Unmodified(CardId, xCard), emptyEnergy));
    }

    [Fact]
    public void IsPolarityActiveTracksConduitAndPlayerEclipseUnitsOnly()
    {
        UnitDefinition eclipseEnemy = new UnitDefinitionBuilder().Named(BattleBuilder.EnemyId, "E").WithTraits(UnitTrait.Eclipse).Build();
        BattleAggregate noPolarity = new BattleBuilder().WithUnit(eclipseEnemy).Build();
        Assert.False(noPolarity.IsPolarityActive);

        noPolarity.AddConduit(1);
        Assert.True(noPolarity.IsPolarityActive);

        UnitDefinition eclipseAlly = new UnitDefinitionBuilder().Named(new UnitDefId("ally_eclipse"), "EA").WithTraits(UnitTrait.Eclipse).Build();
        BattleAggregate withEclipseAlly = new BattleBuilder().WithUnit(eclipseAlly).Build();
        Assert.False(withEclipseAlly.IsPolarityActive);
        Assert.NotNull(withEclipseAlly.TryDeployUnitFromCard(eclipseAlly.Id, Faction.Player, HexCoord.FromOffset(0, 0), new CardInstanceId(1), DeployedCardLoadouts.Plain));
        Assert.True(withEclipseAlly.IsPolarityActive);
    }
}
