using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.Board;

/// <summary>
/// Batches of the combat events the board shows, made for the showcase units: deployments, attacks and damage of every
/// kind the board tells apart, and events about units it doesn't show.
/// </summary>
internal sealed class BoardCombatEvents
{
    // The board pairs a critical attack with damage of the same tick, source and target in one batch, so every event
    // shares this tick and only the critical attack's own damage matches it.
    private const int Tick = 10_000;

    private readonly BoardShowcase _showcase;

    public BoardCombatEvents(BoardShowcase showcase)
    {
        _showcase = showcase;
    }

    private UnitSnapshot Commander => _showcase.Unit("commander", u => u.Profile.UnitClass == UnitClass.Commander);

    private UnitSnapshot Boss => _showcase.Unit("boss", u => u.Profile.UnitClass == UnitClass.Boss);

    private UnitSnapshot Turret => _showcase.Unit("turret", u => u.Profile.UnitClass == UnitClass.Swarm && u.Faction == Faction.Enemy);

    private UnitSnapshot Trooper => _showcase.Unit("breach_trooper");

    private UnitSnapshot Bulwark => _showcase.Unit("aegis_bulwark");

    /// <summary>A boss, a hero, a player unit and an enemy unit deployed, and a unit the board doesn't show.</summary>
    public IReadOnlyList<IDomainEvent> Deployments() =>
    [
        Deployed(Boss),
        Deployed(_showcase.Unit(BoardShowcase.Oracle)),
        Deployed(Bulwark),
        Deployed(_showcase.Unit(BoardShowcase.Hound)),
        new UnitDeployedEvent(Tick, BoardShowcase.UnknownUnit, Trooper.Profile.DefId, Faction.Enemy, Trooper.Position),
    ];

    /// <summary>
    /// Melee, beam and bolt attacks from a weapon of every kind, critical and not, an attack on the attacker's own hex,
    /// and unknown units.
    /// </summary>
    public IReadOnlyList<IDomainEvent> Attacks()
    {
        UnitSnapshot sovereign = _showcase.Unit(BoardShowcase.Sovereign);
        UnitSnapshot archon = _showcase.Unit(BoardShowcase.Archon);
        return
        [
            Attack(sovereign, Boss.Id, isCritical: false),
            Attack(Boss, sovereign.Id, isCritical: true),
            Attack(Commander, Boss.Id, isCritical: false),
            Attack(_showcase.Unit(BoardShowcase.Oracle), Turret.Id, isCritical: true),
            Attack(_showcase.Unit(BoardShowcase.KineticDrone), Trooper.Id, isCritical: false),
            Attack(_showcase.Unit(BoardShowcase.BoneDrone), _showcase.Unit(BoardShowcase.Hound).Id, isCritical: false),
            Attack(_showcase.Unit(BoardShowcase.Hound), _showcase.Unit(BoardShowcase.Oracle).Id, isCritical: false),
            Attack(archon, archon.Id, isCritical: false),
            Attack(_showcase.Unit(BoardShowcase.Vanguard), Trooper.Id, isCritical: false),
            Attack(_showcase.Unit(BoardShowcase.Brawler), Turret.Id, isCritical: false),
            Attack(_showcase.Unit(BoardShowcase.Colossus), Commander.Id, isCritical: false),
            Attack(_showcase.Unit(BoardShowcase.Warden), Bulwark.Id, isCritical: false),
            new AttackExecutedEvent(Tick, BoardShowcase.UnknownUnit, Boss.Id, 10, IsCritical: false),
            Attack(Commander, BoardShowcase.UnknownUnit, isCritical: false),
        ];
    }

    /// <summary>Damage of every type, size and source the board tells apart, none of it critical.</summary>
    public IReadOnlyList<IDomainEvent> Damage()
    {
        UnitSnapshot oracle = _showcase.Unit(BoardShowcase.Oracle);
        return
        [
            Damage(Commander.Id, Turret, 6, DamageType.Kinetic),
            Damage(Bulwark.Id, Trooper, 20, DamageType.Kinetic),
            Damage(Bulwark.Id, Trooper, 25, DamageType.Kinetic),
            Damage(oracle.Id, Boss, Landed(12, DamageType.Flux) with { Origin = DamageOrigin.Ability }),
            Damage(_showcase.Unit(BoardShowcase.BoneDrone).Id, _showcase.Unit(BoardShowcase.Hound), 7, DamageType.Flux),
            Damage(sourceId: null, oracle, Landed(5, DamageType.Flux) with { Origin = DamageOrigin.BlightBurn }),
            Damage(sourceId: null, _showcase.Unit(BoardShowcase.Archon), Landed(5, DamageType.Flux) with { Origin = DamageOrigin.PlasmaBurn }),
            Damage(Commander.Id, Boss, 9, DamageType.True),
            Damage(Commander.Id, Trooper, 4, DamageType.Kinetic) with { TargetId = BoardShowcase.UnknownUnit },
            Damage(BoardShowcase.UnknownUnit, Trooper, 4, DamageType.Kinetic),
        ];
    }

    /// <summary>A critical hit, damage a shield takes whole, a shield broken twice in one batch, and an unknown unit's shield broken.</summary>
    public IReadOnlyList<IDomainEvent> CritsAndShields() =>
        [
            new AttackExecutedEvent(Tick, Commander.Id, Boss.Id, 30, IsCritical: true),
            Damage(Commander.Id, Boss, Landed(30, DamageType.Kinetic) with { IsCritical = true }),
            Damage(Commander.Id, _showcase.Unit(BoardShowcase.Oracle), Landed(8, DamageType.Kinetic) with { ShieldAbsorbed = 8, HpDamage = 0 }),
            Damage(Commander.Id, Bulwark, Landed(8, DamageType.Kinetic) with { ShieldAbsorbed = 5, HpDamage = 3, BrokeShield = true }),
            Damage(Commander.Id, Bulwark, Landed(2, DamageType.Kinetic) with { ShieldAbsorbed = 2, HpDamage = 0 }),
            Damage(Commander.Id, Trooper, Landed(4, DamageType.Kinetic) with { ShieldAbsorbed = 4, HpDamage = 0, BrokeShield = true }) with { TargetId = BoardShowcase.UnknownUnit },
        ];

    /// <summary>More hits in one batch than the board keeps effects for, so the oldest give way.</summary>
    public IReadOnlyList<IDomainEvent> MoreHitsThanTheBoardKeeps(int hits) =>
        [.. Enumerable.Range(0, hits).Select(_ => Damage(Commander.Id, Boss, 5, DamageType.Kinetic))];

    private UnitDeployedEvent Deployed(UnitSnapshot unit) =>
        new(Tick, unit.Id, unit.Profile.DefId, unit.Faction, unit.Position);

    private AttackExecutedEvent Attack(UnitSnapshot attacker, UnitId target, bool isCritical) =>
        new(Tick, attacker.Id, target, 10, isCritical);

    private DamageDealtEvent Damage(UnitId? sourceId, UnitSnapshot target, int amount, DamageType type) =>
        Damage(sourceId, target, Landed(amount, type));

    private DamageDealtEvent Damage(UnitId? sourceId, UnitSnapshot target, LandedDamage damage) =>
        new(Tick, sourceId, target.Id, target.Position, damage);

    /// <summary>An attack's damage, all of it to HP.</summary>
    private static LandedDamage Landed(int amount, DamageType type) =>
        new(amount, ShieldAbsorbed: 0, HpDamage: amount, type, DamageOrigin.Attack, IsCritical: false, BrokeShield: false);
}
