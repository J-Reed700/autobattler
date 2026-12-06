using System.Collections.Immutable;
using System.Numerics;
using PixelForge.Sdf;

namespace AstralBreach.Art.Props.Emblems;

/// <summary>
/// The 3D subject of each Star Chart map medallion, sculpted with exact polygons, continuous Bézier curves,
/// lathed forms, and clean part groups so every emblem reads sharply inside circular/octagonal rims and 36px badges.
/// </summary>
public static class MapEmblemModels
{
    private static readonly ImmutableArray<Vector2> BroadswordBlade =
    [
        new(-0.070f, -0.34f), new(-0.066f, 0.36f), new(0.000f, 0.56f),
        new(0.066f, 0.36f), new(0.070f, -0.34f),
    ];

    private static readonly ImmutableArray<Vector2> BroadswordFuller =
    [
        new(-0.022f, -0.28f), new(-0.018f, 0.32f), new(0.000f, 0.44f),
        new(0.018f, 0.32f), new(0.022f, -0.28f),
    ];

    private static readonly ImmutableArray<Vector2> ShieldOuter =
    [
        new(0.00f, 0.54f), new(0.24f, 0.51f), new(0.42f, 0.46f), new(0.43f, 0.19f),
        new(0.38f, -0.05f), new(0.26f, -0.29f), new(0.13f, -0.44f), new(0.00f, -0.55f),
        new(-0.13f, -0.44f), new(-0.26f, -0.29f), new(-0.38f, -0.05f), new(-0.43f, 0.19f),
        new(-0.42f, 0.46f), new(-0.24f, 0.51f),
    ];

    private static readonly ImmutableArray<Vector2> ShieldInner =
    [
        new(0.00f, 0.45f), new(0.20f, 0.42f), new(0.34f, 0.38f), new(0.35f, 0.16f),
        new(0.30f, -0.05f), new(0.20f, -0.25f), new(0.09f, -0.37f), new(0.00f, -0.45f),
        new(-0.09f, -0.37f), new(-0.20f, -0.25f), new(-0.30f, -0.05f), new(-0.35f, 0.16f),
        new(-0.34f, 0.38f), new(-0.20f, 0.42f),
    ];

    private static readonly ImmutableArray<Vector2> ShieldVerticalBar =
    [
        new(0.00f, 0.40f), new(0.044f, 0.31f), new(0.038f, -0.27f),
        new(0.00f, -0.40f), new(-0.038f, -0.27f), new(-0.044f, 0.31f),
    ];

    private static readonly ImmutableArray<Vector2> ShieldCrossBar =
    [
        new(-0.30f, 0.04f), new(-0.22f, 0.082f), new(0.22f, 0.082f),
        new(0.30f, 0.04f), new(0.22f, -0.002f), new(-0.22f, -0.002f),
    ];

    private static readonly ImmutableArray<Vector2> AnvilSilhouette =
    [
        new(-0.36f, 0.00f), new(0.38f, 0.00f), new(0.38f, 0.08f), new(0.26f, 0.14f),
        new(0.22f, 0.30f), new(0.38f, 0.36f), new(0.46f, 0.48f), new(0.46f, 0.56f),
        new(-0.24f, 0.56f), new(-0.62f, 0.46f), new(-0.62f, 0.42f), new(-0.30f, 0.32f),
        new(-0.18f, 0.28f), new(-0.22f, 0.14f), new(-0.36f, 0.08f),
    ];

    private static readonly ImmutableArray<Vector2> HammerHeadProfile =
    [
        new(-0.100f, -0.180f), new(0.100f, -0.180f), new(0.100f, 0.122f),
        new(0.042f, 0.205f), new(-0.042f, 0.205f), new(-0.100f, 0.122f),
    ];

    private static readonly ImmutableArray<Vector2> SkullEyeSlit =
    [
        new(-0.060f, -0.028f), new(0.066f, 0.036f), new(0.034f, -0.038f),
    ];

    private static readonly ImmutableArray<Vector2> ScalePillarProfile =
    [
        new(0.000f, 0.00f), new(0.235f, 0.00f), new(0.235f, 0.048f), new(0.165f, 0.09f),
        new(0.105f, 0.14f), new(0.050f, 0.19f), new(0.042f, 0.45f), new(0.064f, 0.50f),
        new(0.038f, 0.55f), new(0.034f, 0.78f), new(0.064f, 0.83f), new(0.040f, 0.89f),
        new(0.000f, 0.91f),
    ];

