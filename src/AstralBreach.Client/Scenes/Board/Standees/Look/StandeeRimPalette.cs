using System.Collections.Immutable;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Standees.Look;

/// <summary>
/// The rim color of a unit's standee. A boss, a commander, an enemy and a legendary hero each have a fixed color,
/// checked in that order. Any other unit takes the color of its first trait that has one; failing that, the color of
/// the first of <see cref="Words"/>' groups its id holds a word of, where a swarm matches the last group whatever its
/// id; failing that, a banner takes the banner color and the rest the player's accent.
/// </summary>
internal static class StandeeRimPalette
{
    private static readonly ImmutableArray<RimWords> Words =
    [
        new(AstralPalette.ForgeMoltenGold, ["forge", "solarius"]),
        new(AstralPalette.EclipseViolet, ["eclipse", "selene", "solar", "umbral"]),
        new(AstralPalette.KineticCrimson, ["kinetic", "varek", "vector"]),
        new(AstralPalette.ChronoEmerald, ["chrono", "vexia", "temporal", "rift_obelisk"]),
        new(AstralPalette.ReefOrchid, ["ossuary", "blight", "plague", "chitin", "void_leech", "nanite"], UnitClass.Swarm),
    ];

    public static Color Of(UnitSnapshot unit) =>
        OfStanding(unit) ?? OfTraits(unit.Profile.Traits ?? []) ?? OfWords(unit.Profile) ?? OfClass(unit.Profile.UnitClass);

    /// <summary>The color of <paramref name="trait"/>, or null for a trait without one.</summary>
    public static Color? OfTrait(UnitTrait trait) => trait switch
    {
        UnitTrait.Forge => AstralPalette.ForgeMoltenGold,
        UnitTrait.Eclipse => AstralPalette.EclipseViolet,
        UnitTrait.Kinetic => AstralPalette.KineticCrimson,
        UnitTrait.Chrono => AstralPalette.ChronoEmerald,
        UnitTrait.Swarm or UnitTrait.Blight => AstralPalette.ReefOrchid,
        UnitTrait.Aegis or UnitTrait.Flux or UnitTrait.Reaper => null,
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

    private static Color? OfWords(UnitProfileSnapshot profile) =>
        Words.FirstOrDefault(words => words.Match(profile))?.Color;

    private static Color OfClass(UnitClass unitClass) =>
        unitClass == UnitClass.Banner ? AstralPalette.ForCardType(CardType.Banner) : AstralPalette.PlayerAccent;
}
