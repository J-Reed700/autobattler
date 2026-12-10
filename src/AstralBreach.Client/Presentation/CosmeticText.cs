using System.Globalization;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Presentation;

/// <summary>Single owner for all player-facing cosmetic strings: set names, unlock rules, slot headings, and resonance labels.</summary>
public static class CosmeticText
{
    public static string SetName(CosmeticSetId setId) => setId switch
    {
        CosmeticSetId.CitadelCommand => "Citadel Command",
        CosmeticSetId.CrucibleForge => "Crucible Forge",
        CosmeticSetId.EclipseSolstice => "Eclipse Solstice",
        CosmeticSetId.MachVanguard => "Mach Vanguard",
        CosmeticSetId.ChronoStasis => "Chrono Stasis",
        CosmeticSetId.AbyssalPrism => "Abyssal Prism",
        _ => throw new ArgumentOutOfRangeException(nameof(setId), setId, "Unknown cosmetic set.")
    };

    public static string SetNameCaps(CosmeticSetId setId) => SetName(setId).ToUpperInvariant();

    public static string UnlockRule(CosmeticUnlockRule unlock)
    {
        ArgumentNullException.ThrowIfNull(unlock);
        return unlock switch
        {
            BattleTrophyUnlock trophy => TrophyLabel(trophy.Tier),
            BreachDepthVictoryUnlock victory => string.Create(CultureInfo.InvariantCulture, $"Clear Breach Depth {victory.Depth}+"),
            RunGradeUnlock grade => string.Create(CultureInfo.InvariantCulture, $"Achieve Grade {RunScoreText.GradeBadge(grade.Grade)} Run"),
            _ => throw new ArgumentOutOfRangeException(nameof(unlock), unlock, "Unknown cosmetic unlock.")
        };
    }

    private static string TrophyLabel(TrophyTier tier) => tier switch
    {
        TrophyTier.EliteAndBoss => "Elite & Boss Trophy",
        TrophyTier.ApexOrBoss => "Overclocked Elite & Boss Trophy",
        TrophyTier.ActBoss => "Act Boss Trophy",
        _ => throw new ArgumentOutOfRangeException(nameof(tier), tier, "Unknown trophy tier.")
    };

    public static string LockedDescription(CosmeticUnlockRule unlock) => $"LOCKED — {UnlockRule(unlock)}";

    public static string SlotHeading(CosmeticSlot slot) => $"{BadgeText.For(slot)} SLOT";

    public static string SlotTallyHeading(CosmeticSlot slot, int unlocked, int total) =>
        string.Create(CultureInfo.InvariantCulture, $"{BadgeText.For(slot)} SLOT ({unlocked}/{total} UNLOCKED)");

    public static string SetResonanceLabel(ActiveCosmeticSetSnapshot activeSet)
    {
        ArgumentNullException.ThrowIfNull(activeSet);
        string setName = SetNameCaps(activeSet.SetId);
        if (activeSet.IsComplete)
        {
            return string.Create(CultureInfo.InvariantCulture, $"{setName} · {activeSet.EquippedCount}/{activeSet.TotalPieces} COMPLETE SET");
        }

        return string.Create(CultureInfo.InvariantCulture, $"{setName} · {activeSet.EquippedCount}/{activeSet.TotalPieces} SET RESONANCE");
    }

    public static string SetStatusShort(ActiveCosmeticSetSnapshot? activeSet)
    {
        if (activeSet is null)
        {
            return string.Create(CultureInfo.InvariantCulture, $"EQUIP {CosmeticSetRules.ResonanceThreshold}+ FROM ONE SET FOR RESONANCE");
        }

        return activeSet.IsComplete
            ? string.Create(CultureInfo.InvariantCulture, $"{activeSet.EquippedCount}/{activeSet.TotalPieces} COMPLETE SET")
            : string.Create(CultureInfo.InvariantCulture, $"{activeSet.EquippedCount}/{activeSet.TotalPieces} SET RESONANCE");
    }

    public static string SetMembershipChip(CosmeticSetId setId, int ownedInSet, int totalInSet) =>
        string.Create(CultureInfo.InvariantCulture, $"{SetNameCaps(setId)} SET · {ownedInSet}/{totalInSet} OWNED");

