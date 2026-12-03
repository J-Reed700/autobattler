using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A pair of long whip-like feeding proboscises lashing in dynamic S-curves from the forearms in the picture plane,
/// each ending in a flared sucker mouth with a glowing core. <see cref="Rings"/> adds bony rings along each whip for
/// an elite upgrade.
/// </summary>
public sealed record ProboscisWhips : IPart
{
    public MaterialSlot Flesh { get; init; } = MaterialSlot.Trim;

    public MaterialSlot Ring { get; init; } = MaterialSlot.Bone;

    public MaterialSlot Sucker { get; init; } = MaterialSlot.Energy;

    /// <summary>Scales whip thickness (above 1 for elite/champion).</summary>
    public float Girth { get; init; } = 1f;

    /// <summary>Scales how far each proboscis lashes out from the wrist.</summary>
    public float Reach { get; init; } = 1f;

    /// <summary>Adds bony rings along each whip (elite upgrade).</summary>
    public bool Rings { get; init; }

    public void Attach(UnitBuild u)
    {
        foreach (float side in new[] { 1f, -1f })
        {
            string hand = side > 0f ? "hand.L" : "hand.R";
            Whip(u, hand, side);
        }
    }

    /// <summary>One S-curved proboscis emerging from <paramref name="hand"/> in <see cref="ScreenPlane"/>.</summary>
    private void Whip(UnitBuild u, string hand, float side)
    {
        Matrix4x4 place = LimbFrame.FromStance(u, hand);
        Matrix4x4.Invert(place, out Matrix4x4 posed);
        Vector3 root = Vector3.Transform(u.Rig.Tail[u.Rig[hand]], posed);
        Vector3 across = ScreenPlane.Across(u) * side, toward = ScreenPlane.Toward(u);
        Vector3 p1 = root + (across * 0.16f * Reach) + new Vector3(0, -0.14f, 0) + (toward * 0.12f);
        Vector3 p2 = root + (across * 0.36f * Reach) + new Vector3(0, 0.02f, 0) + (toward * 0.22f);
        Vector3 p3 = root + (across * 0.44f * Reach) + new Vector3(0, 0.28f, 0) + (toward * 0.04f);
        Vector3[] path = new Curve(root, p1, p2, p3).Path(11);
        float baseR = 0.032f * Girth, tipR = 0.017f * Girth;
        float[] radii = [.. Enumerable.Range(0, path.Length).Select(k => float.Lerp(baseR, tipR,
            k / (path.Length - 1f)))];
        u.Rigid(hand, Tube(Flesh, path, radii, 8), place);
        SuckerTip(u, hand, place, path[^2], path[^1], tipR);
        if (Rings) BonyRings(u, hand, place, path, radii);
    }

    /// <summary>The flared lamprey sucker cup and glowing center at the end of a proboscis.</summary>
    private void SuckerTip(UnitBuild u, string hand, Matrix4x4 place, Vector3 prev, Vector3 tip, float tipR)
    {
        Vector3 dir = Vector3.Normalize(tip - prev);
        Matrix4x4 cup = Matrix4x4.CreateFromQuaternion(Between(Vector3.UnitY, dir)) * At(tip) * place;
        u.Rigid(hand, Shell(Flesh, [V(tipR * 0.9f, -0.01f), V(tipR * 2.2f, 0.04f)], 0.012f, 360f, null, 90f, 12), cup);
        u.Rigid(hand, Ball(Sucker, tipR * 1.55f, 8), At(0, 0.028f, 0) * cup);
    }

    /// <summary>Bony chitinous rings spaced along each whip.</summary>
    private void BonyRings(UnitBuild u, string hand, Matrix4x4 place, Vector3[] path, float[] radii)
    {
        foreach (int idx in new[] { 4, 7 })
        {
            Vector3 dir = Vector3.Normalize(path[idx + 1] - path[idx - 1]);
            Matrix4x4 at = Matrix4x4.CreateFromQuaternion(Between(Vector3.UnitY, dir)) * At(path[idx]) * place;
            u.Rigid(hand, Cyl(Ring, radii[idx] * 1.48f, 0.034f, 8), at);
        }
    }
}
