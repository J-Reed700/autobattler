using System.Numerics;
using AstralBreach.Art.Units.Gear;
using AstralBreach.Art.Units.Profile;
using PixelForge.Kit;
using PixelForge.Sdf;

namespace AstralBreach.Art.Props.Banners;

/// <summary>The diorama for each card family: one hero prop on a wide stone stage.</summary>
public static class CardArtModels
{
    public static CardScene Build(CardArtKind kind)
    {
        var subject = new ModelBuilder();
        AddSubject(subject, kind);
        var full = new ModelBuilder();
        AddSubject(full, kind);
        AddStage(full);
        return new CardScene(subject.Build(), full.Build());
    }

    private static void AddSubject(ModelBuilder model, CardArtKind kind)
    {
        switch (kind)
        {
            case CardArtKind.OrderStrike: Strike(model); break;
            case CardArtKind.OrderTactical: HoloTable(model); break;
            case CardArtKind.OrderShield: CardOrderModels.ShieldDome(model); break;
            case CardArtKind.OrderBlight: CardOrderModels.BlightPod(model); break;
            case CardArtKind.OrderChrono: CardOrderModels.ChronoHourglass(model); break;
            case CardArtKind.OrderShift: CardOrderModels.VectorThrusters(model); break;
            case CardArtKind.OrderSalvo: CardOrderModels.OrbitalSalvo(model); break;
            case CardArtKind.AugmentWeapon: WeaponRack(model); break;
            case CardArtKind.AugmentArmor: ArmorStand(model); break;
            case CardArtKind.AugmentAura: FocusCrystal.Build(model, Vector3.Zero, 1f); break;
            case CardArtKind.AugmentFlux: CardRelicModels.FluxCoil(model); break;
            case CardArtKind.RelicChrono: CardRelicModels.ChronoAstrolabe(model); break;
            case CardArtKind.RelicReactor: CardRelicModels.ReactorCore(model); break;
            case CardArtKind.RelicSigil: CardRelicModels.ApexSigil(model); break;
            default: TreasureChest.Build(model, Vector3.Zero, -20f); break;
        }
    }

    /// <summary>A round flagstone dais with a glowing inlay ring and a few scattered shards.</summary>
    private static void AddStage(ModelBuilder model)
    {
        model.Add(new CylinderShape(1.25f, 0.07f, 0.02f), new Vector3(0f, -0.07f, 0f), MaterialSlot.Stone)
             .Add(new CylinderShape(1.32f, 0.05f, 0.02f), new Vector3(0f, -0.16f, 0f), MaterialSlot.PlinthTrim)
             .Add(new TorusShape(1.02f, 0.012f), new Vector3(0f, 0.0f, 0f), MaterialSlot.Energy)
             .Add(new OctahedronShape(new Vector3(0.05f, 0.12f, 0.05f)), new Vector3(-0.95f, 0.06f, 0.4f), Rotations.AboutZ(35f), MaterialSlot.Crystal)
             .Add(new BevelBoxShape(new Vector3(0.08f, 0.05f, 0.07f), 0.02f), new Vector3(0.9f, 0.05f, 0.45f), Rotations.AboutY(30f), MaterialSlot.Stone);
    }

    /// <summary>A bold straight greatsword driven upright into a fractured stone plinth, flanked by slash shards.</summary>
    private static void Strike(ModelBuilder model)
    {
        MeleeWeapons.Sword(GearFrame.Aimed(model, new Vector3(-0.08f, 1.24f, 0.06f), new Vector3(0.12f, -1f, 0.04f)), 1.05f, 0.105f);
        model.Add(new BevelBoxShape(new Vector3(0.32f, 0.11f, 0.25f), 0.05f), new Vector3(0.02f, 0.10f, 0f), Rotations.Euler(4f, 22f, -6f), MaterialSlot.Stone)
             .Add(new BevelBoxShape(new Vector3(0.14f, 0.08f, 0.12f), 0.03f), new Vector3(0.40f, 0.07f, 0.12f), Rotations.Euler(0f, -26f, 14f), MaterialSlot.Stone)
             .Add(new TorusShape(0.46f, 0.024f), new Vector3(0.02f, 0.18f, 0f), MaterialSlot.Energy)
             .AddPair(new SdfPart(new OctahedronShape(new Vector3(0.07f, 0.28f, 0.04f)), new Vector3(0.42f, 0.46f, 0.04f), Rotations.AboutZ(-28f), MaterialSlot.Crystal));
    }

