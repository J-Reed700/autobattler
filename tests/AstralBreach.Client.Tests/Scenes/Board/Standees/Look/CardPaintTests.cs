using AstralBreach.Client.Scenes.Board.Standees.Cosmetics;
using AstralBreach.Client.Scenes.Board.Standees.Look;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Tests.Scenes.Board.Standees.Look;

public sealed class CardPaintTests
{
    private static readonly Color Rim = new(0.2f, 0.4f, 0.6f);

    [Fact]
    public void ACardIsPaintedInItsRimWithAPartSeeThroughInnerGlow()
    {
        CardPaint paint = CardPaint.Of(StandeeUnits.Of(Faction.Player), Rim, foiled: false, CardFramePaint.None);

        Assert.Equal(Rim, paint.Rim);
        Assert.Equal(new Color(0.2f, 0.4f, 0.6f, 0.45f), paint.InnerGlow);
    }

    [Fact]
    public void ACardShowsItsUnitsStatuses()
    {
        CardPaint paint = CardPaint.Of(
            StandeeUnits.Of(Faction.Player).Frozen().WithStatus(StatusType.Blight, 5),
            Rim,
            foiled: false,
            CardFramePaint.None);

        Assert.Equal(new CardStatuses(1.0f, 1.0f, 0.0f, 0.0f, 0.0f), paint.Statuses);
    }

    [Theory]
    [InlineData(1, 0.0f)]
    [InlineData(2, 0.58f)]
    [InlineData(3, 1.0f)]
    public void ACardsFoilGrowsWithItsTier(int tier, float glow) =>
        Assert.Equal(glow, CardPaint.Of(StandeeUnits.Of(Faction.Player).AtTier(tier), Rim, foiled: false, CardFramePaint.None).TierGlow);

    [Theory]
    [InlineData(1, 0.90f)]
    [InlineData(2, 0.90f)]
    [InlineData(3, 1.0f)]
    public void AFoiledCardShinesAtLeastAsAHerosDoes(int tier, float glow) =>
        Assert.Equal(glow, CardPaint.Of(StandeeUnits.Of(Faction.Player).AtTier(tier), Rim, foiled: true, CardFramePaint.None).TierGlow);

    [Fact]
    public void ACardShowsItsShieldAsAShareOfMaxHp()
    {
        Assert.Equal(0.25f, CardPaint.Of(StandeeUnits.Of(Faction.Player).Shielded(5, 20), Rim, foiled: false, CardFramePaint.None).Shield);
        Assert.Equal(1.0f, CardPaint.Of(StandeeUnits.Of(Faction.Player).Shielded(30, 20), Rim, foiled: false, CardFramePaint.None).Shield);
    }

    [Fact]
    public void AUnitWithNoMaxHpShowsNoShield() =>
        Assert.Equal(0.0f, CardPaint.Of(StandeeUnits.Of(Faction.Player).Shielded(5, 0), Rim, foiled: false, CardFramePaint.None).Shield);

    [Theory]
    [InlineData(Faction.Player, true)]
    [InlineData(Faction.Enemy, false)]
    public void OnlyThePlayersPortraitsAreMirroredToFaceTheEnemy(Faction faction, bool mirrored) =>
        Assert.Equal(mirrored, CardPaint.Of(StandeeUnits.Of(faction), Rim, foiled: false, CardFramePaint.None).Mirrored);

    [Fact]
    public void OnlyCommandersAndBossesAreMarkedAsCommanders()
    {
        Assert.Equal(1.0f, CardPaint.Of(StandeeUnits.Of(Faction.Player).AsClass(UnitClass.Commander), Rim, foiled: false, CardFramePaint.None).Commander);
        Assert.Equal(1.0f, CardPaint.Of(StandeeUnits.Of(Faction.Enemy).AsClass(UnitClass.Boss), Rim, foiled: false, CardFramePaint.None).Commander);
        Assert.Equal(0.0f, CardPaint.Of(StandeeUnits.Of(Faction.Player).AsHero(), Rim, foiled: false, CardFramePaint.None).Commander);
    }

    [Fact]
    public void AStyledFrameCarriesStyleCodeDualColorsAndSetResonance()
    {
        var primary = new Color(1.0f, 0.25f, 0.45f);
        var secondary = new Color(0.95f, 0.85f, 0.25f);
        CardFramePaint frame = CardFramePaint.Of(FrameCosmeticLook.Of(CosmeticStyle.HazardRim, new CosmeticPaint(primary, secondary)), 0.65f);

        CardPaint paint = CardPaint.Of(StandeeUnits.Of(Faction.Player).AsClass(UnitClass.Commander), primary, foiled: true, frame);

        Assert.Equal(new CardFramePaint(5, primary, secondary, 0.65f), paint.Frame);
    }
}
