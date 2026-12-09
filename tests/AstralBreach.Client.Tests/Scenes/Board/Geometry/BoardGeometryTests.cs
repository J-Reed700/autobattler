using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.Board;
using AstralBreach.Client.Scenes.Board.Camera;
using AstralBreach.Client.Scenes.Board.Geometry;
using AstralBreach.Client.Scenes.Board.Highlight;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Tests.Scenes.Board.Geometry;

public sealed class BoardGeometryTests
{
    private const float Tolerance = 1e-4f;

    [Fact]
    public void EveryBoardHexMapsBackToItself()
    {
        foreach (HexCoord hex in BattleFactory.Board.Hexes)
        {
            Assert.Equal(hex, BoardGeometry.Standard.World3DToHex(BoardGeometry.Standard.HexToWorld3D(hex)));
        }
    }

    [Fact]
    public void PointsInsideAHexLieOnIt()
    {
        // The circle a hex's sides touch has √3/2 of the hex's radius, so a point just inside it lies on the hex whichever
        // way it lies from the centre, toward a side or toward a corner.
        const int Bearings = 48;
        float reach = BoardGeometry.HexRadius * Mathf.Sqrt(3.0f) * 0.5f * 0.95f;

        foreach (HexCoord hex in BattleFactory.Board.Hexes)
        {
            for (int step = 0; step < Bearings; step++)
            {
                float bearing = Mathf.Tau * step / Bearings;
                var offset = new Vector3(Mathf.Cos(bearing), 0.0f, Mathf.Sin(bearing)) * reach;

                Assert.Equal(hex, BoardGeometry.Standard.World3DToHex(BoardGeometry.Standard.HexToWorld3D(hex) + offset));
            }
        }
    }

    [Fact]
    public void TheBoardIsCentredOnTheOrigin()
    {
        Vector3[] centres = [.. BattleFactory.Board.Hexes.Select(BoardGeometry.Standard.HexToWorld3D)];

        Assert.Equal(0.0f, centres.Min(c => c.X) + centres.Max(c => c.X), Tolerance);
        Assert.Equal(0.0f, centres.Min(c => c.Z) + centres.Max(c => c.Z), Tolerance);
        Assert.All(centres, c => Assert.Equal(0.0f, c.Y));
    }

    [Fact]
    public void NeighbouringHexesSitOneHexWidthApart()
    {
        // A hex 0.92 from centre to corner is 0.92 × √3 across its flats.
        const float HexWidth = 1.5934867f;
        HexCoord hex = BattleFactory.Board.Hexes[0];

        foreach (HexCoord neighbour in new[] { new HexCoord(hex.Q + 1, hex.R), new HexCoord(hex.Q, hex.R + 1), new HexCoord(hex.Q - 1, hex.R + 1) })
        {
            Assert.Equal(HexWidth, BoardGeometry.Standard.HexToWorld3D(hex).DistanceTo(BoardGeometry.Standard.HexToWorld3D(neighbour)), Tolerance);
        }
    }

    [Fact]
    public void AUnitStandsOnTheTopFaceOfItsSlab()
    {
        // A slab 0.34 tall, centred on y = 0, has its top face 0.17 up.
        HexCoord hex = BattleFactory.Board.Hexes[^1];
        Vector3 centre = BoardGeometry.Standard.HexToWorld3D(hex);

        Assert.Equal(new Vector3(centre.X, 0.17f, centre.Z), BoardGeometry.Standard.FloorOf(hex));
    }

    [Fact]
    public void AboveRaisesAPointStraightUp()
    {
        var point = new Vector3(1.5f, 0.25f, -2.0f);

        Assert.Equal(new Vector3(1.5f, 1.0f, -2.0f), BoardGeometry.Above(point, 0.75f));
    }