    public static SdfModel Build(MapEmblemKind kind)
    {
        var model = new ModelBuilder();
        switch (kind)
        {
            case MapEmblemKind.Skirmish: CrossedBlades(model); break;
            case MapEmblemKind.Elite: CrownedSkull(model); break;
            case MapEmblemKind.Forge: ForgeAnvil(model); break;
            case MapEmblemKind.Market: BalanceScales(model); break;
            case MapEmblemKind.Shrine: CrescentShrine(model); break;
            case MapEmblemKind.Vault: VaultChest(model); break;
            case MapEmblemKind.Armory: CrestShield(model); break;
            default: throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown map emblem kind.");
        }

        return model.Build();
    }

    /// <summary>Bold floating crossed broadswords with beveled fullers, distinct sweeping gold guards, and a tight center clasp.</summary>
    private static void CrossedBlades(ModelBuilder model)
    {
        int bladeGroup = model.AllocateGroupId();
        int guardGroup = model.AllocateGroupId();
        int hiltGroup = model.AllocateGroupId();
        int bossGroup = model.AllocateGroupId();
        Quaternion turn = Rotations.AboutZ(-38f);
        var hub = new Vector3(0f, 0.04f, 0f);
        var blade = new PolygonExtrudeShape(BroadswordBlade, 0.022f, 0.010f);
        var fuller = new PolygonExtrudeShape(BroadswordFuller, 0.028f, 0.006f);
        var quillonRight = new QuadraticBezierShape(new(0f, 0f, 0f), new(0.085f, -0.018f, 0f), new(0.155f, 0.040f, 0f), 0.030f, 0.018f);
        var quillonLeft = new QuadraticBezierShape(new(0f, 0f, 0f), new(-0.085f, -0.018f, 0f), new(-0.155f, 0.040f, 0f), 0.030f, 0.018f);
        Vector3 guardAt = hub + Vector3.Transform(new Vector3(0f, -0.34f, 0.01f), turn);
        model.AddPair(new SdfPart(blade, hub, turn, MaterialSlot.Plate) { GroupId = bladeGroup })
             .AddPair(new SdfPart(fuller, hub + new Vector3(0f, 0f, 0.004f), turn, MaterialSlot.Gunmetal) { GroupId = bladeGroup })
             .AddPair(new SdfPart(quillonRight, guardAt, turn, MaterialSlot.Trim) { GroupId = guardGroup })
             .AddPair(new SdfPart(quillonLeft, guardAt, turn, MaterialSlot.Trim) { GroupId = guardGroup })
             .AddPair(new SdfPart(new SphereShape(0.026f), hub + Vector3.Transform(new Vector3(0.155f, -0.30f, 0.01f), turn), Quaternion.Identity, MaterialSlot.Trim) { GroupId = guardGroup })
             .AddPair(new SdfPart(new SphereShape(0.026f), hub + Vector3.Transform(new Vector3(-0.155f, -0.30f, 0.01f), turn), Quaternion.Identity, MaterialSlot.Trim) { GroupId = guardGroup })
             .AddPair(new SdfPart(new CylinderShape(0.026f, 0.105f, 0.008f), hub + Vector3.Transform(new Vector3(0f, -0.45f, 0f), turn), turn, MaterialSlot.Cloth) { GroupId = hiltGroup })
             .AddPair(new SdfPart(new TorusShape(0.032f, 0.011f), hub + Vector3.Transform(new Vector3(0f, -0.45f, 0f), turn), turn, MaterialSlot.Trim) { GroupId = guardGroup })
             .AddPair(new SdfPart(new OctahedronShape(new Vector3(0.048f, 0.054f, 0.042f)), hub + Vector3.Transform(new Vector3(0f, -0.56f, 0f), turn), turn, MaterialSlot.Trim) { GroupId = guardGroup })
             .Add(new SdfPart(new OctahedronShape(new Vector3(0.115f, 0.135f, 0.042f)), hub + new Vector3(0f, 0f, 0.035f), Quaternion.Identity, MaterialSlot.Trim) { GroupId = bossGroup })
             .Add(new SdfPart(new OctahedronShape(new Vector3(0.088f, 0.105f, 0.046f)), hub + new Vector3(0f, 0f, 0.044f), Quaternion.Identity, MaterialSlot.Armor) { GroupId = bossGroup })
             .Add(new SdfPart(new OctahedronShape(new Vector3(0.054f, 0.078f, 0.042f)), hub + new Vector3(0f, 0f, 0.062f), Quaternion.Identity, MaterialSlot.Energy) { GroupId = bossGroup });
    }

