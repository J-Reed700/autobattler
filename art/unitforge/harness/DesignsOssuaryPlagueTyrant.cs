using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Plague Tyrant (<c>ossuary_plague_tyrant</c>): an Ossuary Heroic Mythic-Contender massive crowned skeletal and
/// chitinous bio-tyrant with external ribcage armor over a glowing emerald cavity, twin dripping emerald blight
/// chimney vents erupting from the shoulders, and a massive barbed plague great-scythe in the right fist. Elite
/// broadens the tyrant with massive chitin shoulder domes, spiked pauldrons, box tassets, a taller horned bone
/// crown, swollen twin blight vents, and a barbed wider scythe blade; Champion raises a towering branched bone-spore
/// crown, erupts giant twin emerald blight stacks, drapes a tattered necrotic cape, and blazes the oversized scythe
/// with dripping toxic venom cascades.
/// </summary>
public static partial class Designs
{
    private static UnitBuild OssuaryPlagueTyrant(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        float girth = elite ? 1.13f : 1f;
        var u = TyrantPalette(new UnitBuild(Ual, UnitFaction.Ossuary)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Armor, "thigh.L", "thigh.R", "shin.L", "shin.R", "foot.L", "foot.R", "toe.L", "toe.R")
            .Paint(MaterialSlot.Bone, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(1.24f * girth, 1.03f, "spine.001", "spine.002", "spine.003")
            .Bones(1.22f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.20f * girth, 1.02f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.22f, 1.22f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Scaled(1.24f * tier.Size()));
        TokenStance.Square(u, knees: 20f, headOn: true);
        TyrantPose(u);
        TyrantHeadAndRibs(u, elite, king);
        TyrantArmorAndWeapon(u, elite, king);
        return u;
    }

    private static UnitBuild TyrantPalette(UnitBuild u) => u
        .Style(MaterialSlot.Bone, Dulled("#e4dabf", 0.12f))
        .Style(MaterialSlot.Plate, Dulled("#4a6b5e", 0.14f))
        .Style(MaterialSlot.Armor, Dulled("#5e544c", 0.12f))
        .Style(MaterialSlot.Trim, Dulled("#9e8852", 0.14f))
        .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#302236")))
        .Style(MaterialSlot.Gunmetal, Dulled("#343a3a", 0.10f))
        .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0a0e0c")))
        .Style(MaterialSlot.Energy, Capped("#4aff66"))
        .Style(MaterialSlot.Lava, Ember("#c4ff78"))
        .Glow(Rgb.FromHex("#4aff66"))
        .Backdropped(Rgb.FromHex("#12221a"));

    private static void TyrantPose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.56f, -0.78f, 0.18f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.44f, -0.24f, 0.86f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.54f, -0.82f, 0.16f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.36f, -0.42f, 0.82f));
        Hands.Curl(u, "hand.L", 55f);
    }

    private static void TyrantHeadAndRibs(UnitBuild u, bool elite, bool king)
    {
        u.With(
            new BoneHelm { Carapace = MaterialSlot.Bone, Trim = MaterialSlot.Armor, Flare = 0.18f, Crest = !king },
            Faces.ExpVisorEyes(BoneHelm.Visor, "#4aff66", "#e4ffe8"),
            new CoralCrown
            {
                Coral = MaterialSlot.Bone, Band = MaterialSlot.Trim,
                Tip = king ? MaterialSlot.Energy : null,
                Height = king ? 0.24f : elite ? 0.16f : 0.11f,
                Thickness = king ? 0.026f : 0.020f, Branched = king, BrowY = 1.79f,
            });

        // External skeletal ribcage armor over a dark cavity with a tall narrow glowing emerald blight heart.
        Matrix4x4 chest = Symmetry.ChestFrame(u, 1.30f, 0.19f, "spine.002");
        u.Rigid("spine.002", Box(MaterialSlot.Abyss, 0.26f, 0.30f, 0.08f, 0.02f), chest);
        u.Rigid("spine.002", Box(MaterialSlot.Energy, 0.056f, 0.20f, 0.05f, 0.016f), At(0f, 0f, 0.032f) * chest);
        u.Rigid("spine.002", Box(MaterialSlot.Bone, 0.044f, 0.32f, 0.042f, 0.010f), At(0f, 0f, 0.052f) * chest);
        foreach (float dy in new[] { 0.095f, 0f, -0.095f })
        {
            Vector3[] rib = [new(0.02f, dy, 0.055f), new(0.11f, dy + 0.014f, 0.048f), new(0.19f, dy - 0.01f, -0.02f)];
            Symmetry.Pair(u, "spine.002", Tube(MaterialSlot.Bone, rib, [0.018f, 0.020f, 0.016f], 7), Id, chest);
        }
    }

    private static void TyrantArmorAndWeapon(UnitBuild u, bool elite, bool king)
    {
        u.With(
            new SporeChimneys
            {
                Stalk = MaterialSlot.Bone, Gills = MaterialSlot.Plate, Vent = MaterialSlot.Energy,
                Flesh = MaterialSlot.Armor, Scale = king ? 1.02f : elite ? 0.84f : 0.64f,
                Girth = elite ? 1.14f : 1f, Both = true,
            },
            new DomePauldrons { Screen = true, Plate = MaterialSlot.Armor, Size = king ? 1.32f : elite ? 1.22f : 1.04f },
            new ScallopedSkirt { Hem = 0.28f, Apron = 0.56f, Flare = king ? 1.45f : 1.22f, Belt = MaterialSlot.Bone },
            new Gauntlets { Plate = MaterialSlot.Plate, Trim = MaterialSlot.Bone, Size = elite ? 1.18f : 1.06f,
                ClosedCuff = true },
            new Greaves { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Bone, Knee = MaterialSlot.Bone,
                Pointed = elite, Sabatons = elite ? 1.28f : 1.14f },
            new PlagueScythe
            {
                Hand = "hand.R", Aim = new Vector3(-0.20f, 0.96f, 0.16f), Swing = new Vector3(-0.96f, 0.04f, 0.26f),
                Below = 0.54f, Above = king ? 0.86f : elite ? 0.80f : 0.74f,
                Blade = king ? new Vector2(0.68f, 0.50f) : elite ? new Vector2(0.60f, 0.44f) : new Vector2(0.52f, 0.38f),
                Shaft = MaterialSlot.Bone, Metal = MaterialSlot.Plate, Fittings = MaterialSlot.Armor,
                Venom = MaterialSlot.Energy, Barbed = elite, Blazing = king,
            });
        if (elite)
        {
            u.With(
                new BoxTassets { Plate = MaterialSlot.Armor, Edge = MaterialSlot.Bone, Lames = king ? 3 : 2 },
                new SpikedPauldrons { Seat = Seat.On("shoulder.L"), Plate = MaterialSlot.Plate,
                    Fittings = MaterialSlot.Bone });
        }
        if (king)
        {
            u.With(new Cape { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Bone, Collar = false,
                Torn = true, Hem = 0.24f, Flare = 1.95f });
        }
    }
}
