using System.Collections.Immutable;
using System.Numerics;
using PixelForge.Sdf;

namespace PixelForge.Tests;

/// <summary>Covers degenerate primitive bounds, asymmetric mirroring, CSG intersection and ray-AABB culling.</summary>
public sealed class SdfTests
{
    [Fact]
    public void DegenerateCapsuleAndEnclosedRoundConeStayFinite()
    {
        var zeroCapsule = new CapsuleShape(Vector3.One, Vector3.One, 0.4f);
        float capDist = zeroCapsule.Distance(new Vector3(1f, 2f, 1f));
        Assert.False(float.IsNaN(capDist));
        Assert.Equal(0.6f, capDist, 4);

        var enclosedCone = new RoundConeShape(Vector3.Zero, new Vector3(0f, 0.2f, 0f), 1.0f, 0.2f);
        float coneDist = enclosedCone.Distance(new Vector3(0f, 2f, 0f));
        Assert.False(float.IsNaN(coneDist));
        Assert.True(float.IsFinite(coneDist));
    }

    [Fact]
    public void SteepTaperedBoxKeepsConservativeDistance()
    {
        var steep = new TaperedBoxShape(new Vector3(1f, 0.2f, 1f), TopScale: 4f, Rounding: 0.02f);
        float d = steep.Distance(new Vector3(3.5f, 0f, 0f));
        Assert.True(d > 0f && float.IsFinite(d));
    }

    [Fact]
    public void MirrorXReflectsAsymmetricShapesAndParts()
    {
        var part = new SdfPart(
            new RoundConeShape(new Vector3(0.5f, 0f, 0f), new Vector3(1.5f, 1f, 0f), 0.2f, 0.1f),
            new Vector3(1f, 0f, 0f),
            Rotations.AboutZ(15f),
            MaterialSlot.Armor);
        SdfPart mirrored = part.MirroredX();

        // Point (-2.5, 1, 0) corresponds to mirrored tip at x = -1 + (-1.5) = -2.5.
        float originalAtTip = part.Shape.Distance(part.ToLocal(new Vector3(2.5f, 1f, 0f)));
        float mirroredAtTip = mirrored.Shape.Distance(mirrored.ToLocal(new Vector3(-2.5f, 1f, 0f)));
        Assert.Equal(originalAtTip, mirroredAtTip, 4);
    }

    [Fact]
    public void IntersectOperationClipsVolume()
    {
        SdfModel model = new ModelBuilder()
            .Add(new SphereShape(1f), Vector3.Zero, MaterialSlot.Stone)
            .Intersect(new RoundBoxShape(new Vector3(2f, 0.4f, 2f), 0f), Vector3.Zero, Quaternion.Identity)
            .Build();

        Assert.True(model.Distance(new Vector3(0f, 0.2f, 0f)) < 0f);
        Assert.True(model.Distance(new Vector3(0f, 0.8f, 0f)) > 0f);
    }

    [Fact]
    public void IntersectBoundsHitsInsideAndMissesOutside()
    {
        SdfModel model = new ModelBuilder().Add(new SphereShape(1f), new Vector3(4f, 2f, -3f), MaterialSlot.Stone).Build();
        Assert.True(model.IntersectBounds(new Vector3(4f, 2f, 10f), -Vector3.UnitZ, 0.1f, out float tEnter, out float tExit));
        Assert.True(tExit > tEnter);
        Assert.False(model.IntersectBounds(new Vector3(10f, 2f, 10f), -Vector3.UnitZ, 0.1f, out _, out _));
    }

    [Fact]
    public void AimYZeroDirectionReturnsIdentity()
    {
        Assert.Equal(Quaternion.Identity, Rotations.AimY(Vector3.Zero));
    }

    [Fact]
    public void PolygonExtrudeShapeDistancesAndMirrorsCleanly()
    {
        ImmutableArray<Vector2> wedge =
        [
            new(-0.5f, -0.5f),
            new(0.5f, -0.5f),
            new(0f, 0.5f),
        ];
        var shape = new PolygonExtrudeShape(wedge, 0.25f);
        Assert.True(shape.Distance(Vector3.Zero) < 0f);
        Assert.Equal(0f, shape.Distance(new Vector3(0f, -0.5f, 0f)), 3);
        Assert.True(shape.Distance(new Vector3(0f, 0.8f, 0f)) > 0f);
        Assert.True(shape.Distance(new Vector3(0f, 0f, 0.4f)) > 0f);

        var asymmetric = new PolygonExtrudeShape(
        [
            new(0f, 0f),
            new(1f, 0f),
            new(0f, 1f),
        ], 0.2f);
        ISdfShape mirrored = asymmetric.MirroredX();
        Assert.True(mirrored.Distance(new Vector3(-0.25f, 0.25f, 0f)) < 0f);
        Assert.True(mirrored.Distance(new Vector3(0.25f, 0.25f, 0f)) > 0f);
    }