    /// <summary>Menacing angular horned war-skull with hollowed temples, deep glowing eye sockets, distinct fangs, and a 3-point war-crown.</summary>
    private static void CrownedSkull(ModelBuilder model)
    {
        int skullGroup = model.AllocateGroupId();
        int crownGroup = model.AllocateGroupId();
        int hornGroup = model.AllocateGroupId();
        int eyeGroup = model.AllocateGroupId();
        var head = new Vector3(0f, 0.06f, 0f);
        AddSkullCranium(model, head, skullGroup);
        AddSkullFaceAndTeeth(model, head, skullGroup, eyeGroup);
        AddSkullHornsAndCrown(model, head, crownGroup, hornGroup);
    }

    private static void AddSkullCranium(ModelBuilder model, Vector3 head, int skullGroup)
    {
        model.Add(new SdfPart(new EllipsoidShape(new Vector3(0.285f, 0.275f, 0.25f)), head + new Vector3(0f, 0.06f, -0.02f), Quaternion.Identity, MaterialSlot.Bone) { GroupId = skullGroup })
             .AddPair(new SdfPart(new BevelBoxShape(new Vector3(0.145f, 0.042f, 0.10f), 0.022f), head + new Vector3(0.112f, 0.078f, 0.165f), Rotations.AboutZ(-16f), MaterialSlot.Bone, 0.04f) { GroupId = skullGroup })
             .AddPair(new SdfPart(new BevelBoxShape(new Vector3(0.088f, 0.062f, 0.11f), 0.026f), head + new Vector3(0.205f, -0.095f, 0.125f), Rotations.AboutZ(18f), MaterialSlot.Bone, 0.03f) { GroupId = skullGroup })
             .Add(new SdfPart(new TaperedBoxShape(new Vector3(0.175f, 0.110f, 0.125f), 0.72f, 0.024f), head + new Vector3(0f, -0.185f, 0.115f), Rotations.AboutZ(180f), MaterialSlot.Bone, 0.025f) { GroupId = skullGroup })
             .Carve(new EllipsoidShape(new Vector3(0.095f, 0.115f, 0.13f)), head + new Vector3(0.28f, 0.03f, 0.06f), Quaternion.Identity, 0.022f)
             .Carve(new EllipsoidShape(new Vector3(0.095f, 0.115f, 0.13f)), head + new Vector3(-0.28f, 0.03f, 0.06f), Quaternion.Identity, 0.022f)
             .Carve(new EllipsoidShape(new Vector3(0.106f, 0.080f, 0.125f)), head + new Vector3(0.112f, -0.015f, 0.225f), Rotations.AboutZ(-16f), 0.014f)
             .Carve(new EllipsoidShape(new Vector3(0.106f, 0.080f, 0.125f)), head + new Vector3(-0.112f, -0.015f, 0.225f), Rotations.AboutZ(16f), 0.014f)
             .Carve(new OctahedronShape(new Vector3(0.044f, 0.070f, 0.095f)), head + new Vector3(0f, -0.135f, 0.235f), Quaternion.Identity, 0.008f);
    }

    private static void AddSkullFaceAndTeeth(ModelBuilder model, Vector3 head, int skullGroup, int eyeGroup)
    {
        var eyeSlit = new PolygonExtrudeShape(SkullEyeSlit, 0.026f, 0.006f);
        model.AddPair(new SdfPart(new EllipsoidShape(new Vector3(0.094f, 0.066f, 0.045f)), head + new Vector3(0.112f, -0.015f, 0.175f), Rotations.AboutZ(-16f), MaterialSlot.Abyss) { GroupId = eyeGroup })
             .AddPair(new SdfPart(eyeSlit, head + new Vector3(0.112f, -0.016f, 0.218f), Quaternion.Identity, MaterialSlot.Energy) { GroupId = eyeGroup })
             .Add(new SdfPart(new OctahedronShape(new Vector3(0.036f, 0.056f, 0.04f)), head + new Vector3(0f, -0.135f, 0.205f), Quaternion.Identity, MaterialSlot.Abyss) { GroupId = eyeGroup })
             .AddPair(new SdfPart(new RoundConeShape(head + new Vector3(0.115f, -0.235f, 0.175f), head + new Vector3(0.102f, -0.375f, 0.175f), 0.032f, 0.006f), Vector3.Zero, Quaternion.Identity, MaterialSlot.Bone) { GroupId = skullGroup })
             .AddPair(new SdfPart(new RoundConeShape(head + new Vector3(0.048f, -0.245f, 0.192f), head + new Vector3(0.046f, -0.340f, 0.192f), 0.024f, 0.014f), Vector3.Zero, Quaternion.Identity, MaterialSlot.Bone) { GroupId = skullGroup })
             .Add(new SdfPart(new RoundConeShape(head + new Vector3(0f, -0.245f, 0.200f), head + new Vector3(0f, -0.335f, 0.200f), 0.022f, 0.014f), Vector3.Zero, Quaternion.Identity, MaterialSlot.Bone) { GroupId = skullGroup })
             .Carve(new BevelBoxShape(new Vector3(0.010f, 0.075f, 0.06f), 0.002f), head + new Vector3(0.080f, -0.315f, 0.195f), Quaternion.Identity)
             .Carve(new BevelBoxShape(new Vector3(0.010f, 0.075f, 0.06f), 0.002f), head + new Vector3(-0.080f, -0.315f, 0.195f), Quaternion.Identity)
             .Carve(new BevelBoxShape(new Vector3(0.009f, 0.075f, 0.06f), 0.002f), head + new Vector3(0.024f, -0.315f, 0.200f), Quaternion.Identity)
             .Carve(new BevelBoxShape(new Vector3(0.009f, 0.075f, 0.06f), 0.002f), head + new Vector3(-0.024f, -0.315f, 0.200f), Quaternion.Identity);
    }

