using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Rendering;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Solaris Colossus (<c>aegis_solaris_colossus</c>): an Aegis Heroic Mythic-Contender towering gilded solar siege
/// paladin with broad gilded armor, a centered blazing sunburst chest core, an escalating solar tower shield on his
/// right arm, an escalating solar war-weapon in his left fist, and sweeping multi-layered seraphic solar wings built
/// cleanly in <see cref="ViewerFrame"/>. Standard is a clean crested gilded sentinel carrying a heavy solar war-maul
/// and iron-rimmed tower shield; Elite unfolds architectural four-pinion gilded solar wings, winged crested helm, high
/// armored collar, box tassets, royal-navy half-cape, hardlight-inlaid tower shield, and a twin-bladed solar
/// halberd-hammer; Champion ascends into a colossal Seraphic Solar Champion with grand dual-tier eight-pinion golden
/// and hardlight seraphic wings, a radiant golden solar corona halo framing a winged greathelm, a sweeping full
/// royal-navy war-cape, an ornate winged hardlight fortress shield, and a colossal twin-sun arch-halberd.
/// </summary>
public static partial class Designs
{
    private static float[] SolarisUpperAngles => [24f, 41f, 58f, 75f, 92f];

    private static float[] SolarisUpperLengths => [0.78f, 0.72f, 0.62f, 0.50f, 0.38f];

    private static float[] SolarisLowerAngles => [110f, 126f, 142f];

    private static float[] SolarisLowerLengths => [0.54f, 0.44f, 0.34f];

