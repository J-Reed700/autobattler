using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A swept delta-wing jet pack laid out in a head-aligned viewer frame behind the upper back: a central fuselage
/// spine, mirrored swept delta wings rising past the shoulders with trim stripes and optional wingtip lights, and twin
/// splayed afterburner cone nozzles clear of the ribcage and arms. Options add armoured wing-root plates and nozzle
/// cowls for an elite, and a centred swept vertical dorsal tail fin plus afterburner flames for a champion.
/// </summary>
public sealed record DeltaWingPack : IPart
{
    public string Bone { get; init; } = "spine.003";

    /// <summary>Height of the pack's centre in bind space.</summary>
    public float MountY { get; init; } = 1.38f;

    /// <summary>Distance behind the head's centreline along the camera sightline.</summary>
    public float Behind { get; init; } = 0.22f;

    /// <summary>Half-span of each delta wing from the midline, in metres.</summary>
    public float Span { get; init; } = 0.66f;

    /// <summary>Length of each afterburner nozzle.</summary>
    public float NozzleLength { get; init; } = 0.2f;

    public MaterialSlot Wing { get; init; } = MaterialSlot.Plate;

    public MaterialSlot Casing { get; init; } = MaterialSlot.Armor;

    public MaterialSlot Stripe { get; init; } = MaterialSlot.Trim;

    public MaterialSlot Nozzle { get; init; } = MaterialSlot.Gunmetal;

    public MaterialSlot Core { get; init; } = MaterialSlot.Energy;

    /// <summary>Optional armoured wing-root plates over the inner wings, for an elite.</summary>
    public MaterialSlot? RootPlate { get; init; }

    /// <summary>Optional armoured cowls round the afterburner nozzles, for an elite.</summary>
    public MaterialSlot? Cowl { get; init; }

    /// <summary>Optional glowing wingtip lights.</summary>
    public MaterialSlot? TipLight { get; init; }

    /// <summary>Height of the swept vertical tail fin rising between the wings, when > 0.</summary>
    public float TailFin { get; init; }

    /// <summary>Length of the flame spike below each afterburner mouth, when > 0.</summary>
    public float Flare { get; init; }

    public void Attach(UnitBuild u)
    {
        Matrix4x4 frame = CenteredFrame(u);
        u.Rigid(Bone, Box(Casing, 0.18f, 0.26f, 0.1f, 0.014f), frame);
        foreach (float side in new[] { -1f, 1f })
        {
            AttachWing(u, frame, side);
            AttachJet(u, frame, side);
        }
        if (TailFin > 0f) AttachTailFin(u, frame);
    }

    private Matrix4x4 CenteredFrame(UnitBuild u)
    {
        Vector3 across = ScreenPlane.Across(u), toward = ScreenPlane.Toward(u);
        Vector3 head = StanceSpace.Posed(u, "head", new Vector3(0f, 1.7f, 0f));
        Vector3 chest = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) * 0.5f;
        Vector3 mid = (head + chest) * 0.5f;
        float y = StanceSpace.Posed(u, Bone, new Vector3(0f, MountY, 0f)).Y;
        Vector3 origin = new Vector3(mid.X, y, mid.Z) - (toward * Behind);
        var world = new Matrix4x4(across.X, across.Y, across.Z, 0, 0, 1, 0, 0,
            toward.X, toward.Y, toward.Z, 0, origin.X, origin.Y, origin.Z, 1);
        return StanceSpace.Unposed(u, Bone, world);
    }

    private void AttachWing(UnitBuild u, Matrix4x4 frame, float side)
    {
        float x0 = 0.08f, x1 = Span;
        Vector2[] wing = [V(side * x0, 0.12f), V(side * x1, 0.19f), V(side * x1, 0.05f),
            V(side * (x0 + 0.16f), -0.14f), V(side * x0, -0.14f)];
        Vector2[] stripe = [V(side * (x0 + 0.04f), -0.06f), V(side * (x1 - 0.03f), 0.09f),
            V(side * (x1 - 0.02f), 0.05f), V(side * (x0 + 0.08f), -0.12f)];
        Matrix4x4 pose = Rot(0f, side * 14f, side * 6f) * At(0f, 0.01f, -0.02f) * frame;
        u.Rigid(Bone, Slab(Wing, 0.02f, 0.004f, side < 0f ? [.. wing.Reverse()] : wing), pose);
        u.Rigid(Bone, Slab(Stripe, 0.025f, 0.003f, side < 0f ? [.. stripe.Reverse()] : stripe), pose);
        if (RootPlate is { } root)
        {
            float rx = x0 + ((x1 - x0) * 0.44f);
            Vector2[] plate = [V(side * (x0 + 0.03f), 0.08f), V(side * rx, 0.12f),
                V(side * rx, -0.04f), V(side * (x0 + 0.03f), -0.11f)];
            u.Rigid(Bone, Slab(root, 0.032f, 0.005f, side < 0f ? [.. plate.Reverse()] : plate), pose);
        }
        if (TipLight is { } light)
            u.Rigid(Bone, Box(light, 0.036f, 0.12f, 0.028f, 0.005f), At(side * (x1 - 0.01f), 0.12f, 0f) * pose);
    }

    private void AttachJet(UnitBuild u, Matrix4x4 frame, float side)
    {
        Matrix4x4 jet = Rot(0f, 0f, side * 10f) * At(side * 0.38f, -0.03f, -0.02f) * frame;
        u.Rigid(Bone, Tube(Nozzle, [new(0, 0.05f, 0), new(0, -NozzleLength * 0.5f, 0), new(0, -NozzleLength, 0)],
            [0.046f, 0.038f, 0.064f], 10), jet);
        u.Rigid(Bone, Cyl(Core, 0.05f, 0.016f, 10), At(0f, -NozzleLength - 0.004f, 0f) * jet);
        if (Cowl is { } cowl) u.Rigid(Bone, Cyl(cowl, 0.058f, 0.11f, 8), At(0f, -0.03f, 0f) * jet);
        if (Flare > 0f)
            u.Rigid(Bone, Spike(Core, 0.044f, Flare, 8), Rot(0f, 0f, 180f) * At(0f, -NozzleLength + 0.01f, 0f) * jet);
    }

    private void AttachTailFin(UnitBuild u, Matrix4x4 frame)
    {
        float h = TailFin;
        Vector2[] fin = [V(-0.085f, 0f), V(0.085f, 0f), V(0.045f, h), V(0f, h + 0.04f), V(-0.045f, h)];
        Vector2[] trim = [V(-0.032f, 0.02f), V(0.032f, 0.02f), V(0.018f, h - 0.01f), V(0f, h + 0.015f), V(-0.018f,
            h - 0.01f)];
        Matrix4x4 pose = At(0f, 0.14f, -0.02f) * frame;
        u.Rigid(Bone, Slab(Casing, 0.034f, 0.006f, fin), pose);
        u.Rigid(Bone, Slab(Stripe, 0.038f, 0.004f, trim), pose);
    }
}
