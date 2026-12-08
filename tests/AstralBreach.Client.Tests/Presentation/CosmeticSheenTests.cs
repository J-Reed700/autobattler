using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.Client.Tests.Presentation;

/// <summary>The one ladder that foil, shimmer and badge shine are all read from.</summary>
public sealed class CosmeticSheenTests
{
    private static readonly ActiveCosmeticSetSnapshot Resonant = new(CosmeticSetId.CrucibleForge, 3, 4, IsComplete: false);
    private static readonly ActiveCosmeticSetSnapshot Complete = new(CosmeticSetId.CrucibleForge, 4, 4, IsComplete: true);

    [Theory]
    [InlineData(CosmeticRarity.Uncommon, CosmeticSheenGrade.Plain)]
    [InlineData(CosmeticRarity.Rare, CosmeticSheenGrade.Radiant)]
    [InlineData(CosmeticRarity.Mythic, CosmeticSheenGrade.Peak)]
    public void APiecesRarityDecidesItsGrade(CosmeticRarity rarity, CosmeticSheenGrade grade) =>
        Assert.Equal(grade, CosmeticSheen.GradeOf(rarity));

    [Fact]
    public void PlainPiecesAndNoSetStayPlain()
    {
        Assert.Equal(CosmeticSheenGrade.Plain, CosmeticSheen.GradeOf(null));
        Assert.Equal(CosmeticSheenGrade.Plain, CosmeticSheen.GradeOf(null, null, Piece(CosmeticRarity.Uncommon)));
    }

    [Fact]
    public void ARarePieceOrAResonantSetRaisesTheGradeToRadiant()
    {
        Assert.Equal(CosmeticSheenGrade.Radiant, CosmeticSheen.GradeOf(null, Piece(CosmeticRarity.Uncommon), Piece(CosmeticRarity.Rare)));
        Assert.Equal(CosmeticSheenGrade.Radiant, CosmeticSheen.GradeOf(Resonant, Piece(CosmeticRarity.Uncommon)));
    }

    [Fact]
    public void AMythicPieceOrACompleteSetRaisesTheGradeToPeak()
    {
        Assert.Equal(CosmeticSheenGrade.Peak, CosmeticSheen.GradeOf(null, Piece(CosmeticRarity.Rare), Piece(CosmeticRarity.Mythic)));
        Assert.Equal(CosmeticSheenGrade.Peak, CosmeticSheen.GradeOf(Complete));
        Assert.Equal(CosmeticSheenGrade.Peak, CosmeticSheen.GradeOf(Resonant, Piece(CosmeticRarity.Mythic)));
    }

    [Fact]
    public void EveryShineGrowsWithTheGradeAndFoilNeverGoesDark()
    {
        float[] foil = [.. Enum.GetValues<CosmeticSheenGrade>().Select(CosmeticSheen.FoilStrength)];
        float[] shimmer = [.. Enum.GetValues<CosmeticSheenGrade>().Select(CosmeticSheen.ShimmerStrength)];
        float[] boost = [.. Enum.GetValues<CosmeticRarity>().Select(CosmeticSheen.BadgeBoost)];

        Assert.Equal(foil.Order(), foil);
        Assert.Equal(shimmer.Order(), shimmer);
        Assert.Equal(boost.Order(), boost);
        Assert.Equal(foil.Length, foil.Distinct().Count());
        Assert.All(foil, strength => Assert.InRange(strength, 0.01f, 1.0f));
        Assert.Equal(0.0f, shimmer[0]);
        Assert.Equal(0.0f, boost[0]);
        Assert.Equal(1.0f, boost[^1]);
    }

    [Fact]
    public void UnknownEnumValuesThrow()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CosmeticSheen.GradeOf((CosmeticRarity)99));
        Assert.Throws<ArgumentOutOfRangeException>(() => CosmeticSheen.FoilStrength((CosmeticSheenGrade)99));
        Assert.Throws<ArgumentOutOfRangeException>(() => CosmeticSheen.ShimmerStrength((CosmeticSheenGrade)99));
        Assert.Throws<ArgumentOutOfRangeException>(() => CosmeticSheen.BadgeBoost((CosmeticRarity)99));
    }

    private static HeroCosmeticDefinition Piece(CosmeticRarity rarity) =>
        TestCosmetics.InSlot("cos_test", CosmeticSlot.Frame).OfRarity(rarity);
}
