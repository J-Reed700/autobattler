using AstralBreach.Domain.Battle.Augments;
using AstralBreach.Domain.Battle.Damage;
using AstralBreach.Domain.Battle.Deployment;
using AstralBreach.Domain.Battle.Economy;
using AstralBreach.Domain.Battle.Movement;
using AstralBreach.Domain.Battle.Outcome;
using AstralBreach.Domain.Battle.Phases;
using AstralBreach.Domain.Battle.Polarity;
using AstralBreach.Domain.Battle.Pulses;
using AstralBreach.Domain.Battle.Scaling;
using AstralBreach.Domain.Battle.Setup;
using AstralBreach.Domain.Battle.Spawning;
using AstralBreach.Domain.Battle.Telemetry;
using AstralBreach.Domain.Battle.Timeline;
using AstralBreach.Domain.Battle.Units;
using AstralBreach.Domain.Combat.Threat;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle;

/// <summary>
/// Wires every battle collaborator once at construction so <see cref="BattleAggregate"/> stays focused on orchestrating
/// battle commands.
/// </summary>
internal sealed class BattleAssembly
{
    private BattleAssembly() { }

    public BattleTimeline Timeline { get; private set; } = null!;
    public ThreatTable Threat { get; private set; } = null!;
    public BattleTelemetryLedger Telemetry { get; private set; } = null!;
    public CommanderStep CommanderStep { get; } = new();
    public BattleRoster Roster { get; private set; } = null!;
    public BattleSynergies Synergies { get; private set; } = null!;
    public UnitEffects Effects { get; private set; } = null!;
    public RelicPassives Relics { get; private set; } = null!;
    public CommandEconomy Economy { get; private set; } = null!;
    public PolarityTide Tide { get; private set; } = null!;
    public PlayerDeployZone Zone { get; private set; } = null!;
    public Repositioning Repositioning { get; private set; } = null!;
    public SectorCombatScaling SectorScaling { get; private set; } = null!;
    public UnitCatalog Units { get; private set; } = null!;
    public AugmentCatalog Augments { get; private set; } = null!;
    public UnitSpawner Spawner { get; private set; } = null!;
    public UnitSummons Summons { get; private set; } = null!;
    public EnemyWaves Waves { get; private set; } = null!;
    public UnitPromotions Promotions { get; private set; } = null!;
    public AugmentAttachments Attachments { get; private set; } = null!;
    public UnitLoadouts Loadouts { get; private set; } = null!;
    public ForgeConstructs Forge { get; private set; } = null!;
    public UnitShifts Shifts { get; private set; } = null!;
    public UnitMovement Movement { get; private set; } = null!;
    public UnitRelocation Relocation { get; private set; } = null!;
    public UnitDespawner Despawner { get; private set; } = null!;
    public DamageResolver Damage { get; private set; } = null!;
    public UnitKnockback Knockback { get; private set; } = null!;
    public PulseOpening PulseOpening { get; private set; } = null!;
    public PulseStart PulseStart { get; private set; } = null!;
    public BossPhaseController BossPhases { get; private set; } = null!;
    public EndConditions EndConditions { get; private set; } = null!;
    public UnitId PlayerCommanderId { get; private set; }

    public static BattleAssembly Create(BattleAggregate battle, BattleServices services, BattleSetup setup)
    {
        var assembly = new BattleAssembly();
        var reaches = assembly.WireCore(services, setup);
        var triggers = new BattleTriggers(battle, services.EffectExecutor, services.EventBus);
        var swarm = assembly.WireSpawningAndAugments(services, setup, triggers);
        assembly.WireCombatAndFlow(battle, services, setup, reaches, swarm);
        triggers.RegisterStanding(services.StatusHandlers, setup.Relics);
        services.EventBus.RegisterListener(new TelemetryEventBridge(assembly.Roster, assembly.Telemetry));
        assembly.PlayerCommanderId = assembly.Spawner.DeployCommander(setup.Commander, assembly.Zone.CommanderStart).Id;
        return assembly;
    }

