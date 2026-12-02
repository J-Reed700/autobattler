using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// The beard of a <see cref="HumanHead"/>: one mass laid over the skull from the sideburns down the jaw and over the chin,
/// its upper edge slanting from the ear to the corners of the mouth so the cheeks stay bare. Trimmed close, full and
/// spilling under the chin, or long to the chest. The moustache and the mouth are stamps in the head's face set.
/// </summary>
public sealed record HumanBeard(Seat Seat, MaterialSlot Hair, BeardCut Cut, HumanSkull Skull) : IPart
{
    /// <summary>A trimmed beard: (height, from°, to°, proud) round the skull from the middle of the face.</summary>
    private static (float Y, float From, float To, float Proud)[] Trim =>
    [
        (1.705f, 84f, 98f, 0.004f), (1.685f, 76f, 102f, 0.0045f), (1.665f, 55f, 108f, 0.005f), (1.648f, 30f, 112f, 0.005f),
        (1.632f, 0f, 118f, 0.006f), (1.61f, 0f, 125f, 0.006f), (1.6f, 0f, 135f, 0.005f), (1.592f, 0f, 140f, 0.003f),
    ];

    /// <summary>A full beard, standing well clear of the jaw and spilling under the chin.</summary>
    private static (float Y, float From, float To, float Proud)[] Bush =>
    [
        (1.708f, 82f, 100f, 0.005f), (1.688f, 72f, 106f, 0.006f), (1.668f, 50f, 112f, 0.008f), (1.65f, 25f, 118f, 0.01f),
        (1.635f, 0f, 122f, 0.012f), (1.615f, 0f, 128f, 0.014f), (1.6f, 0f, 140f, 0.016f), (1.585f, 0f, 150f, 0.018f),
        (1.565f, 0f, 160f, 0.014f), (1.552f, 0f, 170f, 0.006f),
    ];

    public void Attach(UnitBuild u)
    {
        if (Cut == BeardCut.None) return;
        Seat.Rigid(u, Slices.Solid(Hair, Skull.Banded(Cut == BeardCut.Short ? Trim : Bush)), Id);
        if (Cut != BeardCut.Long) return;
        Vector3[] fall = [new(0, 1.6f, 0.07f), new(0, 1.55f, 0.088f), new(0, 1.5f, 0.1f), new(0, 1.45f, 0.104f), new(0, 1.41f, 0.1f)];
        Seat.Rigid(u, Shape.Sweep(Hair, fall, [0.05f, 0.05f, 0.042f, 0.028f, 0.008f], [0.032f, 0.034f, 0.03f, 0.02f, 0.006f], 10, Vector3.UnitZ), Id);
    }
}
