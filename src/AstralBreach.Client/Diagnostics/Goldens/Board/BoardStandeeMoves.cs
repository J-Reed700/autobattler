using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.Board;

/// <summary>
/// Standee moves the battle never makes: for units stood beside the battle's, a melee strike and a ranged shot each
/// cut short by a blink, an enemy striking its own hex, and a unit on each side hit by itself, so a move with no
/// direction to go by takes its side's; then the battle rebound with a reset and a unit on a new hex, which a standee
/// takes at once; then that unit knocked back by a hit and blinking away before the knock has eased.
/// </summary>
internal sealed class BoardStandeeMoves
{
    private const int Tick = 10_000;
    private const int Amount = 10;

    // Ids above the rim color gallery's.
    private const int FirstId = 360;

    private readonly BoardStage _stage;

    public BoardStandeeMoves(BoardStage stage)
    {
        _stage = stage;
    }

    public IEnumerable<GoldenCue> Play()
    {
        BattleSnapshot snapshot = new BoardGallery(_stage.Snapshot).With(FirstId,
        [
            BoardGalleryUnit.Named("breach_trooper"),
            BoardGalleryUnit.Named("railgunner"),
            BoardGalleryUnit.Named("aegis_bulwark"),
            BoardGalleryUnit.Named("breach_trooper") with { Faction = Faction.Enemy },
            BoardGalleryUnit.Named("railgunner") with { Faction = Faction.Enemy },
        ]);
        _stage.Show(snapshot, Moves(snapshot));
        foreach (GoldenCue cue in BoardWatch.UntilEffectsEnd("synthesized attacks cut short by blinks, an enemy striking its own hex and self-inflicted hits", _stage.Board))
        {
            yield return cue;
        }

        BattleSnapshot moved = WithAUnitMoved(_stage.Snapshot);
        _stage.BindAfresh(moved);
        yield return GoldenCue.Checkpoint("the battle rebound with a reset and a unit on a new hex");

        _stage.Show(moved, KnockedThenBlinked(moved));
        foreach (GoldenCue cue in BoardWatch.UntilEffectsEnd("a unit knocked back by a hit and blinking away before the knock eases", _stage.Board))
        {
            yield return cue;
        }
    }

    private static List<IDomainEvent> Moves(BattleSnapshot snapshot)
    {
        UnitSnapshot striker = Made(snapshot, 0);
        UnitSnapshot shooter = Made(snapshot, 1);
        UnitSnapshot enemy = Made(snapshot, 3);
        UnitSnapshot target = BoardHexes.Unit(snapshot, "unit beyond the shooter's reach", u => u.Position.DistanceTo(shooter.Position) > 1);
        HexCoord landing = BoardHexes.First("open hex to blink to", hex => BoardHexes.IsEmpty(snapshot, hex));
        HexCoord secondLanding = BoardHexes.First("second open hex to blink to", hex => hex != landing && BoardHexes.IsEmpty(snapshot, hex));
        return
        [
            new AttackExecutedEvent(Tick, striker.Id, striker.Id, Amount, IsCritical: false),
            new UnitBlinkedEvent(Tick, striker.Id, striker.Position, landing),
            new AttackExecutedEvent(Tick, shooter.Id, target.Id, Amount, IsCritical: false),
            new UnitBlinkedEvent(Tick, shooter.Id, shooter.Position, secondLanding),
            new AttackExecutedEvent(Tick, enemy.Id, enemy.Id, Amount, IsCritical: false),
            SelfHit(Made(snapshot, 2)),
            SelfHit(Made(snapshot, 4)),
        ];
    }

    // A hit the battle's first player unit other than the commander deals itself, which knocks it back, and its blink to
    // the board's first open hex in the same beat.
    private static List<IDomainEvent> KnockedThenBlinked(BattleSnapshot battle)
    {
        UnitSnapshot unit = BoardHexes.Unit(battle, "player unit to knock back", u => u.Faction == Faction.Player && u.Profile.UnitClass != UnitClass.Commander);
        HexCoord landing = BoardHexes.First("open hex to blink to", hex => BoardHexes.IsEmpty(battle, hex));
        return [SelfHit(unit), new UnitBlinkedEvent(Tick, unit.Id, unit.Position, landing)];
    }

    // The battle with its first player unit other than the commander moved to the board's first open hex.
    private static BattleSnapshot WithAUnitMoved(BattleSnapshot battle)
    {
        UnitSnapshot mover = BoardHexes.Unit(battle, "player unit to move", u => u.Faction == Faction.Player && u.Profile.UnitClass != UnitClass.Commander);
        HexCoord open = BoardHexes.First("open hex to move to", hex => BoardHexes.IsEmpty(battle, hex));
        return battle with
        {
            Battlefield = battle.Battlefield with { Units = [.. battle.Battlefield.Units.Select(u => u.Id == mover.Id ? u with { Position = open } : u)] },
        };
    }

    private static UnitSnapshot Made(BattleSnapshot snapshot, int index) =>
        BoardHexes.Unit(snapshot, $"gallery unit {FirstId + index}", u => u.Id.Value == FirstId + index);

    private static DamageDealtEvent SelfHit(UnitSnapshot unit) =>
        new(Tick, unit.Id, unit.Id, unit.Position, new LandedDamage(Amount, ShieldAbsorbed: 0, HpDamage: Amount, DamageType.Kinetic, DamageOrigin.Attack, IsCritical: false, BrokeShield: false));
}
