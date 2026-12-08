using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Battle.Modes;
using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Policies;
using AstralBreach.Domain.Combat.Statuses;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Content.Effects.Amounts;
using AstralBreach.Domain.Content.Effects.Targeting;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;
using AstralBreach.Domain.Tests.Combat;

namespace AstralBreach.Domain.Tests.Battle;

/// <summary>
/// A battle is decided as soon as the events of the command that decided it are delivered, not at the next tick: what
/// a pulse opening or ending, a wave arriving, the commander's step, a repositioning or a card play sets off ends the
/// battle it decides, and what the battle's opening set off is judged as its mode starts it, so no later command is
/// taken on a battle already lost or won.
/// </summary>
public sealed class BattleDecisionTests
{
    private const int Lethal = 10_000;
    private static readonly UnitDefId AllyId = new("unit_net_ally");
    private static readonly CardInstanceId CardId = new(1);
    private static readonly HexCoord PlayerZoneHex = HexCoord.FromOffset(1, 1);

    /// <summary>
    /// What the pulse's opening sets off, such as a doctrine's reaction to the wave it brings, fells the commander: the
    /// battle is lost then, so the pulse's end opens no Command Phase and no play is taken.
    /// </summary>
    [Fact]
    public void ACommanderFelledAsAPulseOpensLosesTheBattleBeforeACommandPhaseTakesAPlay()
    {
        BattleAggregate battle = new BattleBuilder().WithUnit(EnemyStriking(DomainEventKinds.For<PulseStartedEvent>(), Lethal)).WithCards(FreeOrder()).Build();
        battle.BeginCommandPhase();

        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);

