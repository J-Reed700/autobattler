using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// An inverted cast-iron crucible bowl with a flared gold rim band, glowing ember seam, radial bronze heat vanes, an
/// optional molten core with slag drips suspended beneath its open mouth, and an optional elite armour collar.
/// </summary>
public sealed record CrucibleBowl : IPart
{
    public Seat Seat { get; init; } = Seat.On("body");

    /// <summary>Height of the crucible rim in the seat's bind space.</summary>
    public required float Base { get; init; }

    /// <summary>Height from the rim to the crucible crown.</summary>
    public required float Height { get; init; }

    /// <summary>Outer radius of the crucible rim.</summary>
    public required float Radius { get; init; }

    /// <summary>Radial reach of the four heat vanes past the bowl wall.</summary>
    public float VaneReach { get; init; } = 0.14f;

    /// <summary>Height of the heat vanes.</summary>
    public float VaneHeight { get; init; } = 0.24f;

    /// <summary>Thickness of the heat vanes.</summary>
    public float VaneThick { get; init; } = 0.052f;

    /// <summary>Radius of the molten core suspended beneath the mouth, or 0 for none.</summary>
    public float CoreRadius { get; init; } = 0.16f;

    public MaterialSlot Iron { get; init; } = MaterialSlot.Plate;

    public MaterialSlot Trim { get; init; } = MaterialSlot.Trim;

    public MaterialSlot Vanes { get; init; } = MaterialSlot.Armor;

    public MaterialSlot Glow { get; init; } = MaterialSlot.Lava;

    public MaterialSlot Seam { get; init; } = MaterialSlot.Energy;

    /// <summary>Dark gunmetal backing for the front furnace slit-vents.</summary>
    public MaterialSlot Recess { get; init; } = MaterialSlot.Gunmetal;

    /// <summary>Stepped armour collar around the upper bowl on elite and champion tiers, when set.</summary>
    public MaterialSlot? Armour { get; init; }

    /// <summary>Compact brass apex vent-cap with a glowing ember eye on top when true.</summary>
    public bool ApexCap { get; init; }

    public void Attach(UnitBuild u)
    {
        Matrix4x4 at = At(0f, Base, 0f);
        Vector2[] bowl =
        [
            V(Radius * 0.48f, Height * 0.30f), V(Radius * 0.80f, Height * 0.06f),
            V(Radius * 0.98f, 0f), V(Radius * 1.03f, Height * 0.08f),
            V(Radius * 0.95f, Height * 0.22f), V(Radius * 0.86f, Height * 0.66f),
            V(Radius * 0.66f, Height * 0.92f), V(Radius * 0.40f, Height), V(0f, Height),
        ];
        Seat.Rigid(u, Shape.Lathe(Iron, bowl, 24, smoothProfile: true), at);
        Seat.Rigid(u, Shell(Trim, [V(Radius * 1.11f, Height * 0.01f), V(Radius * 1.10f, Height * 0.15f)],
            0.042f, 360f, null, 90f, 24), at);
        Seat.Rigid(u, Shell(Seam, [V(Radius * 1.05f, Height * 0.15f), V(Radius * 1.02f, Height * 0.23f)],
            0.036f, 360f, null, 90f, 24), at);
        Seat.Rigid(u, Shell(Trim, [V(Radius * 0.90f, Height * 0.62f), V(Radius * 0.86f, Height * 0.71f)],
            0.032f, 360f, null, 90f, 24), at);
        AttachVanes(u, at);
        AttachFrontVents(u);
        if (Armour is { } plate) AttachArmour(u, at, plate);
        if (ApexCap) AttachApexCap(u, at);
        if (CoreRadius > 0f) AttachCore(u);
    }

    private void AttachVanes(UnitBuild u, Matrix4x4 at)
    {
        float y0 = Height * 0.24f, y1 = y0 + VaneHeight;
        float r0 = Radius * 0.78f, r1 = Radius * 0.96f + VaneReach, r2 = Radius * 0.74f + (VaneReach * 0.82f);
        Shape fin = Slab(Vanes, VaneThick, MathF.Min(VaneThick * 0.22f, 0.01f),
            V(r0, y0), V(r1, y0 + 0.02f), V(r1 * 0.96f, y0 + (VaneHeight * 0.45f)),
            V(r2, y1), V(Radius * 0.66f, y1));
        foreach (float offset in new[] { 56f, -56f, 126f, -126f })
        {
            float a = (Faceted.Viewer + offset) * MathF.PI / 180f;
            Seat.Rigid(u, fin, Matrix4x4.CreateRotationY(-a) * at);
        }
    }

