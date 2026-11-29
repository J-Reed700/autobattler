using System.Text;
using System.Text.RegularExpressions;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Presentation;

public enum GlossaryKind
{
    Status,
    Mechanic,
    Trait,
    Archetype,
    Stat,
    Resource
}

public sealed record GlossaryEntry(
    string Id,
    string Title,
    GlossaryKind Kind,
    string Meta,
    Color Accent,
    string Body,
    IReadOnlyList<string> RelatedIds);

/// <summary>
/// Cross-linked multi-depth codex and BBCode linker for combat statuses, mechanics, traits, stats, and archetypes.
/// </summary>
public static class KeywordGlossary
{
    private sealed record CompiledEntry(GlossaryEntry Entry, Regex Pattern);

    private static readonly CompiledEntry[] CompiledEntries =
    [
        // ── Statuses (6) ────────────────────────────────────────────────────────
        Entry(
            id: "plasma_burn",
            title: "Plasma Burn",
            kind: GlossaryKind.Status,
            meta: "STATUS EFFECT • FLUX DOT",
            accent: AstralPalette.ForStatus(StatusType.PlasmaBurn),
            pattern: @"Plasma[\s\-]+Burn",
            body: "Deals 3 Flux damage per stack every 1.0s, then decays by 1 stack. Amplified by Solar Polarity and Eclipse synergies.",
            relatedIds: ["flux", "solar", "trait_eclipse", "rift_bleed", "overload"]),

        Entry(
            id: "rift_bleed",
            title: "Rift Bleed",
            kind: GlossaryKind.Status,
            meta: "STATUS EFFECT • TRUE DAMAGE ON ACTION",
            accent: AstralPalette.ForStatus(StatusType.RiftBleed),
            pattern: @"Rift[\s\-]+Bleed",
            body: "Deals 3 True Damage per stack whenever the afflicted unit moves or executes an attack.",
            relatedIds: ["true_damage", "plasma_burn", "execute"]),

        Entry(
            id: "stasis",
            title: "Stasis",
            kind: GlossaryKind.Status,
            meta: "STATUS EFFECT • TEMPORAL SLOW",
            accent: AstralPalette.ForStatus(StatusType.Stasis),
            pattern: @"Stasis",
            body: "Reduces Haste and Mana regeneration by 6% per stack (up to 75%). At 10 stacks, consumes all stacks to Freeze the unit for 1.5s.",
            relatedIds: ["freeze", "haste", "mana", "trait_chrono"]),

        Entry(
            id: "freeze",
            title: "Freeze / Frozen",
            kind: GlossaryKind.Status,
            meta: "STATUS EFFECT • HARD CROWD CONTROL",
            accent: AstralPalette.ShieldCyan,
            pattern: @"Freez(?:e|ing)|Frozen",
            body: "Triggered when Stasis reaches 10 stacks. A Frozen unit cannot move, attack, or cast for 1.5s, halting Haste and combat actions.",
            relatedIds: ["stasis", "haste", "mana"]),

        Entry(
            id: "overload",
            title: "Overload",
            kind: GlossaryKind.Status,
            meta: "STATUS EFFECT • AMPLIFY & ARC DETONATION",
            accent: AstralPalette.ForStatus(StatusType.Overload),
            pattern: @"Overload(?:ed|s|ing)?",
            body: "Amplifies non-True Damage taken by 20%. The next ability hit consumes all stacks to arc 8 Flux damage per stack to up to 2 enemies adjacent to the target.",
            relatedIds: ["flux", "true_damage", "plasma_burn"]),

        Entry(
            id: "blight",
            title: "Blight",
            kind: GlossaryKind.Status,
            meta: "STATUS EFFECT • BIO-TOXIN SPORES",
            accent: AstralPalette.ForStatus(StatusType.Blight),
            pattern: @"Blight(?:ed)?",
            body: "Toxic alien bio-spores that reduce incoming healing and Shield gains by 35%. On death, detonates for 4 Flux damage per stack to adjacent allies.",
            relatedIds: ["shield", "flux", "leech", "trait_blight"]),

        // ── Mechanics (18) ──────────────────────────────────────────────────────
        Entry(
            id: "fracture",
            title: "Fracture",
            kind: GlossaryKind.Mechanic,
            meta: "CARD LIFECYCLE • BATTLE EXILE",
            accent: AstralPalette.EnemyAccent,
            pattern: @"Fracture(?:d|s|ing)?",
            body: "When a Champion or Banner unit dies, its source card Fractures and is removed for the rest of this battle unless it has Reforming.",
            relatedIds: ["reforming", "deploy", "legendary_hero"]),

        Entry(
            id: "reforming",
            title: "Reforming",
            kind: GlossaryKind.Mechanic,
            meta: "CARD LIFECYCLE • DISCARD RECYCLE",
            accent: AstralPalette.HpGreen,
            pattern: @"Reforming",
            body: "When a Reforming unit dies, its source card recycles into your discard pile instead of triggering Fracture. Signature persistence of Swarm units.",
            relatedIds: ["fracture", "trait_swarm", "deploy"]),

        Entry(
            id: "promote",
            title: "Promote",
            kind: GlossaryKind.Mechanic,
            meta: "UNIT UPGRADE • TIER MERGE",
            accent: AstralPalette.Gold,
            pattern: @"Promote(?:d|s|ing)?",
            body: "Play a Unit card onto an identical allied unit to Promote it (+1 Tier, +45% Max HP, +35% ATK & Flux, +2 Armor, +10% Haste) and exhaust the card.",
            relatedIds: ["deploy", "legendary_hero", "armor", "haste"]),

        Entry(
            id: "taunt",
            title: "Taunt",
            kind: GlossaryKind.Mechanic,
            meta: "TARGETING CONTROL • 2-HEX AURA",
            accent: AstralPalette.Gold,
            pattern: @"Taunt(?:ed|s|ing)?",
            body: "Compels enemies within 2 hexes to prioritize attacking this unit before other targets. Core frontline role of Bulwark defenders.",
            relatedIds: ["bulwark", "armor", "shield"]),

        Entry(
            id: "shield",
            title: "Shield",
            kind: GlossaryKind.Mechanic,
            meta: "DEFENSE LAYER • ABSORPTION BARRIER",
            accent: AstralPalette.ShieldCyan,
            pattern: @"Shield(?:s|ed|ing)?",
            body: "Absorbs incoming damage—including True Damage—before HP is lost. Shield gains are reduced by 35% while afflicted with Blight.",
            relatedIds: ["blight", "true_damage", "trait_aegis"]),

        Entry(
            id: "thorns",
            title: "Thorns",
            kind: GlossaryKind.Mechanic,
            meta: "RETALIATION • ON-HIT REFLECT",
            accent: AstralPalette.FluxViolet,
            pattern: @"Thorns",
            body: "Reflects flat Flux damage back at attackers whenever this unit is struck by a basic attack.",
            relatedIds: ["flux", "armor", "bulwark"]),

        Entry(
            id: "execute",
            title: "Execute",
            kind: GlossaryKind.Mechanic,
            meta: "FINISHER • LOW-HP LETHAL THRESHOLD",
            accent: AstralPalette.EnemyAccent,
            pattern: @"Execute(?:d|s|ing)?",
            body: "Instantly slays wounded enemies below the HP threshold (halved vs Bosses) when a hit lands, finishing targets as reliably as True Damage.",
            relatedIds: ["true_damage", "crit", "trait_reaper"]),

        Entry(
            id: "banked_energy",
            title: "Banked Energy",
            kind: GlossaryKind.Mechanic,
            meta: "ECONOMY CARRYOVER • NEXT COMMAND PHASE",
            accent: AstralPalette.Gold,
            pattern: @"Banked[\s\-]+Energy",
            body: "Bonus Energy stored during a Clash Pulse—such as on your first enemy kill—and added to your Energy pool at the start of the next Command Phase.",
            relatedIds: ["energy", "clash_pulse", "x_cost"]),

        Entry(
            id: "x_cost",
            title: "X-Cost",
            kind: GlossaryKind.Mechanic,
            meta: "VARIABLE CARD COST • SPEND ALL",
            accent: AstralPalette.Gold,
            pattern: @"X[\-\s]+Cost",
            body: "Consumes all remaining Energy when played, scaling the card's damage, shields, or status potency with the total Energy spent.",
            relatedIds: ["energy", "banked_energy"]),

        Entry(
            id: "legendary_hero",
            title: "Legendary Hero",
            kind: GlossaryKind.Mechanic,
            meta: "UNIQUE CHAMPION • ONCE PER BATTLE",
            accent: AstralPalette.Gold,
            pattern: @"Legendary[\s\-]+Hero(?:es)?",
            body: "Unique once-per-battle Champion card. Only one copy can be fielded per encounter; cannot be stacked via Promote before it would Fracture.",
            relatedIds: ["fracture", "promote", "deploy"]),

        Entry(
            id: "augment",
            title: "Augment",
            kind: GlossaryKind.Mechanic,
            meta: "CARD TYPE • TACTICAL ATTACHMENT",
            accent: AstralPalette.ForCardType(CardType.Augment),
            pattern: @"Augment(?:s|ed)?",
            body: "Tactical attachment card applied directly to an allied unit on the board, granting persistent stat upgrades or combat triggers for the battle.",
            relatedIds: ["enchantment", "deploy", "energy"]),

        Entry(
            id: "enchantment",
            title: "Enchantment",
            kind: GlossaryKind.Mechanic,
            meta: "PERMANENT UPGRADE • FORGE CAMP",
            accent: AstralPalette.FluxViolet,
            pattern: @"Enchantment(?:s|ed)?",
            body: "Permanent card modification forged at a Forge Camp, inscribing enduring stats, leech, or status effects for the remainder of the run.",
            relatedIds: ["augment", "salvage", "leech"]),

        Entry(
            id: "clash_pulse",
            title: "Clash Pulse",
            kind: GlossaryKind.Mechanic,
            meta: "BATTLE PHASE • REAL-TIME RESOLUTION",
            accent: AstralPalette.PlayerAccent,
            pattern: @"Clash[\s\-]+Pulse(?:s)?",
            body: "The real-time auto-battle resolution phase following Command. Units maneuver, build Mana, and cast abilities; your first kill grants Banked Energy toward next phase's Energy.",
            relatedIds: ["energy", "banked_energy", "mana", "phase_stalker"]),

        Entry(
            id: "deploy",
            title: "Deploy",
            kind: GlossaryKind.Mechanic,
            meta: "COMMAND ACTION • BOARD SUMMON",
            accent: AstralPalette.ForCardType(CardType.Unit),
            pattern: @"Deploy(?:ed|s|ing)?",
            body: "Places a Unit or Banner card onto an open hex in your deployment zone. Fallen units either Fracture or cycle back via Reforming.",
            relatedIds: ["promote", "fracture", "reforming", "anchor"]),

        Entry(
            id: "breach_depth",
            title: "Breach Depth",
            kind: GlossaryKind.Mechanic,
            meta: "ASCENSION SCALING • DEPTH 0–5",
            accent: new Color(1.00f, 0.56f, 0.22f, 1.0f),
            pattern: @"Breach[\s\-]+Depth",
            body: "Cumulative ascension difficulty (0–5) across Acts 1–3. Higher Depths scale enemy HP & ATK, raise Void Market prices while reducing starting Salvage, accelerate reinforcement waves by 1 Clash Pulse, and empower Elite & Boss encounters.",
            relatedIds: ["salvage", "void_market", "elite", "boss", "clash_pulse"]),

        Entry(
            id: "void_market",
            title: "Void Market",
            kind: GlossaryKind.Mechanic,
            meta: "STAR-CHART NODE • MERCHANT",
            accent: AstralPalette.Gold,
            pattern: @"Void[\s\-]+Market(?:s)?",
            body: "Star-chart merchant node where Salvage is spent on cards, relics, items, and deck thinning. Higher Breach Depth raises market prices by 15%.",
            relatedIds: ["salvage", "breach_depth", "enchantment"]),

        Entry(
            id: "elite",
            title: "Elite",
            kind: GlossaryKind.Mechanic,
            meta: "ENCOUNTER TIER • HIGH RISK",
            accent: AstralPalette.EnemyAccent,
            pattern: @"Elite(?:s)?",
            body: "High-risk combat node fielding bolstered enemy squads and richer rewards. At Breach Depth 5, Elites gain +15% HP and faster attack cooldowns.",
            relatedIds: ["boss", "breach_depth", "salvage"]),

        Entry(
            id: "boss",
            title: "Boss",
            kind: GlossaryKind.Mechanic,
            meta: "ACT FINALE • APEX ENCOUNTER",
            accent: AstralPalette.BossAccent,
            pattern: @"Boss(?:es)?",
            body: "Act-ending apex encounter guarding progression through Acts 1–3. Execute thresholds are halved against Bosses, and Breach Depth 5 grants +15% HP & Attack Speed.",
            relatedIds: ["elite", "execute", "breach_depth"]),

        Entry(
            id: "polarity",
            title: "Polarity",
            kind: GlossaryKind.Mechanic,
            meta: "BATTLE STATE • SOLAR / UMBRAL ATTUNEMENT",
            accent: AstralPalette.EclipseViolet,
            pattern: @"Polarit(?:y|ies)",
            body: "Alternating battle alignment between Solar and Umbral. Shifting Polarity builds Conduit and reshapes Eclipse abilities and triggers.",
            relatedIds: ["solar", "umbral", "conduit", "shift", "trait_eclipse"]),

        Entry(
            id: "solar",
            title: "Solar",
            kind: GlossaryKind.Mechanic,
            meta: "POLARITY STATE • RADIANT OFFENSE",
            accent: AstralPalette.SolarAmber,
            pattern: @"Solar",
            body: "Offensive Polarity alignment empowering Plasma Burn, Flux strikes, and Conduit-scaled damage. Shift Polarity to cycle into Umbral.",
            relatedIds: ["polarity", "umbral", "conduit", "plasma_burn", "trait_eclipse"]),

        Entry(
            id: "umbral",
            title: "Umbral",
            kind: GlossaryKind.Mechanic,
            meta: "POLARITY STATE • TWILIGHT WARD",
            accent: AstralPalette.UmbralViolet,
            pattern: @"Umbral",
            body: "Defensive and disruptive Polarity alignment empowering Shields, sustain, and twilight Conduit effects. Shift Polarity to cycle into Solar.",
            relatedIds: ["polarity", "solar", "conduit", "shield", "trait_eclipse"]),

        Entry(
            id: "shift",
            title: "Shift",
            kind: GlossaryKind.Mechanic,
            meta: "REPOSITION & POLARITY TRIGGER",
            accent: AstralPalette.KineticCrimson,
            pattern: @"Shift(?:s|ed|ing)?",
            body: "Forces a unit to dash, swap, or reposition across hexes—or flips battle Polarity between Solar and Umbral—triggering Kinetic and Eclipse synergies.",
            relatedIds: ["knockback", "polarity", "trait_kinetic", "trait_eclipse"]),

        Entry(
            id: "knockback",
            title: "Knockback",
            kind: GlossaryKind.Mechanic,
            meta: "FORCED DISPLACEMENT • COLLISION DAMAGE",
            accent: AstralPalette.KineticCrimson,
            pattern: @"Knock(?:back|ed\s+back|s\s+back)",
            body: "Pushes a target away along the hex line. Slamming a displaced enemy into a wall or another unit deals bonus collision damage (amplified by Kinetic Trait).",
            relatedIds: ["shift", "trait_kinetic", "kinetic"]),

        Entry(
            id: "armament",
            title: "Armament",
            kind: GlossaryKind.Mechanic,
            meta: "EQUIPMENT AUGMENT • WEAPON / ARMOR / AURA",
            accent: AstralPalette.ForgeMoltenGold,
            pattern: @"Armament(?:s)?",
            body: "Specialized Equipment Augment (Weapon, Armor, or Aura) attached to an allied unit, granting persistent stats, triggers, and Forge Shield synergy.",
            relatedIds: ["weapon", "armor", "aura", "augment", "trait_forge"]),

        Entry(
            id: "weapon",
            title: "Weapon",
            kind: GlossaryKind.Mechanic,
            meta: "ARMAMENT SLOT • OFFENSIVE EQUIPMENT",
            accent: AstralPalette.ArmamentWeapon,
            pattern: @"Weapon(?:s)?",
            body: "Offensive Armament attached to an ally to boost ATK, Flux, Haste, Range, or on-attack strike triggers for the duration of battle.",
            relatedIds: ["armament", "armor", "aura", "trait_forge"]),

        Entry(
            id: "aura",
            title: "Aura",
            kind: GlossaryKind.Mechanic,
            meta: "ARMAMENT SLOT • FIELD & SYNERGY MATRIX",
            accent: AstralPalette.ArmamentAura,
            pattern: @"Aura(?:s)?",
            body: "Support Armament attached to an ally that radiates team-wide pulses, Star or Conduit generation, or tactical triggers during Clash Pulses.",
            relatedIds: ["armament", "weapon", "armor", "clash_pulse", "trait_forge"]),

        Entry(
            id: "ascension",
            title: "Ascension",
            kind: GlossaryKind.Mechanic,
            meta: "UNIT EVOLUTION • TIER 2 & TIER 3",
            accent: AstralPalette.TierApexGold,
            pattern: @"Ascen(?:sion|d|ded|ding)",
            body: "Promoting a unit to Tier 2 (★★ Veteran) or Tier 3 (★★★ Apex) unlocks signature passive triggers, amplified stats, and radiant Apex scaling.",
            relatedIds: ["promote", "stars", "trait_forge"]),

        // ── Stats & Damage Types (8) ────────────────────────────────────────────
        Entry(
            id: "flux",
            title: "Flux",
            kind: GlossaryKind.Stat,
            meta: "STAT & DAMAGE TYPE • ARMOR-PIERCING",
            accent: AstralPalette.FluxViolet,
            pattern: @"Flux",
            body: "Arcane power stat and energy damage type. Flux damage bypasses Kinetic Armor completely and scales abilities as well as Overload detonations.",
            relatedIds: ["armor", "overload", "kinetic", "trait_flux"]),

        Entry(
            id: "kinetic",
            title: "Kinetic",
            kind: GlossaryKind.Stat,
            meta: "DAMAGE TYPE • PHYSICAL STRIKES",
            accent: AstralPalette.TextPrimary,
            pattern: @"Kinetic",
            body: "Physical damage type used by most basic attacks. Mitigated flatly by the target's Armor (minimum 1 damage).",
            relatedIds: ["armor", "flux", "true_damage"]),

        Entry(
            id: "true_damage",
            title: "True Damage",
            kind: GlossaryKind.Stat,
            meta: "DAMAGE TYPE • UNMITIGATED",
            accent: AstralPalette.Gold,
            pattern: @"True[\s\-]+Damage",
            body: "Pure damage that ignores Armor and non-true damage modifiers, though it is still absorbed by active Shield first.",
            relatedIds: ["armor", "shield", "rift_bleed", "execute"]),

        Entry(
            id: "armor",
            title: "Armor",
            kind: GlossaryKind.Stat,
            meta: "DEFENSIVE STAT & ARMAMENT SLOT",
            accent: AstralPalette.ArmamentArmor,
            pattern: @"Armor(?:ed)?",
            body: "Flatly reduces incoming Kinetic damage by the Armor value (minimum 1); does not mitigate Flux or True Damage. Also denotes defensive Armor Armaments granting HP, Armor, Shield, or Thorns.",
            relatedIds: ["kinetic", "flux", "true_damage", "bulwark", "armament"]),

        Entry(
            id: "haste",
            title: "Haste",
            kind: GlossaryKind.Stat,
            meta: "OFFENSIVE STAT • ATTACK CADENCE",
            accent: AstralPalette.PlayerAccent,
            pattern: @"Haste",
            body: "Controls basic attack rate (attacks per second). Amplified by Chrono synergies and reduced by Stasis stacks.",
            relatedIds: ["stasis", "freeze", "mana", "trait_chrono"]),

        Entry(
            id: "leech",
            title: "Leech",
            kind: GlossaryKind.Stat,
            meta: "SUSTAIN STAT • LIFESTEAL",
            accent: AstralPalette.HpGreen,
            pattern: @"Leech",
            body: "Heals the attacker for a percentage of final damage dealt by attacks and abilities. Healing from Leech is reduced by Blight.",
            relatedIds: ["blight", "crit", "enchantment"]),

        Entry(
            id: "mana",
            title: "Mana",
            kind: GlossaryKind.Stat,
            meta: "ABILITY RESOURCE • ACTIVE CAST",
            accent: AstralPalette.ManaBlue,
            pattern: @"Mana",
            body: "Generated over time and on basic attacks (benefiting from faster Haste). At full Mana, the unit casts its active ability. Slowed by Stasis.",
            relatedIds: ["haste", "stasis", "clash_pulse", "trait_flux"]),

        Entry(
            id: "crit",
            title: "Crit",
            kind: GlossaryKind.Stat,
            meta: "OFFENSIVE STAT • CRITICAL MULTIPLIER",
            accent: AstralPalette.EnemyAccent,
            pattern: @"Crit(?:ical|s|ical\s+Strike)?",
            body: "Chance for basic attacks and crit-enabled hits to deal multiplied damage. Further empowered by Reaper trait thresholds.",
            relatedIds: ["trait_reaper", "execute", "kinetic"]),

        // ── Resources (2) ───────────────────────────────────────────────────────
        Entry(
            id: "energy",
            title: "Energy",
            kind: GlossaryKind.Resource,
            meta: "BATTLE RESOURCE • COMMAND PHASE",
            accent: AstralPalette.PlayerAccent,
            pattern: @"Energy",
            body: "Command Phase resource spent to play cards—including variable X-Cost cards—before starting a Clash Pulse. Surplus can grow via Banked Energy.",
            relatedIds: ["banked_energy", "x_cost", "clash_pulse"]),

        Entry(
            id: "salvage",
            title: "Salvage",
            kind: GlossaryKind.Resource,
            meta: "RUN CURRENCY • MARKET & FORGE",
            accent: AstralPalette.Gold,
            pattern: @"Salvage",
            body: "Currency looted from victories and anomalies, spent at Void Markets and Forge Camps to purchase gear, cards, and permanent upgrades.",
            relatedIds: ["enchantment", "augment"]),

        Entry(
            id: "stars",
            title: "Stars",
            kind: GlossaryKind.Resource,
            meta: "BATTLE RESOURCE • PERSISTENT CHARGE",
            accent: AstralPalette.ForgeMoltenGold,
            pattern: @"Stars?(?!-)",
            body: "Persistent celestial resource that carries across Clash Pulses without decaying. Generated by Forge synergies and cards to pay Star costs and power Ascensions.",
            relatedIds: ["trait_forge", "ascension", "armament", "energy"]),

        Entry(
            id: "conduit",
            title: "Conduit",
            kind: GlossaryKind.Resource,
            meta: "BATTLE RESOURCE • ECLIPSE AMPLIFIER",
            accent: AstralPalette.EclipseViolet,
            pattern: @"Conduit",
            body: "Accumulated astral resonance built by Polarity Shifts and Eclipse effects. Amplifies Solar and Umbral abilities for the rest of the battle.",
            relatedIds: ["polarity", "solar", "umbral", "shift", "trait_eclipse"]),

        // ── Archetypes (5) ──────────────────────────────────────────────────────
        Entry(
            id: "phase_stalker",
            title: "Phase Stalker",
            kind: GlossaryKind.Archetype,
            meta: "ARCHETYPE • BACKLINE TELEPORTER",
            accent: AstralPalette.FluxViolet,
            pattern: @"Phase[\s\-]+Stalker",
            body: "Teleports to an open hex behind the furthest enemy backliner at the start of its first active Clash Pulse.",
            relatedIds: ["clash_pulse", "skirmisher", "trait_reaper"]),

        Entry(
            id: "skirmisher",
            title: "Skirmisher",
            kind: GlossaryKind.Archetype,
            meta: "ARCHETYPE • KITING RANGER",
            accent: AstralPalette.PlayerAccent,
            pattern: @"Skirmisher",
            body: "Fights at range and dashes 1 hex away when threatened in melee while dash is off cooldown.",
            relatedIds: ["phase_stalker", "vanguard", "haste"]),

        Entry(
            id: "bulwark",
            title: "Bulwark",
            kind: GlossaryKind.Archetype,
            meta: "ARCHETYPE • FRONTLINE TANK",
            accent: AstralPalette.Gold,
            pattern: @"Bulwark",
            body: "Armored frontline defender with high Armor that projects Taunt on enemies within 2 hexes to target it first.",
            relatedIds: ["taunt", "armor", "shield", "trait_aegis"]),

        Entry(
            id: "vanguard",
            title: "Vanguard",
            kind: GlossaryKind.Archetype,
            meta: "ARCHETYPE • LINEBREAKER",
            accent: AstralPalette.HpGreen,
            pattern: @"Vanguard",
            body: "Steadfast melee brawler archetype that advances directly toward the nearest hostile unit to anchor the front line.",
            relatedIds: ["bulwark", "skirmisher", "deploy"]),

        Entry(
            id: "anchor",
            title: "Anchor",
            kind: GlossaryKind.Archetype,
            meta: "ARCHETYPE • IMMOBILE STRUCTURE",
            accent: AstralPalette.ForCardType(CardType.Banner),
            pattern: @"Anchor",
            body: "Stationary Banner or construct archetype that holds its deployed hex permanently, radiating persistent team auras or pressure.",
            relatedIds: ["deploy", "fracture", "taunt"]),

        // ── Traits (6) ──────────────────────────────────────────────────────────
        Entry(
            id: "trait_aegis",
            title: "Aegis Trait",
            kind: GlossaryKind.Trait,
            meta: "TRAIT SYNERGY • (2 / 4 UNIQUE ALLIES)",
            accent: AstralPalette.ShieldCyan,
            pattern: @"Aegis(?:\s+Trait)?",
            body: "(2) +25% Shielding, (4) +60% Shielding & +12 Team Shield at the start of every Clash Pulse.",
            relatedIds: ["shield", "clash_pulse", "bulwark"]),

        Entry(
            id: "trait_flux",
            title: "Flux Trait",
            kind: GlossaryKind.Trait,
            meta: "TRAIT SYNERGY • (2 / 4 UNIQUE ALLIES)",
            accent: AstralPalette.FluxViolet,
            pattern: @"Flux\s+Trait",
            body: "(2) +30% Mana Regen & +15% Flux Power, (4) +65% Mana Regen & +35% Flux damage across your squad.",
            relatedIds: ["mana", "flux", "overload"]),

        Entry(
            id: "trait_swarm",
            title: "Swarm Trait",
            kind: GlossaryKind.Trait,
            meta: "TRAIT SYNERGY • (2 / 4 UNIQUE ALLIES)",
            accent: AstralPalette.HpGreen,
            pattern: @"Swarm(?:\s+Trait)?",
            body: "(2) +4 Swarm ATK & 2 Spore Skitterer spawns/pulse, (4) +10 Swarm ATK & 4 Spore Skitterer spawns/pulse with Reforming reef hive pressure.",
            relatedIds: ["reforming", "deploy", "fracture"]),

        Entry(
            id: "trait_blight",
            title: "Blight Trait",
            kind: GlossaryKind.Trait,
            meta: "TRAIT SYNERGY • (2 / 4 UNIQUE ALLIES)",
            accent: AstralPalette.ForStatus(StatusType.Blight),
            pattern: @"Blight\s+Trait",
            body: "(2) Enemy Blight bio-spores burn for 3 Flux/stack every 1.0s, (4) Burns for 7 Flux/stack every 1.0s.",
            relatedIds: ["blight", "flux", "plasma_burn"]),

        Entry(
            id: "trait_chrono",
            title: "Chrono Trait",
            kind: GlossaryKind.Trait,
            meta: "TRAIT SYNERGY • (2 / 4 UNIQUE ALLIES)",
            accent: AstralPalette.Gold,
            pattern: @"Chrono(?:\s+Trait)?",
            body: "(2) +15% Team Haste, (4) +30% Team Haste & inflicts 2 Stasis on all enemies at the start of each Clash Pulse.",
            relatedIds: ["haste", "stasis", "clash_pulse", "freeze"]),

        Entry(
            id: "trait_reaper",
            title: "Reaper Trait",
            kind: GlossaryKind.Trait,
            meta: "TRAIT SYNERGY • (2 / 4 UNIQUE ALLIES)",
            accent: AstralPalette.EnemyAccent,
            pattern: @"Reaper(?:\s+Trait)?",
            body: "(2) +20% Crit Chance & +25% Crit Damage, (4) +40% Crit Chance & +50% Crit Damage to pair lethally with Execute.",
            relatedIds: ["crit", "execute", "rift_bleed"]),

        Entry(
            id: "trait_forge",
            title: "Forge",
            kind: GlossaryKind.Trait,
            meta: "TRAIT SYNERGY • (2 / 4 UNIQUE ALLIES)",
            accent: AstralPalette.ForgeMoltenGold,
            pattern: @"Forge(?:\s+Trait)?(?!\s+Camp)",
            body: "(2) +8 Shield on attaching an Armament & +1 Star per Clash Pulse, (4) +2 Stars per Pulse & +15% ATK/Flux for Tier 2+ ascended allies.",
            relatedIds: ["stars", "armament", "ascension", "shield"]),

        Entry(
            id: "trait_eclipse",
            title: "Eclipse",
            kind: GlossaryKind.Trait,
            meta: "TRAIT SYNERGY • (2 / 4 UNIQUE ALLIES)",
            accent: AstralPalette.EclipseViolet,
            pattern: @"Eclipse(?:\s+Trait)?",
            body: "(2) Gain +4 Conduit on Polarity Shift, (4) Gain +8 Conduit on Shift plus +2 Solar Plasma Burn or +12 Umbral Shield.",
            relatedIds: ["polarity", "solar", "umbral", "conduit", "shift"]),

        Entry(
            id: "trait_kinetic",
            title: "Kinetic Trait",
            kind: GlossaryKind.Trait,
            meta: "TRAIT SYNERGY • (2 / 4 UNIQUE ALLIES)",
            accent: AstralPalette.KineticCrimson,
            pattern: @"Kinetic\s+Trait",
            body: "(2) +6 Shield & +1 ATK whenever an ally Shifts, (4) +12 Shield & +2 ATK on Shift plus +50% Knockback collision damage.",
            relatedIds: ["shift", "knockback", "kinetic", "shield"])
    ];

