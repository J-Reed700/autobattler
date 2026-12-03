using AstralBreach.Application.Rules;
using AstralBreach.Domain.Content.Traits;
using AstralBreach.Domain.Primitives;
using System.Collections.Immutable;
using static AstralBreach.Client.Presentation.FigureText;

namespace AstralBreach.Client.Presentation.Glossary;

/// <summary>The glossary's terms for trait synergies.</summary>
internal static class TraitTerms
{
    private static readonly RuleFigures Rules = RuleFigures.Current;
    private static readonly TraitBonusTable Bonuses = Rules.Traits.Player;
    private static readonly string T1 = Amount(Rules.Traits.Tier1Threshold);
    private static readonly string T2 = Amount(Rules.Traits.Tier2Threshold);
    private static readonly string Badge = $"TRAIT SYNERGY • ({T1} / {T2} UNIQUE ALLIES)";

    public static ImmutableArray<GlossaryTerm> All { get; } =
    [
        GlossaryTerm.Of(
            id: "trait_aegis",
            title: "Aegis Trait",
            kind: GlossaryKind.Trait,
            badge: new GlossaryBadge(Badge, AstralPalette.ForTrait(UnitTrait.Aegis)),
            pattern: @"Aegis(?:\s+Trait)?",
            body: $"({T1}) +{PercentOver(Bonuses.Aegis.Shielding.Tier1)}% Shielding, ({T2}) +{PercentOver(Bonuses.Aegis.Shielding.Tier2)}% Shielding & +{Amount(Bonuses.Aegis.PulseTeamShield.Tier2)} Team Shield at the start of every Clash Pulse.",
            relatedIds: ["shield", "clash_pulse", "bulwark"]),

        GlossaryTerm.Of(
            id: "trait_flux",
            title: "Flux Trait",
            kind: GlossaryKind.Trait,
            badge: new GlossaryBadge(Badge, AstralPalette.ForTrait(UnitTrait.Flux)),
            pattern: @"Flux\s+Trait",
            body: $"({T1}) +{PercentOver(Bonuses.Flux.ManaRegen.Tier1)}% Mana Regen & +{PercentOver(Bonuses.Flux.FluxPower.Tier1)}% Flux Power, ({T2}) +{PercentOver(Bonuses.Flux.ManaRegen.Tier2)}% Mana Regen & +{PercentOver(Bonuses.Flux.FluxPower.Tier2)}% Flux damage across your squad.",
            relatedIds: ["mana", "flux", "overload"]),

        GlossaryTerm.Of(
            id: "trait_swarm",
            title: "Swarm Trait",
            kind: GlossaryKind.Trait,
            badge: new GlossaryBadge(Badge, AstralPalette.ForTrait(UnitTrait.Swarm)),
            pattern: @"Swarm(?:\s+Trait)?",
            body: $"({T1}) +{Amount(Bonuses.Swarm.Attack.Tier1)} Swarm ATK & {Amount(Bonuses.Swarm.DeathSummonsPerPulse.Tier1)} summons/pulse, ({T2}) +{Amount(Bonuses.Swarm.Attack.Tier2)} Swarm ATK & {Amount(Bonuses.Swarm.DeathSummonsPerPulse.Tier2)} summons/pulse with Reforming reef hive pressure.",
            relatedIds: ["reforming", "deploy", "fracture"]),

        GlossaryTerm.Of(
            id: "trait_blight",
            title: "Blight Trait",
            kind: GlossaryKind.Trait,
            badge: new GlossaryBadge(Badge, AstralPalette.ForTrait(UnitTrait.Blight)),
            pattern: @"Blight\s+Trait",
            body: $"({T1}) Enemy Blight bio-spores burn for {Amount(Bonuses.Blight.DamagePerStack.Tier1)} Flux/stack every {Seconds(Rules.Statuses.Blight.TraitBurnIntervalSeconds)}s, ({T2}) Burns for {Amount(Bonuses.Blight.DamagePerStack.Tier2)} Flux/stack every {Seconds(Rules.Statuses.Blight.TraitBurnIntervalSeconds)}s.",
            relatedIds: ["blight", "flux", "plasma_burn"]),

        GlossaryTerm.Of(
            id: "trait_chrono",
            title: "Chrono Trait",
            kind: GlossaryKind.Trait,
            badge: new GlossaryBadge(Badge, AstralPalette.ForTrait(UnitTrait.Chrono)),
            pattern: @"Chrono(?:\s+Trait)?",
            body: $"({T1}) +{PercentOver(Bonuses.Chrono.Haste.Tier1)}% Team Haste, ({T2}) +{PercentOver(Bonuses.Chrono.Haste.Tier2)}% Team Haste & inflicts {Amount(Bonuses.Chrono.PulseFoeStasis.Tier2)} Stasis on all enemies at the start of each Clash Pulse.",
            relatedIds: ["haste", "stasis", "clash_pulse", "freeze"]),

        GlossaryTerm.Of(
            id: "trait_reaper",
            title: "Reaper Trait",
            kind: GlossaryKind.Trait,
            badge: new GlossaryBadge(Badge, AstralPalette.ForTrait(UnitTrait.Reaper)),
            pattern: @"Reaper(?:\s+Trait)?",
            body: $"({T1}) +{Percent(Bonuses.Reaper.CritChance.Tier1)}% Crit Chance & +{Percent(Bonuses.Reaper.CritMultiplier.Tier1)}% Crit Damage, ({T2}) +{Percent(Bonuses.Reaper.CritChance.Tier2)}% Crit Chance & +{Percent(Bonuses.Reaper.CritMultiplier.Tier2)}% Crit Damage to pair lethally with Execute.",
            relatedIds: ["crit", "execute", "rift_bleed"]),

        GlossaryTerm.Of(
            id: "trait_forge",
            title: "Forge",
            kind: GlossaryKind.Trait,
            badge: new GlossaryBadge(Badge, AstralPalette.ForTrait(UnitTrait.Forge)),
            pattern: @"Forge(?:\s+Trait)?(?!\s+Camp)",
            body: $"({T1}) +{Amount(Bonuses.Forge.ArmamentShield.Tier1)} Shield on attaching an Armament & +{Amount(Bonuses.Forge.PulseGiftAmount.Tier1)} Star per Clash Pulse, ({T2}) +{Amount(Bonuses.Forge.PulseGiftAmount.Tier2)} Stars per Pulse & +{PercentOver(Bonuses.Forge.Offense.Tier2)}% ATK/Flux for Tier {Amount(Bonuses.Forge.OffenseFromUnitTier)}+ ascended allies.",
            relatedIds: ["stars", "armament", "ascension", "shield"]),

        GlossaryTerm.Of(
            id: "trait_eclipse",
            title: "Eclipse",
            kind: GlossaryKind.Trait,
            badge: new GlossaryBadge(Badge, AstralPalette.ForTrait(UnitTrait.Eclipse)),
            pattern: @"Eclipse(?:\s+Trait)?",
            body: $"({T1}) Gain +{Amount(Bonuses.Eclipse.ShiftConduit.Tier1)} Conduit on Polarity Shift, ({T2}) Gain +{Amount(Bonuses.Eclipse.ShiftConduit.Tier2)} Conduit on Shift plus +{Amount(Bonuses.Eclipse.SolarBurn.Tier2)} Solar Plasma Burn or +{Amount(Bonuses.Eclipse.UmbralShield.Tier2)} Umbral Shield.",
            relatedIds: ["polarity", "solar", "umbral", "conduit", "shift"]),

        GlossaryTerm.Of(
            id: "trait_kinetic",
            title: "Kinetic Trait",
            kind: GlossaryKind.Trait,
            badge: new GlossaryBadge(Badge, AstralPalette.ForTrait(UnitTrait.Kinetic)),
            pattern: @"Kinetic\s+Trait",
            body: $"({T1}) +{Amount(Bonuses.Kinetic.ShiftShield.Tier1)} Shield & +{Amount(Bonuses.Kinetic.ShiftAttack.Tier1)} ATK whenever an ally Shifts, ({T2}) +{Amount(Bonuses.Kinetic.ShiftShield.Tier2)} Shield & +{Amount(Bonuses.Kinetic.ShiftAttack.Tier2)} ATK on Shift plus +{PercentOver(Bonuses.Kinetic.CollisionDamage.Tier2)}% Knockback collision damage.",
            relatedIds: ["shift", "knockback", "kinetic", "shield"])
    ];
}
