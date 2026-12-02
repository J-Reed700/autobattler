using AstralBreach.Client.Scenes.Board.Standees.Motion;

namespace AstralBreach.Client.Tests.Scenes.Board.Standees.Motion;

public sealed class SpawnDropTests
{
    [Fact]
    public void AStandeeNotDroppingStandsOnItsHexAtFullSize()
    {
        var drop = new SpawnDrop();

        Assert.False(drop.IsDropping);
        Assert.Equal((0.0f, 1.0f), drop.Advance(0.1f));
    }

    [Fact]
    public void ADropStartsHighAndSmall()
    {
        var drop = new SpawnDrop();
        drop.Start();

        Assert.True(drop.IsDropping);
        Assert.Equal((SpawnDrop.Height, SpawnDrop.StartScale), drop.Advance(0.0f));
    }

    [Fact]
    public void ADropSwellsPastFullSizeAsItLands()
    {
        var drop = new SpawnDrop();
        drop.Start();

        (float height, float scale) = drop.Advance(0.2016f);

        Assert.Equal(1.35f * 0.28f * 0.28f, height, 4);
        Assert.Equal(1.05f, scale, 3);
    }

    [Fact]
    public void ADropLandsOnceItHasFallen()
    {
        var drop = new SpawnDrop();
        drop.Start();

        (float height, float scale) = drop.Advance(0.28f);

        Assert.Equal(0.0f, height);
        Assert.Equal(1.0f, scale, 5);
        Assert.False(drop.IsDropping);
    }
}