    private static void AddSkullHornsAndCrown(ModelBuilder model, Vector3 head, int crownGroup, int hornGroup)
    {
        var hornCurve = new QuadraticBezierShape(
            head + new Vector3(0.22f, 0.09f, -0.02f),
            head + new Vector3(0.54f, 0.15f, -0.04f),
            head + new Vector3(0.35f, 0.54f, 0.04f),
            0.082f,
            0.012f);
        var browBand = new QuadraticBezierShape(
            head + new Vector3(0f, 0.185f, 0.215f),
            head + new Vector3(0.11f, 0.195f, 0.20f),
            head + new Vector3(0.185f, 0.225f, 0.145f),
            0.036f,
            0.030f);
        model.AddPair(new SdfPart(hornCurve, Vector3.Zero, Quaternion.Identity, MaterialSlot.Gunmetal) { GroupId = hornGroup })
             .AddPair(new SdfPart(new TorusShape(0.086f, 0.020f), head + new Vector3(0.24f, 0.10f, -0.02f), Rotations.AboutZ(72f), MaterialSlot.Trim) { GroupId = crownGroup })
             .AddPair(new SdfPart(browBand, Vector3.Zero, Quaternion.Identity, MaterialSlot.Gold) { GroupId = crownGroup })
             .Add(new SdfPart(new RoundConeShape(head + new Vector3(0f, 0.20f, 0.21f), head + new Vector3(0f, 0.54f, 0.17f), 0.062f, 0.008f), Vector3.Zero, Quaternion.Identity, MaterialSlot.Gold) { GroupId = crownGroup })
             .AddPair(new SdfPart(new RoundConeShape(head + new Vector3(0.175f, 0.22f, 0.15f), head + new Vector3(0.230f, 0.46f, 0.13f), 0.048f, 0.008f), Vector3.Zero, Quaternion.Identity, MaterialSlot.Gold) { GroupId = crownGroup })
             .Add(new SdfPart(new OctahedronShape(new Vector3(0.038f, 0.056f, 0.035f)), head + new Vector3(0f, 0.265f, 0.245f), Quaternion.Identity, MaterialSlot.Energy) { GroupId = crownGroup });
    }