    private static UnitBuild AegisSolarisColossus(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        var u = SolarisPalette(new UnitBuild(Ual, UnitFaction.Aegis)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Gunmetal), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Abyss, "neck")
            .Paint(MaterialSlot.Armor, "hips", "thigh.L", "thigh.R")
            .Paint(MaterialSlot.Gold, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(king ? 1.18f : elite ? 1.12f : 1.06f, king ? 1.22f : elite ? 1.16f : 1.12f,
                "spine.001", "spine.002", "spine.003")
            .Bones(1.08f, king ? 1.26f : elite ? 1.18f : 1.10f, "shoulder.L", "shoulder.R")
            .Bones(king ? 1.12f : elite ? 1.07f : 1.02f, king ? 1.28f : elite ? 1.24f : 1.20f,
                "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(king ? 1.12f : elite ? 1.07f : 1.02f, king ? 1.30f : elite ? 1.24f : 1.18f,
                "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.14f, 1.14f, "hand.L", "hand.R")
            .Bones(1.26f, 1.12f, [.. Hands.Digits("hand.L"), .. Hands.Digits("hand.R")])
            .Scaled(1.22f * tier.Size()));
        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 12f, headOn: true);
        SolarisPose(u);
        SolarisHelmAndHalo(u, tier, elite, king);
        SolarisArmor(u, elite, king);
        if (elite) SolarisSeraphWings(u, king);
        SolarisArms(u, tier, elite, king);
        return u;
    }

    private static UnitBuild SolarisPalette(UnitBuild u) => u
        .Style(MaterialSlot.Armor, Dulled("#284e8c", 0.14f))
        .Style(MaterialSlot.Plate, Dulled("#edf0f6", 0.14f))
        .Style(MaterialSlot.Trim, Dulled("#f4c246", 0.14f))
        .Style(MaterialSlot.Gold, Dulled("#eab236", 0.15f))
        .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#16284e")))
        .Style(MaterialSlot.Gunmetal, Dulled("#343c4e", 0.10f))
        .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0a0e18")))
        .Style(MaterialSlot.Crystal, SurfaceStyle.Glow(Rgb.FromHex("#066f80")))
        .Style(MaterialSlot.Stone, Hardlight.Style)
        .Style(MaterialSlot.Energy, Capped("#66f6ff"))
        .Style(MaterialSlot.Lava, Ember("#ffba32"))
        .Glow(Rgb.FromHex("#66f6ff"))
        .Backdropped(Rgb.FromHex("#0e203a"));

    private static void SolarisPose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.64f, -0.74f, 0.16f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.44f, -0.10f, 0.88f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.66f, -0.74f, 0.10f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.74f, 0.14f, 0.42f));
    }

    private static void SolarisHelmAndHalo(UnitBuild u, Tier tier, bool elite, bool king)
    {
        u.With(
            new Greathelm
            {
                Metal = MaterialSlot.Gold, Trim = MaterialSlot.Plate, Hem = MaterialSlot.Armor,
                Dome = king ? 0.82f : elite ? 0.92f : 1f,
                Flare = king ? 0.14f : elite ? 0.08f : 0.02f,
                Brow = king ? 0.016f : elite ? 0.012f : 0.008f,
                Slit = MaterialSlot.Abyss, Recess = MaterialSlot.Abyss,
                Tee = false, Ridge = true, Nasal = elite ? MaterialSlot.Plate : null,
                Visor = 0.032f, VisorSweep = 98f,
            },
            Faces.ExpVisorBar(new Vector3(0f, 1.712f, 0.134f), "#5ff2ff", "#e8ffff"));

        if (tier == Tier.Standard)
        {
            u.With(new BladeCrest { Metal = MaterialSlot.Plate, Height = 0.14f, Crown = new(0f, 1.85f, 0f) });
            return;
        }
        u.With(new HelmWings
        {
            Plate = king ? MaterialSlot.Plate : MaterialSlot.Gold,
            Trim = king ? MaterialSlot.Lava : MaterialSlot.Plate,
            Length = king ? 0.24f : 0.17f,
        });
        if (tier == Tier.Elite)
        {
            u.With(new TransverseCrest
            {
                Ridge = MaterialSlot.Gold, Brush = MaterialSlot.Armor, Reach = 0.24f, Rise = 0.20f,
            });
            return;
        }
        SolarisChampionHalo(u);
    }

    private static void SolarisChampionHalo(UnitBuild u)
    {
        // Champion sculpted imperial solar crest + geometrically circular golden Solar Corona Halo centered on the
        // head's midline in the pitched orthographic camera plane.
        u.With(new BladeCrest { Metal = MaterialSlot.Gold, Height = 0.24f, Crown = new(0f, 1.85f, 0f) });
        float pitch = CameraAngle.ThreeQuarter.PitchDegrees;
        Matrix4x4 upright = ViewerFrame.On(u, "head", new Vector3(0f, 1.78f, 0f), behind: 0.26f);
        Matrix4x4 halo = Rot(-pitch, 0f, 0f) * upright;
        u.Rigid("head", Torus.Of(MaterialSlot.Gold, 0.29f, 0.030f, 40, 10).Moved(Rot(90f)), halo);
        for (int k = 0; k < 9; k++)
        {
            float a = (-0.12f * MathF.PI) + (1.24f * MathF.PI * k / 8f);
            float len = k % 2 == 0 ? 0.140f : 0.092f;
            MaterialSlot mat = k % 2 == 0 ? MaterialSlot.Gold : MaterialSlot.Lava;
            Shape ray = Slab(mat, 0.026f, 0.005f, V(-0.034f, 0f), V(0.034f, 0f), V(0f, len));
            u.Rigid("head", ray.Moved(Matrix4x4.CreateRotationZ(a - (MathF.PI / 2f))
                * At(0.29f * MathF.Cos(a), 0.29f * MathF.Sin(a), 0f)), halo);
        }
    }

    private static void SolarisArmor(UnitBuild u, bool elite, bool king)
    {
        u.With(
            new Breastplate
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Gold, Keel = null,
                Width = king ? 1.12f : elite ? 1.06f : 0.98f, BoldCollar = elite,
                Plackart = king ? MaterialSlot.Gold : elite ? MaterialSlot.Gunmetal : null, PlackartTrim = elite,
            },
            new Tabard
            {
                Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Gold, Top = 1.06f,
                Hem = king ? 0.44f : elite ? 0.50f : 0.58f,
                Sweep = king ? 56f : 48f, Belt = null, Star = true,
            },
            new PlatePauldrons
            {
                Plate = MaterialSlot.Gold, Trim = MaterialSlot.Armor,
                Lames = king ? 3 : elite ? 2 : 1,
                Size = king ? 1.20f : elite ? 1.08f : 0.94f,
                Tip = 34f,
                Offset = king ? new Vector3(0.046f, 0.012f, -0.010f) : elite ? new Vector3(0.034f, 0.006f, -0.008f) : new Vector3(0.024f, 0.004f, -0.006f),
            },
            new Gauntlets
            {
                Plate = MaterialSlot.Gold, Trim = MaterialSlot.Plate,
                Size = king ? 1.12f : elite ? 1.06f : 1.00f,
                Banded = elite, Couter = elite ? MaterialSlot.Plate : null, ClosedCuff = true,
            },
            new Greaves
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Gold, Knee = MaterialSlot.Gold,
                Pointed = elite, Girth = king ? 1.10f : elite ? 1.05f : 1.00f,
                Sabatons = king ? 1.28f : elite ? 1.18f : 1.08f,
            });
        SolarisCoreAndPlates(u, elite, king);
    }

    private static void SolarisCoreAndPlates(UnitBuild u, bool elite, bool king)
    {
        // Sculpted blazing solar sunburst chest core centered directly under the visor centerline.
        Matrix4x4 core = CenteredSolarisChest(u, 1.36f, king ? 0.224f : elite ? 0.212f : 0.200f);
        float r = king ? 0.130f : elite ? 0.114f : 0.098f;
        u.Rigid("spine.002", Slab(MaterialSlot.Gold, 0.044f, 0.008f, Polygons.Regular(8, r)), core);
        u.Rigid("spine.002", Slab(MaterialSlot.Abyss, 0.052f, 0.004f, Polygons.Regular(8, r * 0.78f)), core);
        u.Rigid("spine.002", Stars.FourPoint(MaterialSlot.Lava, r * 0.90f, 0.060f, 0.36f), core);
        u.Rigid("spine.002", Stars.FourPoint(MaterialSlot.Energy, r * 0.44f, 0.066f, 0.44f), core);

        if (!elite) return;
        u.With(
            new HighCollar
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Gold,
                Height = king ? 1.58f : 1.54f, Flare = king ? 1.14f : 1.08f, Sweep = 144f,
            },
            new Rerebraces { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Gold },
            new BoxTassets
            {
                Plate = MaterialSlot.Armor, Edge = MaterialSlot.Gold,
                Lames = king ? 3 : 2, Width = king ? 0.94f : 0.86f, Offset = 0.015f,
            },
            new Cape
            {
                Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Gold, Collar = false,
                Hem = king ? 0.14f : 0.34f, Flare = king ? 1.92f : 1.44f, BackOffset = 0.055f,
            });
    }

    private static Matrix4x4 CenteredSolarisChest(UnitBuild u, float y, float forward)
    {
        Matrix4x4 chest = Symmetry.ChestFrame(u, y, forward, "spine.002");
        Vector3 headAt = StanceSpace.Posed(u, "head", new Vector3(0f, 1.712f, 0.134f));
        Vector3 mid = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) * 0.5f;
        float alignX = Vector3.Dot(headAt - mid, ScreenPlane.Across(u));
        return At(alignX, 0f, 0f) * chest;
    }

    private static void SolarisSeraphWings(UnitBuild u, bool king)
    {
        // Grand, sweeping architectural Seraphic Solar Wings built cleanly in ViewerFrame (4 golden pinions on Elite;
        // colossal dual-tier 5 upper golden + 3 lower ivory-hardlight seraphic pinions on Champion).
        Matrix4x4 frame = ViewerFrame.On(u, "spine.003", new Vector3(0f, 1.44f, 0f), behind: 0.24f);
        u.Rigid("spine.003", Box(MaterialSlot.Gold, 0.32f, 0.22f, 0.072f, 0.012f), frame);
        u.Rigid("spine.003", Box(MaterialSlot.Armor, 0.22f, 0.14f, 0.088f, 0.010f), frame);
        float scale = king ? 1.18f : 0.90f;
        int upperCount = king ? 5 : 4;
        foreach (float side in new[] { -1f, 1f })
        {
            Vector2[] wingArm =
            [
                V(0f, -0.05f), V(side * (king ? 0.36f : 0.28f), 0.04f),
                V(side * (king ? 0.30f : 0.24f), 0.24f), V(0f, 0.11f),
            ];
            if (side < 0f) Array.Reverse(wingArm);
            u.Rigid("spine.003", Slab(MaterialSlot.Gold, 0.056f, 0.010f, wingArm), At(0f, 0f, -0.01f) * frame);
            SolarisFeatherFan(u, frame, side, upperCount, scale, false, king);
            if (king) SolarisFeatherFan(u, frame, side, 3, 1.14f, true, true);
        }
    }

    private static void SolarisFeatherFan(
        UnitBuild u, Matrix4x4 frame, float side, int count, float scale, bool lower, bool king)
    {
        float[] angles = lower ? SolarisLowerAngles : SolarisUpperAngles;
        float[] lengths = lower ? SolarisLowerLengths : SolarisUpperLengths;
        float yBase = lower ? -0.08f : 0.06f;
        float rootX = king ? 0.22f : 0.18f;
        for (int k = 0; k < count; k++)
        {
            float len = lengths[k] * scale;
            float wBase = (lower ? 0.046f : 0.056f) - (k * 0.003f);
            float wTip = (lower ? 0.058f : 0.072f) - (k * 0.004f);
            float zStep = (lower ? -0.052f : -0.020f) - (k * 0.012f);
            Matrix4x4 at = Rot(0f, 0f, -side * angles[k]) * At(side * rootX, yBase - (k * 0.018f), zStep) * frame;
            Vector2[] blade = [V(-wBase, 0f), V(wBase, 0f), V(wTip, len * 0.76f), V(0f, len), V(-wTip, len * 0.76f)];
            MaterialSlot mat = lower ? MaterialSlot.Stone : (k % 2 == 0 ? MaterialSlot.Gold : MaterialSlot.Plate);
            u.Rigid("spine.003", Slab(mat, 0.044f, 0.008f, blade), at);
        }
    }

    private static void SolarisArms(UnitBuild u, Tier tier, bool elite, bool king)
    {
        u.With(new TowerShield
        {
            Hand = "hand.R", Face = new Vector3(-0.42f, 0f, 1f),
            Width = king ? 0.56f : elite ? 0.50f : 0.44f,
            Height = king ? 1.44f : elite ? 1.32f : 1.20f,
            Ground = 0.08f, Shift = -0.06f, Cell = 0.13f,
            Lattice = king ? MaterialSlot.Stone : elite ? MaterialSlot.Crystal : MaterialSlot.Gunmetal,
            Rim = elite ? MaterialSlot.Gold : MaterialSlot.Plate,
            RimWidth = king ? 0.058f : elite ? 0.048f : 0.038f,
            Backing = elite ? MaterialSlot.Armor : null,
            Boss = elite ? MaterialSlot.Lava : MaterialSlot.Gold,
            BossSize = king ? 0.17f : elite ? 0.135f : 0.105f,
        });
        SolarisEpicWeapon(u, tier);
    }

    private static void SolarisEpicWeapon(UnitBuild u, Tier tier)
    {
        Vector3 aim = tier == Tier.Champion ? new(0.34f, 0.93f, -0.04f) : new(0.30f, 0.94f, -0.06f);
        Matrix4x4 fist = StanceSpace.TurnedToward(u, "hand.L", Hands.Grip(u, "hand.L", aim), ScreenPlane.Toward(u));
        u.Rigid("hand.L", Ball(MaterialSlot.Gold, 0.066f, 0.074f, 0.066f, 14, 7), fist);
        if (tier == Tier.Standard) SolarisWarMaul(u, fist);
        else if (tier == Tier.Elite) SolarisHalberdHammer(u, fist);
        else SolarisArchSunGlaive(u, fist);
    }

    private static void SolarisWarMaul(UnitBuild u, Matrix4x4 fist)
    {
        // T1: Heavy gilded solar war-maul with molten solar core.
        const float Haft = 0.74f;
        SolarisShaft(u, fist, 0.24f, Haft);
        Matrix4x4 head = At(0f, Haft, 0f) * fist;
        u.Rigid("hand.L", Box(MaterialSlot.Armor, 0.40f, 0.22f, 0.20f, 0.022f), head);
        u.Rigid("hand.L", Box(MaterialSlot.Gold, 0.052f, 0.26f, 0.24f, 0.012f), At(0.18f, 0f, 0f) * head);
        u.Rigid("hand.L", Box(MaterialSlot.Gold, 0.052f, 0.26f, 0.24f, 0.012f), At(-0.18f, 0f, 0f) * head);
        u.Rigid("hand.L", Slab(MaterialSlot.Lava, 0.23f, 0.008f, Polygons.Regular(8, 0.092f)), head);
        u.Rigid("hand.L", Spike(MaterialSlot.Gold, 0.040f, 0.15f, 6), At(0f, 0.11f, 0f) * head);
    }

    private static void SolarisHalberdHammer(UnitBuild u, Matrix4x4 fist)
    {
        // T2: Massive twin-bladed solar halberd-hammer with radiant gold wings and blazing edge.
        const float Haft = 0.80f;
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
        u.Rigid("hand.L", Spike(MaterialSlot.Plate, 0.048f, 0.26f, 6), At(0f, 0.12f, 0f) * head);
    }

    private static void SolarisArchSunGlaive(UnitBuild u, Matrix4x4 fist)
    {
        // T3: Colossal Blazing Solaris Twin-Sun Arch-Halberd with sculpted sun-core, twin flaring crescent wings,
        // and a towering solar spear spire sized cleanly inside the tile frame.
        const float Haft = 0.66f;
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
        Vector2[] spire = [V(-0.085f, 0.13f), V(0.085f, 0.13f), V(0.055f, 0.28f), V(0f, 0.42f), V(-0.055f, 0.28f)];
        Vector2[] spireGlow = [V(-0.036f, 0.16f), V(0.036f, 0.16f), V(0.022f, 0.29f), V(0f, 0.40f), V(-0.022f, 0.29f)];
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
