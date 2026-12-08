using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Presentation;

/// <summary>The one owner of the rarity and resonance ladder that cosmetic shaders scale their shine by.</summary>
public static class CosmeticSheen
{
    /// <summary>The grade of the pieces in <paramref name="worn"/> together with <paramref name="activeSet"/>, the resonant set, which is null when none resonates.</summary>
    public static CosmeticSheenGrade GradeOf(ActiveCosmeticSetSnapshot? activeSet, params HeroCosmeticDefinition?[] worn)
    {
        ArgumentNullException.ThrowIfNull(worn);
        CosmeticSheenGrade[] pieces = [.. worn.OfType<HeroCosmeticDefinition>().Select(piece => GradeOf(piece.Rarity))];
        if (activeSet is { IsComplete: true } || pieces.Contains(CosmeticSheenGrade.Peak))
        {
            return CosmeticSheenGrade.Peak;
        }

        return activeSet is not null || pieces.Contains(CosmeticSheenGrade.Radiant)
            ? CosmeticSheenGrade.Radiant
            : CosmeticSheenGrade.Plain;
    }

    /// <summary>The grade a single piece of <paramref name="rarity"/> shines at.</summary>
    public static CosmeticSheenGrade GradeOf(CosmeticRarity rarity) => rarity switch
    {
        CosmeticRarity.Uncommon => CosmeticSheenGrade.Plain,
        CosmeticRarity.Rare => CosmeticSheenGrade.Radiant,
        CosmeticRarity.Mythic => CosmeticSheenGrade.Peak,
        _ => throw new ArgumentOutOfRangeException(nameof(rarity), rarity, "Not a cosmetic rarity.")
    };

    /// <summary>How strong the foil on a Heroic card's art is at <paramref name="grade"/>.</summary>
    public static float FoilStrength(CosmeticSheenGrade grade) => grade switch
    {
        CosmeticSheenGrade.Plain => 0.52f,
        CosmeticSheenGrade.Radiant => 0.68f,
        CosmeticSheenGrade.Peak => 0.90f,
        _ => throw new ArgumentOutOfRangeException(nameof(grade), grade, "Unknown sheen grade.")
    };

    /// <summary>How strong the shimmer over a portrait frame is at <paramref name="grade"/>.</summary>
    public static float ShimmerStrength(CosmeticSheenGrade grade) => grade switch
    {
        CosmeticSheenGrade.Plain => 0.0f,
        CosmeticSheenGrade.Radiant => 0.50f,
        CosmeticSheenGrade.Peak => 0.90f,
        _ => throw new ArgumentOutOfRangeException(nameof(grade), grade, "Unknown sheen grade.")
    };

    /// <summary>How much the badge shader brightens a piece of <paramref name="rarity"/>.</summary>
    public static float BadgeBoost(CosmeticRarity rarity) => GradeOf(rarity) switch
    {
        CosmeticSheenGrade.Plain => 0.0f,
        CosmeticSheenGrade.Radiant => 0.50f,
        CosmeticSheenGrade.Peak => 1.0f,
        _ => throw new ArgumentOutOfRangeException(nameof(rarity), rarity, "Not a cosmetic rarity.")
    };
}