    /// <summary>Sharp-horned blacksmith anvil with an unobstructed diagonal hammer poised over a glowing molten bar.</summary>
    private static void ForgeAnvil(ModelBuilder model)
    {
        int baseGroup = model.AllocateGroupId();
        int anvilGroup = model.AllocateGroupId();
        int faceGroup = model.AllocateGroupId();
        int ingotGroup = model.AllocateGroupId();
        int hammerGroup = model.AllocateGroupId();
        var anvil = new PolygonExtrudeShape(AnvilSilhouette, 0.165f, 0.020f);
        var hammerHead = new PolygonExtrudeShape(HammerHeadProfile, 0.084f, 0.018f);
        Quaternion hammerTilt = Rotations.AboutZ(-14f);
        var hammerPos = new Vector3(0.04f, 0.94f, 0.06f);
        model.Add(new SdfPart(new CylinderShape(0.45f, 0.028f, 0.010f), new Vector3(-0.04f, -0.028f, 0f), Quaternion.Identity, MaterialSlot.Plinth) { GroupId = baseGroup })
             .Add(new SdfPart(anvil, Vector3.Zero, Quaternion.Identity, MaterialSlot.Gunmetal) { GroupId = anvilGroup })
             .Add(new SdfPart(new BevelBoxShape(new Vector3(0.355f, 0.032f, 0.175f), 0.010f), new Vector3(0.11f, 0.565f, 0f), Quaternion.Identity, MaterialSlot.Plate) { GroupId = faceGroup })
             .Add(new SdfPart(new CapsuleShape(new(-0.11f, 0.618f, 0.03f), new(0.17f, 0.618f, -0.01f), 0.029f), Vector3.Zero, Quaternion.Identity, MaterialSlot.Lava) { GroupId = ingotGroup })
             .Add(new SdfPart(new OctahedronShape(new Vector3(0.024f, 0.024f, 0.024f)), new Vector3(-0.24f, 0.70f, 0.06f), Quaternion.Identity, MaterialSlot.Lava) { GroupId = ingotGroup })
             .Add(new SdfPart(new OctahedronShape(new Vector3(0.020f, 0.020f, 0.020f)), new Vector3(0.28f, 0.68f, 0.05f), Quaternion.Identity, MaterialSlot.Lava) { GroupId = ingotGroup })
             .Add(new SdfPart(hammerHead, hammerPos, hammerTilt, MaterialSlot.Plate) { GroupId = hammerGroup })
             .Add(new SdfPart(new BevelBoxShape(new Vector3(0.106f, 0.049f, 0.092f), 0.012f), hammerPos + Vector3.Transform(new Vector3(0f, -0.01f, 0f), hammerTilt), hammerTilt, MaterialSlot.Trim) { GroupId = hammerGroup })
             .Add(new SdfPart(new CapsuleShape(hammerPos + Vector3.Transform(new Vector3(0.06f, -0.01f, 0f), hammerTilt), hammerPos + Vector3.Transform(new Vector3(0.54f, -0.01f, 0f), hammerTilt), 0.035f), Vector3.Zero, Quaternion.Identity, MaterialSlot.Wood) { GroupId = hammerGroup })
             .Add(new SdfPart(new SphereShape(0.046f), hammerPos + Vector3.Transform(new Vector3(0.55f, -0.01f, 0f), hammerTilt), Quaternion.Identity, MaterialSlot.Trim) { GroupId = hammerGroup });
    }

    /// <summary>Ornate gilded balance scales with a lathed pillar, arched Bézier crossbar, concave bowls, and distinct gold coin stacks.</summary>
    private static void BalanceScales(ModelBuilder model)
    {
        int pillarGroup = model.AllocateGroupId();
        int beamGroup = model.AllocateGroupId();
        int chainGroup = model.AllocateGroupId();
        int panGroup = model.AllocateGroupId();
        int coinA = model.AllocateGroupId();
        int coinB = model.AllocateGroupId();
        var beam = new QuadraticBezierShape(new(0f, 0.80f, 0f), new(0.22f, 0.90f, 0f), new(0.43f, 0.78f, 0f), 0.028f, 0.020f);
        var bowl = new CutHollowSphereShape(0.175f, -0.042f, 0.018f);
        var coin = new CylinderShape(0.048f, 0.015f, 0.005f);
        model.Add(new SdfPart(new LatheShape(ScalePillarProfile, 0.008f), Vector3.Zero, Quaternion.Identity, MaterialSlot.Trim) { GroupId = pillarGroup })
             .Add(new SdfPart(new CylinderShape(0.240f, 0.024f, 0.008f), new Vector3(0f, 0.022f, 0f), Quaternion.Identity, MaterialSlot.Armor) { GroupId = pillarGroup })
             .Add(new SdfPart(new TorusShape(0.056f, 0.014f), new Vector3(0f, 0.50f, 0f), Quaternion.Identity, MaterialSlot.Armor) { GroupId = pillarGroup })
             .Add(new SdfPart(new OctahedronShape(new Vector3(0.064f, 0.098f, 0.064f)), new Vector3(0f, 0.985f, 0f), Quaternion.Identity, MaterialSlot.Energy) { GroupId = beamGroup })
             .AddPair(new SdfPart(beam, Vector3.Zero, Quaternion.Identity, MaterialSlot.Trim) { GroupId = beamGroup })
             .AddPair(new SdfPart(new SphereShape(0.042f), new Vector3(0.43f, 0.78f, 0f), Quaternion.Identity, MaterialSlot.Trim) { GroupId = beamGroup })
             .AddPair(new SdfPart(new CapsuleShape(new(0.43f, 0.75f, 0f), new(0.285f, 0.375f, 0f), 0.013f), Vector3.Zero, Quaternion.Identity, MaterialSlot.Plate) { GroupId = chainGroup })
             .AddPair(new SdfPart(new CapsuleShape(new(0.43f, 0.75f, 0f), new(0.575f, 0.375f, 0f), 0.013f), Vector3.Zero, Quaternion.Identity, MaterialSlot.Plate) { GroupId = chainGroup })
             .AddPair(new SdfPart(bowl, new Vector3(0.43f, 0.42f, 0f), Quaternion.Identity, MaterialSlot.Trim) { GroupId = panGroup })
             .AddPair(new SdfPart(new TorusShape(0.168f, 0.016f), new Vector3(0.43f, 0.378f, 0f), Quaternion.Identity, MaterialSlot.Trim) { GroupId = panGroup })
             .AddPair(new SdfPart(coin, new Vector3(0.385f, 0.385f, 0.02f), Quaternion.Identity, MaterialSlot.Gold) { GroupId = coinA })
             .AddPair(new SdfPart(coin, new Vector3(0.385f, 0.422f, 0.02f), Quaternion.Identity, MaterialSlot.Gold) { GroupId = coinA })
             .AddPair(new SdfPart(coin, new Vector3(0.385f, 0.458f, 0.02f), Quaternion.Identity, MaterialSlot.Gold) { GroupId = coinA })
             .AddPair(new SdfPart(coin, new Vector3(0.475f, 0.385f, -0.01f), Quaternion.Identity, MaterialSlot.Gold) { GroupId = coinB })
             .AddPair(new SdfPart(coin, new Vector3(0.475f, 0.422f, -0.01f), Quaternion.Identity, MaterialSlot.Gold) { GroupId = coinB });
    }

