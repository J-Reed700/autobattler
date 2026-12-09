using System.Numerics;
using PixelForge.Passes;
using PixelForge.Rigging;
using PixelForge.Sdf;
using PixelForge.Shading;

namespace PixelForge.Tests;

/// <summary>Covers analytical 2-bone IK, Bezier splines, chamfered bevel boxes and L-corner thinning.</summary>
public sealed class RiggingAndThinningTests
{
    [Fact]
    public void TwoBoneIkPreservesExactLimbLengthsAndPole()
    {
        Vector3 root = new(0f, 1.5f, 0f);
        Vector3 target = new(0.2f, 0.1f, 0.15f);
        (Vector3 knee, Vector3 foot) = InverseKinematics.SolveTwoBone(root, target, 0.8f, 0.8f, Vector3.UnitZ);
        Assert.Equal(0.8f, Vector3.Distance(root, knee), 3);
        Assert.Equal(0.8f, Vector3.Distance(knee, foot), 3);
        Assert.True(knee.Z > target.Z);
    }

    [Fact]
    public void TwoBoneIkClampsOverstretchedTargetCleanly()
    {
        Vector3 root = Vector3.Zero;
        Vector3 far = new(0f, 5f, 0f);
        (Vector3 joint, Vector3 effector) = InverseKinematics.SolveTwoBone(root, far, 0.5f, 0.5f, Vector3.UnitZ);
        Assert.Equal(0.5f, Vector3.Distance(root, joint), 3);
        Assert.Equal(0.5f, Vector3.Distance(joint, effector), 3);
        Assert.True(effector.Y <= 1.0f);
    }

    [Fact]
    public void QuadraticSplineHitsEndpointsAndMidpointCurve()
    {
        Vector3[] samples = SplineChain.SampleQuadratic(Vector3.Zero, new Vector3(1f, 1f, 0f), new Vector3(2f, 0f, 0f), 4);
        Assert.Equal(5, samples.Length);
        Assert.Equal(Vector3.Zero, samples[0]);
        Assert.Equal(new Vector3(2f, 0f, 0f), samples[^1]);
        Assert.Equal(new Vector3(1f, 0.5f, 0f), samples[2]);
    }

    [Fact]
    public void BevelBoxDistanceMatchesPlanarFacesAndChamfer()
    {
        var box = new BevelBoxShape(new Vector3(1f, 1f, 1f), 0.2f);
        Assert.Equal(0f, box.Distance(new Vector3(1f, 0f, 0f)), 4);
        Assert.Equal(0f, box.Distance(new Vector3(0.9f, 0.9f, 0f)), 4);
        Assert.True(box.Distance(new Vector3(1f, 1f, 0f)) > 0f);
    }

    [Fact]
    public void LineThinningTrimsInnerLineLCorner()
    {
        var tones = new ToneMap(4, 4);
        for (int y = 0; y < 4; y++)
        {
            for (int x = 0; x < 4; x++)
            {
                tones[x, y] = new ToneTexel(ToneKind.Surface, MaterialSlot.Armor, 3);
            }
        }

        tones[1, 1] = new ToneTexel(ToneKind.InnerLine, MaterialSlot.Armor, 0);
        tones[2, 1] = new ToneTexel(ToneKind.InnerLine, MaterialSlot.Armor, 0);
        tones[2, 2] = new ToneTexel(ToneKind.InnerLine, MaterialSlot.Armor, 0);
        LineThinningPass.Apply(tones);
        Assert.Equal(ToneKind.InnerLine, tones[1, 1].Kind);
        Assert.Equal(ToneKind.Surface, tones[2, 1].Kind);
        Assert.Equal(ToneKind.InnerLine, tones[2, 2].Kind);
    }

    [Fact]
    public void SculptBuilderTracksSocketsAndMirrorsPairsInLocalFrame()
    {
        var mb = new ModelBuilder();
        var s = new SculptBuilder(mb, new Vector3(0f, 1f, 0f), Rotations.AboutY(90f));
        s.Mark("crest", new Vector3(0f, 0.5f, 1f))
         .Pair(new SphereShape(0.2f), new Vector3(0.4f, 0f, 0f), MaterialSlot.Armor)
         .SplineTube(Vector3.Zero, new Vector3(0f, 0.5f, 0.5f), new Vector3(0f, 1f, 0f), 0.1f, 0.04f, MaterialSlot.Trim, 3);

        Vector3 crest = s.Socket("crest");
        Assert.Equal(1f, crest.X, 3);
        Assert.Equal(1.5f, crest.Y, 3);
        Assert.Equal(5, mb.Count);
    }
}
