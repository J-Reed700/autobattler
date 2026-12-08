using System.Globalization;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Presentation;

/// <summary>
/// The unit inspector's words for a unit: its eyebrow and tags, its targeting and mana lines, its vitals and stat keys,
/// and the titles of the cards its kit and ascension show.
/// </summary>
public static class UnitDossierText
{
    /// <summary>The eyebrow's side for a boss, whichever side it fights on.</summary>
    public const string BossSide = "BOSS";

    /// <summary>The eyebrow's side for the player's unit.</summary>
    public const string AllySide = "ALLY";

    /// <summary>The eyebrow's side for an enemy that is not a boss.</summary>
    public const string HostileSide = "HOSTILE";

    /// <summary>The tag of a legendary hero.</summary>
    public const string Hero = "HERO";

    /// <summary>The tier badge of an Apex unit, at tier 3 or above.</summary>
    public static string ApexTier { get; } = PromotionStageText.Named(PromotionStage.Apex).ToUpperInvariant();

    /// <summary>The tier badge of a Veteran unit, at tier 2.</summary>
    public static string VeteranTier { get; } = PromotionStageText.Named(PromotionStage.Veteran).ToUpperInvariant();

    /// <summary>The tier badge of a unit below tier 2.</summary>
    public static string FirstTier { get; } = $"{PromotionStageText.Stars(PromotionStage.Base)} TIER {PromotionTiers.Base}";

    /// <summary>The tag of a frozen unit.</summary>
    public const string Frozen = "FROZEN";

    /// <summary>The line in place of the mana bar of a unit with no mana to fill.</summary>
    public const string PassiveMana = "MANA: PASSIVE";

    /// <summary>The key of the unit's HP, on its vital bar and in its stat grid.</summary>
    public const string Hp = "HP";

    /// <summary>The key of the unit's shield, on its vital bar and in its stat grid.</summary>
    public const string Shield = "SHD";

    /// <summary>The caption of the unit's mana bar.</summary>
    public const string Mana = "MANA";

    /// <summary>The stat grid's key for attack.</summary>
    public const string Attack = "ATK";

    /// <summary>The stat grid's key for flux.</summary>
    public const string Flux = "FLX";

    /// <summary>The stat grid's key for armor.</summary>
    public const string Armor = "ARM";

    /// <summary>The stat grid's key for range.</summary>
    public const string Range = "RNG";

    /// <summary>The stat grid's key for haste.</summary>
    public const string Haste = "HST";

    /// <summary>The heading over a unit's statuses.</summary>
    public const string StatusesHeader = "STATUSES";

    /// <summary>The heading over a unit's attached augments.</summary>
    public const string ArmamentsHeader = "ARMAMENTS & AUGMENTS";

    /// <summary>The title of an Apex unit's ascension card.</summary>
    public static string ApexAscension { get; } = $"{ApexTier} ASCENSION";

    /// <summary>The title of a Veteran unit's ascension card.</summary>
    public static string VeteranAscension { get; } = $"{VeteranTier} ASCENSION";

    /// <summary>The title of a Veteran unit's card naming what Apex adds, when nothing names what its own tier added.</summary>
    public static string NextAscension { get; } = $"NEXT ASCENSION · {ApexTier}";

    /// <summary>The title of the card previewing a tier-1 unit's tiers.</summary>
    public const string AscensionPreview = "ASCENSION PREVIEW";

    /// <summary>The eyebrow over a unit's name: its side, tier and movement archetype, e.g. "ALLY · T2 · SKIRMISHER".</summary>
    public static string Eyebrow(string side, int tier, MovementArchetype archetype) =>
        string.Create(CultureInfo.InvariantCulture, $"{side} · T{tier} · {ArchetypeTag(archetype)}");

    /// <summary>The tag of <paramref name="archetype"/>, e.g. "PHASE STALKER".</summary>
    public static string ArchetypeTag(MovementArchetype archetype) => ArchetypeName(archetype).ToUpperInvariant();

    /// <summary>The tag of a unit whose thorns deal <paramref name="damage"/>, e.g. "THORNS 6".</summary>
    public static string Thorns(int damage) => string.Create(CultureInfo.InvariantCulture, $"THORNS {damage}");

    /// <summary>The line naming whom a unit targeting by <paramref name="priority"/> attacks, e.g. "TARGET: LOWEST HP".</summary>
    public static string Targeting(TargetingPriority priority) => $"TARGET: {TargetingName(priority).ToUpperInvariant()}";

    /// <summary>A vital bar's readout of <paramref name="current"/> out of <paramref name="max"/>, e.g. "12 / 20".</summary>
    public static string Readout(int current, int max) => string.Create(CultureInfo.InvariantCulture, $"{current} / {max}");

    /// <summary>The mana bar's readout: the whole mana filled so far, out of <paramref name="max"/>.</summary>
    public static string ManaReadout(double mana, int max) => Readout((int)Math.Floor(mana), max);

    /// <summary>The badge of <paramref name="stacks"/> stacks of <paramref name="status"/>, e.g. "BRN 3".</summary>
    public static string Status(StatusType status, int stacks) =>
        string.Create(CultureInfo.InvariantCulture, $"{AstralPalette.ShortStatusLabel(status)} {stacks}");

    /// <summary>The title of the card showing the unit's active ability, <paramref name="name"/>.</summary>
    public static string Active(string name) => $"ACTIVE · {name}";

    /// <summary>The title of the card showing one of the unit's innate triggers, <paramref name="name"/>.</summary>
    public static string Innate(string name) => $"INNATE · {name}";

    /// <summary>A Veteran's ascension: what its tier <paramref name="unlocked"/>, and what <paramref name="apex"/> adds next.</summary>
    public static string UnlockedAndNext(string unlocked, string apex) => $"{unlocked}\nNext ({PromotionStageText.Named(PromotionStage.Apex)}): {apex}";

    /// <summary>The preview line of what reaching Veteran adds, <paramref name="summary"/>.</summary>
    public static string VeteranPreview(string summary) => $"{PromotionStageText.Named(PromotionStage.Veteran)}: {summary}";

    /// <summary>The preview line of what reaching Apex adds, <paramref name="summary"/>.</summary>
    public static string ApexPreview(string summary) => $"{PromotionStageText.Named(PromotionStage.Apex)}: {summary}";

    internal static string ArchetypeName(MovementArchetype archetype) => archetype switch
    {
        MovementArchetype.Vanguard => "Vanguard",
        MovementArchetype.PhaseStalker => "Phase Stalker",
        MovementArchetype.Skirmisher => "Skirmisher",
        MovementArchetype.Bulwark => "Bulwark",
        MovementArchetype.Anchor => "Anchor",
        MovementArchetype.Swarm => "Swarm",
        _ => throw new ArgumentOutOfRangeException(nameof(archetype), archetype, "Not a movement archetype.")
    };

    internal static string TargetingName(TargetingPriority priority) => priority switch
    {
        TargetingPriority.Nearest => "Nearest",
        TargetingPriority.LowestHp => "Lowest HP",
        TargetingPriority.Furthest => "Furthest",
        TargetingPriority.HighestMana => "Highest Mana",
        TargetingPriority.CommanderHunter => "Commander Hunter",
        _ => throw new ArgumentOutOfRangeException(nameof(priority), priority, "Not a targeting priority.")
    };
}
