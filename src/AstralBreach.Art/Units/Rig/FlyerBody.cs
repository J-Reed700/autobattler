using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Anatomy;
using PixelForge.Passes;
using PixelForge.Rigging;
using PixelForge.Sdf;

namespace AstralBreach.Art.Units.Rig;

/// <summary>
/// Hovering aerial units posed on a <see cref="FlyerSkeleton"/>: swept-wing stealth UAV drones, aero-moths,
/// astrolabe wisps, and fluted jellyfish sacs with smooth Bézier tentacles.
/// </summary>
public static class FlyerBody
{
    public static void Build(ModelBuilder model, UnitArtProfile profile, FlyerRole role) =>
        BuildDetailed(model, profile, role, UnitArtCatalog.For(string.Empty, profile), [], []);

    public static void BuildDetailed(
        ModelBuilder model,
        UnitArtProfile profile,
        FlyerRole role,
        UnitArtRecipe recipe,
        List<PixelStamp> stamps,
        List<Vector3> joints)
    {
        ArgumentNullException.ThrowIfNull(model);
        ArgumentNullException.ThrowIfNull(profile);
        ArgumentNullException.ThrowIfNull(recipe);
        ArgumentNullException.ThrowIfNull(stamps);
        ArgumentNullException.ThrowIfNull(joints);
        FlyerPose pose = role == FlyerRole.Drone
            ? (Math.Abs(recipe.PoseVariant) % 2 == 0 ? FlyerPose.BankedDive : FlyerPose.SweptClimb)
            : (Math.Abs(recipe.PoseVariant) % 2 == 0 ? FlyerPose.Hovering : FlyerPose.SweptClimb);
        FlyerSkeleton skeleton = FlyerSkeleton.Solve(pose);
        SurfacePattern? pattern = UnitArtCatalog.ToSurfacePattern(recipe.Pattern);
        SculptBuilder s = skeleton.CoreFrame(model).NewGroup();
        switch (role)
        {
            case FlyerRole.Moth: Moth(s, pattern); break;
            case FlyerRole.Wisp: Wisp(s); break;
            case FlyerRole.Sac: Sac(s, pattern); break;
            default: Drone(s, profile.Seed, pattern); break;
        }

        joints.AddRange([skeleton.Core, skeleton.NoseSocket, skeleton.TailSocket]);
        _ = stamps;
    }

    private static void Drone(SculptBuilder s, uint seed, SurfacePattern? pattern)
    {
        s.WithPattern(pattern)
         .Extrude(new Vector3(0f, 0.02f, 0f), RigProfiles.StealthDeltaWing, 0.028f, MaterialSlot.Plate, 0.012f, Rotations.AboutX(90f))
         .NewGroup().WithPattern(null)
         .TaperedBox(new Vector3(0f, 0.07f, 0.06f), new Vector3(0.11f, 0.075f, 0.34f), 0.42f, 0.03f, MaterialSlot.Armor)
         .BevelBox(new Vector3(0f, 0.08f, 0.34f), new Vector3(0.085f, 0.020f, 0.06f), 0.008f, MaterialSlot.Energy)
         .NewGroup()
         .Extrude(new Vector3(0.18f, 0.09f, -0.24f), RigProfiles.StealthTailFin, 0.014f, MaterialSlot.Trim, 0.005f, Rotations.Euler(-8f, -90f, -32f))
         .Extrude(new Vector3(-0.18f, 0.09f, -0.24f), RigProfiles.StealthTailFin, 0.014f, MaterialSlot.Trim, 0.005f, Rotations.Euler(-8f, -90f, 32f))
         .Pair(new CylinderShape(0.055f, 0.16f, 0.012f), new Vector3(0.32f, 0.01f, -0.14f), MaterialSlot.Gunmetal, Rotations.AboutX(90f))
         .Pair(new SphereShape(0.044f), new Vector3(0.32f, 0.01f, -0.32f), MaterialSlot.Energy);

        if ((seed & 1u) != 0)
        {
            s.Tube(new Vector3(0f, -0.05f, 0.06f), new Vector3(0f, -0.08f, 0.46f), 0.034f, 0.020f, MaterialSlot.Gunmetal);
        }
    }

