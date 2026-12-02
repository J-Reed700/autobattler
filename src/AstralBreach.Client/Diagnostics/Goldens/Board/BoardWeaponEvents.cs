using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.Board;

/// <summary>
/// A ranged attack and a ranged cast from one unit for each profile the table gives, and a second unit for three of
/// them, each at a foe two or more hexes off, so each profile's colour, its bolt or beam, and its burst style all show.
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

    /// <summary>One plain ranged attack from each of those units.</summary>
    public IReadOnlyList<IDomainEvent> RangedAttacks() =>
        [.. Shooters().Select(shooter => new AttackExecutedEvent(Tick, shooter.Id, FarFoe(shooter).Id, Damage, IsCritical: false))];

    /// <summary>One ability cast from each of those units at a far foe.</summary>
    public IReadOnlyList<IDomainEvent> RangedCasts() =>
        [.. Shooters().Select(shooter => new AbilityCastEvent(Tick, shooter.Id, new AbilityDefId("ab_showcase"), FarFoe(shooter).Id))];

    private IEnumerable<UnitSnapshot> Shooters() =>
    [
        _showcase.Unit("commander", u => u.Profile.UnitClass == UnitClass.Commander),   // hardlight
        _showcase.Unit(BoardShowcase.Brawler),                                           // hardlight
        _showcase.Unit("enemy_scrap_turret"),                                            // forge
        _showcase.Unit(BoardShowcase.Colossus),                                          // forge
        _showcase.Unit(BoardShowcase.Oracle),                                            // eclipse
        _showcase.Unit(BoardShowcase.Vanguard),                                          // eclipse
        _showcase.Unit(BoardShowcase.KineticDrone),                                      // kinetic
        _showcase.Unit(BoardShowcase.Sovereign),                                         // ossuary bio
        _showcase.Unit(BoardShowcase.BoneDrone),                                         // blight bio
        _showcase.Unit(BoardShowcase.Archon),                                            // chrono
        _showcase.Unit("breach_trooper"),                                                // enemy beam
        _showcase.Unit(BoardShowcase.Hound),                                             // enemy needle
        _showcase.Unit(BoardShowcase.Warden),                                            // boss beam
    ];

    // The first unit of the other side two or more hexes off, so the shot is ranged rather than melee.
    private UnitSnapshot FarFoe(UnitSnapshot shooter) =>
        _showcase.Unit($"foe two or more hexes from {shooter.Profile.DefId.Value}", u => u.Faction != shooter.Faction && u.Position.DistanceTo(shooter.Position) >= 2);
}
