using AstralBreach.Client.Scenes.Board.Overlay;
using Godot;

namespace AstralBreach.Client.Tests.Scenes.Board.Overlay;

public sealed class BreachBadgeLayerTests
{
    private static readonly Rect2 Plate = new(new Vector2(270.0f, 190.0f), new Vector2(68.0f, 14.0f));

    [Fact]
    public void TheBadgeHangsClearUnderThePlate()
    {
        Rect2 badge = BreachBadgeLayer.BelowPlate(Plate);

        Assert.True(badge.Position.Y > Plate.End.Y);
        Assert.False(badge.Intersects(Plate));
    }

    [Fact]
    public void TheBadgeIsCentredUnderThePlate() =>
        Assert.Equal(Plate.GetCenter().X, BreachBadgeLayer.BelowPlate(Plate).GetCenter().X, 1e-3f);

    [Fact]
    public void ATallerPlateLowersTheBadge()
    {
        var taller = new Rect2(Plate.Position, Plate.Size + new Vector2(0.0f, 6.0f));

        Assert.Equal(6.0f, BreachBadgeLayer.BelowPlate(taller).Position.Y - BreachBadgeLayer.BelowPlate(Plate).Position.Y, 1e-3f);
    }
}