    private static void Moth(SculptBuilder s, SurfacePattern? pattern)
    {
        s.TaperedBox(Vector3.Zero, new Vector3(0.10f, 0.10f, 0.32f), 0.65f, 0.035f, MaterialSlot.Armor, Rotations.AboutX(-8f))
         .BevelBox(new Vector3(0f, 0.05f, 0.32f), new Vector3(0.10f, 0.09f, 0.12f), 0.035f, MaterialSlot.Plate)
         .Pair(new SphereShape(0.036f), new Vector3(0.06f, 0.07f, 0.40f), MaterialSlot.Energy)
         .NewGroup().WithPattern(pattern)
         .Pair(new BevelBoxShape(new Vector3(0.38f, 0.022f, 0.18f), 0.015f), new Vector3(0.40f, 0.18f, 0.04f), MaterialSlot.Plate, Rotations.Euler(0f, -18f, 22f))
         .WithPattern(null)
         .Pair(new BevelBoxShape(new Vector3(0.24f, 0.02f, 0.10f), 0.01f), new Vector3(0.40f, 0.21f, 0.04f), MaterialSlot.Energy, Rotations.Euler(0f, -18f, 22f))
         .Pair(new BevelBoxShape(new Vector3(0.24f, 0.02f, 0.13f), 0.012f), new Vector3(0.26f, -0.05f, -0.22f), MaterialSlot.Trim, Rotations.Euler(0f, 24f, -14f))
         .Pair(new QuadraticBezierShape(Vector3.Zero, new Vector3(0.06f, 0.12f, 0.08f), new Vector3(0.14f, 0.24f, 0.12f), 0.022f, 0.005f), new Vector3(0.04f, 0.12f, 0.34f), MaterialSlot.Trim);
    }

    private static void Wisp(SculptBuilder s)
    {
        s.Crystal(Vector3.Zero, new Vector3(0.20f, 0.28f, 0.20f), MaterialSlot.Energy, Rotations.AboutY(22f))
         .NewGroup()
         .Torus(Vector3.Zero, 0.34f, 0.025f, MaterialSlot.Trim, Rotations.Euler(68f, 0f, 18f))
         .Torus(Vector3.Zero, 0.29f, 0.02f, MaterialSlot.Plate, Rotations.Euler(-45f, 0f, -55f));
        for (int i = 0; i < 4; i++)
        {
            float angle = (i * MathF.PI * 0.5f) + 0.4f;
            var pos = new Vector3(MathF.Cos(angle) * 0.35f, -0.08f, MathF.Sin(angle) * 0.35f);
            s.TaperedBox(pos, new Vector3(0.045f, 0.26f, 0.045f), 0.35f, 0.01f, MaterialSlot.Armor, Rotations.AboutZ(MathF.Cos(angle) * 14f))
             .Sphere(pos + new Vector3(0f, 0.24f, 0f), 0.035f, MaterialSlot.Crystal);
        }
    }

    private static void Sac(SculptBuilder s, SurfacePattern? pattern)
    {
        s.WithPattern(pattern)
         .FlutedLathe(new Vector3(0f, 0.04f, 0f), RigProfiles.JellyfishBell, 0.024f, 8, MaterialSlot.Plate, 0.016f, Rotations.AboutX(-10f))
         .NewGroup().WithPattern(null)
         .Torus(new Vector3(0f, 0.02f, 0f), 0.39f, 0.026f, MaterialSlot.Trim, Rotations.AboutX(-10f))
         .Sphere(new Vector3(0f, 0.04f, 0.02f), 0.17f, MaterialSlot.Energy)
         .BezierTube(new Vector3(0f, 0.36f, 0.18f), new Vector3(0f, 0.46f, -0.08f), new Vector3(0f, 0.18f, -0.34f), 0.045f, 0.015f, MaterialSlot.Bone);
        for (int i = 0; i < 6; i++)
        {
            float angle = (i * 1.047f) + 0.2f;
            var root = new Vector3(MathF.Cos(angle) * 0.21f, -0.04f, MathF.Sin(angle) * 0.21f);
            s.BezierTube(root, (root * 1.32f) + new Vector3(0f, -0.22f, 0f), (root * 1.45f) + new Vector3(0f, -0.46f, 0f), 0.044f, 0.012f, MaterialSlot.Hide);
        }
    }
}