    [Fact]
    public void LatheShapeRevolvesSolidAndHollowProfiles()
    {
        ImmutableArray<Vector2> cone =
        [
            new(0f, 0f),
            new(0.6f, 0f),
            new(0.1f, 1f),
            new(0f, 1f),
        ];
        var solid = new LatheShape(cone);
        Assert.True(solid.Distance(new Vector3(0f, 0.5f, 0f)) < -0.1f);
        Assert.True(solid.Distance(new Vector3(0.4f, 0.1f, 0f)) < 0f);
        Assert.True(solid.Distance(new Vector3(0f, 0.1f, 0.4f)) < 0f);
        Assert.True(solid.Distance(new Vector3(0.75f, 0.1f, 0f)) > 0f);

        ImmutableArray<Vector2> ring =
        [
            new(0.3f, 0f),
            new(0.5f, 0f),
            new(0.5f, 0.4f),
            new(0.3f, 0.4f),
        ];
        var hollow = new LatheShape(ring);
        Assert.True(hollow.Distance(new Vector3(0f, 0.2f, 0f)) > 0.2f);
        Assert.True(hollow.Distance(new Vector3(0.4f, 0.2f, 0f)) < 0f);
    }

    [Fact]
    public void ShellCutHollowSphereBezierAndDeformEvaluateCleanly()
    {
        var shell = new ShellShape(new SphereShape(1f), 0.1f);
        Assert.True(shell.Distance(Vector3.Zero) > 0.5f);
        Assert.True(shell.Distance(new Vector3(1f, 0f, 0f)) < 0f);

        var bowl = new CutHollowSphereShape(0.8f, 0.2f, 0.08f);
        Assert.True(bowl.Distance(new Vector3(0f, -0.8f, 0f)) < 0f);
        Assert.True(bowl.Distance(new Vector3(0f, 0.7f, 0f)) > 0f);

        var horn = new QuadraticBezierShape(Vector3.Zero, new Vector3(0.4f, 0.5f, 0f), new Vector3(0.2f, 1f, 0f), 0.12f, 0.02f);
        Assert.True(horn.Distance(new Vector3(0f, 0f, 0f)) < 0f);
        Assert.True(horn.Distance(new Vector3(0.2f, 1f, 0f)) < 0f);
        Assert.True(horn.Distance(new Vector3(2f, 2f, 0f)) > 1f);

        var twisted = new DeformedShape(new RoundBoxShape(new Vector3(0.3f, 0.6f, 0.1f), 0.02f), DeformKind.TwistY, 1.2f);
        Assert.True(twisted.Distance(Vector3.Zero) < 0f);
        Assert.True(float.IsFinite(twisted.Distance(new Vector3(1.5f, 0f, 0f))));

        var fluted = new LatheShape([new(0.2f, 0f), new(0.6f, 0f), new(0.5f, 0.8f), new(0.2f, 0.8f)], 0.01f, foldAmplitude: 0.05f, foldCount: 6);
        float angle = MathF.PI / 12f;
        Assert.NotEqual(
            fluted.Distance(new Vector3(0.58f, 0.4f, 0f)),
            fluted.Distance(new Vector3(0.58f * MathF.Cos(angle), 0.4f, 0.58f * MathF.Sin(angle))));
    }

    [Fact]
    public void ScopedGroupIsolatesSubtractiveCutsFromParentModel()
    {
        var body = new ModelBuilder();
        var s = new PixelForge.Rigging.SculptBuilder(body);
        s.Sphere(new Vector3(0f, 0f, -0.4f), 0.35f, MaterialSlot.Hide)
         .Scoped(new Vector3(0f, 0f, 0f), Quaternion.Identity, g =>
         {
             g.Sphere(Vector3.Zero, 0.5f, MaterialSlot.Armor)
              .CarveSphere(new Vector3(0f, 0f, -0.4f), 0.4f);
         });

        SdfModel built = body.Build();
        Assert.True(built.Distance(new Vector3(0f, 0f, -0.4f)) < 0f);
        Assert.True(built.Distance(new Vector3(0f, 0f, 0.4f)) < 0f);
    }

    [Fact]
    public void SurfacePatternVariesMaterialAndToneBiasLocally()
    {
        SurfacePattern trim = SurfacePattern.TrimBand(0.2f, 0.4f, MaterialSlot.Gold);
        Assert.Equal((MaterialSlot.Gold, 0), trim.Evaluate(new Vector3(0f, 0.3f, 0f), MaterialSlot.Armor));
        Assert.Equal((MaterialSlot.Armor, 0), trim.Evaluate(new Vector3(0f, 0f, 0f), MaterialSlot.Armor));

        SurfacePattern panels = SurfacePattern.PanelLines(1f);
        Assert.Equal(-1, panels.Evaluate(Vector3.Zero, MaterialSlot.Plate).ToneBias);
    }
}
