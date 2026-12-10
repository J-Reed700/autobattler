using System.Collections.Immutable;
using AstralBreach.Application.Rules;
using AstralBreach.Domain.Primitives;
using static AstralBreach.Client.Presentation.FigureText;

namespace AstralBreach.Client.Presentation.Glossary;

/// <summary>The glossary's terms for combat statuses.</summary>
internal static class StatusTerms
{
    private static readonly StatusFigures Figures = RuleFigures.Current.Statuses;

    public static ImmutableArray<GlossaryTerm> All { get; } =
    [
        GlossaryTerm.Of(
            id: "plasma_burn",
            title: "Plasma Burn",
            kind: GlossaryKind.Status,
            badge: new GlossaryBadge("STATUS EFFECT • FLUX DOT", AstralPalette.ForStatus(StatusType.PlasmaBurn)),
            pattern: @"Plasma[\s\-]+Burn",
            body: $"Deals {Amount(Figures.PlasmaBurn.DamagePerStack)} Flux damage per stack every {Seconds(Figures.PlasmaBurn.TickSeconds)}s, then decays by {Amount(Figures.PlasmaBurn.StacksShedPerTick)} stack. Amplified by Solar Polarity and Eclipse synergies.",
            relatedIds: ["flux", "solar", "trait_eclipse", "rift_bleed", "overload"]),

        GlossaryTerm.Of(
            id: "rift_bleed",
            title: "Rift Bleed",
            kind: GlossaryKind.Status,
            badge: new GlossaryBadge("STATUS EFFECT • TRUE DAMAGE ON ACTION", AstralPalette.ForStatus(StatusType.RiftBleed)),
            pattern: @"Rift[\s\-]+Bleed",
            body: $"Deals {Amount(Figures.RiftBleedDamagePerStack)} True Damage per stack whenever the afflicted unit moves or attacks, then sheds {Amount(Figures.RiftBleedStacksShedPerTrigger)} {(Figures.RiftBleedStacksShedPerTrigger == 1 ? "stack" : "stacks")}.",
            relatedIds: ["true_damage", "plasma_burn"]),

        GlossaryTerm.Of(
            id: "stasis",
            title: "Stasis",
            kind: GlossaryKind.Status,
            badge: new GlossaryBadge("STATUS EFFECT • TEMPORAL SLOW", AstralPalette.ForStatus(StatusType.Stasis)),
            pattern: @"Stasis",
            body: $"Reduces Haste and Mana regeneration by {Percent(Figures.Stasis.SlowPerStack)}% per stack (up to {Percent(Figures.Stasis.MaxSlow)}%). At {Amount(Figures.Stasis.FreezeStacks)} stacks, consumes all stacks to Freeze the unit for {Seconds(Figures.Stasis.FreezeSeconds)}s.",
            relatedIds: ["freeze", "haste", "mana", "trait_chrono"]),

        GlossaryTerm.Of(
            id: "freeze",
            title: "Freeze / Frozen",
            kind: GlossaryKind.Status,
            badge: new GlossaryBadge("STATUS EFFECT • HARD CROWD CONTROL", AstralPalette.ShieldCyan),
            pattern: @"Freez(?:e|ing)|Frozen",
            body: $"Triggered when Stasis reaches {Amount(Figures.Stasis.FreezeStacks)} stacks. A Frozen unit cannot move, attack, or cast for {Seconds(Figures.Stasis.FreezeSeconds)}s, halting Haste and combat actions.",
            relatedIds: ["stasis", "haste", "mana"]),

        GlossaryTerm.Of(
            id: "overload",
            title: "Overload",
            kind: GlossaryKind.Status,
            badge: new GlossaryBadge("STATUS EFFECT • AMPLIFY & ARC DETONATION", AstralPalette.ForStatus(StatusType.Overload)),
            pattern: @"Overload(?:ed|s|ing)?",
            body: $"Amplifies non-True Damage taken by {PercentOver(Figures.Overload.DamageMultiplier)}%. The next ability hit consumes all stacks to arc {Amount(Figures.Overload.ArcDamagePerStack)} Flux damage per stack to up to {Amount(Figures.Overload.MaxArcTargets)} adjacent units on the target's side.",
            relatedIds: ["flux", "true_damage", "plasma_burn"]),

        GlossaryTerm.Of(
            id: "blight",
            title: "Blight",
            kind: GlossaryKind.Status,
            badge: new GlossaryBadge("STATUS EFFECT • BIO-TOXIN SPORES", AstralPalette.ForStatus(StatusType.Blight)),
            pattern: @"Blight(?:ed)?",
            body: $"Toxic alien bio-spores that reduce incoming healing and Shield gains by {PercentUnder(Figures.Blight.HealingMultiplier)}%. On death, detonates for {Amount(Figures.Blight.DetonationDamagePerStack)} Flux damage per stack to adjacent units on its side. Blight Burst deals damage per stack and consumes half (rounded up) with no splash; Blight Detonate consumes all stacks and splashes half to adjacent foes.",
            relatedIds: ["shield", "flux", "leech", "trait_blight"]),
    ];
}
