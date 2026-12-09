using System.Numerics;
using PixelForge.Rendering;
using PixelForge.Sdf;

namespace PixelForge.Tests;

/// <summary>Verifies camera basis caching, gimbal-safe top-down views and scale/offset-agnostic auto-framing.</summary>
public sealed class CameraAndFramingTests
{
    [Fact]
    public void TopDownAndBottomUpCamerasStayFiniteAndOrthonormal()
    {
        foreach (float pitch in new[] { 90f, -90f, 89.99f })
        {
            var camera = new OrthoCamera(Vector3.Zero, 35f, pitch, 0.05f, 32, 32);
            Assert.Equal(1f, camera.Forward.Length(), 4);
            Assert.Equal(1f, camera.Right.Length(), 4);
            Assert.Equal(1f, camera.Up.Length(), 4);
            Assert.Equal(0f, Vector3.Dot(camera.Forward, camera.Right), 4);
            Assert.Equal(0f, Vector3.Dot(camera.Forward, camera.Up), 4);
        }
    }

    [Fact]
    public void WithExpressionRefreshesCameraBasis()
    {
        var a = new OrthoCamera(Vector3.Zero, 0f, 20f, 0.1f, 32, 32);
        OrthoCamera b = a with { YawDegrees = 90f };
        Assert.NotEqual(a.Forward, b.Forward);
        Assert.Equal(0f, Vector3.Dot(b.Forward, b.Right), 4);
    }

    [Theory]
    [InlineData(25f, -10f, 8f, 1.0f)]
    [InlineData(0f, 0f, 0f, 18.0f)]
    [InlineData(-4f, 6f, 2f, 0.1f)]
    public void FramingWorksForAnyScaleOrWorldOffset(float cx, float cy, float cz, float radius)
    {
        SdfModel model = new ModelBuilder().Add(new SphereShape(radius), new Vector3(cx, cy, cz), MaterialSlot.Armor).Build();
        OrthoCamera camera = CameraFraming.Fit(model, CameraAngle.ThreeQuarter, 48, 48, FrameMargins.Uniform(4));
        (Vector3 origin, Vector3 dir) = camera.RayFor(24, 24);
        Assert.True(model.IntersectBounds(origin, dir, camera.PixelWorldSize, out _, out _));
    }

    [Fact]
    public void InvalidMarginsThrowArgumentOutOfRange()
    {
        SdfModel model = new ModelBuilder().Add(new SphereShape(1f), Vector3.Zero, MaterialSlot.Armor).Build();
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            CameraFraming.Fit(model, CameraAngle.ThreeQuarter, 16, 16, new FrameMargins(10, 2, 10, 2)));
    }
}
