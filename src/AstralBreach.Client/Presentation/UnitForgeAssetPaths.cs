using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Presentation;

/// <summary>
/// Resolves resource paths for baked UnitForge portraits, cutouts, strips, and Studio <c>.pfo.json</c> SDF overrides.
/// </summary>
public static class UnitForgeAssetPaths
{
    private const string UnitsResDir = "res://Assets/Units";

    /// <summary>The Godot resource path of the unit forge's export manifest, which names every unit it baked.</summary>
    public const string ManifestResPath = $"{UnitsResDir}/manifest.json";

    /// <summary>Maps a promotion stage to its 1-based baked portrait tier (<c>1..3</c>); past-Apex keeps tier 3.</summary>
    public static int TierNumber(PromotionStage stage) => stage switch
    {
        PromotionStage.Base => 1,
        PromotionStage.Veteran => 2,
        PromotionStage.Apex or PromotionStage.PastApex => 3,
        _ => throw new ArgumentOutOfRangeException(nameof(stage), stage, "The forge bakes no portrait for this promotion stage."),
    };

    /// <summary>Maps a 1-based unit tier (<c>1..3</c>) to its canonical UnitForge tier file key.</summary>
    public static string TierName(int tier) => tier switch
    {
        1 => "standard",
        2 => "elite",
        3 => "champion",
        _ => throw new ArgumentOutOfRangeException(nameof(tier), tier, "UnitForge portraits only exist for tiers 1 to 3."),
    };

    /// <summary>Maps a unit promotion stage to its canonical UnitForge tier file key.</summary>
    public static string TierName(PromotionStage stage) => TierName(TierNumber(stage));

    /// <summary>Returns the Godot resource path for a baked UnitForge portrait at <paramref name="tier"/>.</summary>
    public static string PortraitResPath(string unitDefId, int tier = 1)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(unitDefId);
        return $"{UnitsResDir}/{unitDefId.Trim()}_{TierName(tier)}.png";
    }

    /// <summary>Returns the Godot resource path for a baked UnitForge portrait at <paramref name="stage"/>.</summary>
    public static string PortraitResPath(string unitDefId, PromotionStage stage) =>
        PortraitResPath(unitDefId, TierNumber(stage));

    /// <summary>Returns the Godot resource path for a baked transparent UnitForge cutout sprite at <paramref name="tier"/>.</summary>
    public static string CutoutResPath(string unitDefId, int tier = 1)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(unitDefId);
        return $"{UnitsResDir}/{unitDefId.Trim()}_cutout_{TierName(tier)}.png";
    }

    /// <summary>Returns the Godot resource path for a baked transparent UnitForge cutout sprite at <paramref name="stage"/>.</summary>
    public static string CutoutResPath(string unitDefId, PromotionStage stage) =>
        CutoutResPath(unitDefId, TierNumber(stage));

    /// <summary>Returns the Godot resource path for a unit's <c>160x80</c> wide card strip texture.</summary>
    public static string StripResPath(string unitDefId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(unitDefId);
        return $"{UnitsResDir}/{unitDefId.Trim()}_strip.png";
    }

    /// <summary>Resolves the expected <c>.pfo.json</c> override file path under <paramref name="overridesDir"/>.</summary>
    public static string OverrideFilePath(string overridesDir, string kind, string key)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(overridesDir);
        ArgumentException.ThrowIfNullOrWhiteSpace(kind);
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        string safeKind = kind.Trim().ToLowerInvariant();
        string safeKey = key.Trim();
        return safeKind == "unitforge"
            ? Path.Combine(overridesDir, $"{safeKey}.pfo.json")
            : Path.Combine(overridesDir, $"{safeKind}_{safeKey}.pfo.json");
    }
}
