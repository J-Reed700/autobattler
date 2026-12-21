using System.Collections.Immutable;

namespace AstralBreach.Client.Presentation.Glossary;

/// <summary>The glossary's terms for stats and damage types.</summary>
internal static class StatTerms
{
    public static ImmutableArray<GlossaryTerm> All { get; } =
    [
        GlossaryTerm.Of(
            id: "flux",
            title: "Flux",
            kind: GlossaryKind.Stat,
            badge: new GlossaryBadge("STAT & DAMAGE TYPE • ARMOR-PIERCING", AstralPalette.FluxViolet),
            pattern: @"Flux",
            body: "Energy power and damage type. Ignores Armor and scales Flux abilities.",
            relatedIds: ["armor", "overload", "kinetic", "trait_flux"]),

        GlossaryTerm.Of(
            id: "kinetic",
            title: "Kinetic",
            kind: GlossaryKind.Stat,
            badge: new GlossaryBadge("DAMAGE TYPE • PHYSICAL STRIKES", AstralPalette.TextPrimary),
            pattern: @"Kinetic",
            body: "Physical damage used by most basic attacks. Reduced flatly by Armor (min 1).",
            relatedIds: ["armor", "flux", "true_damage"]),

        GlossaryTerm.Of(
            id: "true_damage",
            title: "True Damage",
            kind: GlossaryKind.Stat,
            badge: new GlossaryBadge("DAMAGE TYPE • UNMITIGATED", AstralPalette.Gold),
            pattern: @"True[\s\-]+Damage",
            body: "Ignores Armor and damage modifiers. Still absorbed by Shield first.",
            relatedIds: ["armor", "shield", "rift_bleed", "execute"]),

        GlossaryTerm.Of(
            id: "armor",
            title: "Armor",
            kind: GlossaryKind.Stat,
            badge: new GlossaryBadge("DEFENSIVE STAT • KINETIC MITIGATION", AstralPalette.ArmamentArmor),
            pattern: @"Armor(?:ed)?",
            body: "Reduces incoming Kinetic damage flatly (min 1). Does not reduce Flux or True Damage.",
            relatedIds: ["kinetic", "flux", "true_damage", "bulwark", "plating"]),

        GlossaryTerm.Of(
            id: "haste",
            title: "Haste",
            kind: GlossaryKind.Stat,
            badge: new GlossaryBadge("OFFENSIVE STAT • ATTACK CADENCE", AstralPalette.PlayerAccent),
            pattern: @"Haste",
            body: "Attacks per second. Flat bonuses add directly (+0.10 = +0.10/s); Chrono and Promote scale by %. Slowed by Stasis.",
            relatedIds: ["stasis", "freeze", "mana", "trait_chrono"]),

        GlossaryTerm.Of(
            id: "leech",
            title: "Leech",
            kind: GlossaryKind.Stat,
            badge: new GlossaryBadge("SUSTAIN STAT • LIFESTEAL", AstralPalette.HpGreen),
            pattern: @"Leech",
            body: "Heals for a % of damage dealt by attacks and abilities. Reduced by Blight.",
            relatedIds: ["blight", "crit", "enchantment"]),

        GlossaryTerm.Of(
            id: "mana",
            title: "Mana",
            kind: GlossaryKind.Stat,
            badge: new GlossaryBadge("ABILITY RESOURCE • ACTIVE CAST", AstralPalette.ManaBlue),
            pattern: @"Mana",
            body: "Gained over time and on basic attacks. Casts active ability when full. Slowed by Stasis.",
            relatedIds: ["haste", "stasis", "clash_pulse", "trait_flux"]),

        GlossaryTerm.Of(
            id: "crit",
            title: "Crit",
            kind: GlossaryKind.Stat,
            badge: new GlossaryBadge("OFFENSIVE STAT • CRITICAL MULTIPLIER", AstralPalette.EnemyAccent),
            pattern: @"Crit(?:ical|s|ical\s+Strike)?",
            body: "Chance for basic attacks to deal bonus damage. Boosted by Reaper Trait.",
            relatedIds: ["trait_reaper", "execute", "kinetic"]),
    ];
}
