using System.Numerics;
using AstralBreach.Art.Units.Rig;
using PixelForge.Kit;
using PixelForge.Rigging;
using PixelForge.Sdf;

namespace AstralBreach.Art.Props.Emblems;

/// <summary>
/// The 3D subject of each map medallion standing on a hex plinth. All redesigned medallions use bilateral
/// <see cref="ModelBuilder.AddPair"/> symmetry; the Vault treasure chest is kept as approved.
/// </summary>
public static class MapEmblemModels
{
    public static SdfModel Build(MapEmblemKind kind)
    {
        var model = new ModelBuilder();
        Plinth.Build(model, 0.62f, includeEnergyPip: false);
        switch (kind)
        {
            case MapEmblemKind.Skirmish: CrossedBlades(model); break;
            case MapEmblemKind.Elite: CrownedSkull(model); break;
            case MapEmblemKind.Forge: ForgeAnvil(model); break;
            case MapEmblemKind.Market: BalanceScales(model); break;
            case MapEmblemKind.Shrine: CrescentShrine(model); break;
            case MapEmblemKind.Vault: TreasureChest.Build(model, Vector3.Zero, -25f); break;
            default: CrestShield(model); break;
        }

        return model.Build();
    }

    /// <summary>Symmetrical crossed broadswords framed over a central hexagonal war-crest.</summary>
    private static void CrossedBlades(ModelBuilder model)
    {
        Quaternion bladeTurn = Rotations.AboutZ(-32f);
        var hub = new Vector3(0f, 0.56f, 0f);
        model.AddPair(new SdfPart(new BevelBoxShape(new Vector3(0.055f, 0.44f, 0.022f), 0.01f),
                hub, bladeTurn, MaterialSlot.Plate))
             .AddPair(new SdfPart(new TaperedBoxShape(new Vector3(0.052f, 0.11f, 0.020f), 0.1f, 0.008f),
                hub + Vector3.Transform(new Vector3(0f, 0.54f, 0f), bladeTurn), bladeTurn, MaterialSlot.Plate))
             .AddPair(new SdfPart(new BevelBoxShape(new Vector3(0.14f, 0.032f, 0.035f), 0.008f),
                hub + Vector3.Transform(new Vector3(0f, -0.36f, 0f), bladeTurn), bladeTurn, MaterialSlot.Trim))
             .AddPair(new SdfPart(new CylinderShape(0.024f, 0.11f, 0.006f),
                hub + Vector3.Transform(new Vector3(0f, -0.49f, 0f), bladeTurn), bladeTurn, MaterialSlot.Armor))
             .AddPair(new SdfPart(new SphereShape(0.044f),
                hub + Vector3.Transform(new Vector3(0f, -0.61f, 0f), bladeTurn), Quaternion.Identity, MaterialSlot.Trim))
             .Add(new HexPrismShape(0.16f, 0.04f), hub + new Vector3(0f, 0f, 0.02f), Rotations.AboutX(90f), MaterialSlot.Armor)
             .Add(new TorusShape(0.16f, 0.024f), hub + new Vector3(0f, 0f, 0.04f), Rotations.AboutX(90f), MaterialSlot.Trim)
             .Add(new OctahedronShape(new Vector3(0.07f, 0.10f, 0.05f)), hub + new Vector3(0f, 0f, 0.06f), MaterialSlot.Energy);
    }