    private static void HoloTable(ModelBuilder model)
    {
        model.Add(new HexPrismShape(0.5f, 0.05f), new Vector3(0f, 0.42f, 0f), Rotations.AboutY(30f), MaterialSlot.Gunmetal)
             .Add(new CylinderShape(0.12f, 0.2f, 0.02f), new Vector3(0f, 0.2f, 0f), MaterialSlot.Gunmetal)
             .Add(new HexPrismShape(0.46f, 0.012f), new Vector3(0f, 0.48f, 0f), Rotations.AboutY(30f), MaterialSlot.Energy)
             .Add(new OctahedronShape(new Vector3(0.14f, 0.2f, 0.14f)), new Vector3(0f, 0.9f, 0f), MaterialSlot.Crystal)
             .Add(new TorusShape(0.3f, 0.01f), new Vector3(0f, 0.7f, 0f), MaterialSlot.Energy);
        foreach (Vector3 marker in new[] { new Vector3(0.25f, 0.56f, 0.12f), new Vector3(-0.22f, 0.56f, -0.15f), new Vector3(0.05f, 0.56f, 0.3f) })
        {
            model.Add(new RoundConeShape(Vector3.Zero, new Vector3(0f, 0.08f, 0f), 0.035f, 0.01f), marker, MaterialSlot.Trim);
        }

        model.AddPair(new SdfPart(new BevelBoxShape(new Vector3(0.05f, 0.36f, 0.05f), 0.015f), new Vector3(0.75f, 0.36f, -0.3f), Quaternion.Identity, MaterialSlot.Plate))
             .AddPair(new SdfPart(new SphereShape(0.05f), new Vector3(0.75f, 0.78f, -0.3f), Quaternion.Identity, MaterialSlot.Energy));
    }

    private static void WeaponRack(ModelBuilder model)
    {
        model.AddPair(new SdfPart(new BevelBoxShape(new Vector3(0.04f, 0.38f, 0.04f), 0.01f), new Vector3(0.62f, 0.38f, -0.1f), Quaternion.Identity, MaterialSlot.Gunmetal))
             .Add(new BevelBoxShape(new Vector3(0.66f, 0.03f, 0.05f), 0.01f), new Vector3(0f, 0.55f, -0.1f), MaterialSlot.Gunmetal);
        RangedWeapons.Railgun(GearFrame.Aimed(model, new Vector3(-0.5f, 0.66f, 0f), new Vector3(1f, 0.06f, 0.04f)));
        RangedWeapons.Rifle(GearFrame.Aimed(model, new Vector3(-0.45f, 0.32f, 0.1f), new Vector3(1f, -0.03f, 0.08f)), 0.9f);
    }

    /// <summary>An armoured rack displaying a faceted breastplate, angular pauldrons and a full crested helm.</summary>
    private static void ArmorStand(ModelBuilder model)
    {
        model.Add(new BevelBoxShape(new Vector3(0.28f, 0.04f, 0.24f), 0.015f), new Vector3(0f, 0.03f, 0f), MaterialSlot.Gunmetal)
             .Add(new CylinderShape(0.045f, 0.34f, 0.01f), new Vector3(0f, 0.36f, 0f), MaterialSlot.Gunmetal)
             .Add(new TaperedBoxShape(new Vector3(0.23f, 0.25f, 0.15f), 1.32f, 0.035f), new Vector3(0f, 0.84f, 0f), MaterialSlot.Armor)
             .Add(new BevelBoxShape(new Vector3(0.21f, 0.16f, 0.06f), 0.03f), new Vector3(0f, 0.90f, 0.14f), MaterialSlot.Plate)
             .Add(new BevelBoxShape(new Vector3(0.24f, 0.045f, 0.16f), 0.015f), new Vector3(0f, 0.56f, 0f), MaterialSlot.Trim)
             .Add(new OctahedronShape(new Vector3(0.07f, 0.10f, 0.04f)), new Vector3(0f, 0.90f, 0.21f), MaterialSlot.Energy)
             .AddPair(new SdfPart(new BevelBoxShape(new Vector3(0.16f, 0.12f, 0.17f), 0.04f), new Vector3(0.40f, 1.04f, 0f), Rotations.AboutZ(-22f), MaterialSlot.Plate))
             .AddPair(new SdfPart(new BevelBoxShape(new Vector3(0.165f, 0.025f, 0.175f), 0.008f), new Vector3(0.42f, 0.95f, 0f), Rotations.AboutZ(-22f), MaterialSlot.Trim));
        HeadBuilder.Build(model, HeadKind.Crested, new Vector3(0f, 1.24f, 0.02f), new Vector3(0.14f, 0.15f, 0.145f), 1u);
    }
}
