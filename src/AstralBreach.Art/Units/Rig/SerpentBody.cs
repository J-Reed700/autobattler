using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Anatomy;
using PixelForge.Passes;
using PixelForge.Rigging;
using PixelForge.Sdf;

namespace AstralBreach.Art.Units.Rig;

/// <summary>
/// A serpent coiled on the plinth and rearing toward the viewer along a <see cref="SerpentSkeleton"/> spine.
/// Machine factions get banded hull segments with glowing seams; organic serpents get patterned hide and Bézier horns.
/// </summary>
public static class SerpentBody
{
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
        float s = profile.IsBoss ? 1.3f : 0.85f;
        bool machine = profile.Faction is UnitFaction.Kinetic or UnitFaction.Forge or UnitFaction.Aegis;
        SerpentPose pose = (Math.Abs(recipe.PoseVariant) % 3) switch
        {
            1 => SerpentPose.StrikeArch,
            2 => SerpentPose.HoverCoil,
            _ => SerpentPose.CoiledRear,
        };
        SerpentSkeleton skeleton = SerpentSkeleton.Solve(s, pose);
        SurfacePattern pattern = machine ? SurfacePattern.PanelLines(1.1f) : SurfacePattern.Scales(1.0f);
        SculptBuilder body = skeleton.BodyFrame(model).NewGroup().WithPattern(pattern);

        for (int i = 1; i < skeleton.Stations.Length; i++)
        {
            AddSegment(body, skeleton.Stations[i - 1], skeleton.Stations[i], machine, i);
        }

        AddHead(skeleton, model, s, machine);
        joints.AddRange([skeleton.Stations[0].Position, skeleton.Stations[skeleton.Stations.Length / 2].Position, skeleton.HeadPosition]);
    }

    private static void AddSegment(SculptBuilder body, SpineStation prev, SpineStation cur, bool machine, int index)
    {
        Quaternion along = Rotations.AimY(cur.Tangent);
        body.Add(
            new RoundConeShape(prev.Position, cur.Position, prev.Radius * 1.03f, cur.Radius),
            Vector3.Zero,
            machine ? MaterialSlot.Armor : MaterialSlot.Hide,
            null,
            machine ? 0f : cur.Radius * 0.5f);
        if (machine)
        {
            body.WithPattern(null)
                .Torus(cur.Position, cur.Radius * 0.98f, cur.Radius * 0.14f, index % 3 == 0 ? MaterialSlot.Energy : MaterialSlot.Gunmetal, along);
        }

        if (index % 2 == 0)
        {
            var scute = new TaperedBoxShape(new Vector3(cur.Radius * 0.18f, cur.Radius * 0.5f, cur.Radius * 0.55f), 0.3f, cur.Radius * 0.08f);
            body.Add(scute, cur.Position + (cur.Up * cur.Radius * 1.05f), machine ? MaterialSlot.Plate : MaterialSlot.Bone, Quaternion.CreateFromRotationMatrix(Matrix4x4.CreateWorld(Vector3.Zero, cur.Tangent, cur.Up)));
        }
    }

    private static void AddHead(SerpentSkeleton skeleton, ModelBuilder model, float s, bool machine)
    {
        MaterialSlot skull = machine ? MaterialSlot.Plate : MaterialSlot.Bone;
        Vector3 neck = skeleton.Stations[^2].Position;
        var sHead = new SculptBuilder(model).NewGroup();
        sHead.Tube(neck, skeleton.HeadPosition, 0.17f * s, 0.15f * s, machine ? MaterialSlot.Armor : MaterialSlot.Hide, 0.05f * s)
             .Tube(skeleton.HeadPosition, skeleton.HeadPosition + (new Vector3(0.04f, 0.02f, 0.34f) * s), 0.14f * s, 0.07f * s, skull)
             .Tube(skeleton.HeadPosition + (new Vector3(0f, -0.12f, 0.02f) * s), skeleton.HeadPosition + (new Vector3(0.03f, -0.3f, 0.26f) * s), 0.09f * s, 0.045f * s, MaterialSlot.Gunmetal)
             .Sphere(skeleton.MawSocket, 0.085f * s, MaterialSlot.Energy);

        skeleton.HeadFrame(model).NewGroup()
            .Pair(new SphereShape(0.035f * s), new Vector3(0.1f, 0.06f, 0.17f) * s, MaterialSlot.Energy)
            .Pair(new QuadraticBezierShape(Vector3.Zero, new Vector3(0.08f, 0.16f, -0.12f) * s, new Vector3(0.16f, 0.28f, -0.32f) * s, 0.048f * s, 0.008f * s), new Vector3(0.09f, 0.1f, -0.02f) * s, MaterialSlot.Trim)
            .BezierTube(new Vector3(0f, 0.12f, 0f) * s, new Vector3(0f, 0.22f, -0.10f) * s, new Vector3(0f, 0.34f, -0.26f) * s, 0.048f * s, 0.008f * s, MaterialSlot.Trim)
            .Pair(new TaperedBoxShape(new Vector3(0.012f, 0.16f, 0.12f) * s, 0.25f, 0.005f), new Vector3(0.17f, -0.02f, -0.08f) * s, MaterialSlot.Plate, Rotations.AboutZ(-55f));
    }
}
