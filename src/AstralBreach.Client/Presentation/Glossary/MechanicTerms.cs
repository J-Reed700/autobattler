using System.Collections.Immutable;
using AstralBreach.Application.Rules;
using AstralBreach.Domain.Primitives;
using Godot;
using static AstralBreach.Client.Presentation.FigureText;

namespace AstralBreach.Client.Presentation.Glossary;

/// <summary>The glossary's terms for rules and mechanics.</summary>
internal static class MechanicTerms
{
    private static readonly RuleFigures Rules = RuleFigures.Current;
    private static readonly PromotionFigures Promotion = Rules.Promotion;
    private static readonly BreachFigures Breach = Rules.Run.Breach;
    private static readonly string Acts = $"Acts {Amount(Rules.Run.FirstAct)}–{Amount(Rules.Run.LastAct)}";
    private static readonly string Depths = $"{Amount(Breach.MinDepth)}–{Amount(Breach.MaxDepth)}";
    private static readonly string EliteBossBoost =
        $"+{PercentOver(Breach.EliteBossHpMultiplier)}% HP and {PercentUnder(Breach.EliteBossCooldownMultiplier)}% shorter attack cooldowns";

    private static readonly string VeteranStars = PromotionStageText.Stars(PromotionTiers.Veteran);
    private static readonly string ApexStars = PromotionStageText.Stars(PromotionTiers.Apex);

