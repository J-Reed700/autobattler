using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Solarius, The Astral Forgemaster (<c>commander_solarius</c>): a heavily armored Forge Commander clad in layered
/// forged bronze, obsidian-iron, and imperial gold plate over a crimson war-tabard and royal war-cape, bearing an
/// escalating Solar Warhammer. Every tier transforms his helm, armor, cape, and hammer: Standard wears a crested solar
/// knight greathelm, bronze breastplate, lamed pauldrons, and a forged war-hammer; Elite adds flared cheek-guards,
/// swept gilded helm wings, a crimson commander transverse crest, plackart, high gorget collar, heavy box tassets,
/// bronze-and-gold shoulder crests, and a gilded flanged sun-maul; Champion ascends into dark obsidian-iron and gold
/// Imperial Forge plate with grand gilded temple wings, a sculpted imperial star-spire diadem, a clean radiant golden
/// sunburst halo framing the helm, heavy lamed pauldrons, a sweeping three-panel crimson war-mantle, and a colossal
/// molten-core Astral Star-Maul.
/// </summary>
public static partial class Designs
{
    private static UnitBuild Solarius(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        float girth = king ? 1.24f : elite ? 1.16f : 1.08f;
        var u = SolariusPalette(new UnitBuild(Ual, UnitFaction.Forge)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Abyss), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Abyss, "neck")
            .Paint(king ? MaterialSlot.Plate : MaterialSlot.Armor, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Paint(MaterialSlot.Gunmetal, "foot.L", "foot.R", "toe.L", "toe.R")
            .Bones(1.12f * girth, king ? 1.16f : elite ? 1.10f : 1.04f, "spine.001", "spine.002", "spine.003")
            .Bones(1.08f, king ? 1.30f : elite ? 1.22f : 1.14f, "shoulder.L", "shoulder.R")
            .Bones(1.10f * girth, 1.12f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.12f * girth, king ? 1.14f : elite ? 1.08f : 1.04f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.16f, 1.16f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Scaled(1.24f * tier.Size()));
        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 14f, headOn: true);
        SolariusPose(u);
        SolariusHelm(u, tier, elite, king);
        SolariusArmor(u, elite, king);
        SolariusWarhammer(u, tier);
        return u;
    }

    private static UnitBuild SolariusPalette(UnitBuild u) => u
        .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#141218")))
        .Style(MaterialSlot.Gunmetal, Dulled("#383640", 0.10f))
        .Style(MaterialSlot.Plate, Dulled("#504c56", 0.12f))
        .Style(MaterialSlot.Armor, Dulled("#925a38", 0.14f))
        .Style(MaterialSlot.Hide, SurfaceStyle.Satin(Rgb.FromHex("#3c2620")))
        .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#a81c2c")))
        .Style(MaterialSlot.Trim, Dulled("#f0b844", 0.14f))
        .Style(MaterialSlot.Gold, Dulled("#e6aa38", 0.14f))
        .Style(MaterialSlot.Lava, Ember("#ff7e1c"))
        .Style(MaterialSlot.Energy, Capped("#ffe066"))
        .Glow(Rgb.FromHex("#ff8a2a"))
        .Backdropped(Rgb.FromHex("#2a140c"));

    private static void SolariusPose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.62f, -0.74f, 0.22f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.68f, 0.08f, 0.72f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.56f, -0.80f, 0.14f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.42f, -0.36f, 0.82f));
        Hands.Curl(u, "hand.L", 82f);
    }

    private static void SolariusHelm(UnitBuild u, Tier tier, bool elite, bool king)
    {
        u.With(new Greathelm
        {
            Metal = king ? MaterialSlot.Plate : MaterialSlot.Armor, Trim = MaterialSlot.Gold, Hem = MaterialSlot.Gunmetal,
            Dome = king ? 0.72f : elite ? 0.88f : 1f, Flare = king ? 0.16f : elite ? 0.10f : 0.04f,
            Brow = king ? 0.016f : elite ? 0.012f : 0.008f, Ridge = !king, Tee = false,
            Nasal = elite ? MaterialSlot.Gold : null, Slit = MaterialSlot.Abyss, Recess = MaterialSlot.Abyss,
            Visor = 0.032f, VisorSweep = 104f, Glare = ("#ff8822", "#fff4b8"), Squared = true,
        });
        if (tier == Tier.Standard)
        {
            u.With(new BladeCrest { Metal = MaterialSlot.Gold, Height = 0.14f, Crown = new(0f, 1.84f, 0f) });
            return;
        }
        u.With(new HelmWings
        {
            Plate = king ? MaterialSlot.Gold : MaterialSlot.Plate,
            Trim = king ? MaterialSlot.Lava : MaterialSlot.Gold,
            Length = king ? 0.24f : 0.16f,
        });
        if (tier == Tier.Elite)
        {
            u.With(new TransverseCrest
            {
                Ridge = MaterialSlot.Gold, Brush = MaterialSlot.Cloth, Reach = 0.25f, Rise = 0.21f,
            });
            return;
        }
        SolariusImperialCrest(u);
    }

    private static void SolariusImperialCrest(UnitBuild u)
    {
        // Sculpted imperial brow-diadem with tall central forge-star spire, framed by a clean golden sunburst halo.
        Matrix4x4 headView = ViewerFrame.On(u, "head", new Vector3(0f, 1.81f, 0f));
        Vector2[] diadem =
        [
            V(-0.14f, -0.02f), V(-0.16f, 0.10f), V(-0.08f, 0.05f),
            V(0f, 0.24f), V(0.08f, 0.05f), V(0.16f, 0.10f), V(0.14f, -0.02f),
        ];
        u.Rigid("head", Slab(MaterialSlot.Gold, 0.042f, 0.008f, diadem), At(0f, 0f, 0.06f) * headView);
        u.Rigid("head", Stars.FourPoint(MaterialSlot.Lava, 0.078f, 0.024f, 0.34f), At(0f, 0.09f, 0.085f) * headView);
        u.With(new RayCrest
        {
            Centre = new(0f, 1.66f, -0.26f), Count = 9, Inner = 0.44f, Long = 0.72f, Short = 0.56f,
            Gold = MaterialSlot.Gold, Glow = MaterialSlot.Lava, Span = 150f, SkipCentre = true,
        });
    }

    private static void SolariusArmor(UnitBuild u, bool elite, bool king)
    {
        MaterialSlot mainPlate = king ? MaterialSlot.Plate : MaterialSlot.Armor;
        u.With(
            new Breastplate
            {
                Plate = mainPlate, Trim = MaterialSlot.Gold, Width = king ? 1.24f : elite ? 1.16f : 1.08f,
                BoldCollar = elite, Plackart = elite ? MaterialSlot.Gunmetal : null, PlackartTrim = elite,
            },
            new Tabard
            {
                Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Gold, Top = 1.04f, Belt = MaterialSlot.Hide,
                Hem = king ? 0.56f : elite ? 0.60f : 0.64f,
                Sweep = king ? 44f : elite ? 42f : 44f,
                Depth = king ? 1.08f : elite ? 1.04f : 0.98f,
                Star = elite,
            },
            new PlatePauldrons
            {
                Plate = mainPlate, Trim = MaterialSlot.Gold, Tip = 34f,
                Lames = 2, Size = king ? 1.04f : elite ? 0.98f : 0.92f,
                Offset = king ? new Vector3(0.008f, 0.022f, 0f) : elite ? new Vector3(0.012f, 0.014f, -0.002f) : new Vector3(0.010f, 0.006f, 0f),
            },
            new Rerebraces { Plate = mainPlate, Trim = MaterialSlot.Gold },
            new Gauntlets
            {
                Plate = mainPlate, Trim = MaterialSlot.Gold, Size = king ? 1.18f : elite ? 1.10f : 1.02f,
                Banded = elite, Couter = elite ? MaterialSlot.Gold : null, ClosedCuff = true,
            },
            new Greaves
            {
                Plate = mainPlate, Trim = MaterialSlot.Gold, Knee = MaterialSlot.Gold, Pointed = elite,
                Girth = king ? 1.16f : elite ? 1.08f : 1.02f, Sabatons = king ? 1.28f : elite ? 1.18f : 1.08f,
            },
            new Cape
            {
                Cloth = MaterialSlot.Cloth, Trim = elite ? MaterialSlot.Gold : MaterialSlot.Cloth, Collar = false,
                Hem = king ? 0.14f : elite ? 0.28f : 0.52f, Flare = king ? 1.88f : elite ? 1.48f : 1.14f,
                Panels = king ? 3 : 1, BackOffset = king ? 0.05f : 0.02f,
            });
        SolariusCommanderPlates(u, elite, king);
    }

    private static void SolariusCommanderPlates(UnitBuild u, bool elite, bool king)
    {
        // Sculpted molten forge-star breastplate emblem centered under the helm centerline.
        Matrix4x4 chest = CenteredSolariusChest(u, 1.34f, king ? 0.228f : elite ? 0.214f : 0.200f);
        float r = king ? 0.122f : elite ? 0.104f : 0.088f;
        u.Rigid("spine.002", Slab(MaterialSlot.Gold, 0.040f, 0.007f, Polygons.Regular(8, r)), chest);
        u.Rigid("spine.002", Slab(MaterialSlot.Abyss, 0.048f, 0.004f, Polygons.Regular(8, r * 0.74f)), chest);
        u.Rigid("spine.002", Stars.FourPoint(MaterialSlot.Lava, r * 0.88f, 0.056f, 0.34f), chest);
        if (!elite) return;

        MaterialSlot mainPlate = king ? MaterialSlot.Plate : MaterialSlot.Armor;
        u.With(
            new HighCollar
            {
                Plate = mainPlate, Trim = MaterialSlot.Gold,
                Height = king ? 1.57f : 1.54f, Flare = king ? 1.16f : 1.08f, Sweep = 148f,
            },
            new BoxTassets
            {
                Plate = mainPlate, Edge = MaterialSlot.Gold,
                Lames = king ? 3 : 2, Width = king ? 0.84f : 0.78f, Offset = 0.044f,
            });

        // Forged gilded shoulder wing-guards framing the upper pauldrons cleanly below the helm.
        Matrix4x4 sh = Symmetry.ChestFrame(u, 1.54f, -0.02f, "spine.003");
        float w = king ? 0.48f : 0.38f, h = king ? 0.22f : 0.15f;
        Vector2[] guard = [V(0.22f, -0.02f), V(w, h * 0.56f), V(w - 0.06f, h), V(0.20f, 0.09f)];
        Symmetry.Pair(u, "spine.003", [
            Slab(MaterialSlot.Gold, 0.044f, 0.008f, guard),
            Slab(MaterialSlot.Lava, 0.050f, 0.004f,
                V(0.26f, 0.04f), V(w - 0.04f, h * 0.64f), V(w - 0.09f, h * 0.92f), V(0.24f, 0.09f)),
        ], Id, sh);
    }

    private static Matrix4x4 CenteredSolariusChest(UnitBuild u, float y, float forward)
    {
        Matrix4x4 chest = Symmetry.ChestFrame(u, y, forward, "spine.002");
        Vector3 headAt = StanceSpace.Posed(u, "head", new Vector3(0f, 1.71f, 0.13f));
        Vector3 mid = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) * 0.5f;
        float alignX = Vector3.Dot(headAt - mid, ScreenPlane.Across(u));
        return At(alignX, 0f, 0f) * chest;
    }

    private static void SolariusWarhammer(UnitBuild u, Tier tier)
    {
        Vector3 aim = new(-0.28f, 0.94f, 0.18f);
        Matrix4x4 fist = StanceSpace.TurnedToward(u, "hand.R", Hands.Grip(u, "hand.R", aim), ScreenPlane.Toward(u));
        float haft = tier == Tier.Champion ? 0.72f : tier == Tier.Elite ? 0.66f : 0.58f;
        float butt = tier == Tier.Champion ? 0.42f : tier == Tier.Elite ? 0.34f : 0.26f;
        Vector3[] pts = [new(0, -butt, 0), new(0, -0.08f, 0), new(0, -0.05f, 0), new(0, 0.05f, 0), new(0, 0.08f, 0), new(0, haft, 0)];
        u.Rigid("hand.R", Tube(MaterialSlot.Gunmetal, pts, [0.024f, 0.024f, 0.017f, 0.017f, 0.026f, 0.028f], 8), fist);
        u.Rigid("hand.R", Ball(MaterialSlot.Gold, 0.038f, 10), At(0f, -butt, 0f) * fist);
        u.Rigid("hand.R", Cyl(MaterialSlot.Gold, 0.040f, 0.042f, 10), At(0f, 0.11f, 0f) * fist);
        u.Rigid("hand.R", Cyl(MaterialSlot.Gold, 0.046f, 0.048f, 10), At(0f, haft - 0.14f, 0f) * fist);

        Matrix4x4 head = At(0f, haft, 0f) * fist;
        if (tier == Tier.Standard) SolariusHammerT1(u, head);
        else if (tier == Tier.Elite) SolariusHammerT2(u, head);
        else SolariusHammerT3(u, head);
    }

    private static void SolariusHammerT1(UnitBuild u, Matrix4x4 head)
    {
        // T1: Heavy forged iron-and-bronze warhammer with glowing molten star cheek inlay.
        u.Rigid("hand.R", Box(MaterialSlot.Plate, 0.36f, 0.19f, 0.18f, 0.020f), head);
        u.Rigid("hand.R", Box(MaterialSlot.Armor, 0.044f, 0.22f, 0.20f, 0.010f), At(0.16f, 0f, 0f) * head);
        u.Rigid("hand.R", Box(MaterialSlot.Armor, 0.044f, 0.22f, 0.20f, 0.010f), At(-0.16f, 0f, 0f) * head);
        u.Rigid("hand.R", Stars.FourPoint(MaterialSlot.Lava, 0.082f, 0.20f, 0.34f), head);
        u.Rigid("hand.R", Spike(MaterialSlot.Gold, 0.036f, 0.12f, 6), At(0f, 0.095f, 0f) * head);
    }

    private static void SolariusHammerT2(UnitBuild u, Matrix4x4 head)
    {
        // T2: Gilded High-Commander Sun-Maul with flared gold striking caps, molten seam & tall finial.
        Vector2[] block = [V(-0.22f, -0.125f), V(0.22f, -0.125f), V(0.22f, 0.125f), V(0f, 0.095f), V(-0.22f, 0.125f)];
        u.Rigid("hand.R", Slab(MaterialSlot.Gunmetal, 0.22f, 0.016f, block), head);
        foreach (float s in new[] { -1f, 1f })
        {
            u.Rigid("hand.R", Box(MaterialSlot.Gold, 0.058f, 0.28f, 0.25f, 0.012f), At(s * 0.20f, 0f, 0f) * head);
            u.Rigid("hand.R", Spike(MaterialSlot.Gold, 0.042f, 0.10f, 4).Moved(Rot(0, 0, -s * 90f)), At(s * 0.22f, 0f, 0f) * head);
        }
        u.Rigid("hand.R", Box(MaterialSlot.Lava, 0.30f, 0.036f, 0.24f, 0.004f), head);
        u.Rigid("hand.R", Stars.FourPoint(MaterialSlot.Lava, 0.11f, 0.24f, 0.34f), head);
        u.Rigid("hand.R", Spike(MaterialSlot.Gold, 0.044f, 0.20f, 6), At(0f, 0.10f, 0f) * head);
    }

    private static void SolariusHammerT3(UnitBuild u, Matrix4x4 head)
    {
        // T3: Colossal Astral Forgemaster Star-Maul with hourglass obsidian body, massive gold striking flanges,
        // blazing 4-point solar star standing proud on both faces, and fiery spear spire.
        Vector2[] body = [V(-0.26f, -0.155f), V(0f, -0.105f), V(0.26f, -0.155f), V(0.26f, 0.155f), V(0f, 0.105f), V(-0.26f, 0.155f)];
        u.Rigid("hand.R", Slab(MaterialSlot.Abyss, 0.25f, 0.016f, body), head);
        foreach (float s in new[] { -1f, 1f })
        {
            u.Rigid("hand.R", Box(MaterialSlot.Gold, 0.072f, 0.34f, 0.28f, 0.014f), At(s * 0.24f, 0f, 0f) * head);
            u.Rigid("hand.R", Box(MaterialSlot.Lava, 0.024f, 0.26f, 0.29f, 0.004f), At(s * 0.17f, 0f, 0f) * head);
            u.Rigid("hand.R", Spike(MaterialSlot.Gold, 0.054f, 0.14f, 4).Moved(Rot(0, 0, -s * 90f)), At(s * 0.27f, 0f, 0f) * head);
        }
        u.Rigid("hand.R", Stars.FourPoint(MaterialSlot.Gold, 0.19f, 0.26f, 0.34f), head);
        u.Rigid("hand.R", Stars.FourPoint(MaterialSlot.Lava, 0.155f, 0.28f, 0.30f), head);
        u.Rigid("hand.R", Stars.FourPoint(MaterialSlot.Energy, 0.078f, 0.295f, 0.36f), head);
        Vector2[] spire = [V(-0.068f, 0.10f), V(0.068f, 0.10f), V(0.036f, 0.24f), V(0f, 0.34f), V(-0.036f, 0.24f)];
        u.Rigid("hand.R", Slab(MaterialSlot.Gold, 0.044f, 0.008f, spire), head);
        u.Rigid("hand.R", Slab(MaterialSlot.Lava, 0.052f, 0.004f, [V(-0.026f, 0.13f), V(0.026f, 0.13f), V(0f, 0.31f)]), head);
    }
}