    private static readonly IReadOnlyList<GlossaryEntry> EntriesList =
        Array.ConvertAll(CompiledEntries, static c => c.Entry);

    private static readonly Dictionary<string, GlossaryEntry> ByIdOrTitle = BuildLookup();

    /// <summary>
    /// All registered glossary entries in canonical order.
    /// </summary>
    public static IReadOnlyList<GlossaryEntry> AllEntries => EntriesList;

    /// <summary>
    /// Backward-compatible keyword title -> explanation dictionary.
    /// </summary>
    public static IReadOnlyDictionary<string, string> Definitions { get; } =
        EntriesList.ToDictionary(
            static e => e.Title,
            static e => e.Body,
            StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Finds a glossary entry by its canonical ID, title, or common alias (case-insensitive).
    /// </summary>
    public static GlossaryEntry? FindById(string? id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return null;
        }

        string key = id.Trim();
        return ByIdOrTitle.TryGetValue(key, out GlossaryEntry? entry) ? entry : null;
    }

    /// <summary>
    /// Extracts matching glossary keywords from the given text in order of first appearance.
    /// Backward-compatible with existing inspector callers.
    /// </summary>
    public static IReadOnlyList<(string Keyword, string Explanation)> ExtractKeywords(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return [];
        }

        List<(int Start, int Length, GlossaryEntry Entry)> spans = CollectNonOverlappingSpans(text, excludeId: null);
        if (spans.Count == 0)
        {
            return [];
        }

