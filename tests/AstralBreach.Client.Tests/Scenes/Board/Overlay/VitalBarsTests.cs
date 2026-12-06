using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.Board.Overlay;
using AstralBreach.Client.Tests.Scenes.Board.Standees;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Tests.Scenes.Board.Overlay;

public sealed class VitalBarsTests
{
    private static readonly Vector2 Anchor = new(300.0f, 200.0f);

    [Fact]
    public void ThePlateIsCentredUnderItsAnchor() =>
        Assert.Equal(Anchor.X, VitalBars.Plate(WithMana(maxMana: 100), Anchor).GetCenter().X, 1e-3f);

    [Fact]
    public void ThePlateOfAUnitWithManaIsTallerThanOneWithout() =>
        Assert.True(VitalBars.Plate(WithMana(maxMana: 100), Anchor).Size.Y > VitalBars.Plate(WithMana(maxMana: 0), Anchor).Size.Y);

    [Fact]
    public void ThePlateMovesWithItsAnchor()
    {
        Vector2 shift = new(25.0f, -40.0f);
        UnitSnapshot unit = WithMana(maxMana: 100);

        Assert.Equal(VitalBars.Plate(unit, Anchor).Position + shift, VitalBars.Plate(unit, Anchor + shift).Position);
    }

    [Theory]
    [InlineData(80, 25)]
    [InlineData(250, 25)]
    [InlineData(251, 50)]
    [InlineData(600, 50)]
    [InlineData(601, 100)]
    public void SegmentTicksScaleWithUnitCapacity(int scaleMax, int expectedStep) =>
        Assert.Equal(expectedStep, VitalBars.SegmentStep(scaleMax));

    private static UnitSnapshot WithMana(int maxMana)
    {
        UnitSnapshot unit = StandeeUnits.Of(Faction.Player);
        return unit with { Stats = unit.Stats with { MaxMana = maxMana } };
    }
}
