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
            body: "Arcane power stat and energy damage type. Flux damage bypasses Kinetic Armor completely and scales abilities as well as Overload detonations.",
            relatedIds: ["armor", "overload", "kinetic", "trait_flux"]),

        GlossaryTerm.Of(
            id: "kinetic",
            title: "Kinetic",
            kind: GlossaryKind.Stat,
            badge: new GlossaryBadge("DAMAGE TYPE • PHYSICAL STRIKES", AstralPalette.TextPrimary),
            pattern: @"Kinetic",
            body: "Physical damage type used by most basic attacks. Mitigated flatly by the target's Armor (minimum 1 damage).",
            relatedIds: ["armor", "flux", "true_damage"]),

        GlossaryTerm.Of(
            id: "true_damage",
            title: "True Damage",
            kind: GlossaryKind.Stat,
            badge: new GlossaryBadge("DAMAGE TYPE • UNMITIGATED", AstralPalette.Gold),
            pattern: @"True[\s\-]+Damage",
            body: "Pure damage that ignores Armor and non-true damage modifiers, though it is still absorbed by active Shield first.",
            relatedIds: ["armor", "shield", "rift_bleed", "execute"]),

        GlossaryTerm.Of(
            id: "armor",
            title: "Armor",
            kind: GlossaryKind.Stat,
            badge: new GlossaryBadge("DEFENSIVE STAT & ARMAMENT SLOT", AstralPalette.ArmamentArmor),
            pattern: @"Armor(?:ed)?",
            body: "Flatly reduces incoming Kinetic damage by the Armor value (minimum 1); does not mitigate Flux or True Damage. Also denotes defensive Armor Armaments granting HP, Armor, Shield, or Thorns.",
            relatedIds: ["kinetic", "flux", "true_damage", "bulwark", "armament"]),

        GlossaryTerm.Of(
            id: "haste",
            title: "Haste",
            kind: GlossaryKind.Stat,
            badge: new GlossaryBadge("OFFENSIVE STAT • ATTACK CADENCE", AstralPalette.PlayerAccent),
            pattern: @"Haste",
            body: "Controls basic attack rate (attacks per second). Amplified by Chrono synergies and reduced by Stasis stacks.",
            relatedIds: ["stasis", "freeze", "mana", "trait_chrono"]),

        GlossaryTerm.Of(
            id: "leech",
            title: "Leech",
            kind: GlossaryKind.Stat,
            badge: new GlossaryBadge("SUSTAIN STAT • LIFESTEAL", AstralPalette.HpGreen),
            pattern: @"Leech",
            body: "Heals the attacker for a percentage of final damage dealt by attacks and abilities. Healing from Leech is reduced by Blight.",
            relatedIds: ["blight", "crit", "enchantment"]),

        GlossaryTerm.Of(
            id: "mana",
            title: "Mana",
            kind: GlossaryKind.Stat,
            badge: new GlossaryBadge("ABILITY RESOURCE • ACTIVE CAST", AstralPalette.ManaBlue),
            pattern: @"Mana",
            body: "Generated over time and on basic attacks (benefiting from faster Haste). At full Mana, the unit casts its active ability. Slowed by Stasis.",
            relatedIds: ["haste", "stasis", "clash_pulse", "trait_flux"]),

        GlossaryTerm.Of(
            id: "crit",
            title: "Crit",
            kind: GlossaryKind.Stat,
            badge: new GlossaryBadge("OFFENSIVE STAT • CRITICAL MULTIPLIER", AstralPalette.EnemyAccent),
            pattern: @"Crit(?:ical|s|ical\s+Strike)?",
            body: "Chance for basic attacks and crit-enabled hits to deal multiplied damage. Further empowered by Reaper trait thresholds.",
            relatedIds: ["trait_reaper", "execute", "kinetic"]),
    ];
}
