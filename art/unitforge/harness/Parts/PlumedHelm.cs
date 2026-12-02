using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// An open-faced helm: a round bowl banded at the brow, cheek guards hanging either side of the face, a flared guard over
/// the nape, and a plume rising tall from a ridge on the crown and arching back over the nape, all symmetric about the
/// head's midplane. Drawn to fit a young <see cref="HumanHead"/>, leaving its face open from brow to chin.
/// </summary>
public sealed record PlumedHelm : IPart
{
    /// <summary>The helm is deeper front to back than it is wide.</summary>
    private static readonly Vector2 Plan = new(1f, 1.1f);

    /// <summary>The bowl's rim, just above the brows.</summary>
    private const float Rim = 1.738f;

    public Seat Seat { get; init; } = Seat.On("head");

    public MaterialSlot Metal { get; init; } = MaterialSlot.Plate;

    /// <summary>The brow band and the crest ridge.</summary>
    public MaterialSlot Trim { get; init; } = MaterialSlot.Trim;

    public MaterialSlot Plume { get; init; } = MaterialSlot.Trim;

    public void Attach(UnitBuild u)
    {
        Seat.Rigid(u, Dome(Metal, 0.084f, 0.1f, ellipse: Plan, seg: 20), At(0, Rim, 0));
        Seat.Rigid(u, Shell(Trim, [V(0.086f, Rim - 0.004f), V(0.087f, Rim + 0.014f)], 0.012f, 360f, Plan, 90f, 20), Id);
        Seat.Pair(u, Shell(Metal, [V(0.078f, 1.622f), V(0.086f, 1.66f), V(0.088f, 1.7f), V(0.087f, Rim + 0.004f)], 0.01f, 58f, Plan, 28f, 10), Id);
        Seat.Rigid(u, Shell(Metal, [V(0.098f, 1.64f), V(0.092f, 1.69f), V(0.088f, Rim + 0.004f)], 0.01f, 150f, Plan, 270f, 14), Id);
        Seat.Rigid(u, Tube(Trim, [new(0, 1.826f, 0.05f), new(0, 1.842f, 0f), new(0, 1.83f, -0.06f)], 0.012f, 6, 0.6f, Vector3.UnitX), Id);
        Plumes(u);
    }

    /// <summary>
    /// The plume: a crest in the head's midplane rising tall off the ridge, so it stands up over the helm seen from the
    /// front, then arching back over the nape and tapering to a point.
    /// </summary>
    private void Plumes(UnitBuild u)
    {
        Vector3[] sweep = [new(0, 1.83f, 0.05f), new(0, 1.875f, 0.03f), new(0, 1.91f, -0.01f), new(0, 1.925f, -0.07f), new(0, 1.91f, -0.14f), new(0, 1.87f, -0.2f), new(0, 1.81f, -0.24f)];
        float[] wide = [0.014f, 0.026f, 0.03f, 0.03f, 0.026f, 0.016f, 0.004f];
        float[] tall = [0.014f, 0.034f, 0.042f, 0.04f, 0.032f, 0.02f, 0.004f];
        Seat.Rigid(u, Shape.Sweep(Plume, sweep, wide, tall, 10, Vector3.UnitY), Id);
    }
}
