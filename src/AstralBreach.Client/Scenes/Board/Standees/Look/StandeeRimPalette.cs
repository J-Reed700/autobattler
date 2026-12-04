using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Standees.Look;

/// <summary>
/// The rim color of a unit's standee. A boss, a commander, an enemy and a legendary hero each have a fixed color,
/// checked in that order. Any other unit takes the color of its first trait that has one; failing that, a swarm
/// takes the swarm rim color, a banner takes the banner color, and the rest take the player's accent.
/// </summary>
internal static class StandeeRimPalette
{
    public static Color Of(UnitSnapshot unit) =>
        OfStanding(unit) ?? OfTraits(unit.Profile.Traits ?? []) ?? OfClass(unit.Profile.UnitClass);

    /// <summary>The color of <paramref name="trait"/>, the one it has on every screen, or null for a trait that draws no rim.</summary>
    public static Color? OfTrait(UnitTrait trait) => DrawsRim(trait) ? AstralPalette.ForTrait(trait) : null;

    // Aegis, Flux and Reaper units draw no trait rim and fall back to their class or standing color.
    private static bool DrawsRim(UnitTrait trait) => trait switch
    {
        UnitTrait.Aegis or UnitTrait.Flux or UnitTrait.Reaper => false,
        UnitTrait.Swarm or UnitTrait.Blight or UnitTrait.Chrono or UnitTrait.Forge or UnitTrait.Eclipse or UnitTrait.Kinetic => true,
        _ => throw new ArgumentOutOfRangeException(nameof(trait), trait, "Not a unit trait."),
    };

    private static Color? OfStanding(UnitSnapshot unit) => unit switch
    {
        { Profile.UnitClass: UnitClass.Boss } => AstralPalette.FluxViolet,
        { Profile.UnitClass: UnitClass.Commander } => AstralPalette.Gold,
        { Faction: Faction.Enemy } => AstralPalette.EnemyAccent,
        { Profile.IsLegendaryHero: true } => AstralPalette.Gold,
        _ => null,
    };

    private static Color? OfTraits(IReadOnlyList<UnitTrait> traits) =>
        traits.Select(OfTrait).FirstOrDefault(color => color.HasValue);

    private static Color OfClass(UnitClass unitClass) => unitClass switch
    {
        UnitClass.Banner => AstralPalette.ForCardType(CardType.Banner),
        UnitClass.Swarm => AstralPalette.ReefOrchid,
        UnitClass.Commander or UnitClass.Champion or UnitClass.Boss => AstralPalette.PlayerAccent,
        _ => throw new ArgumentOutOfRangeException(nameof(unitClass), unitClass, "Not a unit class."),
    };
}