    /// <summary>Stepped astral altar cradling a smooth inward-sweeping golden crescent, floating crystal, and clean eclipse halo.</summary>
    private static void CrescentShrine(ModelBuilder model)
    {
        int altarGroup = model.AllocateGroupId();
        int crescentGroup = model.AllocateGroupId();
        int haloGroup = model.AllocateGroupId();
        int crystalGroup = model.AllocateGroupId();
        var crescent = new QuadraticBezierShape(new(0f, 0.21f, 0f), new(0.42f, 0.28f, 0f), new(0.19f, 0.79f, 0f), 0.070f, 0.012f);
        model.Add(new SdfPart(new HexPrismShape(0.30f, 0.036f), new Vector3(0f, 0.036f, 0f), Rotations.AboutY(30f), MaterialSlot.Stone) { GroupId = altarGroup })
             .Add(new SdfPart(new HexPrismShape(0.21f, 0.036f), new Vector3(0f, 0.105f, 0f), Rotations.AboutY(30f), MaterialSlot.Armor) { GroupId = altarGroup })
             .Add(new SdfPart(new CylinderShape(0.155f, 0.026f, 0.008f), new Vector3(0f, 0.165f, 0f), Quaternion.Identity, MaterialSlot.Trim) { GroupId = altarGroup })
             .Add(new SdfPart(new TorusShape(0.455f, 0.028f), new Vector3(0f, 0.61f, -0.08f), Rotations.AboutX(90f), MaterialSlot.Trim) { GroupId = haloGroup })
             .AddPair(new SdfPart(crescent, Vector3.Zero, Quaternion.Identity, MaterialSlot.Trim) { GroupId = crescentGroup })
             .Add(new SdfPart(new OctahedronShape(new Vector3(0.135f, 0.235f, 0.130f)), new Vector3(0f, 0.56f, 0.02f), Quaternion.Identity, MaterialSlot.Crystal) { GroupId = crystalGroup })
             .Add(new SdfPart(new OctahedronShape(new Vector3(0.070f, 0.135f, 0.140f)), new Vector3(0f, 0.56f, 0.04f), Quaternion.Identity, MaterialSlot.Energy) { GroupId = crystalGroup });
    }

    /// <summary>Sharpened 3/4 treasure chest with wide-open banded lid, keyhole clasp, diamond, ruby, lustrous pearl, and silver/gold coins.</summary>
    private static void VaultChest(ModelBuilder model)
    {
        int baseGroup = model.AllocateGroupId();
        int woodGroup = model.AllocateGroupId();
        int strapGroup = model.AllocateGroupId();
        int diamondGroup = model.AllocateGroupId();
        int rubyGroup = model.AllocateGroupId();
        int coinGroup = model.AllocateGroupId();
        Quaternion turn = Rotations.AboutY(-25f);
        Vector3 W(float x, float y, float z) => Vector3.Transform(new Vector3(x, y, z), turn);
        Quaternion lidTurn = turn * Rotations.AboutX(-46f);
        model.Add(new SdfPart(new CylinderShape(0.52f, 0.030f, 0.012f), new Vector3(0f, -0.030f, 0f), Quaternion.Identity, MaterialSlot.Plinth) { GroupId = baseGroup })
             .Add(new SdfPart(new BevelBoxShape(new Vector3(0.39f, 0.185f, 0.24f), 0.024f), W(0f, 0.185f, 0f), turn, MaterialSlot.Wood) { GroupId = woodGroup })
             .Add(new SdfPart(new BevelBoxShape(new Vector3(0.33f, 0.024f, 0.18f), 0.008f), W(0f, 0.352f, 0f), turn, MaterialSlot.Abyss) { GroupId = woodGroup })
             .Add(new SdfPart(new BevelBoxShape(new Vector3(0.40f, 0.095f, 0.245f), 0.042f), W(0f, 0.54f, -0.15f), lidTurn, MaterialSlot.Wood) { GroupId = woodGroup });
        foreach (float x in new[] { -0.28f, 0f, 0.28f })
        {
            model.Add(new SdfPart(new BevelBoxShape(new Vector3(0.035f, 0.200f, 0.258f), 0.010f), W(x, 0.185f, 0f), turn, MaterialSlot.Gold) { GroupId = strapGroup })
                 .Add(new SdfPart(new BevelBoxShape(new Vector3(0.035f, 0.105f, 0.260f), 0.012f), W(x, 0.54f, -0.15f), lidTurn, MaterialSlot.Gold) { GroupId = strapGroup });
        }

        AddVaultTreasureHoard(model, W, turn, diamondGroup, rubyGroup, coinGroup, woodGroup);
        AddVaultClaspAndSpill(model, W, turn, strapGroup, coinGroup);
    }

