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

    private static UnitSnapshot WithMana(int maxMana)
    {
        UnitSnapshot unit = StandeeUnits.Of(Faction.Player);
        return unit with { Stats = unit.Stats with { MaxMana = maxMana } };
    }
}
