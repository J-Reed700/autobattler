using System.Numerics;
using PixelForge.Passes;

namespace PixelForge.Tests;

/// <summary>
/// Verifies that pixel-mirrored face stamps, parameterized <see cref="EyeSpec"/> stamps, and all built-in
/// <see cref="StampLibrary"/> facial stamps obey exact horizontal mirror symmetry around their center.
/// </summary>
public sealed class MirroredStampTests
{
    public static TheoryData<string, Func<Vector3, PixelStamp>> FaceStamps() => new()
    {
        { nameof(StampLibrary.SternEyes), StampLibrary.SternEyes },
        { nameof(StampLibrary.FierceEyes), StampLibrary.FierceEyes },
        { nameof(StampLibrary.ArcaneEyes), StampLibrary.ArcaneEyes },
        { nameof(StampLibrary.ScarredEyes), StampLibrary.ScarredEyes },
        { nameof(StampLibrary.VisorSlit), StampLibrary.VisorSlit },
        { nameof(StampLibrary.SkullSockets), StampLibrary.SkullSockets },
        { nameof(StampLibrary.BeastEyes), StampLibrary.BeastEyes },
        { nameof(StampLibrary.SpiderEyes), StampLibrary.SpiderEyes },
    };

    [Theory]
    [MemberData(nameof(FaceStamps))]
    public void BuiltInFaceStampsAreStrictlyHorizontallySymmetric(string _, Func<Vector3, PixelStamp> build)
    {
        PixelStamp stamp = build(Vector3.UnitZ);
        Assert.True(stamp.Symmetric);
        AssertMirrorSymmetry(stamp);
    }

    [Theory]
    [InlineData(1, 1, 1, false, false, 0)]
    [InlineData(2, 2, 3, true, true, 1)]
    [InlineData(2, 2, 2, true, false, 2)]
    [InlineData(3, 1, 3, false, true, 0)]
    public void EyeSpecProducesCenteredSymmetricGrid(
        int eyeWidth,
        int eyeHeight,
        int interEyeGap,
        bool showBrow,
        bool visorBridge,
        int mouthWidth)
    {
        var spec = new EyeSpec
        {
            EyeWidth = eyeWidth,
            EyeHeight = eyeHeight,
            InterEyeGap = interEyeGap,
            ShowBrow = showBrow,
            AngledBrow = showBrow,
            VisorBridge = visorBridge,
            MouthWidth = mouthWidth,
        };
        PixelStamp stamp = PixelStamp.FromEyes(Vector3.Zero, spec);
        Assert.True(stamp.Symmetric);
        Assert.Equal((2 * eyeWidth) + interEyeGap, stamp.Width);
        AssertMirrorSymmetry(stamp);
    }

    [Fact]
    public void FromMirroredHalfMirrorsRowsWithOptionalCenterColumn()
    {
        PixelStamp even = PixelStamp.FromMirroredHalf(Vector3.Zero, [".E", "EH"]);
        Assert.Equal(4, even.Width);
        AssertMirrorSymmetry(even);

        PixelStamp odd = PixelStamp.FromMirroredHalf(Vector3.Zero, ["#E"], centerColumn: "H");
        Assert.Equal(5, odd.Width);
        AssertMirrorSymmetry(odd);
        Assert.Equal(StampCell.Ink, odd.Cells[0]);
        Assert.Equal(StampCell.Emissive, odd.Cells[1]);
        Assert.Equal(StampCell.Highlight, odd.Cells[2]);
    }

    private static void AssertMirrorSymmetry(PixelStamp stamp)
    {
        for (int y = 0; y < stamp.Height; y++)
        {
            for (int x = 0; x < stamp.Width; x++)
            {
                StampCell left = stamp.Cells[(y * stamp.Width) + x];
                StampCell right = stamp.Cells[(y * stamp.Width) + (stamp.Width - 1 - x)];
                Assert.Equal(left, right);
            }
        }
    }
}