    private FoeReaches WireCore(BattleServices services, BattleSetup setup)
    {
        IDomainEventBus bus = services.EventBus;
        Timeline = new BattleTimeline();
        Threat = new ThreatTable();
        Roster = new BattleRoster(services.Grid);
        Telemetry = new BattleTelemetryLedger(Timeline, Threat, Roster.PositionOf, Roster.PositionedAlive);
        Synergies = new BattleSynergies(Roster);
        var reaches = new FoeReaches(Roster);
        Effects = new UnitEffects(Roster, Synergies, Threat, Timeline, Telemetry, bus);
        Relics = RelicPassives.Of(setup.Relics, CommandEconomy.DefaultMaxEnergy);
        Economy = new CommandEconomy(Relics, Roster, Timeline, services.Deck, services.Rng);
        Tide = new PolarityTide(Relics, Roster, Synergies, reaches, Effects, Timeline, bus);
        Zone = new PlayerDeployZone(Roster);
        Repositioning = new Repositioning(Roster, Zone, Timeline, bus);
        return reaches;
    }

    private SwarmSummons WireSpawningAndAugments(BattleServices services, BattleSetup setup, BattleTriggers triggers)
    {
        IDomainEventBus bus = services.EventBus;
        var scaling = new SectorSpawnScaling(setup.Sector, setup.Encounter.IsEliteOrBoss);
        SectorScaling = scaling.ForBattle;
        Augments = new AugmentCatalog(setup.AugmentCatalog);
        var fitter = new AugmentFitter(triggers);
        Promotions = new UnitPromotions(Augments, fitter, Roster, Timeline, bus);
        Spawner = new UnitSpawner(Roster, scaling, triggers, new UnitSettling(scaling, Repositioning, Synergies, Telemetry), Promotions, Timeline, bus);
        Units = new UnitCatalog(setup.UnitCatalog);
        Summons = new UnitSummons(Units, Roster, Spawner);
        var doctrine = new EncounterDoctrine(setup.Doctrine, setup.Encounter.Spawns);
        Waves = new EnemyWaves(setup.Encounter.Spawns, setup.Sector.DepthModifiers, doctrine, Units, Roster, Spawner);
        var swarm = new SwarmSummons(Synergies, Summons, Units);
        Attachments = new AugmentAttachments(Augments, fitter, Effects, Synergies, Promotions, Timeline, bus);
        Loadouts = new UnitLoadouts(Effects, Attachments);
        Forge = new ForgeConstructs(Units, Roster, Zone, Spawner, Effects, Synergies, Promotions);
        return swarm;
    }

    private void WireCombatAndFlow(BattleAggregate battle, BattleServices services, BattleSetup setup, FoeReaches reaches, SwarmSummons swarm)
    {
        IDomainEventBus bus = services.EventBus;
        Shifts = new UnitShifts(Roster, Synergies, Effects, Timeline, bus);
        Movement = new UnitMovement(Roster, Shifts, Timeline, bus);
        Relocation = new UnitRelocation(Roster, Shifts, Timeline, bus);
        IReadOnlyList<Action<UnitId>> unitCleanups = [Repositioning.Forget, Threat.Forget];
        Despawner = new UnitDespawner(Roster, unitCleanups, Synergies, Timeline, bus);
        PulseOpening = new PulseOpening(setup.Encounter.IsBoss, SectorScaling, Roster, Synergies, reaches, Effects, Timeline);
        BossPhases = new BossPhaseController(battle, Roster, Waves, Threat, services.EffectExecutor, Timeline);
        var deaths = new UnitDeaths(Roster, unitCleanups, Economy, swarm, Synergies, Timeline, bus);
        Damage = new DamageResolver(
            Roster,
            new DamageBonuses(Synergies, services.Rng),
            Effects,
            new DamageSinks(deaths, Threat, Telemetry, BossPhases.EvaluateAfterDamage),
            Timeline,
            bus);
        Knockback = new UnitKnockback(Roster, Synergies, Shifts, Effects, Damage);
        PulseStart = new PulseStart([Economy, swarm, Shifts], Tide, Economy, Synergies, Waves, PulseOpening, Timeline);
        EndConditions = new EndConditions(setup.Encounter.IsBoss, Roster, Waves, Timeline, bus);
    }
}
