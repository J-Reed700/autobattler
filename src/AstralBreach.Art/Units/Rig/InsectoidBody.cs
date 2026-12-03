using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Anatomy;
using PixelForge.Passes;
using PixelForge.Rigging;
using PixelForge.Sdf;

namespace AstralBreach.Art.Units.Rig;

/// <summary>
/// Six-legged arachnid/mantis crawler built on an <see cref="ArachnidSkeleton"/> with sculpted carapace,
/// patterned abdomen, wide M-arched IK legs, smooth Bézier mandibles, and swept scythe forelimbs for reavers.
/// </summary>
public static class InsectoidBody
{
    public static void Build(ModelBuilder model, UnitArtProfile profile, InsectRole role) =>
        BuildDetailed(model, profile, role, UnitArtCatalog.For(string.Empty, profile), [], []);

    public static void BuildDetailed(
        ModelBuilder model,
        UnitArtProfile profile,
        InsectRole role,
        UnitArtRecipe recipe,
        List<PixelStamp> stamps,
        List<Vector3> joints)
    {
        ArgumentNullException.ThrowIfNull(model);
        ArgumentNullException.ThrowIfNull(profile);
        ArgumentNullException.ThrowIfNull(recipe);
        ArgumentNullException.ThrowIfNull(stamps);
        ArgumentNullException.ThrowIfNull(joints);
        float abdomenMult = role == InsectRole.Brood ? 1.42f : role == InsectRole.Spitter ? 1.22f : 1f;
        ArachnidPose pose = (Math.Abs(recipe.PoseVariant) % 3) switch
        {
            1 => ArachnidPose.Rearing,
            2 => ArachnidPose.BroodHunched,
            _ => ArachnidPose.Prowl,
        };
        ArachnidSkeleton skeleton = ArachnidSkeleton.Solve(abdomenMult, pose);
        SurfacePattern? pattern = UnitArtCatalog.ToSurfacePattern(recipe.Pattern);
        float totalAb = abdomenMult * pose.AbdomenScale;

        skeleton.ThoraxFrame(model).NewGroup().WithPattern(pattern)
            .Ellipsoid(Vector3.Zero, new Vector3(0.19f, 0.13f, 0.24f), MaterialSlot.Armor)
            .Extrude(new Vector3(0f, 0.10f, -0.08f), RigProfiles.MantisCarapace, 0.045f, MaterialSlot.Plate, 0.015f, Rotations.AboutX(82f));
        skeleton.AbdomenFrame(model).NewGroup().WithPattern(pattern)
            .Ellipsoid(Vector3.Zero, new Vector3(0.22f, 0.19f, 0.32f) * totalAb, MaterialSlot.Hide, null, 0.06f)
            .WithPattern(null)
            .Extrude(new Vector3(0f, 0.16f * totalAb, 0.04f * totalAb), RigProfiles.MantisCarapace, 0.04f * totalAb, MaterialSlot.Plate, 0.012f, Rotations.AboutX(86f));

        AddAbdomenGlow(skeleton.AbdomenFrame(model), totalAb, role);
        AddLegs(model, skeleton);
        SculptBuilder head = skeleton.HeadFrame(model);
        AddHead(head);
        stamps.Add(StampLibrary.SpiderEyes(head.ToWorld(new Vector3(0f, 0.03f, 0.14f))));
        if (role == InsectRole.Reaver)
        {
            AddReaverScythes(model, skeleton);
        }

        joints.AddRange([skeleton.Thorax, skeleton.Abdomen, skeleton.Head]);
    }

    private static void AddReaverScythes(ModelBuilder model, ArachnidSkeleton skeleton)
    {
        var baseBlade = new PolygonExtrudeShape(RigProfiles.MantisScytheBlade, 0.016f, 0.005f);
        Limb[] arms = [skeleton.RightScytheArm, skeleton.LeftScytheArm];
        for (int i = 0; i < 2; i++)
        {
            float side = i == 0 ? 1f : -1f;
            Limb arm = arms[i];
            ISdfShape blade = side < 0f ? baseBlade.MirroredX() : baseBlade;
            new SculptBuilder(model).NewGroup()
                .Tube(arm.Root, arm.Joint, 0.055f, 0.045f, MaterialSlot.Armor)
                .Tube(arm.Joint, arm.End, 0.048f, 0.036f, MaterialSlot.Plate)
                .Add(blade, arm.End, MaterialSlot.Bone, skeleton.Facing * Rotations.Euler(0f, side * -75f, 0f));
        }
    }

    private static void AddAbdomenGlow(SculptBuilder ab, float abdomen, InsectRole role)
    {
        int pairs = role == InsectRole.Hunter ? 1 : 2;
        for (int i = 0; i < pairs; i++)
        {
            ab.Pair(
                new SphereShape(0.055f + (0.02f * abdomen)),
                new Vector3(0.16f * abdomen, (0.08f * abdomen) + (0.05f * i), (0.02f - (0.18f * i)) * abdomen),
                MaterialSlot.Energy);
        }
    }

    private static void AddLegs(ModelBuilder model, ArachnidSkeleton skeleton)
    {
        var legs = new SculptBuilder(model).NewGroup();
        foreach (Limb leg in skeleton.Legs)
        {
            legs.Tube(leg.Root, leg.Joint, 0.056f, 0.042f, MaterialSlot.Armor)
                .Tube(leg.Joint, leg.End, 0.046f, 0.022f, MaterialSlot.Plate)
                .BevelBox(leg.Joint, new Vector3(0.046f, 0.042f, 0.046f), 0.015f, MaterialSlot.Trim);
        }
    }

    private static void AddHead(SculptBuilder head)
    {
        head.NewGroup()
            .TaperedBox(Vector3.Zero, new Vector3(0.13f, 0.10f, 0.15f), 0.55f, 0.025f, MaterialSlot.Plate, Rotations.AboutX(12f))
            .Pair(new QuadraticBezierShape(Vector3.Zero, new Vector3(0.05f, 0.13f, 0.06f), new Vector3(0.10f, 0.22f, 0.14f), 0.016f, 0.005f), new Vector3(0.05f, 0.08f, 0.06f), MaterialSlot.Trim)
            .Pair(new QuadraticBezierShape(Vector3.Zero, new Vector3(0.04f, -0.02f, 0.11f), new Vector3(-0.04f, -0.04f, 0.18f), 0.034f, 0.006f), new Vector3(0.08f, -0.05f, 0.10f), MaterialSlot.Bone);
    }
}
