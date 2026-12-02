using System.Numerics;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// A bare human head for any man or woman of the roster: one smooth surface from chin to crown with a straight nose, small
/// ears and a bare neck, then a <see cref="HairCut"/> and a <see cref="BeardCut"/> laid over it as solid masses. The face is
/// left smooth on purpose; pin <see cref="Faces.Human"/> built from the same head to the same seat for its eyes, brows,
/// nose and mouth. Helms, hoods and hats sit over it as separate parts.
/// </summary>
public sealed record HumanHead : IPart
{
    public Seat Seat { get; init; } = Seat.On("head");

    public MaterialSlot Skin { get; init; } = MaterialSlot.Skin;

    /// <summary>The hair, and the beard unless <see cref="Whiskers"/> is set.</summary>
    public MaterialSlot Hair { get; init; } = MaterialSlot.Hair;

    /// <summary>A beard of a different colour from the hair (grey in a dark head of hair), when set.</summary>
    public MaterialSlot? Whiskers { get; init; }

    public HairCut Cut { get; init; } = HairCut.Crop;

    public BeardCut Beard { get; init; } = BeardCut.None;

    public Age Age { get; init; } = Age.Prime;

    /// <summary>A woman's head: a narrower jaw and a finer nose.</summary>
    public bool Female { get; init; }

    /// <summary>
    /// Skin for this head: a soft ramp whose top step lifts only a little, so the temple and cheekbone never flare into a
    /// pale blob that reads as an extra eye at token size.
    /// </summary>
    public static SurfaceStyle Flesh(string hex) =>
        new(PaletteRamp.Create(Rgb.FromHex(hex), new RampStyle(Steps: 5, ShadowDrop: 0.3f, HighlightLift: 0.1f, HueShiftDegrees: 18f, ChromaScale: 1f)), 0f, 8f, false);

    public void Attach(UnitBuild u)
    {
        float jaw = Female ? 0.86f : Age == Age.Young ? 0.93f : Age == Age.Old ? 0.95f : 1f;
        var skull = new HumanSkull(jaw);
        Seat.Rigid(u, Slices.Solid(Skin, skull.Slices()), Id);
        float nose = Female ? 0.8f : 1f;
        Seat.Rigid(u, Tube(Skin, [new(0, 1.712f, 0.074f), new(0, 1.69f, 0.087f), new(0, 1.679f, 0.088f)], [0.008f * nose, 0.01f * nose, 0.006f * nose], 6), Id);
        Seat.Pair(u, Ball(Skin, 0.011f, 0.021f, 0.015f, 8, 5), At(0.063f, 1.69f, -0.008f));
        Vector3[] neck = [new(0, 1.46f, -0.018f), new(0, 1.565f, -0.01f), new(0, 1.67f, 0.006f)];
        Seat.Beside("neck").Rigid(u, Tube(Skin, neck, [0.058f * jaw, 0.053f * jaw, 0.047f * jaw], 10), Id);
        new HumanHair(Seat, Hair, Cut, Age == Age.Old, skull).Attach(u);
        new HumanBeard(Seat, Whiskers ?? Hair, Beard, skull).Attach(u);
    }
}
