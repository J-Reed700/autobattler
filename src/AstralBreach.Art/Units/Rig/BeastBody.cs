using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Anatomy;
using PixelForge.Rigging;
using PixelForge.Sdf;

namespace AstralBreach.Art.Units.Rig;

/// <summary>
/// A stalking four-legged predator on a real quadruped skeleton: deep chest, tucked loin, digitigrade hind legs,
/// a wedge skull with lit eyes, then the faction's flair over the top: swept horns and a row of dorsal spines.
/// The Ossuary's beasts wear bone where others wear plate.
/// </summary>
public static class BeastBody
{
    private static QuadrupedPose Stalking { get; } = QuadrupedPose.Standing with { YawDegrees = 62f, Crouch = 0.35f, HeadPitchDegrees = -8f };

    public static void Build(ModelBuilder model, UnitArtProfile profile)
    {
        ArgumentNullException.ThrowIfNull(model);
        ArgumentNullException.ThrowIfNull(profile);
        float size = 1.3f + (0.35f * profile.Bulk) + (profile.IsBoss ? 0.28f : 0f);
        QuadrupedSkeleton skeleton = QuadrupedSkeleton.Solve(size, Stalking);
        QuadrupedSculptor.Sculpt(model, skeleton, (MaterialSlot.Hide, MaterialSlot.Armor));
        bool bone = profile.Faction == UnitFaction.Ossuary;
        Horns(model, skeleton, bone ? MaterialSlot.Bone : MaterialSlot.Trim);
        Spines(model, skeleton, bone ? MaterialSlot.Bone : MaterialSlot.Plate, 3 + (int)(profile.Seed % 2u));
    }

    private static void Horns(ModelBuilder model, QuadrupedSkeleton skeleton, MaterialSlot material)
    {
        float k = skeleton.Size;
        SculptBuilder head = skeleton.HeadFrame(model);
        foreach (float side in new[] { 1f, -1f })
        {
            var root = new Vector3(0.05f * side, 0.06f, -0.02f);
            head.SplineTube(root * k, new Vector3(0.1f * side, 0.12f, -0.1f) * k, new Vector3(0.08f * side, 0.2f, -0.22f) * k, 0.03f * k, 0.006f * k, material, 3);
        }
    }

    private static void Spines(ModelBuilder model, QuadrupedSkeleton skeleton, MaterialSlot material, int count)
    {
        float k = skeleton.Size;
        SculptBuilder body = skeleton.BodyFrame(model);
        for (int i = 0; i < count; i++)
        {
            float z = 0.3f - (i * 0.18f);
            float y = 0.2f - (i * 0.012f);
            body.Tube(new Vector3(0f, y - 0.03f, z) * k, new Vector3(0f, y + 0.1f, z - 0.1f) * k, 0.026f * k, 0.005f * k, material);
        }

        body.Sphere(new Vector3(0f, -0.05f, -0.8f) * k, 0.03f * k, MaterialSlot.Energy);
    }
}
