using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.Board;

/// <summary>
/// A ranged attack and a ranged cast from a unit of every weapon profile the board tells apart, each at a foe two or
/// more hexes off, so each profile's colour, its bolt or beam, and its burst style all show. A unit's traits pick its
/// profile before its id does, so each profile is reached by a unit whose traits and id lead there.
/// </summary>
internal sealed class BoardWeaponEvents
{
    private const int Tick = 10_000;
    private const int Damage = 10;

    private readonly BoardShowcase _showcase;

    public BoardWeaponEvents(BoardShowcase showcase)
    {
        _showcase = showcase;
    }

    /// <summary>One plain ranged attack from each weapon profile's unit.</summary>
    public IReadOnlyList<IDomainEvent> RangedAttacks() =>
        [.. Shooters().Select(shooter => new AttackExecutedEvent(Tick, shooter.Id, FarFoe(shooter).Id, Damage, IsCritical: false))];

    /// <summary>One ability cast from each weapon profile's unit at a far foe.</summary>
    public IReadOnlyList<IDomainEvent> RangedCasts() =>
        [.. Shooters().Select(shooter => new AbilityCastEvent(Tick, shooter.Id, new AbilityDefId("ab_showcase"), FarFoe(shooter).Id))];

    private IEnumerable<UnitSnapshot> Shooters() =>
    [
        _showcase.Unit("commander", u => u.Profile.UnitClass == UnitClass.Commander),   // hardlight, by id
        _showcase.Unit(BoardShowcase.Brawler),                                           // the plain player beam
        _showcase.Unit("enemy_scrap_turret"),                                            // forge, by trait
        _showcase.Unit(BoardShowcase.Colossus),                                          // forge, by id
        _showcase.Unit(BoardShowcase.Oracle),                                            // eclipse, by trait
        _showcase.Unit(BoardShowcase.Vanguard),                                          // eclipse, by id
        _showcase.Unit(BoardShowcase.KineticDrone),                                      // kinetic, by trait
        _showcase.Unit(BoardShowcase.Sovereign),                                         // bio, orchid
        _showcase.Unit(BoardShowcase.BoneDrone),                                         // bio, lime
        _showcase.Unit(BoardShowcase.Archon),                                            // chrono
        _showcase.Unit("breach_trooper"),                                                // an enemy's plain beam
        _showcase.Unit(BoardShowcase.Hound),                                             // an enemy's needle bolt
        _showcase.Unit(BoardShowcase.Warden),                                            // a boss's beam
    ];

    // The first unit of the other side two or more hexes off, so the shot is ranged rather than melee.
    private UnitSnapshot FarFoe(UnitSnapshot shooter) =>
        _showcase.Unit($"foe two or more hexes from {shooter.Profile.DefId.Value}", u => u.Faction != shooter.Faction && u.Position.DistanceTo(shooter.Position) >= 2);
}
