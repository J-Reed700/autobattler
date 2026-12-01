using System.Collections.Immutable;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Presentation.Glossary;

/// <summary>The glossary's terms for trait synergies.</summary>
internal static class TraitTerms
{
    public static ImmutableArray<GlossaryTerm> All { get; } =
    [
        GlossaryTerm.Of(
            id: "trait_aegis",
            title: "Aegis Trait",
            kind: GlossaryKind.Trait,
            badge: new GlossaryBadge("TRAIT SYNERGY • (2 / 4 UNIQUE ALLIES)", AstralPalette.ShieldCyan),
            pattern: @"Aegis(?:\s+Trait)?",
            body: "(2) +25% Shielding, (4) +60% Shielding & +12 Team Shield at the start of every Clash Pulse.",
            relatedIds: ["shield", "clash_pulse", "bulwark"]),

        GlossaryTerm.Of(
            id: "trait_flux",
            title: "Flux Trait",
            kind: GlossaryKind.Trait,
            badge: new GlossaryBadge("TRAIT SYNERGY • (2 / 4 UNIQUE ALLIES)", AstralPalette.FluxViolet),
            pattern: @"Flux\s+Trait",
            body: "(2) +30% Mana Regen & +15% Flux Power, (4) +65% Mana Regen & +35% Flux damage across your squad.",
            relatedIds: ["mana", "flux", "overload"]),

        GlossaryTerm.Of(
            id: "trait_swarm",
            title: "Swarm Trait",
            kind: GlossaryKind.Trait,
            badge: new GlossaryBadge("TRAIT SYNERGY • (2 / 4 UNIQUE ALLIES)", AstralPalette.HpGreen),
            pattern: @"Swarm(?:\s+Trait)?",
            body: "(2) +4 Swarm ATK & 2 Spore Skitterer spawns/pulse, (4) +10 Swarm ATK & 4 Spore Skitterer spawns/pulse with Reforming reef hive pressure.",
            relatedIds: ["reforming", "deploy", "fracture"]),

        GlossaryTerm.Of(
            id: "trait_blight",
            title: "Blight Trait",
            kind: GlossaryKind.Trait,
            badge: new GlossaryBadge("TRAIT SYNERGY • (2 / 4 UNIQUE ALLIES)", AstralPalette.ForStatus(StatusType.Blight)),
            pattern: @"Blight\s+Trait",
            body: "(2) Enemy Blight bio-spores burn for 3 Flux/stack every 1.0s, (4) Burns for 7 Flux/stack every 1.0s.",
            relatedIds: ["blight", "flux", "plasma_burn"]),

        GlossaryTerm.Of(
            id: "trait_chrono",
            title: "Chrono Trait",
            kind: GlossaryKind.Trait,
            badge: new GlossaryBadge("TRAIT SYNERGY • (2 / 4 UNIQUE ALLIES)", AstralPalette.Gold),
            pattern: @"Chrono(?:\s+Trait)?",
            body: "(2) +15% Team Haste, (4) +30% Team Haste & inflicts 2 Stasis on all enemies at the start of each Clash Pulse.",
            relatedIds: ["haste", "stasis", "clash_pulse", "freeze"]),

        GlossaryTerm.Of(
            id: "trait_reaper",
            title: "Reaper Trait",
            kind: GlossaryKind.Trait,
            badge: new GlossaryBadge("TRAIT SYNERGY • (2 / 4 UNIQUE ALLIES)", AstralPalette.EnemyAccent),
            pattern: @"Reaper(?:\s+Trait)?",
            body: "(2) +20% Crit Chance & +25% Crit Damage, (4) +40% Crit Chance & +50% Crit Damage to pair lethally with Execute.",
            relatedIds: ["crit", "execute", "rift_bleed"]),

        GlossaryTerm.Of(
            id: "trait_forge",
            title: "Forge",
            kind: GlossaryKind.Trait,
            badge: new GlossaryBadge("TRAIT SYNERGY • (2 / 4 UNIQUE ALLIES)", AstralPalette.ForgeMoltenGold),
            pattern: @"Forge(?:\s+Trait)?(?!\s+Camp)",
            body: "(2) +8 Shield on attaching an Armament & +1 Star per Clash Pulse, (4) +2 Stars per Pulse & +15% ATK/Flux for Tier 2+ ascended allies.",
            relatedIds: ["stars", "armament", "ascension", "shield"]),

        GlossaryTerm.Of(
            id: "trait_eclipse",
            title: "Eclipse",
            kind: GlossaryKind.Trait,
            badge: new GlossaryBadge("TRAIT SYNERGY • (2 / 4 UNIQUE ALLIES)", AstralPalette.EclipseViolet),
            pattern: @"Eclipse(?:\s+Trait)?",
            body: "(2) Gain +4 Conduit on Polarity Shift, (4) Gain +8 Conduit on Shift plus +2 Solar Plasma Burn or +12 Umbral Shield.",
            relatedIds: ["polarity", "solar", "umbral", "conduit", "shift"]),

        GlossaryTerm.Of(
            id: "trait_kinetic",
            title: "Kinetic Trait",
            kind: GlossaryKind.Trait,
            badge: new GlossaryBadge("TRAIT SYNERGY • (2 / 4 UNIQUE ALLIES)", AstralPalette.KineticCrimson),
            pattern: @"Kinetic\s+Trait",
            body: "(2) +6 Shield & +1 ATK whenever an ally Shifts, (4) +12 Shield & +2 ATK on Shift plus +50% Knockback collision damage.",
            relatedIds: ["shift", "knockback", "kinetic", "shield"])
    ];
}
