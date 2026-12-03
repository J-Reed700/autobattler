using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Anatomy;
using PixelForge.Passes;
using PixelForge.Rigging;
using PixelForge.Sdf;

namespace AstralBreach.Art.Units.Rig;

/// <summary>
/// A stalking four-legged predator on a <see cref="QuadrupedSkeleton"/> with varied stances (stalking, lunging,
/// howling, braced), patterned hide, curved Bézier horns, dorsal spines, and glowing eye stamps.
/// </summary>
public static class BeastBody
{
    private static QuadrupedPose Stalking { get; } = QuadrupedPose.Standing with { YawDegrees = 62f, Crouch = 0.35f, HeadPitchDegrees = -8f };

    public static void Build(ModelBuilder model, UnitArtProfile profile) =>
        BuildDetailed(model, profile, UnitArtCatalog.For(string.Empty, profile), [], []);

    public static void BuildDetailed(
        ModelBuilder model,
        UnitArtProfile profile,
        UnitArtRecipe recipe,
        List<PixelStamp> stamps,
        List<Vector3> joints)
    {
        ArgumentNullException.ThrowIfNull(model);
        ArgumentNullException.ThrowIfNull(profile);
        ArgumentNullException.ThrowIfNull(recipe);
        ArgumentNullException.ThrowIfNull(stamps);
        ArgumentNullException.ThrowIfNull(joints);
        float size = 1.3f + (0.35f * profile.Bulk) + (profile.IsBoss ? 0.28f : 0f);
        QuadrupedPose pose = (Math.Abs(recipe.PoseVariant) % 4) switch
        {
            1 => QuadrupedPose.Lunging,
            2 => QuadrupedPose.Howling,
            3 => QuadrupedPose.Braced,
            _ => Stalking,
        };
        QuadrupedSkeleton skeleton = QuadrupedSkeleton.Solve(size, pose);
        QuadrupedSculptor.Sculpt(model, skeleton, (MaterialSlot.Hide, MaterialSlot.Armor));
        bool bone = profile.Faction == UnitFaction.Ossuary;
        Horns(model, skeleton, bone ? MaterialSlot.Bone : MaterialSlot.Trim);
        Spines(model, skeleton, bone ? MaterialSlot.Bone : MaterialSlot.Plate, 3 + (int)(profile.Seed % 2u));

        float k = skeleton.Size;
        joints.AddRange([skeleton.Withers, skeleton.Hips, skeleton.Head, skeleton.Legs.FrontRight.Joint, skeleton.Legs.HindLeft.Thigh.Joint]);
    }

    private static void Horns(ModelBuilder model, QuadrupedSkeleton skeleton, MaterialSlot material)
    {
        float k = skeleton.Size;
        skeleton.HeadFrame(model).NewGroup()
            .Pair(new QuadraticBezierShape(Vector3.Zero, new Vector3(0.05f, 0.08f, -0.08f) * k, new Vector3(0.03f, 0.16f, -0.22f) * k, 0.03f * k, 0.006f * k), new Vector3(0.05f, 0.06f, -0.02f) * k, material);
    }

    private static void Spines(ModelBuilder model, QuadrupedSkeleton skeleton, MaterialSlot material, int count)
    {
        float k = skeleton.Size;
        SculptBuilder body = skeleton.BodyFrame(model).NewGroup();
        for (int i = 0; i < count; i++)
        {
            float z = 0.3f - (i * 0.18f);
            float y = 0.2f - (i * 0.012f);
            body.BezierTube(new Vector3(0f, y - 0.03f, z) * k, new Vector3(0f, y + 0.06f, z - 0.04f) * k, new Vector3(0f, y + 0.12f, z - 0.11f) * k, 0.026f * k, 0.005f * k, material);
        }

        body.Sphere(new Vector3(0f, -0.05f, -0.8f) * k, 0.03f * k, MaterialSlot.Energy);
    }
}
