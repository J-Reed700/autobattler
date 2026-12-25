using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Sdf;

namespace AstralBreach.Art.Units.Rig;

/// <summary>Banners, pylons and other emplacements: architecture rather than anatomy.</summary>
public static class StructureBody
{
    public static void Build(ModelBuilder model, UnitArtProfile profile)
    {
        ArgumentNullException.ThrowIfNull(model);
        ArgumentNullException.ThrowIfNull(profile);
        switch (profile.Structure)
        {
            case StructureKind.Obelisk: Obelisk(model, profile.Seed); break;
            case StructureKind.Prism: Prism(model); break;
            case StructureKind.Core: Core(model); break;
            case StructureKind.Banner: Banner(model); break;
            case StructureKind.Turret: IndustrialStructures.Turret(model); break;
            case StructureKind.Furnace: IndustrialStructures.Furnace(model); break;
            case StructureKind.Anvil: IndustrialStructures.Anvil(model); break;
            case StructureKind.Hive: OrganicStructures.Hive(model); break;
            case StructureKind.Totem: OrganicStructures.Totem(model); break;
            case StructureKind.Pylon: Pylon(model); break;
            default: throw new ArgumentOutOfRangeException(nameof(profile), profile.Structure, "Unsupported structure kind.");
        }
    }

    public static void Footing(ModelBuilder model, float radius)
    {
        ArgumentNullException.ThrowIfNull(model);
        model.Add(new CylinderShape(radius, 0.08f, 0.03f), new Vector3(0f, 0.08f, 0f), MaterialSlot.Gunmetal)
             .Add(new CylinderShape(radius * 0.8f, 0.07f, 0.03f), new Vector3(0f, 0.22f, 0f), MaterialSlot.Armor)
             .Add(new TorusShape(radius * 0.92f, 0.02f), new Vector3(0f, 0.16f, 0f), MaterialSlot.Trim);
    }

    private static void Pylon(ModelBuilder model)
    {
        Footing(model, 0.36f);
        model.Add(new TaperedBoxShape(new Vector3(0.14f, 0.5f, 0.14f), 0.55f, 0.03f), new Vector3(0f, 0.78f, 0f), Rotations.AboutY(45f), MaterialSlot.Armor)
             .AddPair(new SdfPart(new TaperedBoxShape(new Vector3(0.05f, 0.36f, 0.1f), 0.4f, 0.02f), new Vector3(0.17f, 0.66f, 0f), Rotations.AboutZ(-8f), MaterialSlot.Plate))
             .Add(new RoundBoxShape(new Vector3(0.025f, 0.32f, 0.02f), 0.01f), new Vector3(0f, 0.78f, 0.13f), MaterialSlot.Energy)
             .Add(new OctahedronShape(new Vector3(0.13f, 0.22f, 0.13f)), new Vector3(0f, 1.52f, 0f), MaterialSlot.Crystal)
             .Add(new TorusShape(0.22f, 0.018f), new Vector3(0f, 1.52f, 0f), Rotations.AboutX(72f), MaterialSlot.Trim)
             .Add(new TorusShape(0.2f, 0.014f), new Vector3(0f, 1.52f, 0f), Rotations.Euler(20f, 0f, 70f), MaterialSlot.Energy);
    }

    private static void Obelisk(ModelBuilder model, uint seed)
    {
        Footing(model, 0.34f);
        model.Add(new TaperedBoxShape(new Vector3(0.17f, 0.72f, 0.17f), 0.35f, 0.02f), new Vector3(0f, 1.0f, 0f), Rotations.AboutY(45f), MaterialSlot.Armor);
        for (int i = 0; i < 4; i++)
        {
            model.Add(new RoundBoxShape(new Vector3(0.06f - (i * 0.008f), 0.02f, 0.012f), 0.006f), new Vector3(0.07f, 0.62f + (i * 0.22f), 0.07f), Rotations.AboutY(45f), MaterialSlot.Energy);
        }

        int shards = 2 + (int)(seed % 2u);
        for (int i = 0; i < shards; i++)
        {
            float angle = (i * 2.4f) + 0.4f;
            model.Add(new OctahedronShape(new Vector3(0.05f, 0.1f, 0.05f)), new Vector3(MathF.Cos(angle) * 0.36f, 1.25f + (i * 0.18f), MathF.Sin(angle) * 0.36f), MaterialSlot.Crystal);
        }
    }

