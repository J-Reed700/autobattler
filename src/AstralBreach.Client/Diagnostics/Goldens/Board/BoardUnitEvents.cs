using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.Board;

/// <summary>
/// Batches of the events about single units the board shows, made for the showcase units: shields, heals, ability
/// casts, statuses, blinks, promotions, deaths and polarity shifts, with events about units it doesn't show.
/// </summary>
internal sealed class BoardUnitEvents
{
    private const int Tick = 10_000;
    private const int Amount = 12;

    private readonly BoardShowcase _showcase;

    public BoardUnitEvents(BoardShowcase showcase)
    {
        _showcase = showcase;
    }

    private UnitSnapshot Commander => _showcase.Unit("commander", u => u.Profile.UnitClass == UnitClass.Commander);

    private UnitSnapshot Boss => _showcase.Unit("boss", u => u.Profile.UnitClass == UnitClass.Boss);

    private UnitSnapshot Oracle => _showcase.Unit(BoardShowcase.Oracle);

    private UnitSnapshot Sovereign => _showcase.Unit(BoardShowcase.Sovereign);

    private UnitSnapshot Archon => _showcase.Unit(BoardShowcase.Archon);

    private static UnitId Unknown => BoardShowcase.UnknownUnit;

    /// <summary>A shield and a heal on a unit the board shows and on one it doesn't.</summary>
    public IReadOnlyList<IDomainEvent> ShieldsAndHeals() =>
    [
        new ShieldGainedEvent(Tick, Oracle.Id, Commander.Id, Amount),
        new ShieldGainedEvent(Tick, Oracle.Id, Unknown, Amount),
        new HealAppliedEvent(Tick, Commander.Id, Oracle.Id, Amount),
        new HealAppliedEvent(Tick, Commander.Id, Unknown, Amount),
    ];

    /// <summary>The boss casting on a unit beside it and one far off, bolt and cleave casts, and casts with no or an unknown target.</summary>
    public IReadOnlyList<IDomainEvent> AbilityCasts() =>
    [
        Cast(Boss, Sovereign.Id),
        Cast(Boss, Commander.Id),
        Cast(Sovereign, _showcase.Unit(BoardShowcase.Hound).Id),
        Cast(Sovereign, Boss.Id),
        Cast(_showcase.Unit(BoardShowcase.KineticDrone), Boss.Id),
        Cast(Oracle, primaryTargetId: null),
        Cast(Commander, Unknown),
        new AbilityCastEvent(Tick, Unknown, new AbilityDefId("ab_unknown"), Boss.Id),
    ];

    /// <summary>Every status, one that freezes, and statuses on a unit the board doesn't show.</summary>
    public IReadOnlyList<IDomainEvent> Statuses() =>
    [
        .. Enum.GetValues<StatusType>().Select(status => Status(Oracle.Id, status, triggeredFreeze: false)),
        Status(Archon.Id, StatusType.Stasis, triggeredFreeze: true),
        Status(Unknown, StatusType.Stasis, triggeredFreeze: true),
    ];

    /// <summary>A blink to an open hex, a blink that ends where it began, and a blink of a unit the board doesn't show.</summary>
    public IReadOnlyList<IDomainEvent> Blinks()
    {
        UnitSnapshot drone = _showcase.Unit(BoardShowcase.KineticDrone);
        HexCoord open = BoardHexes.First("open hex to blink to", hex => BoardHexes.IsEmpty(_showcase.Snapshot, hex) && hex.DistanceTo(drone.Position) == 2);
        return
        [
            new UnitBlinkedEvent(Tick, drone.Id, drone.Position, open),
            new UnitBlinkedEvent(Tick, Archon.Id, Archon.Position, Archon.Position),
            new UnitBlinkedEvent(Tick, Unknown, Commander.Position, open),
        ];
    }

    /// <summary>Promotions to the second and third tier, and of a unit the board doesn't show.</summary>
    public IReadOnlyList<IDomainEvent> Promotions() =>
    [
        new UnitPromotedEvent(Tick, Sovereign.Id, 2, Sovereign.Position),
        new UnitPromotedEvent(Tick, Archon.Id, 3, Archon.Position),
        new UnitPromotedEvent(Tick, Unknown, 2, Commander.Position),
    ];

    /// <summary>
    /// A player unit's and an enemy's deaths, and the oracle's, which <see cref="WithoutTheOracle"/> takes off the board
    /// first, so the board remembers a hero it just removed.
    /// </summary>
    public IReadOnlyList<IDomainEvent> Deaths() =>
    [
        Died(Archon),
        Died(_showcase.Unit(BoardShowcase.Hound)),
        Died(Oracle),
    ];

    /// <summary>The showcase without the oracle, as a refresh after the oracle's death shows it.</summary>
    public BattleSnapshot WithoutTheOracle() =>
        _showcase.Snapshot with
        {
            Battlefield = _showcase.Snapshot.Battlefield with { Units = [.. _showcase.Snapshot.Battlefield.Units.Where(u => u.Id != Oracle.Id)] },
        };

    /// <summary>The polarity shifting to <paramref name="polarity"/>.</summary>
    public static IReadOnlyList<IDomainEvent> PolarityShift(BattlePolarity polarity) => [new PolarityShiftedEvent(Tick, polarity, Conduit: 2)];

    private static AbilityCastEvent Cast(UnitSnapshot caster, UnitId? primaryTargetId) =>
        new(Tick, caster.Id, new AbilityDefId("ab_showcase"), primaryTargetId);

    private static StatusAppliedEvent Status(UnitId target, StatusType status, bool triggeredFreeze) =>
        new(Tick, SourceId: null, target, status, StacksAdded: 1, triggeredFreeze);

    private static UnitDiedEvent Died(UnitSnapshot unit) => new(Tick, unit.Id, KillerId: null, unit.Faction, unit.Position);
}
