using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A heavy curved salvage bulldozer blade mounted outboard of <see cref="Bone"/> on a mechanical forearm cuff and
/// twin hydraulic bracket arms so the blade never fuses into the torso: a C-curved plow plate with clean proud
/// gold-and-ink hazard stripes, side backing frame, and optional bolted plow teeth and gilded edge reinforcement
/// for elite and champion tiers.
/// </summary>
public sealed record BulldozerBlade : IPart
{
    /// <summary>Forearm bone the mechanical cuff and blade mount onto.</summary>
    public string Bone { get; init; } = "forearm.L";

    /// <summary>Vertical height of the curved blade, in metres.</summary>
    public float Height { get; init; } = 0.56f;

    /// <summary>Width of the blade face across its span, in metres.</summary>
    public float Width { get; init; } = 0.3f;

    /// <summary>Overall scale multiplier.</summary>
    public float Size { get; init; } = 1f;

    /// <summary>Primary curved blade material.</summary>
    public MaterialSlot Blade { get; init; } = MaterialSlot.Armor;

    /// <summary>Mechanical forearm cuff and mounting bracket material.</summary>
    public MaterialSlot Cuff { get; init; } = MaterialSlot.Gunmetal;

    /// <summary>Hazard stripe gold band material.</summary>
    public MaterialSlot Trim { get; init; } = MaterialSlot.Trim;

    /// <summary>Dark ink alternating bands for the hazard stripes.</summary>
    public MaterialSlot Dark { get; init; } = MaterialSlot.Abyss;

    /// <summary>Optional bolted plow teeth / heavy reinforcement edge (elite/champion upgrade).</summary>
    public MaterialSlot? Teeth { get; init; }

    /// <summary>Optional gilded outer rim cap (champion upgrade).</summary>
    public MaterialSlot? Gilt { get; init; }

    public void Attach(UnitBuild u)
    {
        float s = Size, h = Height * s, w = Width * s;
        Vector3 elbow = u.Rig.Head[u.Rig[Bone]];
        Vector3 wrist = u.Rig.Tail[u.Rig[Bone]];
        Vector3 mid = Vector3.Lerp(elbow, wrist, 0.52f);
        Vector3 along = Vector3.Normalize(wrist - elbow);
        Vector3 refZ = MathF.Abs(along.Z) > 0.85f ? Vector3.UnitX : Vector3.UnitZ;
        Vector3 front = Vector3.Normalize(refZ - (Vector3.Dot(refZ, along) * along));
        Vector3 side = Vector3.Cross(along, front);
        var armFrame = new Matrix4x4(
            side.X, side.Y, side.Z, 0f,
            along.X, along.Y, along.Z, 0f,
            front.X, front.Y, front.Z, 0f,
            elbow.X, elbow.Y, elbow.Z, 1f);
        float len = Vector3.Distance(elbow, wrist);
        u.Rigid(Bone, Cyl(Cuff, 0.07f, len * 0.62f, 10), At(0f, len * 0.5f, 0f) * armFrame);
        u.Rigid(Bone, Cyl(Trim, 0.076f, 0.032f, 10), At(0f, len * 0.26f, 0f) * armFrame);
        u.Rigid(Bone, Cyl(Trim, 0.076f, 0.032f, 10), At(0f, len * 0.72f, 0f) * armFrame);

        Vector3 across = ScreenPlane.Across(u);
        Vector3 toward = ScreenPlane.Toward(u);
        Vector3 mount = StanceSpace.Posed(u, Bone, mid) + (across * 0.175f) + (toward * 0.05f);
        Matrix4x4 bladeFrame = Rot(0f, 24f, 0f) * StanceSpace.Unposed(u, Bone, new Matrix4x4(
            across.X, across.Y, across.Z, 0f,
            0f, 1f, 0f, 0f,
            toward.X, toward.Y, toward.Z, 0f,
            mount.X, mount.Y, mount.Z, 1f));

        foreach (float dy in new[] { -0.09f * s, 0.09f * s })
        {
            Vector3 p0 = StanceSpace.Posed(u, Bone, mid) + new Vector3(0f, dy * 0.45f, 0f);
            Vector3 p1 = mount + new Vector3(0f, dy, 0f);
            u.Rigid(Bone, Tube(Cuff, StanceSpace.Unposed(u, Bone, [p0, p1]), 0.025f * s, 8), Id);
        }

        AttachPlow(u, bladeFrame, s, h, w);
    }

    private void AttachPlow(UnitBuild u, Matrix4x4 frame, float s, float h, float w)
    {
        float halfH = h * 0.5f;
        Vector2[] curve =
        [
            V(-0.045f * s, -halfH),
            V(0.06f * s, -halfH * 0.84f),
            V(0.09f * s, -halfH * 0.35f),
            V(0.085f * s, halfH * 0.35f),
            V(0.05f * s, halfH * 0.85f),
            V(-0.045f * s, halfH),
            V(-0.09f * s, halfH * 0.76f),
            V(-0.06f * s, 0f),
            V(-0.09f * s, -halfH * 0.76f),
        ];
        Matrix4x4 side = Rot(0f, 90f, 0f) * frame;
        u.Rigid(Bone, Slab(Blade, w, 0.012f, curve), side);
        u.Rigid(Bone, Box(Cuff, w * 0.88f, h * 0.42f, 0.06f * s, 0.01f),
            At(-0.02f * s, 0f, -0.035f * s) * frame);

        // Clean proud alternating gold / dark-ink hazard stripe collar near the bottom plow lip.
        for (int k = -1; k <= 1; k++)
        {
            MaterialSlot stripe = (k & 1) == 0 ? Trim : Dark;
            u.Rigid(Bone, Box(stripe, w * 0.32f, 0.066f * s, 0.064f * s, 0.008f),
                At(k * w * 0.32f, -halfH * 0.56f, 0.092f * s) * frame);
        }
        AttachPlowUpgrades(u, frame, s, halfH, w);
    }

    private void AttachPlowUpgrades(UnitBuild u, Matrix4x4 frame, float s, float halfH, float w)
    {
        if (Teeth is { } teeth)
        {
            for (int k = -1; k <= 1; k++)
            {
                u.Rigid(Bone, Spike(teeth, 0.042f * s, 0.12f * s, 4).Moved(Rot(110f)),
                    At(k * w * 0.31f, -halfH * 0.88f, 0.078f * s) * frame);
            }
            u.Rigid(Bone, Box(teeth, w + (0.04f * s), 0.075f * s, 0.08f * s, 0.012f),
                At(0f, halfH * 0.84f, 0.055f * s) * frame);
        }
        if (Gilt is { } gilt)
        {
            u.Rigid(Bone, Box(gilt, w + (0.05f * s), 0.05f * s, 0.052f * s, 0.008f),
                At(0f, 0f, 0.088f * s) * frame);
        }
    }
}