    private void AttachFrontVents(UnitBuild u)
    {
        Vector3 seatOrigin = Vector3.Transform(new Vector3(0f, Base, 0f), Seat.Move);
        Matrix4x4 frame = ViewerFrame.On(u, Seat.Bone, seatOrigin);
        float ventY = Height * 0.40f, ventZ = Radius * 0.92f, ventH = Height * 0.23f;
        Matrix4x4 panel = Rot(-10f, 0f, 0f) * At(0f, ventY, ventZ) * frame;
        u.Rigid(Seat.Bone, Box(Trim, Radius * 0.66f, ventH + 0.044f, 0.032f, 0.008f), panel);
        u.Rigid(Seat.Bone, Box(Recess, Radius * 0.56f, ventH + 0.018f, 0.036f, 0.006f), At(0f, 0f, 0.004f) * panel);
        Shape slit = Box(Glow, 0.030f, ventH * 0.88f, 0.040f, 0.005f);
        u.Rigid(Seat.Bone, slit, At(0f, 0f, 0.008f) * panel);
        Symmetry.Pair(u, Seat.Bone, slit, At(Radius * 0.17f, 0f, 0.008f) * Rot(-10f, 0f, 0f)
            * At(0f, ventY, ventZ), frame);
    }

    private void AttachArmour(UnitBuild u, Matrix4x4 at, MaterialSlot plate)
    {
        Seat.Rigid(u, Shell(plate, [V(Radius * 0.94f, Height * 0.60f), V(Radius * 0.87f, Height * 0.81f)],
            0.046f, 360f, null, 90f, 20), at);
        Seat.Rigid(u, Shell(Trim, [V(Radius * 0.89f, Height * 0.81f), V(Radius * 0.83f, Height * 0.90f)],
            0.034f, 360f, null, 90f, 20), at);
    }

    private void AttachApexCap(UnitBuild u, Matrix4x4 at)
    {
        float capR = Radius * 0.30f, capH = Height * 0.14f;
        Seat.Rigid(u, Cyl(Trim, capR, capH, 12, 0.008f), At(0f, Height + (capH * 0.32f), 0f) * at);
        Seat.Rigid(u, Cyl(Iron, capR * 0.78f, capH * 0.55f, 12, 0.006f),
            At(0f, Height + (capH * 0.82f), 0f) * at);
        Seat.Rigid(u, Ball(Glow, capR * 0.44f, capH * 0.48f, capR * 0.44f, 10, 6),
            At(0f, Height + (capH * 1.05f), 0f) * at);
    }

    private void AttachCore(UnitBuild u)
    {
        Vector3 seatOrigin = Vector3.Transform(new Vector3(0f, Base, 0f), Seat.Move);
        Matrix4x4 frame = ViewerFrame.On(u, Seat.Bone, seatOrigin);
        Vector3 coreAt = new(0f, -CoreRadius * 0.36f, 0f);
        u.Rigid(Seat.Bone, Ball(Glow, CoreRadius, CoreRadius * 1.04f, CoreRadius, 14, 8), At(coreAt) * frame);
        Vector2[] plume =
        [
            V(0f, -CoreRadius * 0.45f),
            V(CoreRadius * 0.52f, -CoreRadius * 0.55f),
            V(CoreRadius * 0.36f, -CoreRadius * 1.15f),
            V(CoreRadius * 0.14f, -CoreRadius * 1.70f),
            V(0f, -CoreRadius * 1.88f),
        ];
        u.Rigid(Seat.Bone, Shape.Lathe(Glow, plume, 12, smoothProfile: true), At(coreAt) * frame);
        float dripX = CoreRadius * 0.44f;
        Vector3[] drip =
        [
            coreAt + new Vector3(dripX, -CoreRadius * 0.52f, 0.01f),
            coreAt + new Vector3(dripX * 1.04f, -CoreRadius * 1.02f, 0.01f),
            coreAt + new Vector3(dripX * 0.90f, -CoreRadius * 1.48f, 0.005f),
        ];
        Symmetry.Pair(u, Seat.Bone, Tube(Glow, drip, [0.040f, 0.030f, 0.015f], 7), Id, frame);
    }
}
