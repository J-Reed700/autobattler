using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.CombatLog;

/// <summary>
/// Batches of synthesized events for each way the log words an event that the seeded battles never bring, logged
/// as Vaelis's overrun opens, so her unit, the commander, is among the units the log knows and no killing blow is
/// logged yet. Every unit and ability they name is one the catalog defines and the log has seen, since the log refuses
/// any other.
/// </summary>
internal sealed class CombatLogBatches
{
    // 20 seconds in.
    private const int Tick = 400;
    private const int Burst = 13;

    // Units the batches bring in themselves, numbered past every unit a seeded battle deploys.
    private static readonly UnitId Bulwark = new(41);
    private static readonly UnitId Assassin = new(42);
    private static readonly UnitId Hound = new(43);
    private static readonly HexCoord Hex = new(1, 2);

    private readonly UnitId _commander;

    public CombatLogBatches(UnitId commander)
    {
        _commander = commander;
    }

    /// <summary>Each batch with the label its checkpoint carries.</summary>
    public IEnumerable<(string Label, IReadOnlyList<IDomainEvent> Events)> All() =>
    [
        ("deployed: an ally, an enemy breaching late, an enemy placed at the start", Deployments()),
        ("promotions and attacks: an ally promoted, crits on an ally and the commander, a plain hit", Attacks()),
        ("casts: an ally's ability and an enemy's", Casts()),
        ("damage to the commander: shield and HP, HP alone, shield alone", CommanderHits()),
        ("damage to others: 8 and 7 HP to an ally, an ability's light hit, a shield hit on an enemy, a hazard", OtherHits()),
        ("commander HP: a hit she survives, a killing blow, a second killing blow", CommanderHp()),
        ("statuses: a freeze, a status that doesn't freeze, a shield gained, a pulse", Statuses()),
        ($"{Burst} commander hits in one batch", Enumerable.Range(1, Burst).Select(Hit).ToList()),
        ("deaths: an enemy, an ally, a death with no killer, the commander", Deaths()),
    ];

    private static LandedDamage Landed(int shield, int hp, DamageType type, bool ability) => new(shield + hp, shield, hp, type, ability ? DamageOrigin.Ability : DamageOrigin.Attack, IsCritical: false, BrokeShield: shield > 0 && hp > 0);

    private static IReadOnlyList<IDomainEvent> Deployments() =>
    [
        new UnitDeployedEvent(Tick, Bulwark, new UnitDefId("aegis_bulwark"), Faction.Player, Hex),
        new UnitDeployedEvent(Tick, Assassin, new UnitDefId("void_assassin"), Faction.Enemy, Hex),
        new UnitDeployedEvent(0, Hound, new UnitDefId("rift_hound"), Faction.Enemy, Hex),
    ];

    private IReadOnlyList<IDomainEvent> Attacks() =>
    [
        new UnitPromotedEvent(Tick + 2, Bulwark, 2, Hex),
        new AttackExecutedEvent(Tick + 3, Assassin, Bulwark, 31, IsCritical: true),
        new AttackExecutedEvent(Tick + 3, Assassin, _commander, 27, IsCritical: true),
        new AttackExecutedEvent(Tick + 3, Bulwark, Assassin, 12, IsCritical: false),
    ];

    private static IReadOnlyList<IDomainEvent> Casts() =>
    [
        new AbilityCastEvent(Tick + 4, Bulwark, new AbilityDefId("ab_aegis_bastion"), null),
        new AbilityCastEvent(Tick + 4, Assassin, new AbilityDefId("ab_void_strike"), Bulwark),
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
    ];

    private IReadOnlyList<IDomainEvent> CommanderHp() =>
    [
        new CommanderDamagedEvent(Tick + 7, _commander, 9, 41),
        new CommanderDamagedEvent(Tick + 7, _commander, 41, 0),
        new CommanderDamagedEvent(Tick + 8, _commander, 12, -12),
    ];

    // The commander's death is the last event of the last batch, since nothing in a battle follows it.
    private IReadOnlyList<IDomainEvent> Deaths() =>
    [
        new UnitDiedEvent(Tick + 9, Assassin, Bulwark, Faction.Enemy, Hex),
        new UnitDiedEvent(Tick + 9, Bulwark, Hound, Faction.Player, Hex),
        new UnitDiedEvent(Tick + 9, Hound, null, Faction.Enemy, Hex),
        new UnitDiedEvent(Tick + 10, _commander, Hound, Faction.Player, Hex),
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
