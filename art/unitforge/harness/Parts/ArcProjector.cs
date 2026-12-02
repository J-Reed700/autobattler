using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// An arc projector sleeved over a forearm like a cannon: a barrel from below the elbow to past the knuckles, swallowing
/// the fist and narrowing a little to the front, its rear sleeved in a <see cref="Cuff"/> of plate when set, bound with
/// bands and ending in a rimmed muzzle whose dark face carries three emitter prongs splayed round a flash, each tipped with
/// light; a frozen bolt leaps from the flash,
/// along the forearm's line, kinking irregularly and forking near its end. Drawn for the standard rig's left forearm and
/// mirrored onto a right one; <see cref="Rear"/> starts the sleeve at the elbow for the heavier gauntlet, a
/// <see cref="Spine"/> plates the top of the barrel, and a <see cref="Focus"/> ring can stand ahead of the muzzle.
/// </summary>
public sealed record ArcProjector : IPart
{
    /// <summary>The bolt's kinks as (along, up, across), in fractions of <see cref="Reach"/>.</summary>
    private static Vector3[] Bolt =>
        [new(0, 0, 0), new(0.1f, 0.08f, 0.02f), new(0.2f, 0.01f, -0.02f), new(0.4f, -0.08f, 0.03f), new(0.56f, 0.04f, -0.01f), new(0.68f, 0.01f, 0.02f), new(0.86f, 0.12f, 0f), new(1f, 0.05f, 0f)];

    /// <summary>The bolt's radius at each kink.</summary>
    private static float[] Core => [0.042f, 0.038f, 0.034f, 0.03f, 0.025f, 0.02f, 0.015f, 0.008f];

    /// <summary>The fork leaving the bolt's fifth kink, so its end splits in two.</summary>
    private static Vector3[] Branch => [new(0.56f, 0.04f, -0.01f), new(0.7f, -0.09f, 0.02f), new(0.84f, -0.07f, 0f), new(0.93f, -0.15f, 0f)];

    /// <summary>The sleeve's radius along its length, rear to muzzle, against <see cref="Radius"/>.</summary>
    private static float[] Swell => [0.95f, 1.06f, 1.02f, 0.94f, 0.9f];

    public string Arm { get; init; } = "forearm.R";

    /// <summary>Where the sleeve starts, as a distance along the forearm from the elbow.</summary>
    public float Rear { get; init; } = 0.07f;

    /// <summary>Where the muzzle stands, as a distance along the forearm from the elbow: past a big fist's knuckles.</summary>
    public float Muzzle { get; init; } = 0.46f;

    /// <summary>The sleeve's radius at the muzzle.</summary>
    public float Radius { get; init; } = 0.08f;

    /// <summary>How far the bolt leaps past the muzzle.</summary>
    public float Reach { get; init; } = 0.32f;

    public MaterialSlot Housing { get; init; } = MaterialSlot.Plate;

    public MaterialSlot Bands { get; init; } = MaterialSlot.Trim;

    /// <summary>The muzzle's face, behind the nubs: dark, so they burn.</summary>
    public MaterialSlot Face { get; init; } = MaterialSlot.Gunmetal;

    public MaterialSlot Glow { get; init; } = MaterialSlot.Energy;

    /// <summary>A plate sleeve over the rear two fifths of the barrel, when set, so the barrel looks worn rather than bolted on.</summary>
    public MaterialSlot? Cuff { get; init; }

    /// <summary>A plate along the top of the barrel, when set: the heavier gauntlet's.</summary>
    public MaterialSlot? Spine { get; init; }

    /// <summary>A thin hex ring standing square to the barrel just ahead of the muzzle, the bolt leaping through it, when set: a focusing lens.</summary>
    public MaterialSlot? Focus { get; init; }