    /// <summary>A symmetrical crowned void demon skull seated squarely on a spiked collar.</summary>
    private static void CrownedSkull(ModelBuilder model)
    {
        var head = new Vector3(0f, 0.56f, 0f);
        model.Add(new CylinderShape(0.24f, 0.08f, 0.02f), new Vector3(0f, 0.08f, 0f), MaterialSlot.Gunmetal)
             .Add(new TorusShape(0.25f, 0.032f), new Vector3(0f, 0.16f, 0f), MaterialSlot.Trim)
             .Add(new EllipsoidShape(new Vector3(0.28f, 0.28f, 0.26f)), head, MaterialSlot.Bone)
             .Add(new BevelBoxShape(new Vector3(0.15f, 0.13f, 0.12f), 0.04f), new Vector3(0f, 0.30f, 0.12f), MaterialSlot.Bone)
             .Add(new BevelBoxShape(new Vector3(0.24f, 0.045f, 0.10f), 0.02f), head + new Vector3(0f, 0.06f, 0.19f), MaterialSlot.Bone)
             .AddPair(new SdfPart(new SphereShape(0.08f), head + new Vector3(0.21f, -0.08f, 0.14f), Quaternion.Identity, MaterialSlot.Bone))
             .Carve(new SphereShape(0.088f), head + new Vector3(0.11f, -0.02f, 0.24f), Quaternion.Identity, 0.015f)
             .Carve(new SphereShape(0.088f), head + new Vector3(-0.11f, -0.02f, 0.24f), Quaternion.Identity, 0.015f)
             .Carve(new OctahedronShape(new Vector3(0.036f, 0.055f, 0.06f)), head + new Vector3(0f, -0.14f, 0.24f), Quaternion.Identity)
             .AddPair(new SdfPart(new BevelBoxShape(new Vector3(0.046f, 0.028f, 0.03f), 0.008f),
                head + new Vector3(0.11f, -0.02f, 0.19f), Rotations.AboutZ(14f), MaterialSlot.Energy))
             .Add(new RoundConeShape(head + new Vector3(0f, 0.24f, 0.14f), head + new Vector3(0f, 0.44f, 0.16f), 0.045f, 0.008f),
                Vector3.Zero, MaterialSlot.Trim);
        for (int dx = -1; dx <= 1; dx += 2)
        {
            model.Add(new BevelBoxShape(new Vector3(0.014f, 0.045f, 0.04f), 0.004f), new Vector3(dx * 0.055f, 0.24f, 0.23f), MaterialSlot.Gunmetal);
        }

        Vector3 start = head + new Vector3(0.21f, 0.12f, 0f);
        Vector3 ctrl = head + new Vector3(0.52f, 0.24f, -0.04f);
        Vector3 tip = head + new Vector3(0.38f, 0.56f, -0.02f);
        Vector3[] horn = SplineChain.SampleQuadratic(start, ctrl, tip, 4);
        for (int seg = 0; seg < horn.Length - 1; seg++)
        {
            float rA = float.Lerp(0.078f, 0.014f, seg / 4f);
            float rB = float.Lerp(0.078f, 0.014f, (seg + 1) / 4f);
            model.AddPair(new SdfPart(new RoundConeShape(horn[seg], horn[seg + 1], rA, rB), Vector3.Zero, Quaternion.Identity, MaterialSlot.Trim));
        }
    }

    /// <summary>An unmistakable Astral Forge blacksmith anvil with a glowing molten ingot and spark crest.</summary>
    private static void ForgeAnvil(ModelBuilder model)
    {
        model.Add(new BevelBoxShape(new Vector3(0.36f, 0.065f, 0.25f), 0.018f), new Vector3(0.02f, 0.065f, 0f), MaterialSlot.Stone)
             .Add(new TaperedBoxShape(new Vector3(0.24f, 0.14f, 0.16f), 0.62f, 0.022f), new Vector3(0.05f, 0.26f, 0f), MaterialSlot.Gunmetal)
             .Add(new BevelBoxShape(new Vector3(0.37f, 0.115f, 0.20f), 0.022f), new Vector3(0.08f, 0.48f, 0f), MaterialSlot.Gunmetal)
             .Add(new BevelBoxShape(new Vector3(0.39f, 0.032f, 0.215f), 0.008f), new Vector3(0.08f, 0.56f, 0f), MaterialSlot.Trim)
             .Add(new RoundConeShape(new Vector3(-0.22f, 0.49f, 0f), new Vector3(-0.62f, 0.52f, 0f), 0.11f, 0.020f),
                Vector3.Zero, MaterialSlot.Gunmetal)
             .Add(new BevelBoxShape(new Vector3(0.16f, 0.055f, 0.11f), 0.015f), new Vector3(0.06f, 0.62f, 0f), MaterialSlot.Lava)
             .Add(new OctahedronShape(new Vector3(0.065f, 0.11f, 0.065f)), new Vector3(0.06f, 0.72f, 0f), MaterialSlot.Energy);
    }

    /// <summary>Symmetrical golden merchant balance scales heaped with coin stacks and energy gems.</summary>
    private static void BalanceScales(ModelBuilder model)
    {
        model.Add(new HexPrismShape(0.24f, 0.055f), new Vector3(0f, 0.055f, 0f), MaterialSlot.Armor)
             .Add(new CylinderShape(0.12f, 0.045f, 0.015f), new Vector3(0f, 0.14f, 0f), MaterialSlot.Trim)
             .Add(new CylinderShape(0.048f, 0.40f, 0.01f), new Vector3(0f, 0.56f, 0f), MaterialSlot.Trim)
             .Add(new OctahedronShape(new Vector3(0.075f, 0.11f, 0.075f)), new Vector3(0f, 1.02f, 0f), MaterialSlot.Energy)
             .Add(new BevelBoxShape(new Vector3(0.46f, 0.036f, 0.044f), 0.01f), new Vector3(0f, 0.86f, 0f), MaterialSlot.Trim)
             .AddPair(new SdfPart(new SphereShape(0.052f), new Vector3(0.45f, 0.86f, 0f), Quaternion.Identity, MaterialSlot.Trim))
             .AddPair(new SdfPart(new CylinderShape(0.022f, 0.24f, 0.004f), new Vector3(0.36f, 0.61f, 0f), Rotations.AboutZ(15f), MaterialSlot.Gunmetal))
             .AddPair(new SdfPart(new CylinderShape(0.022f, 0.24f, 0.004f), new Vector3(0.47f, 0.61f, 0f), Rotations.AboutZ(-14f), MaterialSlot.Gunmetal))
             .AddPair(new SdfPart(new CylinderShape(0.18f, 0.028f, 0.008f), new Vector3(0.415f, 0.36f, 0f), Quaternion.Identity, MaterialSlot.Trim))
             .AddPair(new SdfPart(new CylinderShape(0.095f, 0.055f, 0.01f), new Vector3(0.415f, 0.44f, 0f), Quaternion.Identity, MaterialSlot.Gold))
             .AddPair(new SdfPart(new OctahedronShape(new Vector3(0.05f, 0.07f, 0.05f)), new Vector3(0.415f, 0.53f, 0f), Quaternion.Identity, MaterialSlot.Energy));
    }

