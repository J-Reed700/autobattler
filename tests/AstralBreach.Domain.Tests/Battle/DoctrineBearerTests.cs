using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Battle.Setup;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Content.Effects.Amounts;
using AstralBreach.Domain.Content.Effects.Targeting;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Tests.Combat;

namespace AstralBreach.Domain.Tests.Battle;

/// <summary>
/// An encounter's doctrine rides on its bearer: the one spawn marked so arrives carrying the doctrine's triggers, which
/// act in its name and hold while it lives. Here the doctrine shields every enemy by its source's Flux as each pulse
/// starts. The bearer, Flux 30, arrives after a guard of Flux 7, so a shield of 30 is the bearer's and no other's.
/// </summary>
public sealed class DoctrineBearerTests
{
    private const int BearerFlux = 30;
    private static readonly UnitDefId GuardId = new("unit_net_guard");
    private static readonly UnitDefId BearerId = new("unit_net_bearer");

    private static readonly DoctrineDefinition ShieldWall = new(
        new DoctrineDefId("doctrine_net_shield_wall"),
        "Net Shield Wall",
        "Every enemy gains Shield as each pulse starts.",
        [
            new TriggerDefinition(
                new AugmentDefId("doctrine_net_shield_wall_pulse"),
                "Net Shield Wall",
                string.Empty,
                new TriggerReaction(
                    DomainEventKinds.For<PulseStartedEvent>(),
                    TriggerPriority.Doctrine,
                    TriggerScope.Any,
                    [new TargetedStep(new AllSelector(TargetSide.Allies), [new GrantShieldAction(new FluxScaledAmount(0, 1.0))], [])],
                    AfterActivations: 1,
                    FireOnce: false),
                new TriggerAttachment())
        ]);

    [Fact]
    public void TheBearerArrivesCarryingTheDoctrineAndShieldsTheSquadInItsOwnName()
    {
        BattleAggregate battle = WithBearer(bearerSpawnPulse: 1).Build();
        (Unit guard, Unit bearer) = (Single(battle, GuardId), Single(battle, BearerId));

        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);

        Assert.Same(ShieldWall, battle.Doctrine);
        Assert.Equal(bearer.Id, battle.DoctrineBearerId);
        Assert.Equal(BearerFlux, guard.Shield);
        Assert.Equal(BearerFlux, bearer.Shield);
        Assert.Equal(0, battle.PlayerCommander.Shield);
    }

    [Fact]
    public void KillingTheBearerBreaksTheDoctrine()
    {
        BattleAggregate battle = WithBearer(bearerSpawnPulse: 1).Build();
        (Unit guard, Unit bearer) = (Single(battle, GuardId), Single(battle, BearerId));
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        int shielded = guard.Shield;

        battle.DealDamage(null, bearer.Id, 10_000, DamageType.True, DamageOrigin.Attack);
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);

        Assert.Equal(shielded, guard.Shield);
        Assert.Equal(bearer.Id, battle.DoctrineBearerId);
    }

    /// <summary>A bearer in a later wave brings the doctrine with it: until it arrives, no pulse is shielded.</summary>
    [Fact]
    public void ABearerInALaterWaveBringsTheDoctrineWhenItArrives()
    {
        BattleAggregate battle = WithBearer(bearerSpawnPulse: 2).Build();
        Unit guard = Single(battle, GuardId);

        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        Assert.Null(battle.DoctrineBearerId);
        Assert.Equal(0, guard.Shield);

        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        Assert.Equal(Single(battle, BearerId).Id, battle.DoctrineBearerId);
        Assert.Equal(BearerFlux, guard.Shield);
    }

    [Fact]
    public void AnEncounterWithoutADoctrineHasNoBearer()
    {
        BattleAggregate battle = new BattleBuilder().Build();

        Assert.Null(battle.Doctrine);
        Assert.Null(battle.DoctrineBearerId);
    }

    /// <summary>Content validation reports each of these; a battle built from one anyway refuses to open.</summary>
    [Theory]
    [InlineData(0, true)]
    [InlineData(2, true)]
    [InlineData(1, false)]
    public void ABattleRefusesADoctrineWithoutExactlyOneBearer(int bearers, bool hasDoctrine)
    {
        EnemySpawnSpec[] spawns = [.. Enumerable.Range(0, 2).Select(row => new EnemySpawnSpec(GuardId, 6, row, IsDoctrineBearer: row < bearers, StartingTier: PromotionTiers.Base))];
        BattleBuilder builder = new BattleBuilder().WithUnit(Guard()).WithSpawns(spawns);
        if (hasDoctrine)
        {
            builder.WithDoctrine(ShieldWall);
        }

        Assert.Throws<ArgumentException>(() => builder.Build());
    }

    [Fact]
    public void ASetupRefusesADoctrineItsEncounterDoesNotName()
    {
        EncounterDefinition encounter = new(
            new EncounterDefId("enc_net"), "Net Encounter", [new EnemySpawnSpec(GuardId, 6, 0, IsDoctrineBearer: true, StartingTier: PromotionTiers.Base)],
            BattlefieldLayout.Standard7x6,
            DoctrineId: new DoctrineDefId("doctrine_net_other"));
        UnitDefinition commander = new UnitDefinitionBuilder().Named(BattleBuilder.CommanderId, "Net Commander").OfClass(UnitClass.Commander).Build();

        ArgumentException refused = Assert.Throws<ArgumentException>(() => new BattleSetup(
            encounter,
            new BattleSector(1, 0, 0, SectorModifier.None),
            new BattleCommander(commander, UnitDefinitionBuilder.DefaultMaxHp, null, []),
            [],
            new Dictionary<UnitDefId, UnitDefinition>(),
            new Dictionary<AugmentDefId, TriggerDefinition>(),
            ShieldWall));

        Assert.Equal("Doctrine", refused.ParamName);
    }

    /// <summary>A guard on (6,0), then the bearer on (6,2), arriving at <paramref name="bearerSpawnPulse"/>.</summary>
    private static BattleBuilder WithBearer(int bearerSpawnPulse) =>
        new BattleBuilder()
            .WithUnit(Guard())
            .WithUnit(new UnitDefinitionBuilder().Named(BearerId, "Net Bearer").WithFlux(BearerFlux).Build())
            .WithSpawns(new EnemySpawnSpec(GuardId, 6, 0, StartingTier: PromotionTiers.Base), new EnemySpawnSpec(BearerId, 6, 2, SpawnPulse: bearerSpawnPulse, IsDoctrineBearer: true, StartingTier: PromotionTiers.Base))
            .WithDoctrine(ShieldWall);

    private static UnitDefinition Guard() => new UnitDefinitionBuilder().Named(GuardId, "Net Guard").WithFlux(7).Build();

    private static Unit Single(BattleAggregate battle, UnitDefId id) =>
        Assert.Single(battle.GetAliveUnits(Faction.Enemy), unit => unit.Definition.Id == id);
}
