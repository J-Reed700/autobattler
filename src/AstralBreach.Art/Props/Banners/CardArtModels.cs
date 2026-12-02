using System.Numerics;
using PixelForge.Rigging;
using PixelForge.Sdf;

namespace AstralBreach.Art.Props.Banners;

/// <summary>The diorama for each card family: one symmetrical hero prop on a ceremonial relic dais.</summary>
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
            case CardArtKind.AugmentAura: CrescentAura(model); break;
            case CardArtKind.AugmentFlux: CardRelicModels.FluxCoil(model); break;
            case CardArtKind.RelicChrono: CardRelicModels.ChronoAstrolabe(model); break;
            case CardArtKind.RelicReactor: CardRelicModels.ReactorCore(model); break;
            case CardArtKind.RelicSigil: CardRelicModels.ApexSigil(model); break;
            default: CardRelicModels.VoidReliquary(model); break;
        }
    }

    /// <summary>A stepped octagonal stone-and-trim ceremonial dais with glowing relay pylons.</summary>
    private static void AddStage(ModelBuilder model)
    {
        model.Add(new HexPrismShape(1.22f, 0.065f), new Vector3(0f, -0.065f, 0f), MaterialSlot.Stone)
             .Add(new HexPrismShape(1.32f, 0.048f), new Vector3(0f, -0.155f, 0f), MaterialSlot.PlinthTrim)
             .Add(new TorusShape(1.04f, 0.018f), new Vector3(0f, -0.004f, 0f), MaterialSlot.Energy)
             .AddPair(new SdfPart(new BevelBoxShape(new Vector3(0.08f, 0.09f, 0.08f), 0.015f),
                new Vector3(0.96f, 0.04f, 0.24f), Quaternion.Identity, MaterialSlot.Gunmetal))
             .AddPair(new SdfPart(new BevelBoxShape(new Vector3(0.09f, 0.025f, 0.09f), 0.008f),
                new Vector3(0.96f, 0.13f, 0.24f), Quaternion.Identity, MaterialSlot.Trim))
             .AddPair(new SdfPart(new OctahedronShape(new Vector3(0.055f, 0.08f, 0.055f)),
                new Vector3(0.96f, 0.22f, 0.24f), Quaternion.Identity, MaterialSlot.Energy));
    }

    /// <summary>An upright broadsword driven dead center into a symmetrical stepped obsidian plinth with energy arcs.</summary>
    private static void Strike(ModelBuilder model)
    {
        model.Add(new HexPrismShape(0.38f, 0.08f), new Vector3(0f, 0.08f, 0f), MaterialSlot.Stone)
             .Add(new BevelBoxShape(new Vector3(0.24f, 0.12f, 0.20f), 0.03f), new Vector3(0f, 0.16f, 0f), MaterialSlot.Gunmetal)
             .Add(new TaperedBoxShape(new Vector3(0.075f, 0.36f, 0.028f), 1.15f, 0.01f), new Vector3(0f, 0.54f, 0f), MaterialSlot.Plate)
             .Add(new BevelBoxShape(new Vector3(0.022f, 0.28f, 0.034f), 0.005f), new Vector3(0f, 0.56f, 0f), MaterialSlot.Energy)
             .Add(new BevelBoxShape(new Vector3(0.24f, 0.038f, 0.055f), 0.012f), new Vector3(0f, 0.90f, 0f), MaterialSlot.Trim)
             .Add(new CylinderShape(0.032f, 0.11f, 0.006f), new Vector3(0f, 1.04f, 0f), MaterialSlot.Armor)
             .Add(new OctahedronShape(new Vector3(0.065f, 0.075f, 0.065f)), new Vector3(0f, 1.18f, 0f), MaterialSlot.Trim)
             .Add(new TorusShape(0.46f, 0.026f), new Vector3(0f, 0.18f, 0f), MaterialSlot.Energy)
             .AddPair(new SdfPart(new OctahedronShape(new Vector3(0.065f, 0.26f, 0.045f)),
                new Vector3(0.42f, 0.42f, 0f), Rotations.AboutZ(-28f), MaterialSlot.Crystal));
    }

    /// <summary>An octagonal Aegis command holo-table with central projection prism, beacons and flanking emitters.</summary>
    private static void HoloTable(ModelBuilder model)
    {
        model.Add(new HexPrismShape(0.24f, 0.16f), new Vector3(0f, 0.16f, 0f), MaterialSlot.Gunmetal)
             .Add(new HexPrismShape(0.56f, 0.06f), new Vector3(0f, 0.38f, 0f), MaterialSlot.Armor)
             .Add(new HexPrismShape(0.59f, 0.025f), new Vector3(0f, 0.43f, 0f), MaterialSlot.Trim)
             .Add(new HexPrismShape(0.48f, 0.018f), new Vector3(0f, 0.46f, 0f), MaterialSlot.Energy)
             .Add(new OctahedronShape(new Vector3(0.14f, 0.24f, 0.14f)), new Vector3(0f, 0.86f, 0f), MaterialSlot.Crystal)
             .Add(new TorusShape(0.32f, 0.022f), new Vector3(0f, 0.72f, 0f), MaterialSlot.Energy)
             .AddPair(new SdfPart(new BevelBoxShape(new Vector3(0.055f, 0.36f, 0.055f), 0.012f),
                new Vector3(0.68f, 0.36f, -0.10f), Quaternion.Identity, MaterialSlot.Plate))
             .AddPair(new SdfPart(new SphereShape(0.06f), new Vector3(0.68f, 0.78f, -0.10f), Quaternion.Identity, MaterialSlot.Energy))
             .AddPair(new SdfPart(new RoundConeShape(Vector3.Zero, new Vector3(0f, 0.11f, 0f), 0.04f, 0.01f),
                new Vector3(0.28f, 0.49f, 0.12f), Quaternion.Identity, MaterialSlot.Trim));
    }

    /// <summary>A gilded Forge war-trophy shrine displaying a straight molten greatsword flanked by halberds.</summary>
    private static void WeaponRack(ModelBuilder model)
    {
        model.Add(new HexPrismShape(0.44f, 0.07f), new Vector3(0f, 0.07f, 0f), MaterialSlot.Gunmetal)
             .Add(new BevelBoxShape(new Vector3(0.52f, 0.045f, 0.12f), 0.012f), new Vector3(0f, 0.44f, -0.06f), MaterialSlot.Trim)
             .AddPair(new SdfPart(new BevelBoxShape(new Vector3(0.045f, 0.28f, 0.055f), 0.01f),
                new Vector3(0.46f, 0.30f, -0.06f), Quaternion.Identity, MaterialSlot.Gunmetal))
             .Add(new BevelBoxShape(new Vector3(0.08f, 0.42f, 0.028f), 0.01f), new Vector3(0f, 0.64f, 0.02f), MaterialSlot.Plate)
             .Add(new TaperedBoxShape(new Vector3(0.075f, 0.12f, 0.026f), 0.1f, 0.008f), new Vector3(0f, 1.15f, 0.02f), MaterialSlot.Plate)
             .Add(new BevelBoxShape(new Vector3(0.028f, 0.36f, 0.036f), 0.006f), new Vector3(0f, 0.66f, 0.025f), MaterialSlot.Lava)
             .Add(new BevelBoxShape(new Vector3(0.22f, 0.036f, 0.05f), 0.01f), new Vector3(0f, 0.25f, 0.02f), MaterialSlot.Trim)
             .Add(new CylinderShape(0.03f, 0.09f, 0.006f), new Vector3(0f, 0.14f, 0.02f), MaterialSlot.Armor)
             .AddPair(new SdfPart(new CylinderShape(0.022f, 0.48f, 0.005f),
                new Vector3(0.28f, 0.56f, -0.04f), Rotations.AboutZ(-20f), MaterialSlot.Gunmetal))
             .AddPair(new SdfPart(new BevelBoxShape(new Vector3(0.11f, 0.14f, 0.026f), 0.012f),
                new Vector3(0.42f, 0.88f, -0.04f), Rotations.AboutZ(-20f), MaterialSlot.Plate))
             .AddPair(new SdfPart(new BevelBoxShape(new Vector3(0.035f, 0.14f, 0.032f), 0.008f),
                new Vector3(0.48f, 0.86f, -0.04f), Rotations.AboutZ(-20f), MaterialSlot.Lava));
    }

    /// <summary>A headless Chrono-plate cuirass stand with sculpted pauldrons, chest crystal and gilded belt.</summary>
    private static void ArmorStand(ModelBuilder model)
    {
        model.Add(new HexPrismShape(0.32f, 0.06f), new Vector3(0f, 0.06f, 0f), MaterialSlot.Gunmetal)
             .Add(new CylinderShape(0.055f, 0.24f, 0.01f), new Vector3(0f, 0.28f, 0f), MaterialSlot.Trim)
             .Add(new TaperedBoxShape(new Vector3(0.25f, 0.27f, 0.15f), 1.32f, 0.03f), new Vector3(0f, 0.72f, 0f), MaterialSlot.Armor)
             .Add(new BevelBoxShape(new Vector3(0.22f, 0.18f, 0.07f), 0.025f), new Vector3(0f, 0.76f, 0.12f), MaterialSlot.Plate)
             .Add(new BevelBoxShape(new Vector3(0.27f, 0.055f, 0.17f), 0.014f), new Vector3(0f, 0.44f, 0f), MaterialSlot.Trim)
             .Add(new CylinderShape(0.10f, 0.07f, 0.015f), new Vector3(0f, 1.03f, 0f), MaterialSlot.Trim)
             .Add(new OctahedronShape(new Vector3(0.08f, 0.12f, 0.045f)), new Vector3(0f, 0.78f, 0.18f), MaterialSlot.Energy)
             .AddPair(new SdfPart(new BevelBoxShape(new Vector3(0.17f, 0.14f, 0.17f), 0.035f),
                new Vector3(0.39f, 0.90f, 0f), Rotations.AboutZ(-20f), MaterialSlot.Plate))
             .AddPair(new SdfPart(new BevelBoxShape(new Vector3(0.18f, 0.032f, 0.18f), 0.008f),
                new Vector3(0.41f, 0.80f, 0f), Rotations.AboutZ(-20f), MaterialSlot.Trim))
             .AddPair(new SdfPart(new BevelBoxShape(new Vector3(0.09f, 0.13f, 0.12f), 0.015f),
                new Vector3(0.22f, 0.34f, 0.04f), Rotations.AboutZ(12f), MaterialSlot.Trim));
    }

    /// <summary>An Eclipse crescent altar cradling a faceted focus prism, outer halo and twin crystal shards.</summary>
    private static void CrescentAura(ModelBuilder model)
    {
        model.Add(new HexPrismShape(0.34f, 0.07f), new Vector3(0f, 0.07f, 0f), MaterialSlot.Stone)
             .Add(new CylinderShape(0.21f, 0.07f, 0.015f), new Vector3(0f, 0.20f, 0f), MaterialSlot.Trim)
             .Add(new OctahedronShape(new Vector3(0.16f, 0.28f, 0.15f)), new Vector3(0f, 0.68f, 0f), MaterialSlot.Crystal)
             .Add(new OctahedronShape(new Vector3(0.09f, 0.16f, 0.17f)), new Vector3(0f, 0.68f, 0.02f), MaterialSlot.Energy)
             .Add(new TorusShape(0.50f, 0.028f), new Vector3(0f, 0.68f, -0.04f), Rotations.AboutX(90f), MaterialSlot.Trim)
             .AddPair(new SdfPart(new OctahedronShape(new Vector3(0.07f, 0.16f, 0.07f)),
                new Vector3(0.64f, 0.42f, 0f), Quaternion.Identity, MaterialSlot.Crystal));

        Vector3[] horn = SplineChain.SampleQuadratic(new(0f, 0.26f, 0f), new(0.40f, 0.38f, 0f), new(0.30f, 0.90f, 0f), 4);
        for (int seg = 0; seg < horn.Length - 1; seg++)
        {
            float rA = float.Lerp(0.082f, 0.020f, seg / 4f);
            float rB = float.Lerp(0.082f, 0.020f, (seg + 1) / 4f);
            model.AddPair(new SdfPart(new RoundConeShape(horn[seg], horn[seg + 1], rA, rB),
                Vector3.Zero, Quaternion.Identity, MaterialSlot.Trim));
        }
    }
}