    /// <summary>An eclipse stone-and-gold altar cradling a golden crescent moon around a crystal prism and clean halo.</summary>
    private static void CrescentShrine(ModelBuilder model)
    {
        model.Add(new HexPrismShape(0.28f, 0.06f), new Vector3(0f, 0.06f, 0f), MaterialSlot.Stone)
             .Add(new CylinderShape(0.18f, 0.06f, 0.015f), new Vector3(0f, 0.18f, 0f), MaterialSlot.Trim)
             .Add(new OctahedronShape(new Vector3(0.15f, 0.24f, 0.14f)), new Vector3(0f, 0.58f, 0f), MaterialSlot.Crystal)
             .Add(new OctahedronShape(new Vector3(0.08f, 0.14f, 0.16f)), new Vector3(0f, 0.58f, 0.02f), MaterialSlot.Energy)
             .Add(new TorusShape(0.48f, 0.026f), new Vector3(0f, 0.60f, -0.04f), Rotations.AboutX(90f), MaterialSlot.Trim);

        Vector3[] horn = SplineChain.SampleQuadratic(new(0f, 0.24f, 0f), new(0.37f, 0.34f, 0f), new(0.28f, 0.82f, 0f), 4);
        for (int seg = 0; seg < horn.Length - 1; seg++)
        {
            float rA = float.Lerp(0.076f, 0.018f, seg / 4f);
            float rB = float.Lerp(0.076f, 0.018f, (seg + 1) / 4f);
            model.AddPair(new SdfPart(new RoundConeShape(horn[seg], horn[seg + 1], rA, rB), Vector3.Zero, Quaternion.Identity, MaterialSlot.Trim));
        }
    }

    /// <summary>Symmetrical heroic Aegis crest shield with winged flanges, rivets and a central diamond gem.</summary>
    private static void CrestShield(ModelBuilder model)
    {
        model.Add(new BevelBoxShape(new Vector3(0.24f, 0.07f, 0.18f), 0.015f), new Vector3(0f, 0.07f, 0f), MaterialSlot.Stone)
             .Add(new TaperedBoxShape(new Vector3(0.36f, 0.42f, 0.06f), 1.18f, 0.022f), new Vector3(0f, 0.50f, 0f), MaterialSlot.Trim)
             .Add(new TaperedBoxShape(new Vector3(0.30f, 0.36f, 0.072f), 1.16f, 0.020f), new Vector3(0f, 0.50f, 0.012f), MaterialSlot.Armor)
             .Add(new TaperedBoxShape(new Vector3(0.22f, 0.26f, 0.05f), 1.14f, 0.016f), new Vector3(0f, 0.50f, 0.056f), MaterialSlot.Plate)
             .Add(new BevelBoxShape(new Vector3(0.16f, 0.045f, 0.07f), 0.01f), new Vector3(0f, 0.90f, 0.02f), MaterialSlot.Trim)
             .Add(new OctahedronShape(new Vector3(0.10f, 0.16f, 0.05f)), new Vector3(0f, 0.52f, 0.10f), MaterialSlot.Energy)
             .AddPair(new SdfPart(new BevelBoxShape(new Vector3(0.08f, 0.14f, 0.04f), 0.012f),
                new Vector3(0.42f, 0.66f, -0.01f), Rotations.AboutZ(-14f), MaterialSlot.Plate))
             .AddPair(new SdfPart(new SphereShape(0.036f), new Vector3(0.24f, 0.72f, 0.07f), Quaternion.Identity, MaterialSlot.Trim))
             .AddPair(new SdfPart(new SphereShape(0.036f), new Vector3(0.18f, 0.26f, 0.07f), Quaternion.Identity, MaterialSlot.Trim));
    }
}
