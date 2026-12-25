using System.Numerics;
using AstralBreach.Art.Units.Humans;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;

namespace AstralBreach.Art.Tests;

public sealed class UnitArtCatalogTests
{
    [Fact]
    public void NoneAndNeutralCatalogMappingsReturnNullOrDefaultRig()
    {
        Assert.Null(UnitArtCatalog.ToSurfacePattern(ArmorPatternKind.None));
        Assert.Null(UnitArtCatalog.ToFaceStamp(FaceExpression.Neutral, Vector3.Zero));
        Assert.Null(UnitArtCatalog.ToFaceStamp(FaceExpression.None, Vector3.Zero));
        Assert.Null(UnitArtCatalog.ToEmblemStamp(EmblemMark.None, Vector3.Zero));
        Assert.NotNull(UnitArtCatalog.ToLightRig(LightMood.Standard, new Rgb(1f, 0.5f, 0.25f)));
    }

    [Fact]
    public void HasFaceStampMatchesToFaceStampForEveryExpression()
    {
        foreach (FaceExpression expression in Enum.GetValues<FaceExpression>())
        {
            Assert.Equal(UnitArtCatalog.ToFaceStamp(expression, Vector3.Zero) is not null, UnitArtCatalog.HasFaceStamp(expression));
        }

        Assert.False(UnitArtCatalog.HasFaceStamp(FaceExpression.Neutral));
        Assert.Throws<ArgumentOutOfRangeException>(() => UnitArtCatalog.HasFaceStamp((FaceExpression)999));
    }

    [Theory]
    [InlineData(HeadKind.Crested, HumanoidArchetype.Caster, true)]
    [InlineData(HeadKind.Horned, HumanoidArchetype.Marksman, true)]
    [InlineData(HeadKind.Visor, HumanoidArchetype.Bulwark, true)]
    [InlineData(HeadKind.Visor, HumanoidArchetype.Vanguard, true)]
    [InlineData(HeadKind.Visor, HumanoidArchetype.Caster, false)]
    [InlineData(HeadKind.Visor, HumanoidArchetype.Assassin, false)]
    [InlineData(HeadKind.Crowned, HumanoidArchetype.Bulwark, false)]
    public void WearsClosedHelmMatchesHeadAndArchetypeRules(HeadKind head, HumanoidArchetype archetype, bool expected)
    {
        Assert.Equal(expected, HumanHead.WearsClosedHelm(head, archetype));
    }

    [Fact]
    public void InvalidEnumValuesThrowArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => UnitArtCatalog.ToSurfacePattern((ArmorPatternKind)999));
        Assert.Throws<ArgumentOutOfRangeException>(() => UnitArtCatalog.ToLightRig((LightMood)999, new Rgb(1f, 0.5f, 0.25f)));
        Assert.Throws<ArgumentOutOfRangeException>(() => UnitArtCatalog.ToFaceStamp((FaceExpression)999, Vector3.Zero));
        Assert.Throws<ArgumentOutOfRangeException>(() => UnitArtCatalog.ToEmblemStamp((EmblemMark)999, Vector3.Zero));
    }
}