    private static void Prism(ModelBuilder model)
    {
        Footing(model, 0.3f);
        model.Add(new CylinderShape(0.1f, 0.25f, 0.02f), new Vector3(0f, 0.5f, 0f), MaterialSlot.Gunmetal)
             .Add(new OctahedronShape(new Vector3(0.22f, 0.36f, 0.22f)), new Vector3(0f, 1.22f, 0f), Rotations.AboutY(20f), MaterialSlot.Crystal)
             .Add(new TorusShape(0.34f, 0.022f), new Vector3(0f, 1.22f, 0f), Rotations.AboutX(80f), MaterialSlot.Trim)
             .Add(new TorusShape(0.42f, 0.014f), new Vector3(0f, 1.22f, 0f), Rotations.Euler(-60f, 0f, 30f), MaterialSlot.Energy)
             .AddPair(new SdfPart(new RoundConeShape(Vector3.Zero, new Vector3(0.12f, 0.3f, 0f), 0.04f, 0.01f), new Vector3(0.1f, 0.72f, 0f), Quaternion.Identity, MaterialSlot.Trim));
    }

    private static void Core(ModelBuilder model)
    {
        Footing(model, 0.4f);
        model.Add(new SphereShape(0.3f), new Vector3(0f, 0.86f, 0f), MaterialSlot.Energy);
        for (int i = 0; i < 4; i++)
        {
            model.Add(new TorusShape(0.38f, 0.035f), new Vector3(0f, 0.86f, 0f), Rotations.Euler(90f, i * 45f, 0f), MaterialSlot.Gunmetal);
        }

        model.Add(new TorusShape(0.42f, 0.03f), new Vector3(0f, 0.86f, 0f), MaterialSlot.Trim)
             .Add(new CylinderShape(0.09f, 0.08f, 0.02f), new Vector3(0f, 1.3f, 0f), MaterialSlot.Plate)
             .Add(new OctahedronShape(new Vector3(0.06f, 0.1f, 0.06f)), new Vector3(0f, 1.46f, 0f), MaterialSlot.Crystal);
    }

    private static void Banner(ModelBuilder model)
    {
        Footing(model, 0.3f);
        model.Add(new CapsuleShape(new Vector3(0f, 0.2f, 0f), new Vector3(0f, 1.95f, 0f), 0.035f), Vector3.Zero, MaterialSlot.Gunmetal)
             .Add(new CapsuleShape(new Vector3(-0.38f, 1.78f, 0.02f), new Vector3(0.38f, 1.78f, 0.02f), 0.025f), Vector3.Zero, MaterialSlot.Trim)
             .Add(new TaperedBoxShape(new Vector3(0.34f, 0.5f, 0.02f), 1.12f, 0.015f), new Vector3(0f, 1.28f, 0.06f), Rotations.AboutX(4f), MaterialSlot.Cloth)
             .Add(new RoundBoxShape(new Vector3(0.36f, 0.04f, 0.025f), 0.01f), new Vector3(0f, 0.8f, 0.09f), MaterialSlot.Trim)
             .Add(new OctahedronShape(new Vector3(0.11f, 0.15f, 0.03f)), new Vector3(0f, 1.34f, 0.1f), MaterialSlot.Energy)
             .Add(new OctahedronShape(new Vector3(0.06f, 0.11f, 0.06f)), new Vector3(0f, 2.06f, 0f), MaterialSlot.Gold);
    }
}