        AssertLost(battle);
        battle.EndClashPulse();
        AssertLost(battle);
        Assert.Equal(BattleCommandError.BattleEnded, Play(battle, targetHex: null).Error);
    }

    /// <summary>The second pulse's wave brings the doctrine's bearer, whose doctrine answers its arrival by felling the commander.</summary>
    [Fact]
    public void ACommanderFelledByADoctrinesAnswerToAWaveLosesTheBattleAsThePulseOpens()
    {
        var doctrine = new DoctrineDefinition(new DoctrineDefId("doctrine_net_strike"), "Net Strike", string.Empty, [Strike(DomainEventKinds.For<UnitDeployedEvent>(), Lethal, TriggerScope.Owner)]);
        BattleAggregate battle = new BattleBuilder()
            .WithSpawns(new EnemySpawnSpec(BattleBuilder.EnemyId, 5, 2, StartingTier: PromotionTiers.Base), new EnemySpawnSpec(BattleBuilder.EnemyId, 6, 2, SpawnPulse: 2, IsDoctrineBearer: true, StartingTier: PromotionTiers.Base))
            .WithDoctrine(doctrine)
            .WithCards(FreeOrder())
            .Build();
        battle.BeginCommandPhase();
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        battle.EndClashPulse();
        Assert.Equal((BattleOutcome.InProgress, BattlePhase.Command), (battle.Outcome, battle.Phase));

        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);

        AssertLost(battle);
        Assert.Equal(BattleCommandError.BattleEnded, Play(battle, targetHex: null).Error);
    }

    [Fact]
    public void TheLastEnemyFelledAsAPulseOpensWinsTheBattleThen()
    {
        BattleAggregate battle = new BattleBuilder().WithRelic(RelicStriking(DomainEventKinds.For<PulseStartedEvent>())).Build();
        battle.BeginCommandPhase();

        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);

        Assert.Equal((BattleOutcome.Victory, BattlePhase.Ended), (battle.Outcome, battle.Phase));
    }

    [Fact]
    public void ACommanderFelledAsAPulseEndsLosesTheBattleBeforeACommandPhaseTakesAPlay()
    {
        BattleAggregate battle = new BattleBuilder().WithUnit(EnemyStriking(DomainEventKinds.For<PulseEndedEvent>(), Lethal)).WithCards(FreeOrder()).Build();
        battle.BeginCommandPhase();
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);

        battle.EndClashPulse();

        AssertLost(battle);
        Assert.Equal(BattleCommandError.BattleEnded, Play(battle, targetHex: null).Error);
    }

    /// <summary>The commander lives through the strike as the real-time battle opens and falls to the one as the next wave arrives.</summary>
    [Fact]
    public void ACommanderFelledAsAWaveArrivesLosesTheRealtimeBattleBeforeTheNextPlay()
    {
        int strike = (UnitDefinitionBuilder.DefaultMaxHp / 2) + 1;
        BattleAggregate battle = new BattleBuilder().WithUnit(EnemyStriking(DomainEventKinds.For<PulseStartedEvent>(), strike)).WithCards(FreeOrder()).Build();
        battle.EnterRealtimeMode(BattleAggregate.OpeningCommandEnergy);
        Assert.Equal(BattleOutcome.InProgress, battle.Outcome);

        battle.AdvanceRealtimeWavePulse();

        AssertLost(battle);
        Assert.Equal(BattleCommandError.BattleEnded, Play(battle, targetHex: null).Error);
    }

    [Fact]
    public void ACommanderFelledAsTheBattleOpensLosesTheTacticalBattleBeforeACommandPhaseBegins()
    {
        BattleAggregate battle = new BattleBuilder().WithUnit(EnemyStriking(DomainEventKinds.For<UnitDeployedEvent>(), Lethal)).Build();
        var mode = new TacticalPulseModeController(
            new CardPlayService(new EffectExecutor()),
            new CombatTickService(new TargetingPolicyResolver(), new MovementPolicyResolver(new AStarHexPathfinder()), new EffectExecutor()),
            BattleAggregate.DefaultPulseDurationTicks);

        mode.Initialize(battle);

        AssertLost(battle);
    }

    [Fact]
    public void ACommanderFelledAsTheBattleOpensLosesTheRealtimeBattleBeforeItsFirstPlay()
    {
        BattleAggregate battle = new BattleBuilder().WithUnit(EnemyStriking(DomainEventKinds.For<UnitDeployedEvent>(), Lethal)).WithCards(FreeOrder()).Build();

        battle.EnterRealtimeMode(BattleAggregate.OpeningCommandEnergy);

        AssertLost(battle);
        Assert.Equal(BattleCommandError.BattleEnded, Play(battle, targetHex: null).Error);
    }

    /// <summary>Rift Bleed hurts a unit that moves, and the commander's step is a move.</summary>
    [Fact]
    public void ACommanderFelledByItsOwnStepLosesTheBattleBeforeTheNextPlay()
    {
        BattleAggregate battle = new BattleBuilder()
            .WithStatusHandlers([new RiftBleedHandler()])
            .WithCommanderHp(RiftBleedHandler.DamagePerStack, runMaxHp: null)
            .WithCards(FreeOrder())
            .Build();
        battle.BeginCommandPhase();
        battle.ApplyStatus(null, battle.PlayerCommanderId, StatusType.RiftBleed, stacks: 1);

        Assert.True(battle.TryMoveCommanderOneHex(OpenHexBesideTheCommander(battle)));

        AssertLost(battle);
        Assert.Equal(BattleCommandError.BattleEnded, Play(battle, targetHex: null).Error);
    }

    [Fact]
    public void ACommanderFelledByARepositioningLosesTheBattleThen()
    {
        BattleAggregate battle = new BattleBuilder()
            .WithUnit(EnemyStriking(DomainEventKinds.For<UnitMovedEvent>(), Lethal))
            .WithUnit(new UnitDefinitionBuilder().Named(AllyId, "Net Ally").Build())
            .Build();
        battle.BeginCommandPhase();
        Unit? ally = battle.TryDeployUnitFromCard(AllyId, Faction.Player, HexCoord.FromOffset(1, 0), new CardInstanceId(9), DeployedCardLoadouts.Plain);
        Assert.NotNull(ally);

        Assert.True(battle.TryRepositionUnit(ally.Id, PlayerZoneHex));

        AssertLost(battle);
    }

    [Fact]
    public void TheLastEnemyFelledByTheArrivalACardDeploysWinsTheBattleThen()
    {
        UnitDefinition ally = new UnitDefinitionBuilder()
            .Named(AllyId, "Net Ally")
            .WithInnateTriggers(Strike(DomainEventKinds.For<UnitDeployedEvent>(), Lethal, TriggerScope.Owner))
            .Build();
        var card = new CardDefinition(
            new CardDefId("card_test_deploy"),
            "Test Deploy",
            string.Empty,
            FactionTags.Neutral,
            new CardCost(Energy: 1),
            new CardPlay(CardType.Unit, CardTargetRule.DeployOrPromoteHex, DeployUnitDefId: AllyId));
        BattleAggregate battle = new BattleBuilder().WithUnit(ally).WithCards(CardInstance.Unmodified(CardId, card)).Build();
        battle.EnterRealtimeMode(BattleAggregate.OpeningCommandEnergy);

        Assert.True(Play(battle, PlayerZoneHex).Succeeded);

        Assert.Equal((BattleOutcome.Victory, BattlePhase.Ended), (battle.Outcome, battle.Phase));
    }

    private static void AssertLost(BattleAggregate battle) =>
        Assert.Equal((BattleOutcome.Defeat, BattlePhase.Ended), (battle.Outcome, battle.Phase));

    /// <summary>The encounter's enemy, which strikes every unit on the player's side for <paramref name="damage"/> whenever <paramref name="eventKind"/> is reported.</summary>
    private static UnitDefinition EnemyStriking(DomainEventKind eventKind, int damage) =>
        new UnitDefinitionBuilder()
            .Named(BattleBuilder.EnemyId, "Net Enemy")
            .WithInnateTriggers(Strike(eventKind, damage, TriggerScope.Any))
            .Build();

    /// <summary>A relic that fells every enemy whenever <paramref name="eventKind"/> is reported.</summary>
    private static RelicDefinition RelicStriking(DomainEventKind eventKind) =>
        new(new RelicDefId("relic_net_strike"), "Net Strike", string.Empty, FactionTags.Neutral, Trigger: Strike(eventKind, Lethal, TriggerScope.Any));

    /// <summary>A trigger dealing <paramref name="damage"/> True damage to every unit on the other side.</summary>
    private static TriggerDefinition Strike(DomainEventKind eventKind, int damage, TriggerScope scope) =>
        new(
            new AugmentDefId($"trigger_net_strike_{eventKind.Name}"),
            "Net Strike",
            string.Empty,
            new TriggerReaction(
                eventKind,
                TriggerPriority.Innate,
                scope,
                [new TargetedStep(new AllSelector(TargetSide.Enemies), [new DamageAction(DamageType.True, new FlatAmount(damage))], [])],
                AfterActivations: 1,
                FireOnce: false),
            new TriggerAttachment());

    /// <summary>An order that costs nothing, needs no target and does nothing, so only the battle's end refuses it.</summary>
    private static CardInstance FreeOrder() =>
        CardInstance.Unmodified(CardId, new CardDefinition(
            new CardDefId("card_test_order"),
            "Test Order",
            string.Empty,
            FactionTags.Neutral,
            new CardCost(Energy: 0),
            new CardPlay(CardType.Order, CardTargetRule.None)));

    private static CardPlayOutcome Play(BattleAggregate battle, HexCoord? targetHex) =>
        new CardPlayService(new EffectExecutor()).PlayCard(battle, CardId, targetHex);

    private static HexCoord OpenHexBesideTheCommander(BattleAggregate battle) =>
        battle.Grid.GetValidNeighbors(battle.Grid.GetUnitPosition(battle.PlayerCommanderId)!.Value).First(hex => !battle.Grid.IsOccupied(hex));
}
