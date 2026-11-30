using System.Numerics;
using AstralBreach.Art.Units.Gear;
using AstralBreach.Art.Units.Rig;
using PixelForge.Kit;
using PixelForge.Rigging;
using PixelForge.Sdf;

namespace AstralBreach.Art.Props.Emblems;

/// <summary>The 3D subject of each map medallion, standing on a small hex base.</summary>
public static class MapEmblemModels
{
    public static SdfModel Build(MapEmblemKind kind)
    {
        var model = new ModelBuilder();
        Plinth.Build(model, 0.62f, includeEnergyPip: false);
        switch (kind)
        {
            case MapEmblemKind.Skirmish: CrossedBlades(model); break;
            case MapEmblemKind.Elite: HornedSkull(model); break;
            case MapEmblemKind.Forge: IndustrialStructures.Anvil(model); break;
            case MapEmblemKind.Market: Stall(model); break;
            case MapEmblemKind.Shrine: FocusCrystal.Build(model, Vector3.Zero, 0.9f); break;
            case MapEmblemKind.Vault: TreasureChest.Build(model, Vector3.Zero, -25f); break;
            default: ShieldAndRifle(model); break;
        }

        return model.Build();
    }

    private static void CrossedBlades(ModelBuilder model)
    {
        MeleeWeapons.Sword(GearFrame.Aimed(model, new Vector3(-0.32f, 0.12f, 0.05f), new Vector3(0.55f, 1f, 0f)), 0.95f, 0.07f);
        MeleeWeapons.Sword(GearFrame.Aimed(model, new Vector3(0.32f, 0.12f, -0.05f), new Vector3(-0.55f, 1f, 0f)), 0.95f, 0.07f);
    }

    /// <summary>A horned skull: elongated cranium, heavy brow, dark sockets with ember eyes, curling horns.</summary>
    private static void HornedSkull(ModelBuilder model)
    {
        var at = new Vector3(0f, 0.6f, 0f);
        model.Add(new EllipsoidShape(new Vector3(0.28f, 0.3f, 0.3f)), at, MaterialSlot.Bone)
             .Add(new RoundBoxShape(new Vector3(0.15f, 0.1f, 0.12f), 0.05f), at + new Vector3(0f, -0.26f, 0.12f), MaterialSlot.Bone, 0.06f)
             .Add(new RoundBoxShape(new Vector3(0.26f, 0.04f, 0.08f), 0.03f), at + new Vector3(0f, 0.04f, 0.22f), MaterialSlot.Bone, 0.03f)
             .Carve(new SphereShape(0.085f), at + new Vector3(0.11f, -0.05f, 0.3f), Quaternion.Identity, 0.02f)
             .Carve(new SphereShape(0.085f), at + new Vector3(-0.11f, -0.05f, 0.3f), Quaternion.Identity, 0.02f)
             .Carve(new OctahedronShape(new Vector3(0.035f, 0.05f, 0.06f)), at + new Vector3(0f, -0.16f, 0.29f), Quaternion.Identity)
             .AddPair(new SdfPart(new SphereShape(0.04f), at + new Vector3(0.11f, -0.05f, 0.23f), Quaternion.Identity, MaterialSlot.Energy))
             .Add(new RoundBoxShape(new Vector3(0.12f, 0.015f, 0.03f), 0.008f), at + new Vector3(0f, -0.33f, 0.2f), MaterialSlot.Gunmetal);
        for (int side = -1; side <= 1; side += 2)
        {
            Vector3 start = at + new Vector3(side * 0.22f, 0.12f, 0f);
            Vector3 ctrl = at + new Vector3(side * 0.56f, 0.30f, -0.06f);
            Vector3 tip = at + new Vector3(side * 0.40f, 0.62f, -0.04f);
            Vector3[] horn = SplineChain.SampleQuadratic(start, ctrl, tip, 4);
            for (int seg = 0; seg < horn.Length - 1; seg++)
            {
                float rA = float.Lerp(0.082f, 0.012f, seg / 4f);
                float rB = float.Lerp(0.082f, 0.012f, (seg + 1) / 4f);
                model.Add(new RoundConeShape(horn[seg], horn[seg + 1], rA, rB), Vector3.Zero, MaterialSlot.Trim);
            }
        }
    }

    private static void Stall(ModelBuilder model)
    {
        Quaternion turn = Rotations.AboutY(-30f);
        model.Add(new RoundBoxShape(new Vector3(0.2f, 0.18f, 0.2f), 0.02f), new Vector3(-0.18f, 0.18f, 0f), turn, MaterialSlot.Wood)
             .Add(new RoundBoxShape(new Vector3(0.21f, 0.025f, 0.21f), 0.01f), new Vector3(-0.18f, 0.2f, 0f), turn, MaterialSlot.Trim)
             .Add(new RoundBoxShape(new Vector3(0.15f, 0.13f, 0.15f), 0.02f), new Vector3(-0.12f, 0.5f, -0.04f), Rotations.AboutY(-12f), MaterialSlot.Wood)
             .Add(new OctahedronShape(new Vector3(0.07f, 0.14f, 0.07f)), new Vector3(-0.12f, 0.78f, -0.04f), MaterialSlot.Crystal);
        for (int i = 0; i < 5; i++)
        {
            model.Add(new CylinderShape(0.11f, 0.022f, 0.008f), new Vector3(0.26f, 0.024f + (i * 0.05f), 0.16f), Rotations.AboutY(i * 17f), MaterialSlot.Gold);
        }

        model.Add(new CylinderShape(0.11f, 0.022f, 0.008f), new Vector3(0.3f, 0.2f, -0.2f), Rotations.AboutX(80f), MaterialSlot.Gold);
    }

    private static void ShieldAndRifle(ModelBuilder model)
    {
        ArcaneGear.Shield(new GearFrame(model, new Vector3(-0.16f, 0.45f, -0.03f), Rotations.Euler(-4f, -28f, 0f)), 0.4f);
        RangedWeapons.Rifle(GearFrame.Aimed(model, new Vector3(-0.28f, 0.1f, 0.22f), new Vector3(0.45f, 1f, 0.05f)), 1f);
    }
}