    public static string WardrobeButtonText(IContentCatalog catalog, HeroCosmeticsSnapshot owned)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(owned);
        return string.Create(CultureInfo.InvariantCulture, $"WARDROBE ({owned.UnlockedIds.Count}/{catalog.Cosmetics.Count})");
    }

    public static string WardrobeTabText(IContentCatalog catalog, HeroCosmeticsSnapshot owned, bool hasUnviewed)
    {
        string baseText = WardrobeButtonText(catalog, owned);
        return hasUnviewed ? $"{baseText} · NEW" : baseText;
    }

    public static string WardrobeSubtitle(string commanderName, int equippedCount, int slotCount, int unlockedCount, int totalCosmetics) =>
        string.Create(
            CultureInfo.InvariantCulture,
            $"Customizing {commanderName} — {equippedCount}/{slotCount} slots equipped, {unlockedCount}/{totalCosmetics} trophies unlocked (Battle Drops & Mastery).");

    public static string PreviewTag(HeroCosmeticDefinition cosmetic, bool unlocked)
    {
        ArgumentNullException.ThrowIfNull(cosmetic);
        return unlocked
            ? $"PREVIEWING · {cosmetic.Name.ToUpperInvariant()}"
            : $"PREVIEWING · LOCKED ({UnlockRule(cosmetic.Acquisition.Unlock).ToUpperInvariant()})";
    }

    /// <summary>The badge a wardrobe's title wears while it holds cosmetics the player has not seen.</summary>
    public const string NewUnlockBadge = "NEW UNLOCK";

    /// <summary>The marker on a cosmetic's card that the player has not seen.</summary>
    public const string NewMarker = "NEW";

    /// <summary>What the deck viewer's wardrobe says its cosmetics are.</summary>
    public const string WardrobeBlurb =
        "Pure visual trophies earned from Battle Drops & Mastery. Zero combat stats — updates your 3D Commander standee live.";

    /// <summary>How the wardrobe's turntable is used.</summary>
    public const string PreviewControlsHint = "DRAG TO ROTATE · HOVER CARDS TO TRY ON";

    /// <summary>The label on the wardrobe's miniature Heroic card.</summary>
    public const string HeroicCardEyebrow = "HEROIC CARD";

    /// <summary>The caption over the cosmetic a battle's reward adds to the commander.</summary>
    public const string BonusDropHeader = "BONUS HERO COSMETIC (0 STATS · ADDED ON TOP)";

    /// <summary>The caption over the cosmetic an act's boss adds to the commander.</summary>
    public const string ActBossDropHeader = "BOSS TROPHY UNLOCKED (0 STATS · ADDED ON TOP)";

    /// <summary>The caption over the cosmetic a run's final boss adds to the commander.</summary>
    public const string FinalBossDropHeader = "FINAL BOSS COSMETIC TROPHY (0 STATS · ADDED ON TOP)";

    /// <summary>The caption over the cosmetics a run's prestige mastery adds to the commander.</summary>
    public const string MasteryDropHeader = "PRESTIGE MASTERY UNLOCKED (0 STATS · ADDED ON TOP)";

    /// <summary>The caption of a drop showcase: <paramref name="header"/>, then the slot and the rarity of <paramref name="cosmetic"/>.</summary>
    public static string ShowcaseCaption(string header, HeroCosmeticDefinition cosmetic)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(header);
        ArgumentNullException.ThrowIfNull(cosmetic);
        return $"{header}  ·  {SlotHeading(cosmetic.Slot)}  ·  {BadgeText.For(cosmetic.Rarity)}";
    }

    /// <summary>The title of <paramref name="cosmetic"/>'s card: its name and rarity.</summary>
    public static string CardTitle(HeroCosmeticDefinition cosmetic)
    {
        ArgumentNullException.ThrowIfNull(cosmetic);
        return $"{cosmetic.Name} · {BadgeText.For(cosmetic.Rarity)}";
    }

    /// <summary>What a commander's leaderboard card says of its cosmetics: the slots worn, when any, and the trophies unlocked.</summary>
    public static string TrophyPip(int worn, int slotCount, int unlocked, int total) =>
        worn > 0
            ? string.Create(CultureInfo.InvariantCulture, $"{worn}/{slotCount} WORN · {unlocked}/{total} TROPHIES")
            : string.Create(CultureInfo.InvariantCulture, $"{unlocked}/{total} TROPHIES");
}