    private static void AddVaultTreasureHoard(
        ModelBuilder model,
        Func<float, float, float, Vector3> world,
        Quaternion turn,
        int diamondGroup,
        int rubyGroup,
        int coinGroup,
        int shadowGroup)
    {
        int pearlGroup = model.AllocateGroupId();
        var coin = new CylinderShape(0.062f, 0.016f, 0.006f);
        model.Add(new SdfPart(new OctahedronShape(new Vector3(0.082f, 0.125f, 0.082f)), world(-0.20f, 0.445f, 0.04f), turn * Rotations.AboutZ(12f), MaterialSlot.Crystal) { GroupId = diamondGroup })
             .Add(new SdfPart(new OctahedronShape(new Vector3(0.086f, 0.130f, 0.086f)), world(0.18f, 0.450f, 0.04f), turn * Rotations.AboutZ(-14f), MaterialSlot.Lava) { GroupId = rubyGroup })
             .Add(new SdfPart(new SphereShape(0.056f), world(-0.01f, 0.450f, 0.03f), Quaternion.Identity, MaterialSlot.Bone) { GroupId = pearlGroup })
             .Add(new SdfPart(coin, world(-0.08f, 0.390f, 0.09f), Rotations.AboutZ(10f), MaterialSlot.Gold) { GroupId = coinGroup })
             .Add(new SdfPart(coin, world(0.04f, 0.390f, 0.10f), Rotations.AboutZ(-8f), MaterialSlot.Plate) { GroupId = coinGroup })
             .Add(new SdfPart(coin, world(-0.02f, 0.415f, -0.02f), Rotations.AboutZ(6f), MaterialSlot.Gold) { GroupId = coinGroup })
             .Add(new SdfPart(coin, world(0.08f, 0.412f, -0.03f), Rotations.AboutZ(-12f), MaterialSlot.Gold) { GroupId = coinGroup })
             .Add(new SdfPart(coin, world(-0.14f, 0.388f, -0.04f), Rotations.AboutZ(14f), MaterialSlot.Plate) { GroupId = coinGroup })
             .Add(new SdfPart(coin, world(0.24f, 0.390f, -0.04f), Rotations.AboutZ(-10f), MaterialSlot.Gold) { GroupId = coinGroup })
             .Add(new SdfPart(coin, world(-0.24f, 0.372f, 0.12f), Rotations.AboutZ(14f), MaterialSlot.Armor) { GroupId = shadowGroup })
             .Add(new SdfPart(coin, world(-0.15f, 0.370f, 0.14f), Rotations.AboutZ(-10f), MaterialSlot.Gunmetal) { GroupId = shadowGroup })
             .Add(new SdfPart(coin, world(-0.25f, 0.372f, -0.02f), Rotations.AboutZ(-12f), MaterialSlot.Gunmetal) { GroupId = shadowGroup })
             .Add(new SdfPart(coin, world(-0.09f, 0.376f, -0.10f), Rotations.AboutZ(8f), MaterialSlot.Armor) { GroupId = shadowGroup })
             .Add(new SdfPart(coin, world(0.11f, 0.370f, 0.13f), Rotations.AboutZ(12f), MaterialSlot.Armor) { GroupId = shadowGroup })
             .Add(new SdfPart(coin, world(0.24f, 0.372f, 0.10f), Rotations.AboutZ(-14f), MaterialSlot.Gunmetal) { GroupId = shadowGroup })
             .Add(new SdfPart(coin, world(0.16f, 0.376f, -0.10f), Rotations.AboutZ(10f), MaterialSlot.Armor) { GroupId = shadowGroup });
    }

