using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Scrapyard Brawler (<c>neutral_scrap_brawler</c>, Neutral / Forge): a gritty, stocky pit-fighting bruiser in a
/// sculpted battle-scarred scrap-iron helm with glowing amber optics and a bolted jaw-guard, heavy riveted
/// brigandine cuirass with a hazard-striped chest plate, asymmetric salvaged tyre and spiked steel pauldrons,
/// armored box tassets and heavy greaves, a massive hydraulic Piston-Fist on the left arm, and a pneumatic
/// Scrap-Maul gripped in the right fist. Elite welds rebar cheek-spikes onto the helm, arms the tyre pauldron with
/// bolted tread, adds glowing hydraulic coils to the Piston-Fist, doubles the box tassets, and upgrades the maul
/// with a ram shield; Champion crowns the helm with a five-spike rebar mohawk, drapes a torn scrap-leather cape,
/// plates the Piston-Fist with heavy knuckle shields, and caps the maul in burnished gold with twin exhaust stacks.
/// </summary>
public static partial class Designs
{
    private static UnitBuild ScrapyardBrawler(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        float girth = king ? 1.12f : elite ? 1.06f : 1f;
        var u = ScrapBrawlerPalette(new UnitBuild(Ual, UnitFaction.Forge))
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Skin, ["upper_arm.L", "upper_arm.R", "forearm.R", .. Hands.Of("hand.R")])
            .Paint(MaterialSlot.Gunmetal, ["forearm.L", .. Hands.Of("hand.L"), "foot.L", "foot.R", "toe.L", "toe.R"])
            .Bone("head", 1.08f, 1.08f)
            .Bones(1.26f * girth, 0.98f, "spine.001", "spine.002", "spine.003")
            .Bones(1.24f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.R")
            .Bones(1.16f * girth, 1f, "forearm.L")
            .Bones(1.26f * girth, 0.98f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.20f, 1.20f, "hand.L", "hand.R")
            .Bones(1.42f, 1.18f, [.. Hands.Digits("hand.L"), .. Hands.Digits("hand.R")])
            .Scaled(1.06f * tier.Size());
        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 12f, headOn: true);
        BrawlerGuard(u);
        AttachBrawlerHelm(u, elite, king);
        AttachBrawlerArmour(u, girth, elite, king);
        AttachBrawlerWeapons(u, elite, king);
        return u;
    }

    private static UnitBuild ScrapBrawlerPalette(UnitBuild u) => u
        .Style(MaterialSlot.Skin, HumanHead.Flesh("#c4845e"))
        .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#141012")))
        .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#6e2618")))
        .Style(MaterialSlot.Hide, SurfaceStyle.Satin(Rgb.FromHex("#342420")))
        .Style(MaterialSlot.Armor, SurfaceStyle.Metal(Rgb.FromHex("#985a34")))
        .Style(MaterialSlot.Plate, SurfaceStyle.Metal(Rgb.FromHex("#7c7874")))
        .Style(MaterialSlot.Trim, SurfaceStyle.Metal(Rgb.FromHex("#eba830")))
        .Style(MaterialSlot.Gold, SurfaceStyle.Metal(Rgb.FromHex("#f2be44")))
        .Style(MaterialSlot.Gunmetal, SurfaceStyle.Metal(Rgb.FromHex("#363438")))
        .Style(MaterialSlot.Bone, SurfaceStyle.Satin(Rgb.FromHex("#2c2420")))
        .Style(MaterialSlot.Lava, Kit.Ember("#ff7a18"))
        .Glow(Rgb.FromHex("#ff8a2a"))
        .Backdropped(Rgb.FromHex("#28140c"));

    private static void BrawlerGuard(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.68f, -0.70f, 0.18f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.56f, 0.24f, 0.78f));
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.66f, -0.72f, 0.16f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.54f, 0.28f, 0.78f));
    }

    private static void AttachBrawlerHelm(UnitBuild u, bool elite, bool king)
    {
        u.With(new Greathelm
        {
            Metal = MaterialSlot.Plate,
            Trim = king ? MaterialSlot.Gold : elite ? MaterialSlot.Trim : MaterialSlot.Armor,
            Hem = MaterialSlot.Gunmetal,
            Flat = false,
            Dome = 0.88f,
            Drop = 0.94f,
            Flare = 0.16f,
            Ridge = true,
            Brow = elite ? 0.016f : 0.012f,
            Tee = false,
            Visor = 0.036f,
            VisorSweep = 112f,
            Slit = MaterialSlot.Abyss,
            Recess = MaterialSlot.Abyss,
            Glare = ("#ff8818", "#fff0b4"),
            Squared = true,
        });

        Matrix4x4 jaw = ViewerFrame.On(u, "head", new Vector3(0f, 1.615f, 0f), -0.02f);
        u.Rigid("head", Box(MaterialSlot.Gunmetal, 0.16f, 0.088f, 0.056f, 0.016f), At(0f, 0f, 0.082f) * jaw);
        u.Rigid("head", Box(elite ? MaterialSlot.Trim : MaterialSlot.Armor, 0.12f, 0.024f, 0.064f, 0.006f),
            At(0f, 0.004f, 0.086f) * jaw);

        if (!elite) return;
        Matrix4x4 brow = ViewerFrame.On(u, "head", new Vector3(0f, 1.79f, 0f), 0.006f);
        Symmetry.Pair(u, "head", Spike(MaterialSlot.Plate, 0.022f, king ? 0.15f : 0.10f, 5).Moved(Rot(0f, 0f, -48f)),
            At(0.105f, 0.01f, 0f), brow);
        if (!king) return;

        u.Rigid("head", Spike(MaterialSlot.Gold, 0.026f, 0.19f, 5), At(0f, 0.048f, 0f) * brow);
        Symmetry.Pair(u, "head", Spike(MaterialSlot.Plate, 0.022f, 0.15f, 5).Moved(Rot(0f, 0f, -24f)),
            At(0.055f, 0.038f, 0f), brow);
    }

    private static void AttachBrawlerArmour(UnitBuild u, float girth, bool elite, bool king)
    {
        u.With(
            new Cuirass { Plate = MaterialSlot.Gunmetal, Trim = MaterialSlot.Armor, Width = 1.12f, Depth = 1.06f,
                Belt = MaterialSlot.Hide },
            new BoxTassets { Plate = elite ? MaterialSlot.Plate : MaterialSlot.Armor, Edge = MaterialSlot.Trim,
                Belt = MaterialSlot.Hide, Lames = king ? 3 : elite ? 2 : 1, Width = 1.14f },
            new TyrePauldron { Rubber = MaterialSlot.Hide, Strap = MaterialSlot.Trim,
                Size = king ? 1.24f : elite ? 1.14f : 1.04f, Armoured = elite },
            new Greaves { Plate = MaterialSlot.Plate, Trim = MaterialSlot.Trim, Knee = MaterialSlot.Armor,
                Pointed = elite, Sabatons = elite ? 1.28f : 1.18f, Girth = 1.22f });

        Matrix4x4 chest = Symmetry.ChestFrame(u, 1.30f, 0.265f + ((girth - 1f) * 0.22f), "spine.002");
        u.Rigid("spine.002", Box(MaterialSlot.Armor, 0.24f, 0.18f, 0.038f, 0.014f), chest);
        u.Rigid("spine.002", Box(MaterialSlot.Trim, 0.25f, 0.036f, 0.044f, 0.008f), At(0f, 0.045f, 0.002f) * chest);
        u.Rigid("spine.002", Box(MaterialSlot.Plate, 0.14f, 0.088f, 0.046f, 0.010f), At(-0.02f, -0.024f, 0.004f) * chest);

        Matrix4x4 rShoulder = Symmetry.ChestFrame(u, 1.48f, 0.02f);
        float capR = king ? 0.16f : elite ? 0.145f : 0.128f;
        Matrix4x4 rCap = Rot(0f, 0f, 26f) * At(-0.28f, 0.02f, 0f) * rShoulder;
        u.Rigid("spine.003", Dome(MaterialSlot.Plate, capR, capR * 0.78f, seg: 16, lip: 0.025f), rCap);
        u.Rigid("spine.003", Shell(MaterialSlot.Trim, [V(capR - 0.003f, -0.028f), V(capR + 0.004f, -0.002f)],
            0.014f, 360f, null, 90f, 16), rCap);
        if (elite)
        {
            u.Rigid("spine.003", Spike(king ? MaterialSlot.Gold : MaterialSlot.Plate, 0.026f, king ? 0.19f : 0.13f, 5),
                Rot(0f, 0f, 34f) * At(-0.33f, 0.09f, 0f) * rShoulder);
        }

        if (king)
        {
            u.With(new Cape { Cloth = MaterialSlot.Hide, Trim = MaterialSlot.Trim, Collar = false,
                Torn = true, Hem = 0.28f, Flare = 1.72f });
        }
    }

    private static void AttachBrawlerWeapons(UnitBuild u, bool elite, bool king)
    {
        u.With(
            new PistonFist
            {
                Side = ".L",
                Size = king ? 1.24f : elite ? 1.12f : 1.00f,
                Fist = MaterialSlot.Plate,
                Piston = MaterialSlot.Gunmetal,
                Casing = MaterialSlot.Armor,
                Trim = king ? MaterialSlot.Gold : MaterialSlot.Trim,
                Coils = elite ? MaterialSlot.Lava : null,
                HeavyGauntlet = king,
            },
            new Gauntlets
            {
                Sides = Sides.Right,
                Plate = MaterialSlot.Hide,
                Trim = MaterialSlot.Trim,
                Size = 1.12f,
                HandPlate = false,
                ClosedCuff = true,
            },
            new ScrapMaul
            {
                Hand = "hand.R",
                Aim = new(-0.36f, 0.88f, 0.22f),
                Roll = 18f,
                Haft = king ? 0.48f : elite ? 0.45f : 0.42f,
                Heavy = elite,
                Size = king ? 1.10f : elite ? 1.04f : 0.98f,
                Gilt = king ? MaterialSlot.Gold : null,
            });
    }
}