    public static ImmutableArray<GlossaryTerm> All { get; } =
    [
        GlossaryTerm.Of(
            id: "fracture",
            title: "Fracture",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge("CARD LIFECYCLE • BATTLE EXILE", AstralPalette.EnemyAccent),
            pattern: @"Fracture(?:d|s|ing)?",
            body: "When a Champion or Banner unit dies, its source card Fractures and is removed for the rest of this battle unless it has Reforming.",
            relatedIds: ["reforming", "exhaust", "deploy", "legendary_hero"]),

        GlossaryTerm.Of(
            id: "reforming",
            title: "Reforming",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge("CARD LIFECYCLE • DISCARD RECYCLE", AstralPalette.HpGreen),
            pattern: @"Reforming",
            body: "When a Reforming unit dies, its source card recycles into your discard pile instead of triggering Fracture. Signature persistence of Swarm units.",
            relatedIds: ["fracture", "trait_swarm", "deploy"]),

        GlossaryTerm.Of(
            id: "exhaust",
            title: "Exhaust",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge("CARD LIFECYCLE • ONCE PER BATTLE", AstralPalette.EnemyAccent),
            pattern: @"Exhaust(?:ed|s|ing)?",
            body: "Removes a card from your deck for the remainder of the current battle once played, rather than sending it to your discard pile. Cards return to your deck for the next encounter.",
            relatedIds: ["fracture", "reforming", "deploy", "command_phase"]),

        GlossaryTerm.Of(
            id: "promote",
            title: "Promote",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge("IN-BATTLE UPGRADE • TIER MERGE", AstralPalette.Gold),
            pattern: @"Promote(?:d|s|ing)?",
            body: $"In-battle tier upgrade: play a Unit card onto an identical allied unit—or trigger a Promote or Temper milestone—to raise its Tier (+{PercentOver(Promotion.MaxHpMultiplier)}% Max HP, +{PercentOver(Promotion.OffenseMultiplier)}% ATK & Flux, +{Amount(Promotion.Armor)} Armor, +{PercentOver(Promotion.HasteMultiplier)}% Haste per tier), unlocking {VeteranStars} Veteran and {ApexStars} Apex passives, and Exhaust the played card. Playing a duplicate Unit card also transfers its upgrades, Enchantment, and equipped gear, and a promoted {VeteranStars} Veteran or {ApexStars} Apex copy combines tiers up to {ApexStars} Apex (always at least +1 Tier).",
            relatedIds: ["ascension", "temper", "deploy", "legendary_hero", "enchantment", "armor", "haste"]),

        GlossaryTerm.Of(
            id: "temper",
            title: "Temper",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge("CONSTRUCT ENGINE • SUMMON & UPGRADE", AstralPalette.ForgeMoltenGold),
            pattern: @"Temper(?:ed|s|ing)?",
            body: $"Summons your Sovereign Colossus construct beside your Commander if none is alive; otherwise buffs it with bonus ATK, Max HP, and Shield, adds +1 Temper stack, and Promotes it every {Amount(Rules.Combat.TempersPerPromotion)} Tempers.",
            relatedIds: ["promote", "ember", "trait_forge", "shield"]),

        GlossaryTerm.Of(
            id: "taunt",
            title: "Taunt",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge($"TARGETING CONTROL • {Amount(Rules.Combat.TauntRadius)}-HEX AURA", AstralPalette.Gold),
            pattern: @"Taunt(?:ed|s|ing)?",
            body: $"Compels enemies within {Amount(Rules.Combat.TauntRadius)} hexes to prioritize attacking this unit before other targets. Core frontline role of Bulwark defenders.",
            relatedIds: ["guard", "bulwark", "threat", "armor", "shield"]),

        GlossaryTerm.Of(
            id: "guard",
            title: "Guard",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge($"FRONTLINE PROTECTION • {Amount(Rules.Combat.Threat.GuardRadius)}-HEX INTERCEPT", AstralPalette.Gold),
            pattern: @"Guard(?:ed|s|ing)?",
            body: $"A Bulwark protects allies within {Amount(Rules.Combat.Threat.GuardRadius)} {(Rules.Combat.Threat.GuardRadius == 1 ? "hex" : "hexes")}, intercepting hostile attacks aimed at them so the frontline absorbs the strike.",
            relatedIds: ["bulwark", "taunt", "threat", "armor"]),

        GlossaryTerm.Of(
            id: "threat",
            title: "Combat Threat",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge("AGGRO • TARGET SWITCHING", AstralPalette.Gold),
            pattern: @"Aggro|Combat\s+Threat",
            body: $"Damage, nearby healing/shielding, and status stacks build threat against enemies; Bulwark hits generate {Figure(Rules.Combat.Threat.BulwarkThreatMultiplier)}× threat. Allied units ignore passive threat and stick to their targeting roles and Taunts. A role picks among the enemies a unit can already strike before it chases one out of reach; only a Commander Hunter walks past them. Switching away from a locked target requires +{PercentOver(Rules.Combat.Threat.MeleePullMultiplier)}% more threat in melee or +{PercentOver(Rules.Combat.Threat.RangedPullMultiplier)}% at range.",
            relatedIds: ["taunt", "guard", "bulwark"]),

        GlossaryTerm.Of(
            id: "shield",
            title: "Shield",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge("DEFENSE LAYER • ABSORPTION BARRIER", AstralPalette.ShieldCyan),
            pattern: @"Shield(?:s|ed|ing)?",
            body: $"Absorbs incoming damage—including True Damage—before HP is lost. Shield gains are reduced by {PercentUnder(Rules.Statuses.Blight.HealingMultiplier)}% while afflicted with Blight.",
            relatedIds: ["blight", "true_damage", "trait_aegis"]),

        GlossaryTerm.Of(
            id: "thorns",
            title: "Thorns",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge("RETALIATION • ON-HIT REFLECT", AstralPalette.FluxViolet),
            pattern: @"Thorns",
            body: "Reflects flat Flux damage back at attackers whenever this unit is struck by a basic attack.",
            relatedIds: ["flux", "armor", "bulwark"]),

        GlossaryTerm.Of(
            id: "execute",
            title: "Execute",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge("FINISHER • LOW-HP LETHAL THRESHOLD", AstralPalette.EnemyAccent),
            pattern: @"Execute(?:d|s)?(?!\s+(?:an?|the)\s)",
            body: $"Instantly slays wounded enemies below the HP threshold ({Halved(Rules.Combat.ExecuteBossThresholdShare)} vs Bosses) when a hit lands, finishing targets as reliably as True Damage.",
            relatedIds: ["true_damage", "crit", "trait_reaper"]),

        GlossaryTerm.Of(
            id: "command_phase",
            title: "Command Phase",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge("BATTLE PHASE • PAUSED PLANNING", AstralPalette.PlayerAccent),
            pattern: @"Command[\s\-]+Phase(?:s)?",
            body: "The paused planning phase before each Clash Pulse. Spend Energy to deploy Units, attach Armaments, cast Orders, reposition newly deployed units, and take your Commander step before starting the clash.",
            relatedIds: ["energy", "banked_energy", "clash_pulse", "deploy"]),

        GlossaryTerm.Of(
            id: "banked_energy",
            title: "Banked Energy",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge("ECONOMY CARRYOVER • NEXT COMMAND PHASE", AstralPalette.Gold),
            pattern: @"Banked[\s\-]+Energy",
            body: "Bonus Energy stored during a Clash Pulse—by cards, units, or relics (such as first-kill Energy relics)—and added to your Energy pool at the start of the next Command Phase.",
            relatedIds: ["energy", "command_phase", "clash_pulse", "x_cost"]),

        GlossaryTerm.Of(
            id: "x_cost",
            title: "X-Cost",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge("VARIABLE CARD COST • SPEND ALL", AstralPalette.Gold),
            pattern: @"X[\-\s]+Cost",
            body: "Consumes all remaining Energy when played, scaling the card's damage, shields, or status potency with the total Energy spent.",
            relatedIds: ["energy", "banked_energy"]),

        GlossaryTerm.Of(
            id: "legendary_hero",
            title: "Legendary Hero",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge("UNIQUE CHAMPION • ONCE PER BATTLE", AstralPalette.Gold),
            pattern: @"Legendary[\s\-]+Hero(?:es)?",
            body: "Unique once-per-battle Champion card. Only one copy can be fielded per encounter; cannot be stacked via Promote before it would Fracture.",
            relatedIds: ["fracture", "promote", "deploy"]),

        GlossaryTerm.Of(
            id: "augment",
            title: "Augment",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge("CARD TYPE • TACTICAL ATTACHMENT", AstralPalette.ForCardType(CardType.Augment)),
            pattern: @"Augment(?:s|ed)?",
            body: "Tactical attachment card applied directly to an allied unit on the board, granting persistent stat upgrades or combat triggers for the battle.",
            relatedIds: ["armament", "enchantment", "deploy", "energy"]),

        GlossaryTerm.Of(
            id: "enchantment",
            title: "Enchantment",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge("PERMANENT UPGRADE • ASTRAL FOUNDRY", AstralPalette.FluxViolet),
            pattern: @"Enchantment(?:s|ed)?",
            body: "Permanent card modification inscribed at an Astral Foundry, granting enduring stats, Leech, or status effects for the remainder of the run.",
            relatedIds: ["augment", "salvage", "leech"]),

        GlossaryTerm.Of(
            id: "clash_pulse",
            title: "Clash Pulse",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge("BATTLE PHASE • REAL-TIME RESOLUTION", AstralPalette.PlayerAccent),
            pattern: @"Clash[\s\-]+Pulse(?:s)?",
            body: "The real-time auto-battle resolution phase following Command Phase. Units maneuver, build Mana, and cast abilities until the pulse timer ends or one side falls.",
            relatedIds: ["command_phase", "energy", "banked_energy", "mana", "phase_stalker"]),

        GlossaryTerm.Of(
            id: "deploy",
            title: "Deploy",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge("COMMAND ACTION • BOARD SUMMON", AstralPalette.ForCardType(CardType.Unit)),
            pattern: @"Deploy(?:ed|s|ing)?",
            body: "Places a Unit or Banner card onto an open hex in your deployment zone. Fallen units either Fracture or cycle back via Reforming.",
            relatedIds: ["promote", "fracture", "reforming", "anchor"]),

        GlossaryTerm.Of(
            id: "doctrine",
            title: "Doctrine",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge("ENEMY MODIFIER • SQUAD PASSIVE", AstralPalette.BossAccent),
            pattern: @"Doctrine(?:s)?",
            body: "Tactical squad passive carried by Elite and Boss encounters. While its bearer lives, the Doctrine empowers hostile units with specialized combat rules.",
            relatedIds: ["elite", "boss", "clash_pulse"]),

        GlossaryTerm.Of(
            id: "breach_depth",
            title: "Breach Depth",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge($"DIFFICULTY SCALING • DEPTH {Depths}", new Color(1.00f, 0.56f, 0.22f, 1.0f)),
            pattern: @"Breach[\s\-]+Depth",
            body: $"Cumulative difficulty scaling ({Depths}) across {Acts}. Higher Depths scale enemy HP & ATK, raise Void Market prices while reducing starting Salvage, accelerate reinforcement waves by {Amount(Breach.WavePulseReduction)} Clash Pulse, and empower Elite & Boss encounters.",
            relatedIds: ["salvage", "void_market", "elite", "boss", "clash_pulse"]),

        GlossaryTerm.Of(
            id: "void_market",
            title: "Void Market",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge("STAR-CHART NODE • MERCHANT", AstralPalette.Gold),
            pattern: @"Void[\s\-]+Market(?:s)?",
            body: $"Star-chart merchant node where Salvage is spent on cards, relics, items, and deck thinning. Higher Breach Depth raises market prices by {PercentOver(Breach.MarketPriceMultiplier)}%.",
            relatedIds: ["salvage", "breach_depth", "enchantment"]),

        GlossaryTerm.Of(
            id: "elite",
            title: "Elite",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge("ENCOUNTER TIER • HIGH RISK", AstralPalette.EnemyAccent),
            pattern: @"Elite(?:s)?",
            body: $"High-risk combat node fielding bolstered enemy squads and richer rewards. At Breach Depth {Amount(Breach.EliteBossDepth)}, Elites gain {EliteBossBoost}.",
            relatedIds: ["boss", "doctrine", "breach_depth", "salvage"]),

        GlossaryTerm.Of(
            id: "boss",
            title: "Boss",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge("ACT FINALE • BOSS ENCOUNTER", AstralPalette.BossAccent),
            pattern: @"Boss(?:es)?",
            body: $"Climactic act-ending encounter guarding progression through {Acts}. Bosses change phases at marked HP bar notches—swapping AI stance, surging pending waves early, and broadcasting squad focus orders. Execute thresholds are {Halved(Rules.Combat.ExecuteBossThresholdShare)} against Bosses, and at Breach Depth {Amount(Breach.EliteBossDepth)} Bosses gain {EliteBossBoost}.",
            relatedIds: ["elite", "doctrine", "execute", "threat", "breach_depth"]),

        GlossaryTerm.Of(
            id: "polarity",
            title: "Polarity",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge("BATTLE STATE • SOLAR / UMBRAL ATTUNEMENT", AstralPalette.EclipseViolet),
            pattern: @"Polarit(?:y|ies)",
            body: "Alternating battle alignment between Solar and Umbral; every battle begins in Solar Polarity. Triggering a Polarity Shift flips alignment, builds Conduit, and reshapes Eclipse abilities and triggers.",
            relatedIds: ["solar", "umbral", "conduit", "polarity_shift", "trait_eclipse"]),

        GlossaryTerm.Of(
            id: "solar",
            title: "Solar",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge("POLARITY STATE • RADIANT OFFENSE", AstralPalette.SolarAmber),
            pattern: @"Solar",
            body: "Offensive Polarity alignment empowering Plasma Burn, Flux strikes, and Conduit-scaled damage. Trigger a Polarity Shift to cycle into Umbral.",
            relatedIds: ["polarity", "umbral", "conduit", "plasma_burn", "trait_eclipse"]),

        GlossaryTerm.Of(
            id: "umbral",
            title: "Umbral",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge("POLARITY STATE • TWILIGHT WARD", AstralPalette.UmbralViolet),
            pattern: @"Umbral",
            body: "Defensive and disruptive Polarity alignment empowering Shields, sustain, and twilight Conduit effects. Trigger a Polarity Shift to cycle into Solar.",
            relatedIds: ["polarity", "solar", "conduit", "shield", "trait_eclipse"]),

        GlossaryTerm.Of(
            id: "polarity_shift",
            title: "Polarity Shift",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge("ECLIPSE TRIGGER • SOLAR ↔ UMBRAL", AstralPalette.EclipseViolet),
            pattern: @"Polarity[\s\-]+Shift(?:s|ed|ing)?|Shift(?:s|ed|ing)?\s+Polarity",
            body: "Flips battle Polarity between Solar and Umbral. Builds Conduit and fires Eclipse Trait synergies and Polarity-reactive triggers.",
            relatedIds: ["polarity", "solar", "umbral", "conduit", "trait_eclipse"]),

        GlossaryTerm.Of(
            id: "hex_shift",
            title: "Hex-Shift",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge("KINETIC TRIGGER • FORCED REPOSITION", AstralPalette.KineticCrimson),
            pattern: @"Hex[\s\-]+Shift(?:s|ed|ing)?",
            body: "Moves a unit across the battlefield via a dash, blink, swap, or displacement during combat, triggering Kinetic Trait Shield and Attack bonuses.",
            relatedIds: ["knockback", "trait_kinetic", "kinetic", "shield"]),

        GlossaryTerm.Of(
            id: "knockback",
            title: "Knockback",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge("FORCED DISPLACEMENT • COLLISION DAMAGE", AstralPalette.KineticCrimson),
            pattern: @"Knock(?:back|ed\s+back|s\s+back)",
            body: "Pushes a target away along the hex line. Slamming a displaced enemy into a wall or another unit deals bonus collision damage (amplified by Kinetic Trait).",
            relatedIds: ["hex_shift", "trait_kinetic", "kinetic"]),

        GlossaryTerm.Of(
            id: "armament",
            title: "Armament",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge("EQUIPMENT AUGMENT • WEAPON / PLATING / MODULE", AstralPalette.ForgeMoltenGold),
            pattern: @"Armament(?:s)?",
            body: "Specialized Equipment Augment (Weapon, Plating, or Module) attached to an allied unit, granting persistent stats, triggers, and Forge Trait Shield synergy.",
            relatedIds: ["weapon", "plating", "module", "augment", "trait_forge"]),

        GlossaryTerm.Of(
            id: "weapon",
            title: "Weapon",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge("ARMAMENT SLOT • OFFENSIVE EQUIPMENT", AstralPalette.ArmamentWeapon),
            pattern: @"Weapon(?:s)?",
            body: "Offensive Armament attached to an ally to boost ATK, Flux, Haste, Range, or on-attack strike triggers for the duration of battle.",
            relatedIds: ["armament", "plating", "module", "trait_forge"]),

        GlossaryTerm.Of(
            id: "plating",
            title: "Plating",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge("ARMAMENT SLOT • DEFENSIVE PLATING", AstralPalette.ArmamentArmor),
            pattern: @"Plating",
            body: "Defensive Armament attached to an ally to grant Max HP, Armor, Shield, Thorns, or defensive triggers for the duration of battle.",
            relatedIds: ["armament", "weapon", "module", "armor", "trait_forge"]),

        GlossaryTerm.Of(
            id: "module",
            title: "Module",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge("ARMAMENT SLOT • FIELD & SYNERGY MODULE", AstralPalette.ArmamentAura),
            pattern: @"(?<!Gear\s)(?<!Item\s)Module(?:s)?",
            body: "Support Armament attached to an ally that radiates team-wide pulses, Ember or Conduit generation, or tactical triggers during Clash Pulses.",
            relatedIds: ["armament", "weapon", "plating", "clash_pulse", "trait_forge"]),

        GlossaryTerm.Of(
            id: "ascension",
            title: "Ascension",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge($"PERMANENT TIER UPGRADE • ASTRAL FOUNDRY", AstralPalette.TierApexGold),
            pattern: @"Ascen(?:sion|d|ded|ding)",
            body: $"Permanently elevates a Unit card's starting deployment tier at an Astral Foundry—to Tier {Amount(PromotionTiers.Veteran)} ({VeteranStars} Veteran) or Tier {Amount(PromotionTiers.Apex)} ({ApexStars} Apex)—so it enters every battle already Promoted with its tier passives unlocked.",
            relatedIds: ["promote", "salvage", "enchantment"]),
    ];
}
