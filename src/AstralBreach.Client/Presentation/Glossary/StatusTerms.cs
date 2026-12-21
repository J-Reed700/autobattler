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
            body: $"Deals {Amount(Figures.PlasmaBurn.DamagePerStack)} Flux per stack every {Seconds(Figures.PlasmaBurn.TickSeconds)}s, then loses {Amount(Figures.PlasmaBurn.StacksShedPerTick)} stack. Boosted by Solar Polarity.",
            relatedIds: ["flux", "solar", "trait_eclipse", "rift_bleed", "overload"]),

        GlossaryTerm.Of(
            id: "rift_bleed",
            title: "Rift Bleed",
            kind: GlossaryKind.Status,
            badge: new GlossaryBadge("STATUS EFFECT • TRUE DAMAGE ON ACTION", AstralPalette.ForStatus(StatusType.RiftBleed)),
            pattern: @"Rift[\s\-]+Bleed",
            body: $"Deals {Amount(Figures.RiftBleedDamagePerStack)} True Damage per stack when the unit moves or attacks, then loses {Amount(Figures.RiftBleedStacksShedPerTrigger)} {(Figures.RiftBleedStacksShedPerTrigger == 1 ? "stack" : "stacks")}.",
            relatedIds: ["true_damage", "plasma_burn"]),

        GlossaryTerm.Of(
            id: "stasis",
            title: "Stasis",
            kind: GlossaryKind.Status,
            badge: new GlossaryBadge("STATUS EFFECT • TEMPORAL SLOW", AstralPalette.ForStatus(StatusType.Stasis)),
            pattern: @"Stasis",
            body: $"Slows Haste and Mana regen by {Percent(Figures.Stasis.SlowPerStack)}% per stack (max {Percent(Figures.Stasis.MaxSlow)}%). At {Amount(Figures.Stasis.FreezeStacks)} stacks, consumes all to Freeze for {Seconds(Figures.Stasis.FreezeSeconds)}s.",
            relatedIds: ["freeze", "haste", "mana", "trait_chrono"]),

        GlossaryTerm.Of(
            id: "freeze",
            title: "Freeze / Frozen",
            kind: GlossaryKind.Status,
            badge: new GlossaryBadge("STATUS EFFECT • HARD CROWD CONTROL", AstralPalette.ShieldCyan),
            pattern: @"Freez(?:e|ing)|Frozen",
            body: $"Triggered at {Amount(Figures.Stasis.FreezeStacks)} Stasis. Cannot move, attack, or cast for {Seconds(Figures.Stasis.FreezeSeconds)}s.",
            relatedIds: ["stasis", "haste", "mana"]),

        GlossaryTerm.Of(
            id: "overload",
            title: "Overload",
            kind: GlossaryKind.Status,
            badge: new GlossaryBadge("STATUS EFFECT • AMPLIFY & ARC DETONATION", AstralPalette.ForStatus(StatusType.Overload)),
            pattern: @"Overload(?:ed|s|ing)?",
            body: $"Increases non-True Damage taken by {PercentOver(Figures.Overload.DamageMultiplier)}%. Next ability hit consumes all stacks to arc {Amount(Figures.Overload.ArcDamagePerStack)} Flux/stack to up to {Amount(Figures.Overload.MaxArcTargets)} adjacent allies.",
            relatedIds: ["flux", "true_damage", "plasma_burn"]),

        GlossaryTerm.Of(
            id: "blight",
            title: "Blight",
            kind: GlossaryKind.Status,
            badge: new GlossaryBadge("STATUS EFFECT • BIO-TOXIN SPORES", AstralPalette.ForStatus(StatusType.Blight)),
            pattern: @"Blight(?:ed)?",
            body: $"Cuts healing and Shield gains by {PercentUnder(Figures.Blight.HealingMultiplier)}%. On death, deals {Amount(Figures.Blight.DetonationDamagePerStack)} Flux/stack to adjacent allies. Burst consumes half (rounded up); Detonate consumes all and splashes half.",
            relatedIds: ["shield", "flux", "leech", "trait_blight"]),
    ];
}
