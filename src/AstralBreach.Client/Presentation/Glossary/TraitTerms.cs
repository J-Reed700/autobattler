using System.Collections.Immutable;
using AstralBreach.Application.Rules;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content.Traits;
using AstralBreach.Domain.Primitives;
using static AstralBreach.Client.Presentation.FigureText;

namespace AstralBreach.Client.Presentation.Glossary;

/// <summary>The glossary's terms for trait synergies, derived from <see cref="TraitBonusText"/>.</summary>
internal static class TraitTerms
{
    private static readonly RuleFigures Rules = RuleFigures.Current;
    private static readonly TraitBonusTable Bonuses = Rules.Traits.Player;
    private static readonly string T1 = Amount(Rules.Traits.Tier1Threshold);
    private static readonly string T2 = Amount(Rules.Traits.Tier2Threshold);
    private static readonly string Badge = $"TRAIT SYNERGY • ({T1} / {T2} UNIQUE ALLIES)";

    private static readonly TraitSynergyFigures SynergyFigures = new(
        Rules.Traits.Tier1Threshold,
        Rules.Traits.Tier2Threshold,
        Rules.Statuses.Blight.TraitBurnIntervalSeconds,
        Rules.Statuses.Blight.TraitStacksShedPerBurn,
        "summon");

    public static ImmutableArray<GlossaryTerm> All { get; } =
    [
        Term(UnitTrait.Aegis, "Aegis Trait", @"Aegis(?:\s+Trait)?", ["shield", "clash_pulse", "bulwark"]),
        Term(UnitTrait.Flux, "Flux Trait", @"Flux\s+Trait", ["mana", "flux", "overload"]),
        Term(UnitTrait.Swarm, "Swarm Trait", @"Swarm(?:\s+Trait)?", ["reforming", "deploy", "fracture"]),
        Term(UnitTrait.Blight, "Blight Trait", @"Blight\s+Trait", ["blight", "flux", "plasma_burn"]),
        Term(UnitTrait.Chrono, "Chrono Trait", @"Chrono(?:\s+Trait)?", ["haste", "stasis", "clash_pulse", "freeze"]),
        Term(UnitTrait.Reaper, "Reaper Trait", @"Reaper(?:\s+Trait)?", ["crit", "execute", "rift_bleed"]),
        Term(UnitTrait.Forge, "Forge Trait", @"Forge\s+Trait", ["ember", "temper", "armament", "shield"]),
        Term(UnitTrait.Eclipse, "Eclipse Trait", @"Eclipse(?:\s+Trait)?", ["polarity", "solar", "umbral", "conduit", "polarity_shift"]),
        Term(UnitTrait.Kinetic, "Kinetic Trait", @"Kinetic\s+Trait", ["hex_shift", "knockback", "kinetic", "shield"]),
    ];

    private static GlossaryTerm Term(UnitTrait trait, string title, string pattern, ImmutableArray<string> relatedIds) =>
        GlossaryTerm.Of(
            id: $"trait_{trait.ToString().ToLowerInvariant()}",
            title: title,
            kind: GlossaryKind.Trait,
            badge: new GlossaryBadge(Badge, AstralPalette.ForTrait(trait)),
            pattern: pattern,
            body: TraitBonusText.DescribeGlossary(trait, Bonuses, SynergyFigures),
            relatedIds: relatedIds);
}