    private static void AddVaultClaspAndSpill(
        ModelBuilder model,
        Func<float, float, float, Vector3> world,
        Quaternion turn,
        int strapGroup,
        int coinGroup)
    {
        var coin = new CylinderShape(0.062f, 0.016f, 0.006f);
        model.Add(new SdfPart(new BevelBoxShape(new Vector3(0.082f, 0.095f, 0.034f), 0.014f), world(0f, 0.23f, 0.255f), turn, MaterialSlot.Gold) { GroupId = strapGroup })
             .Add(new SdfPart(new SphereShape(0.022f), world(0f, 0.245f, 0.288f), Quaternion.Identity, MaterialSlot.Abyss) { GroupId = coinGroup })
             .Add(new SdfPart(new BevelBoxShape(new Vector3(0.011f, 0.026f, 0.016f), 0.004f), world(0f, 0.212f, 0.286f), turn, MaterialSlot.Abyss) { GroupId = coinGroup })
             .Add(new SdfPart(coin, world(0.24f, 0.016f, 0.37f), Quaternion.Identity, MaterialSlot.Gold) { GroupId = coinGroup })
             .Add(new SdfPart(coin, world(0.25f, 0.048f, 0.36f), Rotations.AboutZ(8f), MaterialSlot.Plate) { GroupId = coinGroup })
             .Add(new SdfPart(coin, world(0.39f, 0.016f, 0.24f), Quaternion.Identity, MaterialSlot.Plate) { GroupId = coinGroup })
             .Add(new SdfPart(coin, world(-0.28f, 0.016f, 0.36f), Quaternion.Identity, MaterialSlot.Gold) { GroupId = coinGroup })
             .Add(new SdfPart(coin, world(-0.27f, 0.048f, 0.35f), Rotations.AboutZ(-10f), MaterialSlot.Gold) { GroupId = coinGroup });
    }

    /// <summary>Pointed heroic heater shield with gold outer rim, recessed steel field, heraldic cross crest, rivets, and cyan diamond core.</summary>
    private static void CrestShield(ModelBuilder model)
    {
        int rimGroup = model.AllocateGroupId();
        int fieldGroup = model.AllocateGroupId();
        int crestGroup = model.AllocateGroupId();
        int bezelGroup = model.AllocateGroupId();
        int gemGroup = model.AllocateGroupId();
        var outer = new PolygonExtrudeShape(ShieldOuter, 0.056f, 0.018f);
        var inner = new PolygonExtrudeShape(ShieldInner, 0.056f, 0.014f);
        var vertical = new PolygonExtrudeShape(ShieldVerticalBar, 0.026f, 0.008f);
        var horizontal = new PolygonExtrudeShape(ShieldCrossBar, 0.026f, 0.008f);
        model.Add(new SdfPart(outer, Vector3.Zero, Quaternion.Identity, MaterialSlot.Trim) { GroupId = rimGroup })
             .Carve(inner, new Vector3(0f, 0f, 0.046f), Quaternion.Identity, 0.008f)
             .Add(new SdfPart(inner, new Vector3(0f, 0f, -0.006f), Quaternion.Identity, MaterialSlot.Armor) { GroupId = fieldGroup })
             .Add(new SdfPart(vertical, new Vector3(0f, 0f, 0.042f), Quaternion.Identity, MaterialSlot.Plate) { GroupId = crestGroup })
             .Add(new SdfPart(horizontal, new Vector3(0f, 0f, 0.042f), Quaternion.Identity, MaterialSlot.Plate) { GroupId = crestGroup })
             .AddPair(new SdfPart(new SphereShape(0.026f), new Vector3(0.26f, 0.31f, 0.052f), Quaternion.Identity, MaterialSlot.Trim) { GroupId = rimGroup })
             .AddPair(new SdfPart(new SphereShape(0.024f), new Vector3(0.20f, -0.14f, 0.052f), Quaternion.Identity, MaterialSlot.Trim) { GroupId = rimGroup })
             .Add(new SdfPart(new OctahedronShape(new Vector3(0.118f, 0.168f, 0.046f)), new Vector3(0f, 0.04f, 0.068f), Quaternion.Identity, MaterialSlot.Trim) { GroupId = bezelGroup })
             .Add(new SdfPart(new OctahedronShape(new Vector3(0.084f, 0.132f, 0.048f)), new Vector3(0f, 0.04f, 0.088f), Quaternion.Identity, MaterialSlot.Energy) { GroupId = gemGroup });
    }
}
