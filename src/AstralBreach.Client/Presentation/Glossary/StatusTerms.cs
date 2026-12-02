using System.Collections.Immutable;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Presentation.Glossary;

/// <summary>The glossary's terms for combat statuses.</summary>
internal static class StatusTerms
{
    public static ImmutableArray<GlossaryTerm> All { get; } =
    [
        GlossaryTerm.Of(
            id: "plasma_burn",
            title: "Plasma Burn",
            kind: GlossaryKind.Status,
            badge: new GlossaryBadge("STATUS EFFECT • FLUX DOT", AstralPalette.ForStatus(StatusType.PlasmaBurn)),
            pattern: @"Plasma[\s\-]+Burn",
            body: "Deals 3 Flux damage per stack every 1.0s, then decays by 1 stack. Amplified by Solar Polarity and Eclipse synergies.",
            relatedIds: ["flux", "solar", "trait_eclipse", "rift_bleed", "overload"]),

        GlossaryTerm.Of(
            id: "rift_bleed",
            title: "Rift Bleed",
            kind: GlossaryKind.Status,
            badge: new GlossaryBadge("STATUS EFFECT • TRUE DAMAGE ON ACTION", AstralPalette.ForStatus(StatusType.RiftBleed)),
            pattern: @"Rift[\s\-]+Bleed",
            body: "Deals 3 True Damage per stack whenever the afflicted unit moves or executes an attack.",
            relatedIds: ["true_damage", "plasma_burn", "execute"]),

        GlossaryTerm.Of(
            id: "stasis",
            title: "Stasis",
            kind: GlossaryKind.Status,
            badge: new GlossaryBadge("STATUS EFFECT • TEMPORAL SLOW", AstralPalette.ForStatus(StatusType.Stasis)),
            pattern: @"Stasis",
            body: "Reduces Haste and Mana regeneration by 6% per stack (up to 75%). At 10 stacks, consumes all stacks to Freeze the unit for 1.5s.",
            relatedIds: ["freeze", "haste", "mana", "trait_chrono"]),

        GlossaryTerm.Of(
            id: "freeze",
            title: "Freeze / Frozen",
            kind: GlossaryKind.Status,
            badge: new GlossaryBadge("STATUS EFFECT • HARD CROWD CONTROL", AstralPalette.ShieldCyan),
            pattern: @"Freez(?:e|ing)|Frozen",
            body: "Triggered when Stasis reaches 10 stacks. A Frozen unit cannot move, attack, or cast for 1.5s, halting Haste and combat actions.",
            relatedIds: ["stasis", "haste", "mana"]),

        GlossaryTerm.Of(
            id: "overload",
            title: "Overload",
            kind: GlossaryKind.Status,
            badge: new GlossaryBadge("STATUS EFFECT • AMPLIFY & ARC DETONATION", AstralPalette.ForStatus(StatusType.Overload)),
            pattern: @"Overload(?:ed|s|ing)?",
            body: "Amplifies non-True Damage taken by 20%. The next ability hit consumes all stacks to arc 8 Flux damage per stack to up to 2 enemies adjacent to the target.",
            relatedIds: ["flux", "true_damage", "plasma_burn"]),

        GlossaryTerm.Of(
            id: "blight",
            title: "Blight",
            kind: GlossaryKind.Status,
            badge: new GlossaryBadge("STATUS EFFECT • BIO-TOXIN SPORES", AstralPalette.ForStatus(StatusType.Blight)),
            pattern: @"Blight(?:ed)?",
            body: "Toxic alien bio-spores that reduce incoming healing and Shield gains by 35%. On death, detonates for 4 Flux damage per stack to adjacent allies.",
            relatedIds: ["shield", "flux", "leech", "trait_blight"]),
    ];
}
