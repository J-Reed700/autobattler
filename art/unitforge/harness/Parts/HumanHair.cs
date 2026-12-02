using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// The hair of a <see cref="HumanHead"/>: a cap laid over the skull whose hairline crosses the brow, dips at the temples and
/// runs behind the ears to the nape, plus whatever the cut adds: a fall to the collar, long hair down the back with a lock
/// either side of the face, or a knot at the back of the crown. A receding cap leaves the crown bare above a fringe that
/// runs round the back, for an old head.
/// </summary>
public sealed record HumanHair(Seat Seat, MaterialSlot Hair, HairCut Cut, bool Receding, HumanSkull Skull) : IPart
{
    /// <summary>A close crop, crown to nape: (height, from°, to°, proud) round the skull from the middle of the face.</summary>
    private static (float Y, float From, float To, float Proud)[] Crop =>
    [
        (1.809f, 0f, 180f, 0.004f), (1.757f, 0f, 180f, 0.004f), (1.745f, 28f, 180f, 0.004f), (1.728f, 58f, 180f, 0.0035f),
        (1.71f, 80f, 180f, 0.003f), (1.692f, 98f, 180f, 0.003f), (1.674f, 112f, 180f, 0.003f), (1.66f, 126f, 180f, 0.003f),
        (1.65f, 140f, 180f, 0.002f),
    ];

    /// <summary>A full head of hair over the ears, down to the jaw at the sides.</summary>
    private static (float Y, float From, float To, float Proud)[] Mane =>
    [
        (1.814f, 0f, 180f, 0.009f), (1.762f, 0f, 180f, 0.009f), (1.75f, 22f, 180f, 0.009f), (1.73f, 50f, 180f, 0.009f),
        (1.7f, 72f, 180f, 0.008f), (1.67f, 84f, 180f, 0.008f), (1.64f, 100f, 180f, 0.007f), (1.62f, 120f, 180f, 0.005f),
    ];

    public void Attach(UnitBuild u)
    {
        if (Cut == HairCut.Bald) return;
        var bands = (Cut is HairCut.Mane or HairCut.Long ? Mane : Crop).Select(Recede).ToArray();
        Seat.Rigid(u, Slices.Solid(Hair, Skull.Banded(bands, bands.Max(b => b.Proud))), Id);
        if (Cut is HairCut.Mane or HairCut.Long) Fall(u, Cut == HairCut.Long ? 1.4f : 1.57f);
        if (Cut == HairCut.Long) Locks(u);
        if (Cut == HairCut.Bun) Seat.Rigid(u, Ball(Hair, 0.034f, 0.031f, 0.031f, 10, 6), At(0, 1.79f, -0.07f));
    }

    /// <summary>On a receding head, the band pulled back from the brow, more the higher it sits, down to a fringe at the back.</summary>
    private (float Y, float From, float To, float Proud) Recede((float Y, float From, float To, float Proud) b) =>
        Receding && b.Y > 1.72f ? b with { From = MathF.Max(b.From, 70f + ((b.Y - 1.72f) / 0.09f * 40f)) } : b;

    /// <summary>Hair falling down the back of the neck from under the cap to <paramref name="end"/>.</summary>
    private void Fall(UnitBuild u, float end)
    {
        Vector3[] path = [new(0, 1.7f, -0.05f), new(0, 1.63f, -0.055f), new(0, float.Lerp(1.63f, end, 0.5f), -0.062f), new(0, end, -0.07f)];
        Seat.Rigid(u, Shape.Sweep(Hair, path, [0.06f, 0.058f, 0.056f, 0.046f], [0.022f, 0.018f, 0.015f, 0.008f], 12, Vector3.UnitZ), Id);
    }

    /// <summary>A flat lock either side of the face, from the temple down past the jaw onto the collarbone.</summary>
    private void Locks(UnitBuild u)
    {
        Vector3[] path = [new(0.066f, 1.73f, 0.02f), new(0.074f, 1.66f, 0.012f), new(0.072f, 1.58f, 0f), new(0.085f, 1.48f, -0.005f)];
        Seat.Pair(u, Tube(Hair, path, [0.015f, 0.018f, 0.017f, 0.01f], 7, 0.5f, Vector3.UnitX), Id);
    }
}
