using AstralBreach.Client.Scenes.Board.Standees.Body;
using Godot;

namespace AstralBreach.Client.Tests.Scenes.Board.Standees.Body;

public sealed class StandeeHexGeometryTests
{
    private const float Tolerance = 1e-4f;
    private static readonly Vector2 UvCentre = new(0.5f, 0.5f);

    [Theory]
    [InlineData(1.0f)]
    [InlineData(1.40f)]
    [InlineData(1.68f)]
    public void EveryCornersTextureCoordinateLiesAtTheSharedRadiusFromTheCentre(float size)
    {
        StandeeHexGeometry geometry = StandeeHexGeometry.Of(size);

        Assert.Equal(UvCentre, geometry.Uvs[0]);
        foreach (Vector2 uv in geometry.Uvs.Skip(1))
        {
            Assert.Equal(StandeeHexGeometry.CircumradiusRatio, uv.DistanceTo(UvCentre), Tolerance);
        }
    }

    [Fact]
    public void EveryCornerLiesAtTheSharedShareOfTheCardsWidthFromTheCentre()
    {
        const float size = 1.40f;
        StandeeHexGeometry geometry = StandeeHexGeometry.Of(size);

        Assert.Equal(Vector3.Zero, geometry.Vertices[0]);
        foreach (Vector3 corner in geometry.Vertices.Skip(1))
        {
            Assert.Equal(StandeeHexGeometry.CircumradiusRatio * size, corner.Length(), Tolerance);
            Assert.Equal(0.0f, corner.Z);
        }
    }

    [Fact]
    public void TheHexagonIsPointyTop()
    {
        StandeeHexGeometry geometry = StandeeHexGeometry.Of(1.0f);
        Vector3[] corners = [.. geometry.Vertices.Skip(1)];
        float reach = StandeeHexGeometry.CircumradiusRatio;

        Assert.Equal(reach, corners.Max(corner => corner.Y), Tolerance);
        Assert.Equal(-reach, corners.Min(corner => corner.Y), Tolerance);
        Assert.Equal(2, corners.Count(corner => Mathf.Abs(corner.X) < Tolerance));
        Assert.Equal(4, corners.Count(corner => Mathf.Abs(corner.Y) > Tolerance && Mathf.Abs(corner.Y) < reach - Tolerance));
        Assert.True(corners.Max(corner => corner.X) < reach);
    }

    [Fact]
    public void TheTopCornerComesFirstAndTheRestFollowClockwiseSeenFromTheFront()
    {
        StandeeHexGeometry geometry = StandeeHexGeometry.Of(1.0f);

        Assert.True(Mathf.Abs(geometry.Vertices[1].X) < Tolerance && geometry.Vertices[1].Y > 0.0f);
        for (int k = 1; k <= 6; k++)
        {
            Vector3 corner = geometry.Vertices[k];
            Vector3 next = geometry.Vertices[(k % 6) + 1];
            Assert.True(corner.X * next.Y - corner.Y * next.X < 0.0f, "A corner follows its neighbour counterclockwise.");
        }
    }

    [Fact]
    public void SixTrianglesFanFromTheCentreAcrossNeighbouringCorners()
    {
        StandeeHexGeometry geometry = StandeeHexGeometry.Of(1.0f);

        Assert.Equal(18, geometry.Indices.Length);
        for (int k = 0; k < 6; k++)
        {
            Assert.Equal(0, geometry.Indices[k * 3]);
            Assert.Equal(k + 1, geometry.Indices[(k * 3) + 1]);
            Assert.Equal(((k + 1) % 6) + 1, geometry.Indices[(k * 3) + 2]);
        }
    }

    [Fact]
    public void TheTexturePlacesTheTopOfTheCardAtTheTopOfTheTexture() =>
        Assert.True(StandeeHexGeometry.Of(1.40f).Uvs[1].Y < 0.5f);

    [Theory]
    [InlineData(0.0f)]
    [InlineData(-1.40f)]
    [InlineData(float.NaN)]
    [InlineData(float.PositiveInfinity)]
    public void ACardWithoutAPositiveFiniteSizeIsRefused(float size) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => StandeeHexGeometry.Of(size));
}