    public void Attach(UnitBuild u)
    {
        Matrix4x4 side = Arm.EndsWith(".R", StringComparison.Ordinal) ? Mirror : Matrix4x4.Identity;
        Vector3 Along(float d) => Vector3.Transform(Gauntlets.Elbow + new Vector3(d, 0f, 0f), side);
        Vector3[] sleeve = [.. new[] { 0f, 0.15f, 0.5f, 0.92f, 1f }.Select(t => Along(float.Lerp(Rear, Muzzle, t)))];
        u.Rigid(Arm, Tube(Housing, sleeve, [.. Swell.Select(s => s * Radius)], 14), Id);
        if (Cuff is { } cuff) u.Rigid(Arm, Tube(cuff, [.. new[] { 0f, 0.15f, 0.4f }.Select(t => Along(float.Lerp(Rear, Muzzle, t) - 0.01f))], [.. Swell.Take(3).Select(s => s * Radius * 1.08f)], 14), Id);
        foreach (float t in new[] { 0.28f, 0.62f }) u.Rigid(Arm, Ring(Bands, Along(float.Lerp(Rear, Muzzle, t)), Along(Muzzle), Radius * 1.04f, 0.024f), Id);
        u.Rigid(Arm, Ring(Housing, Along(Muzzle - 0.03f), Along(Muzzle), Radius * 1.14f, 0.04f), Id);
        Vector3 ahead = Vector3.Normalize(Along(Muzzle + 1f) - Along(Muzzle));
        Matrix4x4 face = Matrix4x4.CreateFromQuaternion(Between(Vector3.UnitY, ahead)) * At(Along(Muzzle + 0.008f));
        u.Rigid(Arm, Cyl(Face, Radius * 0.88f, 0.012f, 14), face);
        for (int k = 0; k < 3; k++)
        {
            float a = (90f + (k * 120f)) * MathF.PI / 180f;
            Vector3 root = new(Radius * 0.6f * MathF.Cos(a), 0f, Radius * 0.6f * MathF.Sin(a)), tip = new(root.X * 1.7f, Radius * 0.55f, root.Z * 1.7f);
            u.Rigid(Arm, Tube(Bands, [root, tip], [Radius * 0.16f, Radius * 0.1f], 6), face);
            u.Rigid(Arm, Ball(Glow, Radius * 0.18f, 8), At(tip) * face);
        }
        u.Rigid(Arm, Ball(Glow, Radius * 0.32f, Radius * 0.14f, Radius * 0.32f, 10, 5), At(0, 0.012f, 0) * face);
        if (Focus is { } focus)
        {
            Matrix4x4 lens = Rot(90f, 0, 0) * At(0, Radius * 1.4f, 0) * face;
            foreach (Vector2[] quad in Polygons.Band(Polygons.Regular(6, Radius * 1.5f), Radius * 0.22f)) u.Rigid(Arm, Slab(focus, 0.02f, 0.005f, quad), lens);
        }
        if (Spine is { } spine)
        {
            Vector3 top = Top(u, sleeve);
            u.Rigid(Arm, Tube(spine, [.. sleeve.Skip(1).Take(3).Select(p => p + (top * Radius * 0.95f))], Radius * 0.42f, 8, 0.4f, top), Id);
        }
        Leap(u, side);
    }

    /// <summary>The side of the barrel facing up in the unit's stance, square to the barrel, as a bind-space direction.</summary>
    private Vector3 Top(UnitBuild u, Vector3[] sleeve)
    {
        Vector3 axis = Vector3.Normalize(sleeve[^1] - sleeve[0]), up = StanceSpace.Unposed(u, Arm, StanceSpace.Posed(u, Arm, sleeve[2]) + Vector3.UnitY) - sleeve[2];
        return Vector3.Normalize(up - (Vector3.Dot(up, axis) * axis));
    }

    /// <summary>A band round the sleeve at <paramref name="at"/>, <paramref name="wide"/> long toward <paramref name="toward"/>.</summary>
    private static Shape Ring(MaterialSlot slot, Vector3 at, Vector3 toward, float radius, float wide) =>
        Tube(slot, [at, at + (wide * Vector3.Normalize(toward - at))], radius, 14);

    /// <summary>The frozen bolt, laid out from the muzzle along the posed forearm's line.</summary>
    private void Leap(UnitBuild u, Matrix4x4 side)
    {
        Vector3 root = Vector3.Transform(Gauntlets.Elbow + new Vector3(Muzzle + (Radius * 0.75f), 0f, 0f), side);
        Vector3 elbow = StanceSpace.Posed(u, Arm, Vector3.Transform(Gauntlets.Elbow, side));
        Matrix4x4 frame = LimbFrame.Facing(u, Arm, root, StanceSpace.Posed(u, Arm, root) - elbow, Vector3.UnitY);
        u.Rigid(Arm, Tube(Glow, Laid(Bolt), Core, 6), frame);
        u.Rigid(Arm, Tube(Glow, Laid(Branch), [0.02f, 0.016f, 0.012f, 0.006f], 6), frame);
    }

    /// <summary>Kinks given as (along, up, across) laid out in a frame looking along the forearm.</summary>
    private Vector3[] Laid(Vector3[] kinks) => kinks.Select(p => new Vector3(p.Z, p.Y, p.X) * Reach).ToArray();
}
