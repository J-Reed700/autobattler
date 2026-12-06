using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A fitted plate bodice on the standard rig for a slim figure: a shell drawn in at the waist and swelling over the chest,
/// stopping under the collarbones so the robe shows above it, with a gilt band round its hem and a pointed stomacher
/// dipping from the hem over the belly, edged in gilt: one gold girdle with a point, which carries the rank at board size,
/// where a second band round the top only stacks parallel lines and a barrel breastplate turns a dancer into a knight.
/// The girdle is broad: a thin one breaks into gold specks along the robe's folds.
/// Bends with the spine.
/// </summary>
public sealed record Bodice : IPart
{
    private static string[] Torso => ["spine.003", "spine.002", "spine.001", "hips"];

    /// <summary>The plan's depth against its width (clears flaring robes and tabards on slim-waisted rigs).</summary>
    private static readonly Vector2 Plan = new(1f, 0.92f);

    /// <summary>The shell's fall as (radius, height), hem to top.</summary>
    private static Vector2[] Fall => [V(0.176f, 1.02f), V(0.172f, 1.1f), V(0.192f, 1.2f), V(0.214f, 1.3f), V(0.206f, 1.37f)];

    public MaterialSlot Plate { get; init; } = MaterialSlot.Armor;

    /// <summary>The band round the hem and the stomacher's edge.</summary>
    public MaterialSlot Trim { get; init; } = MaterialSlot.Trim;

    /// <summary>How far the stomacher's point dips below the hem at the front.</summary>
    public float Point { get; init; } = 0.11f;

    public void Attach(UnitBuild u)
    {
        const float T = 0.016f;
        var (clip, phase) = Posing.Stance(u);
        Matrix4x4 waist = u.Skin(clip, phase)[u.Rig["spine.001"]] * u.Turn(clip);
        Matrix4x4.Invert(waist, out Matrix4x4 invWaist);
        Vector3 toward = Vector3.Normalize(Vector3.TransformNormal(ScreenPlane.Toward(u), invWaist));
        float frontRad = MathF.Atan2(toward.Z / Plan.Y, toward.X / Plan.X);
        float startDeg = (frontRad * 180f / MathF.PI) - 180f;
        float Dip(float ang)
        {
            float d = MathF.Atan2(MathF.Sin(ang - frontRad), MathF.Cos(ang - frontRad));
            float t = MathF.Max(0f, 1f - (MathF.Abs(d) / (58f * MathF.PI / 180f)));
            return Point * t;
        }
        Vector2[] fall = Fall;
        Vector2[] plateShell =
        [
            fall[0] with { X = fall[0].X - T }, fall[0], .. fall[1..^1], fall[^1],
            fall[^1] with { X = fall[^1].X - T }, fall[0] with { X = fall[0].X - T },
        ];
        u.Soft(Shape.Lathe(Plate, plateShell, 28, smoothProfile: false, faceted: false, radii: Plan,
            sweepDegrees: 360f, startDegrees: startDeg,
            dipY: (k, ang) => k is 0 or 1 or 7 ? Dip(ang) : 0f), Id, Torso);
        Vector2 hem = fall[0];
        Vector2[] girdle =
        [
            V(hem.X - 0.008f, hem.Y - 0.026f), V(hem.X + 0.024f, hem.Y - 0.024f),
            V(hem.X + 0.024f, hem.Y + 0.024f), V(hem.X - 0.008f, hem.Y + 0.026f),
            V(hem.X - 0.008f, hem.Y - 0.026f),
        ];
        u.Soft(Shape.Lathe(Trim, girdle, 28, smoothProfile: false, faceted: false, radii: Plan,
            sweepDegrees: 360f, startDegrees: startDeg, dipY: (_, ang) => Dip(ang)), Id, Torso);
    }
}