    [Fact]
    public void Colossal9x7BoardSpaceCentersAll63HexesAndRoundTripsEveryHex()
    {
        BattleBoardSnapshot colossal = BattleFactory.BoardFor(BattlefieldLayout.Colossal9x7);
        var space = new BoardSpace(colossal);

        Assert.Equal(63, colossal.Hexes.Count);
        Assert.False(BoardGeometry.Standard.Matches(colossal));
        Assert.True(space.Matches(colossal));

        Vector3[] centres = [.. colossal.Hexes.Select(space.HexToWorld3D)];
        Assert.Equal(0.0f, centres.Min(c => c.X) + centres.Max(c => c.X), Tolerance);
        Assert.Equal(0.0f, centres.Min(c => c.Z) + centres.Max(c => c.Z), Tolerance);

        foreach (HexCoord hex in colossal.Hexes)
        {
            Assert.Equal(hex, space.World3DToHex(space.HexToWorld3D(hex)));
        }
    }

    [Fact]
    public void CameraMotionFramesColossalBoardFurtherBackWhileStandardBoardKeepsBasePosition()
    {
        CameraPose unframed = new CameraMotion().PoseAt(0.0f);
        var camera = new CameraMotion();
        camera.FrameFor(BattleFactory.Board);
        CameraPose standardPose = camera.PoseAt(0.0f);

        camera.FrameFor(BattleFactory.BoardFor(BattlefieldLayout.Colossal9x7));
        CameraPose colossalPose = camera.PoseAt(0.0f);

        Assert.Equal(unframed.Position.X, standardPose.Position.X, Tolerance);
        Assert.Equal(unframed.Position.Y, standardPose.Position.Y, Tolerance);
        Assert.Equal(unframed.Position.Z, standardPose.Position.Z, Tolerance);
        Assert.True(colossalPose.Position.Y > standardPose.Position.Y);
        Assert.True(colossalPose.Position.Z > standardPose.Position.Z);

        camera.FrameFor(BattleFactory.BoardFor(BattlefieldLayout.Leviathan11x8));
        CameraPose leviathanPose = camera.PoseAt(0.0f);
        Assert.True(leviathanPose.Position.Y > colossalPose.Position.Y);
        Assert.True(leviathanPose.Position.Z > colossalPose.Position.Z);
    }

    [Fact]
    public void Leviathan11x8BoardSpaceCentersAll88HexesAndRoundTripsEveryHex()
    {
        BattleBoardSnapshot leviathan = BattleFactory.BoardFor(BattlefieldLayout.Leviathan11x8);
        var space = new BoardSpace(leviathan);

        Assert.Equal(88, leviathan.Hexes.Count);
        Assert.True(space.Matches(leviathan));

        Vector3[] centres = [.. leviathan.Hexes.Select(space.HexToWorld3D)];
        Assert.Equal(0.0f, centres.Min(c => c.X) + centres.Max(c => c.X), Tolerance);
        Assert.Equal(0.0f, centres.Min(c => c.Z) + centres.Max(c => c.Z), Tolerance);

        foreach (HexCoord hex in leviathan.Hexes)
        {
            Assert.Equal(hex, space.World3DToHex(space.HexToWorld3D(hex)));
        }
    }

    [Fact]
    public void ColossalOccupiedTileUsesColossalFootprintPalette()
    {
        BattleBoardSnapshot colossal = BattleFactory.BoardFor(BattlefieldLayout.Colossal9x7);
        HexCoord bossHex = HexCoord.FromOffset(6, 3);

        HexTileLook normal = HexTileLook.For(colossal, bossHex, HexHighlightKind.None, hovered: false, breachIncoming: false, colossalOccupied: false, HexConsecration.None);
        HexTileLook footprint = HexTileLook.For(colossal, bossHex, HexHighlightKind.None, hovered: false, breachIncoming: false, colossalOccupied: true, HexConsecration.None);

        Assert.Equal(BoardPalette.EnemyZoneBase, normal.BaseColor);
        Assert.Equal(BoardPalette.ColossalFootprintBase, footprint.BaseColor);
        Assert.Equal(BoardPalette.ColossalFootprintEdge, footprint.EdgeColor);
    }
}