        var seenIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var results = new List<(string Keyword, string Explanation)>(spans.Count);
        for (int i = 0; i < spans.Count; i++)
        {
            GlossaryEntry entry = spans[i].Entry;
            if (seenIds.Add(entry.Id))
            {
                results.Add((entry.Title, entry.Body));
            }
        }

        return results;
    }

    /// <summary>
    /// Converts plain text into Godot RichTextLabel BBCode with clickable color-coded keyword links.
    /// Safely escapes plain-text '[' as '[lb]' and resolves overlapping tokens by earliest start, then longest match.
    /// </summary>
    public static string ToClickableBbCode(string text, string? excludeId = null)
    {
        if (string.IsNullOrEmpty(text))
        {
            return string.Empty;
        }

        List<(int Start, int Length, GlossaryEntry Entry)> spans = CollectNonOverlappingSpans(text, excludeId);
        if (spans.Count == 0)
        {
            return EscapeBbCode(text);
        }

        var sb = new StringBuilder(text.Length + (spans.Count * 48));
        int cursor = 0;

        for (int i = 0; i < spans.Count; i++)
        {
            (int start, int length, GlossaryEntry entry) = spans[i];
            if (start > cursor)
            {
                AppendEscaped(sb, text.AsSpan(cursor, start - cursor));
            }

            string matchedText = text.Substring(start, length);
            string hex = AstralPalette.GlossaryLink.ToHtml(false);

            sb.Append("[url=");
            sb.Append(entry.Id);
            sb.Append("][u][color=#");
            sb.Append(hex);
            sb.Append(']');
            AppendEscaped(sb, matchedText.AsSpan());
            sb.Append("[/color][/u][/url]");

            cursor = start + length;
        }

        if (cursor < text.Length)
        {
            AppendEscaped(sb, text.AsSpan(cursor));
        }

        return sb.ToString();
    }

    private static List<(int Start, int Length, GlossaryEntry Entry)> CollectNonOverlappingSpans(
        string text,
        string? excludeId)
    {
        var candidates = new List<(int Start, int Length, GlossaryEntry Entry)>();

        for (int i = 0; i < CompiledEntries.Length; i++)
        {
            CompiledEntry compiled = CompiledEntries[i];
            if (!string.IsNullOrWhiteSpace(excludeId) &&
                string.Equals(compiled.Entry.Id, excludeId, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            MatchCollection matches = compiled.Pattern.Matches(text);
            for (int m = 0; m < matches.Count; m++)
            {
                Match match = matches[m];
                if (match.Success && match.Length > 0)
                {
                    candidates.Add((match.Index, match.Length, compiled.Entry));
                }
            }
        }

        if (candidates.Count == 0)
        {
            return candidates;
        }

        candidates.Sort(static (a, b) =>
        {
            int startCmp = a.Start.CompareTo(b.Start);
            return startCmp != 0 ? startCmp : b.Length.CompareTo(a.Length);
        });

        var accepted = new List<(int Start, int Length, GlossaryEntry Entry)>(candidates.Count);
        int cursor = 0;

        for (int i = 0; i < candidates.Count; i++)
        {
            (int start, int length, GlossaryEntry entry) = candidates[i];
            if (start < cursor)
            {
                continue;
            }

            accepted.Add((start, length, entry));
            cursor = start + length;
        }

        return accepted;
    }

    private static string EscapeBbCode(string value)
    {
        if (!value.Contains('['))
        {
            return value;
        }

        return value.Replace("[", "[lb]", StringComparison.Ordinal);
    }

    private static void AppendEscaped(StringBuilder sb, ReadOnlySpan<char> span)
    {
        for (int i = 0; i < span.Length; i++)
        {
            char c = span[i];
            if (c == '[')
            {
                sb.Append("[lb]");
            }
            else
            {
                sb.Append(c);
            }
        }
    }

    private static Dictionary<string, GlossaryEntry> BuildLookup()
    {
        var map = new Dictionary<string, GlossaryEntry>(StringComparer.OrdinalIgnoreCase);

        for (int i = 0; i < EntriesList.Count; i++)
        {
            GlossaryEntry e = EntriesList[i];
            map[e.Id] = e;
            map[e.Title] = e;
        }

        // Common aliases for direct lookup convenience
        TryAlias(map, "Freeze", "freeze");
        TryAlias(map, "Frozen", "freeze");
        TryAlias(map, "Fractured", "fracture");
        TryAlias(map, "True", "true_damage");
        TryAlias(map, "BankedEnergy", "banked_energy");
        TryAlias(map, "X Cost", "x_cost");
        TryAlias(map, "XCost", "x_cost");
        TryAlias(map, "Aegis", "trait_aegis");
        TryAlias(map, "Swarm", "trait_swarm");
        TryAlias(map, "Chrono", "trait_chrono");
        TryAlias(map, "Reaper", "trait_reaper");
        TryAlias(map, "Critical", "crit");
        TryAlias(map, "Crit Chance", "crit");
        TryAlias(map, "Crit Damage", "crit");
        TryAlias(map, "BreachDepth", "breach_depth");
        TryAlias(map, "VoidMarket", "void_market");
        TryAlias(map, "Void Markets", "void_market");
        TryAlias(map, "Elites", "elite");
        TryAlias(map, "Bosses", "boss");
        TryAlias(map, "Star", "stars");
        TryAlias(map, "Forge Trait", "trait_forge");
        TryAlias(map, "Eclipse Trait", "trait_eclipse");
        TryAlias(map, "Armaments", "armament");
        TryAlias(map, "Weapons", "weapon");
        TryAlias(map, "Auras", "aura");
        TryAlias(map, "Ascend", "ascension");
        TryAlias(map, "PlasmaBurn", "plasma_burn");

        return map;
    }

    private static void TryAlias(Dictionary<string, GlossaryEntry> map, string alias, string targetId)
    {
        if (map.TryGetValue(targetId, out GlossaryEntry? target) && !map.ContainsKey(alias))
        {
            map[alias] = target;
        }
    }

    private static CompiledEntry Entry(
        string id,
        string title,
        GlossaryKind kind,
        string meta,
        Color accent,
        string pattern,
        string body,
        IReadOnlyList<string> relatedIds) =>
        new(
            new GlossaryEntry(id, title, kind, meta, accent, body, relatedIds),
            CreatePattern(pattern));

    private static Regex CreatePattern(string body) =>
        new($@"\b(?:{body})\b", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);
}
