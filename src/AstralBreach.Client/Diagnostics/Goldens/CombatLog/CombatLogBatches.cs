using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.CombatLog;

/// <summary>
/// Batches of synthesized events for each way the log words an event that the seeded battles never bring, logged
/// as Vaelis's overrun opens, so her unit, the commander, is among the units the log knows and no killing blow is
/// logged yet.
/// </summary>
internal sealed class CombatLogBatches
{
    // 20 seconds in.
    private const int Tick = 400;
    private const int Burst = 13;

    // Units the batches bring in themselves, numbered past every unit a seeded battle deploys. The decoy is an ally
    // whose name says commander though it is none, since the log knows a commander by its class alone.
    private static readonly UnitId Bulwark = new(41);
    private static readonly UnitId Assassin = new(42);
    private static readonly UnitId Hound = new(43);
    private static readonly UnitId Rogue = new(44);
    private static readonly UnitId Decoy = new(45);

    // A unit no batch brings in, so the log never learns its name.
    private static readonly UnitId Stranger = new(77);
    private static readonly HexCoord Hex = new(1, 2);

    private readonly UnitId _commander;

    public CombatLogBatches(UnitId commander)
    {
        _commander = commander;
    }

    /// <summary>
    /// Events the log is given before any battle resets it, so it has no catalog: a unit deployed, the commander
    /// casting, and <paramref name="enemy"/> landing a critical hit on the commander.
    /// </summary>
    public IReadOnlyList<IDomainEvent> BeforeACatalog(UnitId enemy) =>
    [
        new UnitDeployedEvent(0, Bulwark, new UnitDefId("aegis_bulwark"), Faction.Player, Hex),
        new AbilityCastEvent(0, _commander, new AbilityDefId("ab_aegis_bastion"), null),
        new AttackExecutedEvent(0, enemy, _commander, 18, IsCritical: true),
    ];

    /// <summary>Each batch with the label its checkpoint carries.</summary>
    public IEnumerable<(string Label, IReadOnlyList<IDomainEvent> Events)> All() =>
    [
        ("deployed: an ally, an enemy breaching late, an enemy placed at the start, two kinds the catalog lacks", Deployments()),
        ("promotions and attacks: a known and an unknown unit promoted, crits on an ally, the commander and a decoy, a plain hit", Attacks()),
        ("casts: an ally's ability, an enemy's, and one the catalog lacks", Casts()),
        ("damage to the commander: shield and HP, HP alone, shield alone", CommanderHits()),
        ("damage to others: 8 and 7 HP to an ally, an ability's light hit, a shield hit on an enemy, a hazard, an unknown target, the decoy", OtherHits()),
        ("commander HP: a hit she survives, a killing blow, a second killing blow", CommanderHp()),
        ("deaths: an enemy, an ally, a death with no killer, the commander", Deaths()),
        ("statuses: a freeze, a status that doesn't freeze, a shield gained, a pulse", Statuses()),
        ($"{Burst} commander hits in one batch", Enumerable.Range(1, Burst).Select(Hit).ToList()),
    ];

    private static LandedDamage Landed(int shield, int hp, DamageType type, bool ability) => new(shield + hp, shield, hp, type, ability ? DamageOrigin.Ability : DamageOrigin.Attack, IsCritical: false, BrokeShield: shield > 0 && hp > 0);

    // The last two are unknown to the catalog, so the log names them by their ids: one with a bracket the log must
    // escape, one whose lowercase "commander" the log takes for a commander.
    private static IReadOnlyList<IDomainEvent> Deployments() =>
    [
        new UnitDeployedEvent(Tick, Bulwark, new UnitDefId("aegis_bulwark"), Faction.Player, Hex),
        new UnitDeployedEvent(Tick, Assassin, new UnitDefId("void_assassin"), Faction.Enemy, Hex),
        new UnitDeployedEvent(0, Hound, new UnitDefId("rift_hound"), Faction.Enemy, Hex),
        new UnitDeployedEvent(Tick + 1, Rogue, new UnitDefId("[probe] Rogue Drone"), Faction.Player, Hex),
        new UnitDeployedEvent(Tick + 1, Decoy, new UnitDefId("decoy commander"), Faction.Player, Hex),
    ];

