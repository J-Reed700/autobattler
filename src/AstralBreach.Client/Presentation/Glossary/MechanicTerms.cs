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
            body: "When a Champion or Banner dies, its card is removed for this battle unless it has Reforming.",
            relatedIds: ["reforming", "exhaust", "deploy", "legendary_hero"]),

        GlossaryTerm.Of(
            id: "reforming",
            title: "Reforming",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge("CARD LIFECYCLE • DISCARD RECYCLE", AstralPalette.HpGreen),
            pattern: @"Reforming",
            body: "When this unit dies, its card returns to your discard pile instead of Fracturing.",
            relatedIds: ["fracture", "trait_swarm", "deploy"]),

        GlossaryTerm.Of(
            id: "exhaust",
            title: "Exhaust",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge("CARD LIFECYCLE • ONCE PER BATTLE", AstralPalette.EnemyAccent),
            pattern: @"Exhaust(?:ed|s|ing)?",
            body: "Removed for the rest of this battle after play. Returns to your deck next battle.",
            relatedIds: ["fracture", "reforming", "deploy", "command_phase"]),

        GlossaryTerm.Of(
            id: "promote",
            title: "Promote",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge("IN-BATTLE UPGRADE • TIER MERGE", AstralPalette.Gold),
            pattern: @"Promote(?:d|s|ing)?",
            body: $"Play a matching Unit card onto an ally—or trigger Promote/Temper—to gain +1 Tier (+{PercentOver(Promotion.MaxHpMultiplier)}% Max HP, +{PercentOver(Promotion.OffenseMultiplier)}% ATK & Flux, +{Amount(Promotion.Armor)} Armor, +{PercentOver(Promotion.HasteMultiplier)}% Haste) and Exhaust the card. Unlocks {VeteranStars} Veteran and {ApexStars} Apex passives. Duplicate plays transfer upgrades, Enchantment, and gear, and promoted copies combine tiers up to {ApexStars} Apex.",
            relatedIds: ["ascension", "temper", "deploy", "legendary_hero", "enchantment", "armor", "haste"]),

        GlossaryTerm.Of(
            id: "temper",
            title: "Temper",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge("CONSTRUCT ENGINE • SUMMON & UPGRADE", AstralPalette.ForgeMoltenGold),
            pattern: @"Temper(?:ed|s|ing)?",
            body: $"Summons your Sovereign Colossus beside your Commander if absent; otherwise grants it ATK, Max HP, Shield, and +1 Temper. Promotes every {Amount(Rules.Combat.TempersPerPromotion)} Tempers.",
            relatedIds: ["promote", "ember", "trait_forge", "shield"]),

        GlossaryTerm.Of(
            id: "taunt",
            title: "Taunt",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge($"TARGETING CONTROL • {Amount(Rules.Combat.TauntRadius)}-HEX AURA", AstralPalette.Gold),
            pattern: @"Taunt(?:ed|s|ing)?",
            body: $"Forces enemies within {Amount(Rules.Combat.TauntRadius)} hexes to attack this unit first.",
            relatedIds: ["guard", "bulwark", "threat", "armor", "shield"]),

        GlossaryTerm.Of(
            id: "guard",
            title: "Guard",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge($"FRONTLINE PROTECTION • {Amount(Rules.Combat.Threat.GuardRadius)}-HEX INTERCEPT", AstralPalette.Gold),
            pattern: @"Guard(?:ed|s|ing)?",
            body: $"Bulwarks intercept attacks aimed at allies within {Amount(Rules.Combat.Threat.GuardRadius)} {(Rules.Combat.Threat.GuardRadius == 1 ? "hex" : "hexes")}.",
            relatedIds: ["bulwark", "taunt", "threat", "armor"]),

        GlossaryTerm.Of(
            id: "threat",
            title: "Combat Threat",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge("AGGRO • TARGET SWITCHING", AstralPalette.Gold),
            pattern: @"Aggro|Combat\s+Threat",
            body: $"Damage, nearby heals/shields, and statuses draw enemy aggro (Bulwarks build {Figure(Rules.Combat.Threat.BulwarkThreatMultiplier)}×). Allies ignore passive aggro and follow their role or Taunt, fighting targets in reach first (except Commander Hunters). Pulling a locked enemy takes +{PercentOver(Rules.Combat.Threat.MeleePullMultiplier)}% threat in melee or +{PercentOver(Rules.Combat.Threat.RangedPullMultiplier)}% at range.",
            relatedIds: ["taunt", "guard", "bulwark"]),

        GlossaryTerm.Of(
            id: "shield",
            title: "Shield",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge("DEFENSE LAYER • ABSORPTION BARRIER", AstralPalette.ShieldCyan),
            pattern: @"Shield(?:s|ed|ing)?",
            body: $"Absorbs all damage—including True Damage—before HP. Reduced by {PercentUnder(Rules.Statuses.Blight.HealingMultiplier)}% while afflicted with Blight.",
            relatedIds: ["blight", "true_damage", "trait_aegis"]),

        GlossaryTerm.Of(
            id: "thorns",
            title: "Thorns",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge("RETALIATION • ON-HIT REFLECT", AstralPalette.FluxViolet),
            pattern: @"Thorns",
            body: "Deals flat Flux damage back to basic attackers.",
            relatedIds: ["flux", "armor", "bulwark"]),

        GlossaryTerm.Of(
            id: "execute",
            title: "Execute",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge("FINISHER • LOW-HP LETHAL THRESHOLD", AstralPalette.EnemyAccent),
            pattern: @"Execute(?:d|s)?(?!\s+(?:an?|the)\s)",
            body: $"Instantly kills foes below the HP threshold on hit ({Halved(Rules.Combat.ExecuteBossThresholdShare)} vs Bosses).",
            relatedIds: ["true_damage", "crit", "trait_reaper"]),

        GlossaryTerm.Of(
            id: "command_phase",
            title: "Command Phase",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge("BATTLE PHASE • PAUSED PLANNING", AstralPalette.PlayerAccent),
            pattern: @"Command[\s\-]+Phase(?:s)?",
            body: "Paused planning before each Clash Pulse. Spend Energy to play cards, reposition new units, and step your Commander.",
            relatedIds: ["energy", "banked_energy", "clash_pulse", "deploy"]),

        GlossaryTerm.Of(
            id: "banked_energy",
            title: "Banked Energy",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge("ECONOMY CARRYOVER • NEXT COMMAND PHASE", AstralPalette.Gold),
            pattern: @"Banked[\s\-]+Energy",
            body: "Bonus Energy stored during a Clash Pulse and added to your next Command Phase.",
            relatedIds: ["energy", "command_phase", "clash_pulse", "x_cost"]),

        GlossaryTerm.Of(
            id: "x_cost",
            title: "X-Cost",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge("VARIABLE CARD COST • SPEND ALL", AstralPalette.Gold),
            pattern: @"X[\-\s]+Cost",
            body: "Spends all remaining Energy and scales the card's effect with the Energy spent.",
            relatedIds: ["energy", "banked_energy"]),

        GlossaryTerm.Of(
            id: "legendary_hero",
            title: "Legendary Hero",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge("UNIQUE CHAMPION • ONCE PER BATTLE", AstralPalette.Gold),
            pattern: @"Legendary[\s\-]+Hero(?:es)?",
            body: "Unique Champion card—only one can be fielded per battle and cannot stack via Promote before Fracturing.",
            relatedIds: ["fracture", "promote", "deploy"]),

        GlossaryTerm.Of(
            id: "augment",
            title: "Augment",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge("CARD TYPE • TACTICAL ATTACHMENT", AstralPalette.ForCardType(CardType.Augment)),
            pattern: @"Augment(?:s|ed)?",
            body: "Attaches to an allied unit for the battle, granting stats or combat triggers.",
            relatedIds: ["armament", "enchantment", "deploy", "energy"]),

        GlossaryTerm.Of(
            id: "enchantment",
            title: "Enchantment",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge("PERMANENT UPGRADE • ASTRAL FOUNDRY", AstralPalette.FluxViolet),
            pattern: @"Enchantment(?:s|ed)?",
            body: "Permanent Foundry upgrade on a card, granting stats, Leech, or triggers for the rest of the run.",
            relatedIds: ["augment", "salvage", "leech"]),

        GlossaryTerm.Of(
            id: "clash_pulse",
            title: "Clash Pulse",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge("BATTLE PHASE • REAL-TIME RESOLUTION", AstralPalette.PlayerAccent),
            pattern: @"Clash[\s\-]+Pulse(?:s)?",
            body: "Real-time combat after Command Phase. Units fight, build Mana, and cast until the timer ends or one side falls.",
            relatedIds: ["command_phase", "energy", "banked_energy", "mana", "phase_stalker"]),

        GlossaryTerm.Of(
            id: "deploy",
            title: "Deploy",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge("COMMAND ACTION • BOARD SUMMON", AstralPalette.ForCardType(CardType.Unit)),
            pattern: @"Deploy(?:ed|s|ing)?",
            body: "Places a Unit or Banner on an open hex in your deploy zone.",
            relatedIds: ["promote", "fracture", "reforming", "anchor"]),

        GlossaryTerm.Of(
            id: "doctrine",
            title: "Doctrine",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge("ENEMY MODIFIER • SQUAD PASSIVE", AstralPalette.BossAccent),
            pattern: @"Doctrine(?:s)?",
            body: "Squad passive carried by an Elite or Boss enemy. Active while its bearer lives.",
            relatedIds: ["elite", "boss", "clash_pulse"]),

        GlossaryTerm.Of(
            id: "breach_depth",
            title: "Breach Depth",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge($"DIFFICULTY SCALING • DEPTH {Depths}", new Color(1.00f, 0.56f, 0.22f, 1.0f)),
            pattern: @"Breach[\s\-]+Depth",
            body: $"Difficulty tiers ({Depths}) across {Acts}. Higher Depths boost enemy HP & ATK, raise Void Market prices, cut starting Salvage, send waves {Amount(Breach.WavePulseReduction)} Pulse sooner, and buff Elites & Bosses.",
            relatedIds: ["salvage", "void_market", "elite", "boss", "clash_pulse"]),

        GlossaryTerm.Of(
            id: "void_market",
            title: "Void Market",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge("STAR-CHART NODE • MERCHANT", AstralPalette.Gold),
            pattern: @"Void[\s\-]+Market(?:s)?",
            body: $"Shop node to spend Salvage on cards, gear, relics, and card removal. Higher Breach Depth raises prices by {PercentOver(Breach.MarketPriceMultiplier)}%.",
            relatedIds: ["salvage", "breach_depth", "enchantment"]),

        GlossaryTerm.Of(
            id: "elite",
            title: "Elite",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge("ENCOUNTER TIER • HIGH RISK", AstralPalette.EnemyAccent),
            pattern: @"Elite(?:s)?",
            body: $"Tougher battle with better loot. At Breach Depth {Amount(Breach.EliteBossDepth)}+, Elites gain {EliteBossBoost}.",
            relatedIds: ["boss", "doctrine", "breach_depth", "salvage"]),

        GlossaryTerm.Of(
            id: "boss",
            title: "Boss",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge("ACT FINALE • BOSS ENCOUNTER", AstralPalette.BossAccent),
            pattern: @"Boss(?:es)?",
            body: $"Act finale ({Acts}). Shifts phases at HP notches—changing stance, surging waves, and calling focus targets. Execute is {Halved(Rules.Combat.ExecuteBossThresholdShare)} vs Bosses; Breach Depth {Amount(Breach.EliteBossDepth)}+ grants {EliteBossBoost}.",
            relatedIds: ["elite", "doctrine", "execute", "threat", "breach_depth"]),

        GlossaryTerm.Of(
            id: "polarity",
            title: "Polarity",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge("BATTLE STATE • SOLAR / UMBRAL ATTUNEMENT", AstralPalette.EclipseViolet),
            pattern: @"Polarit(?:y|ies)",
            body: "Alternates between Solar and Umbral (battles start in Solar). Polarity Shifts flip alignment, build Conduit, and change Eclipse effects.",
            relatedIds: ["solar", "umbral", "conduit", "polarity_shift", "trait_eclipse"]),

        GlossaryTerm.Of(
            id: "solar",
            title: "Solar",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge("POLARITY STATE • RADIANT OFFENSE", AstralPalette.SolarAmber),
            pattern: @"Solar",
            body: "Offensive Polarity boosting Plasma Burn, Flux damage, and Solar effects. Shift Polarity to switch to Umbral.",
            relatedIds: ["polarity", "umbral", "conduit", "plasma_burn", "trait_eclipse"]),

        GlossaryTerm.Of(
            id: "umbral",
            title: "Umbral",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge("POLARITY STATE • TWILIGHT WARD", AstralPalette.UmbralViolet),
            pattern: @"Umbral",
            body: "Defensive Polarity boosting Shields, sustain, and Umbral effects. Shift Polarity to switch to Solar.",
            relatedIds: ["polarity", "solar", "conduit", "shield", "trait_eclipse"]),

        GlossaryTerm.Of(
            id: "polarity_shift",
            title: "Polarity Shift",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge("ECLIPSE TRIGGER • SOLAR ↔ UMBRAL", AstralPalette.EclipseViolet),
            pattern: @"Polarity[\s\-]+Shift(?:s|ed|ing)?|Shift(?:s|ed|ing)?\s+Polarity",
            body: "Flips Polarity between Solar and Umbral, building Conduit and triggering Eclipse effects.",
            relatedIds: ["polarity", "solar", "umbral", "conduit", "trait_eclipse"]),

        GlossaryTerm.Of(
            id: "hex_shift",
            title: "Hex-Shift",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge("KINETIC TRIGGER • FORCED REPOSITION", AstralPalette.KineticCrimson),
            pattern: @"Hex[\s\-]+Shift(?:s|ed|ing)?",
            body: "Dashing, blinking, swapping, or displacing a unit in combat. Triggers Kinetic Trait bonuses.",
            relatedIds: ["knockback", "trait_kinetic", "kinetic", "shield"]),

        GlossaryTerm.Of(
            id: "knockback",
            title: "Knockback",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge("FORCED DISPLACEMENT • COLLISION DAMAGE", AstralPalette.KineticCrimson),
            pattern: @"Knock(?:back|ed\s+back|s\s+back)",
            body: "Pushes a target along the hex line. Hitting a wall or another unit deals bonus collision damage.",
            relatedIds: ["hex_shift", "trait_kinetic", "kinetic"]),

        GlossaryTerm.Of(
            id: "armament",
            title: "Armament",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge("EQUIPMENT AUGMENT • WEAPON / PLATING / MODULE", AstralPalette.ForgeMoltenGold),
            pattern: @"Armament(?:s)?",
            body: "Equipment Augment (Weapon, Plating, or Module) attached to an ally for stats, triggers, and Forge Shield synergy.",
            relatedIds: ["weapon", "plating", "module", "augment", "trait_forge"]),

        GlossaryTerm.Of(
            id: "weapon",
            title: "Weapon",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge("ARMAMENT SLOT • OFFENSIVE EQUIPMENT", AstralPalette.ArmamentWeapon),
            pattern: @"Weapon(?:s)?",
            body: "Offensive Armament granting ATK, Flux, Haste, Range, or on-attack triggers.",
            relatedIds: ["armament", "plating", "module", "trait_forge"]),

        GlossaryTerm.Of(
            id: "plating",
            title: "Plating",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge("ARMAMENT SLOT • DEFENSIVE PLATING", AstralPalette.ArmamentArmor),
            pattern: @"Plating",
            body: "Defensive Armament granting Max HP, Armor, Shield, Thorns, or defensive triggers.",
            relatedIds: ["armament", "weapon", "module", "armor", "trait_forge"]),

        GlossaryTerm.Of(
            id: "module",
            title: "Module",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge("ARMAMENT SLOT • FIELD & SYNERGY MODULE", AstralPalette.ArmamentAura),
            pattern: @"(?<!Gear\s)(?<!Item\s)Module(?:s)?",
            body: "Support Armament granting team auras, Ember/Conduit gain, or Clash Pulse triggers.",
            relatedIds: ["armament", "weapon", "plating", "clash_pulse", "trait_forge"]),

        GlossaryTerm.Of(
            id: "ascension",
            title: "Ascension",
            kind: GlossaryKind.Mechanic,
            badge: new GlossaryBadge($"PERMANENT TIER UPGRADE • ASTRAL FOUNDRY", AstralPalette.TierApexGold),
            pattern: @"Ascen(?:sion|d|ded|ding)",
            body: $"Foundry upgrade that raises a Unit card's starting tier to Tier {Amount(PromotionTiers.Veteran)} ({VeteranStars} Veteran) or Tier {Amount(PromotionTiers.Apex)} ({ApexStars} Apex), so it deploys Promoted every battle.",
            relatedIds: ["promote", "salvage", "enchantment"]),
    ];
}
