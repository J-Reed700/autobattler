using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A sleek aerodynamic cyber-helmet covering the whole head down to the chin, with swept cheek contours, a collared
/// neck seal, and a smooth faceplate for a stamped visor (<see cref="Faces.Phantom"/>). Hide the head bone under it.
/// </summary>
public sealed record CyberHelm : IPart
{
    private static readonly Vector2 Plan = new(0.95f, 1.18f);

    private static Vector2[] ShellProfile =>
    [
        V(0.088f, 1.545f), V(0.106f, 1.60f), V(0.116f, 1.68f), V(0.112f, 1.755f),
        V(0.098f, 1.805f), V(0.068f, 1.835f), V(0.03f, 1.848f), V(0f, 1.85f),
    ];

    public Seat Seat { get; init; } = Seat.On("head");

    public MaterialSlot Armor { get; init; } = MaterialSlot.Armor;

    public MaterialSlot Plate { get; init; } = MaterialSlot.Plate;

    /// <summary>Optional crest/keel fin swept back over the crown.</summary>
    public bool Crest { get; init; } = true;

    /// <summary>Optional neon rim/accent along the temple or brow.</summary>
    public MaterialSlot? Accent { get; init; }

    public void Attach(UnitBuild u)
    {
        Seat.Rigid(u, Shape.Lathe(Armor, ShellProfile, 22, smoothProfile: true, radii: Plan), At(0, 0, 0.002f));
        // Cheek/ear pods to give the sleek cyber silhouette width at the temples.
        Seat.Pair(u, Box(Plate, 0.026f, 0.095f, 0.08f, 0.008f), Rot(12, 0, 0) * At(0.098f, 1.685f, -0.015f));
        if (Crest)
        {
            Vector3[] fin = [new(0, 1.78f, 0.085f), new(0, 1.842f, 0.02f), new(0, 1.855f, -0.07f),
                new(0, 1.825f, -0.145f)];
            Seat.Rigid(u, Tube(Plate, fin, [0.009f, 0.014f, 0.015f, 0.008f], 6, 0.55f, Vector3.UnitZ), Id);
        }
        if (Accent is { } glow)
        {
            Seat.Pair(u, Tube(glow, [new(0.088f, 1.69f, 0.055f), new(0.104f, 1.725f, -0.01f),
                new(0.095f, 1.745f, -0.085f)], 0.009f, 5), Id);
        }
        Seat.Face(u, new FaceMark(new Vector3(0, 1.695f, 0.118f), Vector3.UnitZ,
            Stamp.Mirrored(Stamp.Palette(), 0, ",")));
    }
}