    private IReadOnlyList<IDomainEvent> Attacks() =>
    [
        new UnitPromotedEvent(Tick + 2, Bulwark, 2, Hex),
        new UnitPromotedEvent(Tick + 2, Stranger, 3, Hex),
        new AttackExecutedEvent(Tick + 3, Assassin, Bulwark, 31, IsCritical: true),
        new AttackExecutedEvent(Tick + 3, Assassin, _commander, 27, IsCritical: true),
        new AttackExecutedEvent(Tick + 3, Assassin, Decoy, 22, IsCritical: true),
        new AttackExecutedEvent(Tick + 3, Bulwark, Assassin, 12, IsCritical: false),
    ];

    private static IReadOnlyList<IDomainEvent> Casts() =>
    [
        new AbilityCastEvent(Tick + 4, Bulwark, new AbilityDefId("ab_aegis_bastion"), null),
        new AbilityCastEvent(Tick + 4, Assassin, new AbilityDefId("ab_void_strike"), Bulwark),
        new AbilityCastEvent(Tick + 4, Rogue, new AbilityDefId("ab_[probe]_overdrive"), null),
    ];

    private IReadOnlyList<IDomainEvent> CommanderHits() =>
    [
        new DamageDealtEvent(Tick + 5, Assassin, _commander, Hex, Landed(6, 9, DamageType.Kinetic, ability: false)),
        new DamageDealtEvent(Tick + 5, Assassin, _commander, Hex, Landed(0, 4, DamageType.Flux, ability: true)),
        new DamageDealtEvent(Tick + 5, Assassin, _commander, Hex, Landed(5, 0, DamageType.Kinetic, ability: false)),
    ];

    private static IReadOnlyList<IDomainEvent> OtherHits() =>
    [
        new DamageDealtEvent(Tick + 6, Assassin, Bulwark, Hex, Landed(0, 8, DamageType.Kinetic, ability: false)),
        new DamageDealtEvent(Tick + 6, Assassin, Bulwark, Hex, Landed(0, 7, DamageType.Kinetic, ability: false)),
        new DamageDealtEvent(Tick + 6, Assassin, Bulwark, Hex, Landed(2, 3, DamageType.True, ability: true)),
        new DamageDealtEvent(Tick + 6, Bulwark, Assassin, Hex, Landed(7, 0, DamageType.Flux, ability: false)),
        new DamageDealtEvent(Tick + 6, null, Assassin, Hex, Landed(0, 5, DamageType.True, ability: false)),
        new DamageDealtEvent(Tick + 6, Assassin, Stranger, Hex, Landed(0, 2, DamageType.Kinetic, ability: false)),
        new DamageDealtEvent(Tick + 6, Assassin, Decoy, Hex, Landed(0, 3, DamageType.Kinetic, ability: false)),
    ];

    private IReadOnlyList<IDomainEvent> CommanderHp() =>
    [
        new CommanderDamagedEvent(Tick + 7, _commander, 9, 41),
        new CommanderDamagedEvent(Tick + 7, _commander, 41, 0),
        new CommanderDamagedEvent(Tick + 8, _commander, 12, -12),
    ];

    private IReadOnlyList<IDomainEvent> Deaths() =>
    [
        new UnitDiedEvent(Tick + 9, Hound, Bulwark, Faction.Enemy, Hex),
        new UnitDiedEvent(Tick + 9, Bulwark, Assassin, Faction.Player, Hex),
        new UnitDiedEvent(Tick + 9, Rogue, null, Faction.Player, Hex),
        new UnitDiedEvent(Tick + 10, _commander, Assassin, Faction.Player, Hex),
    ];

    private IReadOnlyList<IDomainEvent> Statuses() =>
    [
        new StatusAppliedEvent(Tick + 11, Bulwark, Assassin, StatusType.Stasis, 3, TriggeredFreeze: true),
        new StatusAppliedEvent(Tick + 11, Assassin, _commander, StatusType.RiftBleed, 2, TriggeredFreeze: false),
        new ShieldGainedEvent(Tick + 11, Bulwark, _commander, 30),
        new PulseStartedEvent(Tick + 12, 9),
    ];

    private IDomainEvent Hit(int n) => new CommanderDamagedEvent(Tick + 12 + n, _commander, n, 100 - n);
}
