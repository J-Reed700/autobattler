using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Solaris Colossus (<c>aegis_solaris_colossus</c>): an Aegis Heroic Mythic-Contender towering gilded solar siege
/// colossus with a massively broadened chest, wide balanced gilded solar pauldrons, a blazing golden sunburst chest
/// core, a great tower shield on the right arm, and an escalating solar war-weapon in the left fist. Standard wields
/// a heavy gilded solar war-maul; Elite widens the armored chassis with doubled solar shoulder crests, flame vents,
/// box tassets, rerebraces, and a twin-bladed solar halberd-hammer; Champion crowns the helm with a blazing star
/// crown and towering sunburst ray-crest, drapes a sweeping royal-navy and gold cape, lights the shield lattice with
/// hardlight, and raises a colossal twin-sun blazing solar arch-halberd.
/// </summary>
public static partial class Designs
{
    private static UnitBuild AegisSolarisColossus(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        var u = SolarisPalette(new UnitBuild(Ual, UnitFaction.Aegis)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Gunmetal), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Armor, "hips", "thigh.L", "thigh.R")
            .Paint(MaterialSlot.Gold, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(king ? 1.14f : elite ? 1.08f : 1.04f, king ? 1.20f : elite ? 1.16f : 1.12f, "spine.001", "spine.002", "spine.003")
            .Bones(1.06f, king ? 1.18f : elite ? 1.12f : 1.06f, "shoulder.L", "shoulder.R")
            .Bones(king ? 1.08f : elite ? 1.05f : 1.02f, king ? 1.28f : elite ? 1.24f : 1.20f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(king ? 1.10f : elite ? 1.06f : 1.02f, king ? 1.30f : elite ? 1.24f : 1.18f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.12f, 1.12f, "hand.L", "hand.R")
            .Bones(1.28f, 1.12f, [.. Hands.Digits("hand.L"), .. Hands.Digits("hand.R")])
            .Scaled(1.24f * tier.Size()));
        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 12f, headOn: true);
        SolarisPose(u);
        SolarisArmor(u, elite, king);
        SolarisArms(u, tier, elite, king);
        return u;
    }

    private static UnitBuild SolarisPalette(UnitBuild u) => u
        .Style(MaterialSlot.Armor, Dulled("#2f5898", 0.14f))
        .Style(MaterialSlot.Plate, Dulled("#e6ecf4", 0.14f))
        .Style(MaterialSlot.Trim, Dulled("#f4c246", 0.14f))
        .Style(MaterialSlot.Gold, Dulled("#eab438", 0.16f))
        .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#182c54")))
        .Style(MaterialSlot.Gunmetal, Dulled("#343c4e", 0.10f))
        .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0a0e18")))
        .Style(MaterialSlot.Crystal, SurfaceStyle.Glow(Rgb.FromHex("#066f80")))
        .Style(MaterialSlot.Stone, Hardlight.Style)
        .Style(MaterialSlot.Energy, Capped("#66f6ff"))
        .Style(MaterialSlot.Lava, Ember("#ffc636"))
        .Glow(Rgb.FromHex("#66f6ff"))
        .Backdropped(Rgb.FromHex("#0e203a"));

    private static void SolarisPose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.62f, -0.76f, 0.16f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.42f, -0.10f, 0.90f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.64f, -0.76f, 0.08f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.72f, 0.16f, 0.42f));
    }

    private static void SolarisArmor(UnitBuild u, bool elite, bool king)
    {
        u.With(
            new Greathelm
            {
                Metal = MaterialSlot.Gold, Trim = MaterialSlot.Plate, Hem = MaterialSlot.Armor,
                Dome = king ? 0.54f : 1f, Slit = MaterialSlot.Abyss, Tee = false, Ridge = !king,
                Visor = 0.030f, VisorSweep = 96f, Recess = MaterialSlot.Abyss,
            },
            Faces.ExpVisorBar(new Vector3(0f, 1.712f, 0.134f), "#5ff2ff", "#e8ffff"),
            new Breastplate
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Gold, Keel = null,
                Width = king ? 1.04f : elite ? 1.00f : 0.96f, BoldCollar = elite,
                Plackart = elite ? MaterialSlot.Gunmetal : null, PlackartTrim = elite,
            },
            new Tabard
            {
                Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Gold, Top = 1.06f, Hem = 0.56f,
                Sweep = 50f, Belt = null, Star = true,
            },
            new PlatePauldrons
            {
                Plate = MaterialSlot.Gold, Trim = MaterialSlot.Plate,
                Lames = king ? 3 : elite ? 2 : 1,
                Size = king ? 1.10f : elite ? 1.00f : 0.90f,
                Tip = 34f,
                Offset = king ? new Vector3(0.048f, 0.024f, -0.012f) : elite ? new Vector3(0.036f, 0.018f, -0.012f) : new Vector3(0.024f, 0.012f, -0.010f),
            },
            new Gauntlets
            {
                Plate = MaterialSlot.Gold, Trim = MaterialSlot.Plate,
                Size = king ? 1.08f : elite ? 1.04f : 1.00f,
                Banded = elite, Couter = elite ? MaterialSlot.Gold : null, ClosedCuff = true,
            },
            new Greaves
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Gold, Knee = MaterialSlot.Gold,
                Pointed = elite,
                Girth = 1.02f,
                Sabatons = king ? 1.24f : elite ? 1.16f : 1.08f,
            });
        SolarisChestCoreAndCrests(u, elite, king);
        SolarisUpgrades(u, elite, king);
    }

    private static void SolarisChestCoreAndCrests(UnitBuild u, bool elite, bool king)
    {
        // Escalating sculpted blazing solar sunburst core dead-center on the athletic chest.
        Matrix4x4 core = Symmetry.ChestFrame(u, 1.35f, king ? 0.215f : elite ? 0.205f : 0.195f, "spine.002");
        float r = king ? 0.128f : elite ? 0.114f : 0.098f;
        u.Rigid("spine.002", Slab(MaterialSlot.Gold, 0.044f, 0.008f, Polygons.Regular(8, r)), core);
        u.Rigid("spine.002", Slab(MaterialSlot.Abyss, 0.052f, 0.004f, Polygons.Regular(8, r * 0.78f)), core);
        u.Rigid("spine.002", Stars.FourPoint(MaterialSlot.Lava, r * 0.90f, 0.060f, 0.36f), core);
        u.Rigid("spine.002", Stars.FourPoint(MaterialSlot.Energy, r * 0.44f, 0.066f, 0.44f), core);

        if (!elite) return;

        // Sweeping cathedral-spired solar shoulder wings & towering dorsal armor fins at Elite -> Champion.
        Matrix4x4 back = Symmetry.ChestFrame(u, 1.56f, -0.05f, "spine.003");
        float wingW = king ? 0.56f : 0.46f;
        float wingH = king ? 0.32f : 0.22f;
        Vector2[] crest = [V(0.20f, -0.02f), V(wingW, wingH * 0.62f), V(wingW - 0.08f, wingH), V(0.18f, 0.11f)];
        Vector2[] flameTrim = [V(0.24f, 0.04f), V(wingW - 0.03f, wingH * 0.70f), V(wingW - 0.10f, wingH * 0.94f), V(0.22f, 0.12f)];
        Symmetry.Pair(u, "spine.003", [
            Slab(MaterialSlot.Gold, 0.042f, 0.008f, crest),
            Slab(MaterialSlot.Lava, 0.048f, 0.005f, flameTrim),
        ], Id, back);

        if (king)
        {
            // Towering cathedral-spired shoulder pinnacles & radiant dorsal solar arch-frame on Champion.
            Vector2[] spire = [V(0.21f, 0.06f), V(0.35f, 0.06f), V(0.31f, 0.32f), V(0.26f, 0.44f), V(0.21f, 0.28f)];
            Vector2[] spireCore = [V(0.24f, 0.11f), V(0.31f, 0.11f), V(0.29f, 0.30f), V(0.26f, 0.38f), V(0.24f, 0.26f)];
            Symmetry.Pair(u, "spine.003", [
                Slab(MaterialSlot.Armor, 0.054f, 0.010f, spire),
                Slab(MaterialSlot.Gold, 0.062f, 0.006f, spireCore),
                Spike(MaterialSlot.Lava, 0.036f, 0.14f, 5).Moved(Rot(0, 0, -24f) * At(0.44f, 0.26f, 0.01f)),
            ], Id, back);
        }
    }

    private static void SolarisUpgrades(UnitBuild u, bool elite, bool king)
    {
        if (!king)
        {
            u.With(new TransverseCrest
            {
                Ridge = MaterialSlot.Gold, Brush = elite ? MaterialSlot.Lava : MaterialSlot.Armor,
                Reach = elite ? 0.22f : 0.16f,
            });
        }
        if (elite)
        {
            u.With(
                new HighCollar
                {
                    Plate = MaterialSlot.Armor, Trim = MaterialSlot.Gold,
                    Height = king ? 1.57f : 1.54f, Flare = king ? 1.12f : 1.06f, Sweep = 142f,
                },
                new Rerebraces { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Gold },
                new BoxTassets
                {
                    Plate = MaterialSlot.Armor, Edge = MaterialSlot.Gold,
                    Lames = king ? 2 : 1,
                    Width = king ? 0.86f : 0.82f,
                    Offset = 0.014f,
                });
        }
        if (king)
        {
            u.With(
                new StarCrown
                {
                    Seat = Seat.On("head").Resized(new(0, 1.76f, 0), 1.48f, new(0, 0.024f, 0)),
                    Tall = 0.155f, Gold = MaterialSlot.Trim,
                },
                new RayCrest
                {
                    Gold = MaterialSlot.Gold, Glow = MaterialSlot.Lava, Count = 9,
                    Inner = 0.44f, Long = 0.74f, Short = 0.56f, SkipCentre = true,
                },
                new Cape
                {
                    Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Gold, Collar = false,
                    Hem = 0.18f, Flare = 1.72f, BackOffset = 0.055f,
                });
        }
    }

    private static void SolarisArms(UnitBuild u, Tier tier, bool elite, bool king)
    {
        // Right-sized tower shield complementing his tall athletic paladin silhouette.
        u.With(new TowerShield
        {
            Hand = "hand.R", Face = new Vector3(-0.42f, 0f, 1f),
            Width = king ? 0.52f : elite ? 0.48f : 0.44f,
            Height = king ? 1.38f : elite ? 1.30f : 1.22f,
            Ground = 0.08f,
            Shift = -0.06f, Cell = 0.13f,
            Lattice = king ? MaterialSlot.Crystal : MaterialSlot.Gunmetal,
            Rim = MaterialSlot.Gold, RimWidth = king ? 0.052f : elite ? 0.046f : 0.040f,
            Backing = elite ? MaterialSlot.Armor : null,
            Boss = MaterialSlot.Lava, BossSize = king ? 0.15f : elite ? 0.13f : 0.11f,
        });
        SolarisEpicWeapon(u, tier);
    }

    private static void SolarisEpicWeapon(UnitBuild u, Tier tier)
    {
        Vector3 aim = tier == Tier.Champion ? new(0.24f, 0.96f, -0.04f) : new(0.30f, 0.94f, -0.06f);
        Matrix4x4 fist = StanceSpace.TurnedToward(u, "hand.L", Hands.Grip(u, "hand.L", aim), ScreenPlane.Toward(u));
        u.Rigid("hand.L", Ball(MaterialSlot.Gold, 0.066f, 0.074f, 0.066f, 14, 7), fist);
        if (tier == Tier.Standard)
        {
            SolarisWarMaul(u, fist);
            return;
        }
        if (tier == Tier.Elite)
        {
            SolarisHalberdHammer(u, fist);
            return;
        }
        SolarisArchSunGlaive(u, fist);
    }

    private static void SolarisWarMaul(UnitBuild u, Matrix4x4 fist)
    {
        // T1: Heavy gilded solar war-maul with molten solar core.
        const float Haft = 0.78f;
        SolarisShaft(u, fist, 0.24f, Haft);
        Matrix4x4 head = At(0f, Haft, 0f) * fist;
        u.Rigid("hand.L", Box(MaterialSlot.Armor, 0.42f, 0.23f, 0.22f, 0.024f), head);
        u.Rigid("hand.L", Box(MaterialSlot.Gold, 0.055f, 0.27f, 0.25f, 0.012f), At(0.19f, 0f, 0f) * head);
        u.Rigid("hand.L", Box(MaterialSlot.Gold, 0.055f, 0.27f, 0.25f, 0.012f), At(-0.19f, 0f, 0f) * head);
        u.Rigid("hand.L", Slab(MaterialSlot.Lava, 0.25f, 0.008f, Polygons.Regular(8, 0.095f)), head);
        u.Rigid("hand.L", Spike(MaterialSlot.Gold, 0.042f, 0.16f, 6), At(0f, 0.115f, 0f) * head);
    }

    private static void SolarisHalberdHammer(UnitBuild u, Matrix4x4 fist)
    {
        // T2: Massive twin-bladed solar halberd-hammer with radiant gold wings and blazing edge.
        const float Haft = 0.84f;
        SolarisShaft(u, fist, 0.48f, Haft);
        Matrix4x4 head = At(0f, Haft, 0f) * fist;
        u.Rigid("hand.L", Box(MaterialSlot.Gold, 0.24f, 0.24f, 0.16f, 0.020f), head);
        u.Rigid("hand.L", Slab(MaterialSlot.Lava, 0.19f, 0.008f, Polygons.Regular(8, 0.095f)), head);
        Vector2[] axe = [V(0.06f, -0.11f), V(0.32f, -0.24f), V(0.38f, 0f), V(0.32f, 0.24f), V(0.06f, 0.11f)];
        Vector2[] edge = [V(0.24f, -0.20f), V(0.34f, -0.25f), V(0.41f, 0f), V(0.34f, 0.25f), V(0.24f, 0.20f), V(0.30f, 0f)];
        u.Rigid("hand.L", Slab(MaterialSlot.Plate, 0.030f, 0.008f, axe), head);
        u.Rigid("hand.L", Slab(MaterialSlot.Lava, 0.036f, 0.004f, edge), head);
        u.Rigid("hand.L", Box(MaterialSlot.Plate, 0.18f, 0.22f, 0.18f, 0.018f), At(-0.19f, 0f, 0f) * head);
        u.Rigid("hand.L", Spike(MaterialSlot.Gold, 0.046f, 0.16f, 4).Moved(Rot(0, 0, 90)), At(-0.27f, 0f, 0f) * head);
        u.Rigid("hand.L", Spike(MaterialSlot.Plate, 0.048f, 0.28f, 6), At(0f, 0.12f, 0f) * head);
    }

    private static void SolarisArchSunGlaive(UnitBuild u, Matrix4x4 fist)
    {
        // T3: COLOSSAL Blazing Solaris Twin-Sun Arch-Halberd with sculpted sun-core, twin flaring crescent wings,
        // and a towering solar spear spire (compact haft so the colossus body stays massive in frame).
        const float Haft = 0.74f;
        SolarisShaft(u, fist, 0.68f, Haft);
        Matrix4x4 head = At(0f, Haft, 0f) * fist;
        u.Rigid("hand.L", Slab(MaterialSlot.Gold, 0.11f, 0.014f, Polygons.Regular(12, 0.17f)), head);
        u.Rigid("hand.L", Slab(MaterialSlot.Lava, 0.135f, 0.008f, Polygons.Regular(10, 0.115f)), head);
        u.Rigid("hand.L", Stars.FourPoint(MaterialSlot.Energy, 0.075f, 0.145f, 0.42f), head);
        foreach (float s in new[] { -1f, 1f })
        {
            Vector2[] wing =
            [
                V(s * 0.10f, -0.14f), V(s * 0.34f, -0.34f), V(s * 0.44f, -0.10f),
                V(s * 0.44f, 0.12f), V(s * 0.34f, 0.36f), V(s * 0.10f, 0.14f),
            ];
            Vector2[] glow =
            [
                V(s * 0.30f, -0.32f), V(s * 0.39f, -0.36f), V(s * 0.48f, -0.10f),
                V(s * 0.48f, 0.12f), V(s * 0.39f, 0.38f), V(s * 0.30f, 0.34f), V(s * 0.38f, 0f),
            ];
            if (s < 0f)
            {
                Array.Reverse(wing);
                Array.Reverse(glow);
            }
            u.Rigid("hand.L", Slab(MaterialSlot.Plate, 0.034f, 0.008f, wing), head);
            u.Rigid("hand.L", Slab(MaterialSlot.Lava, 0.042f, 0.004f, glow), head);
        }
        Vector2[] spire = [V(-0.085f, 0.13f), V(0.085f, 0.13f), V(0.055f, 0.30f), V(0f, 0.44f), V(-0.055f, 0.30f)];
        Vector2[] spireGlow = [V(-0.036f, 0.16f), V(0.036f, 0.16f), V(0.022f, 0.31f), V(0f, 0.42f), V(-0.022f, 0.31f)];
        u.Rigid("hand.L", Slab(MaterialSlot.Plate, 0.032f, 0.008f, spire), head);
        u.Rigid("hand.L", Slab(MaterialSlot.Lava, 0.040f, 0.004f, spireGlow), head);
    }

    private static void SolarisShaft(UnitBuild u, Matrix4x4 fist, float butt, float top)
    {
        Vector3[] pts =
        [
            new(0, -butt, 0), new(0, -0.09f, 0), new(0, -0.06f, 0),
            new(0, 0.06f, 0), new(0, 0.10f, 0), new(0, top, 0),
        ];
        float[] rs = [0.024f, 0.024f, 0.016f, 0.016f, 0.026f, 0.028f];
        u.Rigid("hand.L", Tube(MaterialSlot.Gunmetal, pts, rs, 8), fist);
        u.Rigid("hand.L", Spike(MaterialSlot.Gold, 0.032f, 0.12f, 6).Moved(Rot(0, 0, 180)), At(0, -butt, 0) * fist);
        u.Rigid("hand.L", Cyl(MaterialSlot.Gold, 0.042f, 0.038f, 8), At(0, 0.12f, 0) * fist);
        u.Rigid("hand.L", Cyl(MaterialSlot.Gold, 0.048f, 0.044f, 8), At(0, top - 0.14f, 0) * fist);
    }
}
