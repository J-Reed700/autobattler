using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Rigging;
using PixelForge.Sdf;

namespace AstralBreach.Art.Units.Rig;

/// <summary>
/// Six-legged arachnid/mantis crawler built with sculpted dorsal carapace plates, segmented abdomen,
/// wide M-arched 2-bone IK legs, and swept polygon scythe forelimbs for reavers.
/// </summary>
public static class InsectoidBody
{
    public static void Build(ModelBuilder model, UnitArtProfile profile, InsectRole role)
    {
        ArgumentNullException.ThrowIfNull(model);
        ArgumentNullException.ThrowIfNull(profile);
        float abdomen = role == InsectRole.Brood ? 1.42f : role == InsectRole.Spitter ? 1.22f : 1f;
        var s = new SculptBuilder(model, Vector3.Zero, Rotations.AboutY(38f));
        s.Ellipsoid(new Vector3(0f, 0.62f, 0.12f), new Vector3(0.19f, 0.13f, 0.24f), MaterialSlot.Armor)
         .Extrude(new Vector3(0f, 0.72f, 0.04f), RigProfiles.MantisCarapace, 0.045f, MaterialSlot.Plate, 0.015f, Rotations.AboutX(82f))
         .Ellipsoid(new Vector3(0f, 0.64f + (0.06f * abdomen), -0.20f - (0.24f * abdomen)), new Vector3(0.22f, 0.19f, 0.32f) * abdomen, MaterialSlot.Hide, Rotations.AboutX(-12f), 0.06f);
        AddAbdomenGlow(s, abdomen, role);
        AddLegs(s);
        AddHead(s);
        if (role == InsectRole.Reaver)
            AddReaverScythes(s);
    }

    private static void AddReaverScythes(SculptBuilder s)
    {
        for (int side = -1; side <= 1; side += 2)
        {
            var shoulder = new Vector3(side * 0.16f, 0.68f, 0.26f);
            var wristTarget = new Vector3(side * 0.38f, 1.04f, 0.42f);
            (Vector3 elbow, Vector3 wrist) = InverseKinematics.SolveTwoBone(shoulder, wristTarget, 0.34f, 0.34f, new Vector3(side * 0.9f, -0.3f, 0.4f));
            s.Tube(shoulder, elbow, 0.055f, 0.045f, MaterialSlot.Armor)
             .Tube(elbow, wrist, 0.048f, 0.036f, MaterialSlot.Plate)
             .Extrude(wrist, RigProfiles.MantisScytheBlade, 0.016f, MaterialSlot.Bone, 0.005f, Rotations.Euler(0f, side < 0 ? -110f : -70f, 0f));
        }
    }

    private static void AddAbdomenGlow(SculptBuilder s, float abdomen, InsectRole role)
    {
        int sacs = role == InsectRole.Hunter ? 2 : 4;
        for (int i = 0; i < sacs; i++)
        {
            float side = i % 2 == 0 ? 1f : -1f;
            s.Sphere(new Vector3(side * 0.16f * abdomen, 0.72f + (0.04f * i), -0.22f - (0.12f * i * abdomen)), 0.055f + (0.02f * abdomen), MaterialSlot.Energy);
        }

        s.Extrude(new Vector3(0f, 0.80f + (0.10f * abdomen), -0.22f - (0.20f * abdomen)), RigProfiles.MantisCarapace, 0.04f * abdomen, MaterialSlot.Plate, 0.012f, Rotations.AboutX(74f));
    }

    private static void AddLegs(SculptBuilder s)
    {
        for (int pair = 0; pair < 3; pair++)
        {
            float z = 0.20f - (pair * 0.17f);
            float splay = (pair - 1) * 0.22f;
            for (int side = -1; side <= 1; side += 2)
            {
                var hip = new Vector3(side * 0.14f, 0.56f, z);
                var foot = new Vector3(side * 0.64f, 0.02f, z + (splay * 1.4f));
                (Vector3 knee, Vector3 solved) = InverseKinematics.SolveTwoBone(hip, foot, 0.48f, 0.68f, new Vector3(side * 0.5f, 1.5f, splay));
                s.Tube(hip, knee, 0.056f, 0.042f, MaterialSlot.Armor)
                 .Tube(knee, solved, 0.046f, 0.022f, MaterialSlot.Plate)
                 .BevelBox(knee, new Vector3(0.046f, 0.042f, 0.046f), 0.015f, MaterialSlot.Trim);
            }
        }
    }

    private static void AddHead(SculptBuilder s)
    {
        var head = new Vector3(0f, 0.66f, 0.42f);
        s.TaperedBox(head, new Vector3(0.13f, 0.10f, 0.15f), 0.55f, 0.025f, MaterialSlot.Plate, Rotations.AboutX(12f))
         .Pair(new SphereShape(0.038f), head + new Vector3(0.08f, 0.04f, 0.11f), MaterialSlot.Energy)
         .Pair(new CapsuleShape(Vector3.Zero, new Vector3(0.1f, 0.22f, 0.12f), 0.014f), head + new Vector3(0.05f, 0.08f, 0.06f), MaterialSlot.Trim);
        for (int side = -1; side <= 1; side += 2)
        {
            Vector3 root = head + new Vector3(side * 0.08f, -0.05f, 0.10f);
            s.SplineTube(root, root + new Vector3(side * 0.04f, -0.03f, 0.10f), root + new Vector3(-side * 0.05f, -0.04f, 0.18f), 0.036f, 0.008f, MaterialSlot.Bone, 3);
        }
    }
}
