using System.Numerics;
using PixelForge.Rigging;
using PixelForge.Sdf;

namespace AstralBreach.Art.Units.Rig;

/// <summary>Machine emplacements: armored tripod rail turrets, blast furnaces and forge anvils.</summary>
public static class IndustrialStructures
{
    public static void Turret(ModelBuilder model)
    {
        ArgumentNullException.ThrowIfNull(model);
        var tripod = new SculptBuilder(model);
        for (int i = 0; i < 3; i++)
        {
            float angle = (i * MathF.PI * 2f / 3f) + 0.35f;
            Vector3 foot = new(MathF.Cos(angle) * 0.52f, 0.03f, MathF.Sin(angle) * 0.44f);
            Vector3 knee = new(MathF.Cos(angle) * 0.34f, 0.34f, MathF.Sin(angle) * 0.30f);
            Vector3 hip = new(MathF.Cos(angle) * 0.16f, 0.44f, MathF.Sin(angle) * 0.16f);
            tripod.Tube(hip, knee, 0.068f, 0.056f, MaterialSlot.Armor)
                  .Tube(knee, foot, 0.052f, 0.036f, MaterialSlot.Plate)
                  .BevelBox(foot, new Vector3(0.08f, 0.035f, 0.09f), 0.012f, MaterialSlot.Gunmetal);
        }

        tripod.Cylinder(new Vector3(0f, 0.50f, 0f), 0.18f, 0.12f, 0.025f, MaterialSlot.Gunmetal)
              .InFrame(new Vector3(0f, 0.78f, 0f), Rotations.AboutY(-46f), gun => gun
                  .Extrude(Vector3.Zero, RigProfiles.TurretShield, 0.20f, MaterialSlot.Armor, 0.03f, Rotations.AboutY(-90f))
                  .BevelBox(new Vector3(0f, 0.22f, -0.06f), new Vector3(0.14f, 0.05f, 0.18f), 0.02f, MaterialSlot.Plate)
                  .Sphere(new Vector3(0f, 0.28f, 0.12f), 0.055f, MaterialSlot.Energy)
                  .AimedFrame(new Vector3(0f, 0.03f, 0.18f), new Vector3(0f, 0.20f, 0.98f), barrels => barrels
                      .Pair(new CylinderShape(0.044f, 0.48f, 0.01f), new Vector3(0.10f, 0.38f, 0f), MaterialSlot.Plate)
                      .Pair(new TorusShape(0.058f, 0.014f), new Vector3(0.10f, 0.64f, 0f), MaterialSlot.Trim)
                      .Pair(new SphereShape(0.042f), new Vector3(0.10f, 0.84f, 0f), MaterialSlot.Energy)));
    }

    public static void Furnace(ModelBuilder model)
    {
        ArgumentNullException.ThrowIfNull(model);
        StructureBody.Footing(model, 0.44f);
        var s = new SculptBuilder(model)
            .Cylinder(new Vector3(0f, 0.62f, 0f), 0.36f, 0.34f, 0.06f, MaterialSlot.Armor)
            .Torus(new Vector3(0f, 0.5f, 0f), 0.37f, 0.03f, MaterialSlot.Trim)
            .Torus(new Vector3(0f, 0.82f, 0f), 0.37f, 0.03f, MaterialSlot.Trim)
            .RoundBox(new Vector3(0f, 0.6f, 0.33f), new Vector3(0.16f, 0.12f, 0.06f), 0.03f, MaterialSlot.Lava)
            .Cylinder(new Vector3(0f, 0.97f, 0f), 0.28f, 0.03f, 0.01f, MaterialSlot.Lava)
            .Pair(new CylinderShape(0.07f, 0.28f, 0.02f), new Vector3(0.22f, 1.1f, -0.12f), MaterialSlot.Gunmetal)
            .Pair(new CylinderShape(0.05f, 0.02f, 0.01f), new Vector3(0.22f, 1.39f, -0.12f), MaterialSlot.Energy);
        for (int i = 0; i < 3; i++)
        {
            s.RoundBox(new Vector3((i - 1) * 0.06f, 0.6f, 0.4f), new Vector3(0.012f, 0.13f, 0.02f), 0.005f, MaterialSlot.Gunmetal);
        }
    }

    public static void Anvil(ModelBuilder model)
    {
        ArgumentNullException.ThrowIfNull(model);
        StructureBody.Footing(model, 0.42f);
        new SculptBuilder(model)
            .InFrame(Vector3.Zero, Rotations.AboutY(-35f), anvil => anvil
                .TaperedBox(new Vector3(0f, 0.5f, 0f), new Vector3(0.18f, 0.22f, 0.14f), 0.7f, 0.03f, MaterialSlot.Gunmetal)
                .BevelBox(new Vector3(0f, 0.8f, 0f), new Vector3(0.38f, 0.09f, 0.18f), 0.025f, MaterialSlot.Plate)
                .Tube(new Vector3(0.28f, 0.8f, 0f), new Vector3(0.60f, 0.82f, 0f), 0.09f, 0.02f, MaterialSlot.Plate)
                .BevelBox(new Vector3(0f, 0.9f, 0f), new Vector3(0.2f, 0.015f, 0.08f), 0.008f, MaterialSlot.Lava))
            .Tube(new Vector3(-0.12f, 0.9f, 0.08f), new Vector3(-0.07f, 1.32f, 0.2f), 0.025f, 0.025f, MaterialSlot.Gunmetal)
            .BevelBox(new Vector3(-0.07f, 1.34f, 0.2f), new Vector3(0.1f, 0.06f, 0.07f), 0.02f, MaterialSlot.Trim, Rotations.AboutX(20f));
    }
}
