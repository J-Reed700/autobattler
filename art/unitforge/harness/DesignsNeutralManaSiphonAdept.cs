using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Mana Siphon Adept (<c>neutral_mana_siphon_adept</c>, Neutral Rare Skirmisher): a hooded arcane battlemage in
/// slate-indigo robes with glowing mana-runed trim, light shoulder plates and brass siphon-coils, glowing cyan eyes
/// inside the deep cowl hollow, a tall runed crystal siphon staff gripped in the right hand, and a glowing mana focus
/// orb above the left fist. Elite promotes to a broad-shouldered Arcane Battlemage with an armored gold-trimmed
/// breastplate and plackart, bold 2-lame battle pauldrons crowned with twin-ringed violet crystal siphon pylons,
/// armored rerebraces and banded gauntlets, a high gold-edged arcane collar, a flared battle-cape, armored box
/// tassets and greaves, a twin-ringed arcane conduit staff, and an orbiting crystal focus; Champion ascends to a
/// towering Archmage War-Sovereign in wide ornate armored robes, colossal 3-lame crystal-pylon pauldrons, a blazing
/// aether chest reactor, a towering high-collared sovereign cloak, massive 3-lame tassets and pointed greaves, a
/// radiant multi-pronged cyan-violet arcane halo-crown, a blazing dual-ringed off-hand mana singularity orb, and a
/// towering Grand Aether-Siphon Archstaff.
/// </summary>
public static partial class Designs
{
    private static UnitBuild NeutralManaSiphonAdept(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float waist = champion ? 1.20f : elite ? 1.16f : 1.10f;
        float chest = champion ? 1.36f : elite ? 1.28f : 1.18f;
        float spineLen = champion ? 1.24f : elite ? 1.18f : 1.10f;
        float arm = champion ? 1.28f : elite ? 1.22f : 1.14f;
        float leg = champion ? 1.28f : elite ? 1.22f : 1.14f;
        float legLen = champion ? 1.32f : elite ? 1.24f : 1.16f;
        float hand = champion ? 1.16f : elite ? 1.12f : 1.06f;
        var u = new UnitBuild(Ual, UnitFaction.Neutral)
            .Standing("Spell_Simple_Idle_Loop", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Abyss, "neck", "head")
            .Paint(MaterialSlot.Hide, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Paint(MaterialSlot.Gunmetal, "foot.L", "foot.R", "toe.L", "toe.R")
            .Bones(waist, spineLen, "spine.001")
            .Bones(chest, spineLen, "spine.002", "spine.003")
            .Bones(champion ? 1.14f : elite ? 1.10f : 1.06f, champion ? 1.28f : elite ? 1.22f : 1.14f,
                "shoulder.L", "shoulder.R")
            .Bones(arm, champion ? 1.24f : elite ? 1.20f : 1.16f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(leg, legLen, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(hand, hand, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#2c304c")))
            .Style(MaterialSlot.Armor, TwoTone.Of("#545e78", 0.09f, 0.05f))
            .Style(MaterialSlot.Plate, TwoTone.Of("#8692ac", 0.08f, 0.04f))
            .Style(MaterialSlot.Trim, TwoTone.Of("#d6a248", 0.08f, 0.04f))
            .Style(MaterialSlot.Gold, TwoTone.Of("#f0c25c", 0.08f, 0.04f))
            .Style(MaterialSlot.Gunmetal, TwoTone.Of("#363b4a", 0.08f, 0.04f))
            .Style(MaterialSlot.Hide, SurfaceStyle.Matte(Rgb.FromHex("#4c3c42")))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0e0e18")))
            .Style(MaterialSlot.Crystal, Capped("#b068ff"))
            .Style(MaterialSlot.Energy, Capped("#4ce8ff"))
            .Glow(Rgb.FromHex("#5ce8ff"))
            .Backdropped(Rgb.FromHex("#141628"))
            .Scaled((champion ? 1.44f : elite ? 1.35f : 1.22f) * tier.Size());

        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 10f, headOn: true);
        ManaSiphonPose(u, elite, champion);
        AttachManaSiphonKit(u, elite, champion);
        return u;
    }

    private static void ManaSiphonPose(UnitBuild u, bool elite, bool champion)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        float outR = champion ? 0.64f : elite ? 0.60f : 0.56f;
        float outL = champion ? 0.66f : elite ? 0.62f : 0.58f;
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-outR, -0.78f, 0.14f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.56f, 0.02f, 0.82f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(outL, -0.74f, 0.18f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.60f, 0.18f, 0.76f));
    }

    private static void AttachManaSiphonKit(UnitBuild u, bool elite, bool champion)
    {
        AttachSiphonRobes(u, elite, champion);
        AttachSiphonStaff(u, elite, champion);
        AttachShoulderSiphonCoils(u, elite, champion);
        AttachSiphonFocus(u, elite, champion);
        if (elite)
        {
            u.With(
                new PlatePauldrons
                {
                    Seat = Seat.On("shoulder.L"),
                    Plate = MaterialSlot.Armor, Trim = MaterialSlot.Gold,
                    Lames = champion ? 3 : 2,
                    Size = champion ? 1.12f : 1.02f,
                    Tip = 30f, Droop = 32f,
                    Offset = champion ? new(0.044f, -0.018f, 0f) : new(0.032f, -0.016f, 0f),
                },
                new Rerebraces { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Gold },
                new Gauntlets
                {
                    Plate = MaterialSlot.Armor, Trim = MaterialSlot.Gold,
                    Size = champion ? 1.18f : 1.10f,
                    Couter = champion ? MaterialSlot.Gold : null,
                    Banded = true, ClosedCuff = true, HandPlate = false,
                },
                new BoxTassets
                {
                    Plate = MaterialSlot.Armor, Edge = MaterialSlot.Gold, Belt = MaterialSlot.Gunmetal,
                    Lames = champion ? 3 : 2,
                    Width = champion ? 1.00f : 0.95f,
                    Offset = champion ? 0.016f : 0.012f,
                },
                new Greaves
                {
                    Plate = MaterialSlot.Armor, Trim = MaterialSlot.Gold, Knee = MaterialSlot.Gold,
                    Pointed = champion,
                    Sabatons = champion ? 1.26f : 1.16f,
                    Girth = champion ? 1.14f : 1.10f,
                },
                new HighCollar
                {
                    Plate = champion ? MaterialSlot.Armor : MaterialSlot.Cloth,
                    Trim = MaterialSlot.Gold,
                    Height = champion ? 1.60f : 1.54f,
                    Flare = champion ? 1.18f : 1.10f,
                    Width = champion ? 1.12f : 1.06f,
                },
                new Cape
                {
                    Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Gold,
                    Hem = champion ? 0.16f : 0.34f,
                    HemHeight = champion ? 0.050f : 0.038f,
                    Flare = champion ? 1.88f : 1.58f,
                    BackOffset = champion ? 0.04f : 0.03f,
                });
        }
        else
        {
            u.With(
                new DomePauldrons { Screen = true, Plate = MaterialSlot.Armor, Size = 0.94f },
                new LimbPlate
                {
                    Span = new(0.45f, 1.02f), Radii = new(0.074f, 0.066f),
                    Plate = MaterialSlot.Gunmetal, Rim = MaterialSlot.Trim,
                });
        }
    }

    private static void AttachSiphonRobes(UnitBuild u, bool elite, bool champion)
    {
        Seat hood = Seat.On("head").Resized(new Vector3(0f, 1.50f, 0f), champion ? 1.14f : elite ? 1.12f : 1.10f);
        u.With(
            new DeepCowl
            {
                Seat = hood, Cloth = MaterialSlot.Cloth, Rim = elite ? MaterialSlot.Gold : MaterialSlot.Trim,
                Hem = MaterialSlot.Gold,
                ShoulderMantle = elite ? MaterialSlot.Armor : null,
                Band = elite ? MaterialSlot.Gold : null, Plating = elite ? MaterialSlot.Armor : null,
                Tail = champion ? 0.82f : 0.65f, MantleDepth = 0.94f,
                MantleWidth = champion ? 1.10f : elite ? 1.04f : 0.98f, MantleSweep = 235f,
            },
            Faces.CowlArcEyes("#5ce8ff", "#e8fdff", hood),
            new Tabard
            {
                Top = 1.04f, Hem = champion ? 0.20f : elite ? 0.26f : 0.34f,
                Sweep = champion ? 82f : elite ? 74f : 66f, Depth = 0.92f,
                Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Gold, Belt = null,
            });
        if (elite)
        {
            u.With(new Breastplate
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Gold,
                Width = champion ? 1.18f : 1.12f,
                BoldCollar = true, Keel = null,
                Plackart = MaterialSlot.Gunmetal, PlackartTrim = true,
            });
        }
        else
        {
            u.With(new Cuirass
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim,
                Belt = MaterialSlot.Gold, Width = 1.04f,
            });
        }

        // Bold glowing aether chest diamond centered directly under the hood/chin on the visual chest centerline!
        Matrix4x4 chest = CenteredSiphonChestFrame(u, 1.35f, champion ? 0.256f : elite ? 0.248f : 0.238f);
        float dr = champion ? 0.130f : elite ? 0.106f : 0.088f;
        u.Rigid("spine.003", Slab(MaterialSlot.Gold, 0.036f, 0.005f,
            V(0f, dr), V(dr, 0f), V(0f, -dr), V(-dr, 0f)), chest);
        u.Rigid("spine.003", Slab(elite ? MaterialSlot.Crystal : MaterialSlot.Energy, 0.042f, 0.005f,
            V(0f, dr * 0.70f), V(dr * 0.70f, 0f), V(0f, -dr * 0.70f), V(-dr * 0.70f, 0f)),
            At(0f, 0f, 0.006f) * chest);
        u.Rigid("spine.003", Ball(MaterialSlot.Energy, champion ? 0.056f : elite ? 0.044f : 0.036f, 12),
            At(0f, 0f, 0.020f) * chest);
    }

    private static Matrix4x4 CenteredSiphonChestFrame(UnitBuild u, float y, float forward)
    {
        Matrix4x4 chest = Symmetry.ChestFrame(u, y, forward);
        Vector3 headAt = StanceSpace.Posed(u, "head", new Vector3(0f, 1.50f, 0f));
        Vector3 mid = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) * 0.5f;
        float alignX = Vector3.Dot(headAt - mid, ScreenPlane.Across(u));
        return At(alignX, 0f, 0f) * chest;
    }

    private static void AttachSiphonStaff(UnitBuild u, bool elite, bool champion)
    {
        if (!champion)
        {
            u.With(new SiphonClaw
            {
                Hand = "hand.R", Aim = new(-0.22f, 0.97f, 0.14f),
                ShaftBelow = elite ? 0.80f : 0.70f,
                ShaftAbove = elite ? 0.44f : 0.38f,
                ProngLength = elite ? 0.28f : 0.22f,
                Size = elite ? 1.24f : 1.06f,
                Haft = MaterialSlot.Gunmetal, Collar = MaterialSlot.Trim,
                Prongs = elite ? MaterialSlot.Gold : MaterialSlot.Trim, Core = MaterialSlot.Crystal,
            });
            if (elite)
            {
                Matrix4x4 grip = StanceSpace.TurnedToward(u, "hand.R",
                    Hands.Grip(u, "hand.R", new Vector3(-0.22f, 0.97f, 0.14f)), ScreenPlane.Toward(u));
                u.Rigid("hand.R", Torus.Of(MaterialSlot.Energy, 0.130f, 0.020f, 16, 6).Moved(Rot(90f)),
                    At(0f, 0.62f, 0f) * grip);
                u.Rigid("hand.R", Spike(MaterialSlot.Crystal, 0.036f, 0.15f, 6), At(0f, 0.74f, 0f) * grip);
            }
            return;
        }
        AttachGrandArchstaff(u);
    }

    private static void AttachGrandArchstaff(UnitBuild u)
    {
        Vector3 aim = Vector3.Normalize(new Vector3(-0.22f, 0.96f, 0.12f));
        Matrix4x4 grip = StanceSpace.TurnedToward(u, "hand.R", Hands.Grip(u, "hand.R", aim), ScreenPlane.Toward(u));
        float[] ys = [-0.88f, -0.06f, -0.045f, 0.045f, 0.06f, 0.50f];
        float[] rs = [0.024f, 0.024f, 0.015f, 0.015f, 0.025f, 0.028f];
        u.Rigid("hand.R", Tube(MaterialSlot.Gunmetal, [.. ys.Select(y => new Vector3(0f, y, 0f))], rs, 8), grip);
        foreach (float by in new[] { -0.82f, -0.40f, 0.26f, 0.47f })
        {
            u.Rigid("hand.R", Cyl(MaterialSlot.Gold, 0.038f, 0.046f, 10), At(0f, by, 0f) * grip);
        }
        u.Rigid("hand.R", Spike(MaterialSlot.Gold, 0.030f, 0.14f, 6), Rot(0f, 0f, 180f) * At(0f, -0.88f, 0f) * grip);
        const float cy = 0.70f;
        u.Rigid("hand.R", Cyl(MaterialSlot.Gold, 0.062f, 0.065f, 10), At(0f, 0.51f, 0f) * grip);
        foreach (float s in new[] { -1f, 1f })
        {
            Vector3[] arc =
            [
                new(s * 0.04f, 0.52f, 0f), new(s * 0.18f, 0.58f, 0f),
                new(s * 0.24f, cy + 0.02f, 0f), new(s * 0.17f, cy + 0.18f, 0f), new(s * 0.06f, cy + 0.23f, 0f),
            ];
            u.Rigid("hand.R", Tube(MaterialSlot.Gold, arc, [0.028f, 0.032f, 0.030f, 0.024f, 0.014f], 8), grip);
            u.Rigid("hand.R", Spike(MaterialSlot.Gold, 0.026f, 0.12f, 5),
                Rot(0f, 0f, s * -65f) * At(s * 0.23f, cy + 0.03f, 0f) * grip);
        }
        u.Rigid("hand.R", Torus.Of(MaterialSlot.Crystal, 0.160f, 0.022f, 18, 6).Moved(Rot(90f)), At(0f, cy, 0f) * grip);
        u.Rigid("hand.R", Ball(MaterialSlot.Energy, 0.104f, 12), At(0f, cy, 0f) * grip);
        u.Rigid("hand.R", Spike(MaterialSlot.Energy, 0.038f, 0.16f, 6), At(0f, cy + 0.19f, 0f) * grip);
    }

    private static void AttachShoulderSiphonCoils(UnitBuild u, bool elite, bool champion)
    {
        Matrix4x4 chest = Symmetry.ChestFrame(u, 1.52f, -0.03f);
        float spread = champion ? 0.34f : elite ? 0.29f : 0.24f;
        float sc = champion ? 1.08f : elite ? 0.98f : 0.88f;
        Symmetry.Pair(u, "spine.003", Cyl(MaterialSlot.Gunmetal, 0.060f * sc, 0.18f * sc, 10).Moved(Rot(0f, 0f, -24f)),
            At(spread, 0.08f, -0.02f), chest);
        Symmetry.Pair(u, "spine.003", Torus.Of(elite ? MaterialSlot.Gold : MaterialSlot.Trim,
            0.072f * sc, 0.022f * sc, 12, 6).Moved(Rot(0f, 0f, -24f)),
            At(spread + 0.02f, 0.12f * sc, -0.02f), chest);
        Symmetry.Pair(u, "spine.003", Ball(MaterialSlot.Energy, 0.052f * sc, 10),
            At(spread + 0.04f, 0.19f * sc, -0.02f), chest);
        if (elite)
        {
            Symmetry.Pair(u, "spine.003", Torus.Of(MaterialSlot.Gold, 0.090f * sc, 0.024f * sc, 12, 6)
                .Moved(Rot(0f, 0f, -28f)), At(spread + 0.05f, 0.19f * sc, -0.02f), chest);
            Symmetry.Pair(u, "spine.003", Spike(MaterialSlot.Crystal, 0.048f * sc, 0.22f * sc, 6)
                .Moved(Rot(0f, 0f, -28f)), At(spread + 0.09f, 0.25f * sc, -0.02f), chest);
        }
        if (champion)
        {
            // Towering radiant arcane halo-crown centered directly behind the hood & high collar!
            Matrix4x4 halo = CenteredSiphonChestFrame(u, 1.78f, -0.15f);
            u.Rigid("spine.003", Torus.Of(MaterialSlot.Gold, 0.36f, 0.032f, 24, 8).Moved(Rot(90f)), halo);
            u.Rigid("spine.003", Torus.Of(MaterialSlot.Crystal, 0.28f, 0.020f, 20, 6).Moved(Rot(90f)), halo);
            u.Rigid("spine.003", Spike(MaterialSlot.Energy, 0.046f, 0.17f, 6), At(0f, 0.36f, 0f) * halo);
            Symmetry.Pair(u, "spine.003", Spike(MaterialSlot.Energy, 0.040f, 0.16f, 6).Moved(Rot(0f, 0f, -42f)),
                At(0.24f, 0.25f, 0f), halo);
            Symmetry.Pair(u, "spine.003", Spike(MaterialSlot.Crystal, 0.036f, 0.14f, 6).Moved(Rot(0f, 0f, -76f)),
                At(0.35f, 0.08f, 0f), halo);
        }
    }

    private static void AttachSiphonFocus(UnitBuild u, bool elite, bool champion)
    {
        Matrix4x4 grip = Hands.Grip(u, "hand.L", new Vector3(0.22f, 0.96f, 0.20f));
        float r = champion ? 0.106f : elite ? 0.078f : 0.054f;
        u.Rigid("hand.L", Cyl(MaterialSlot.Gold, 0.044f, 0.14f, 8), At(0f, 0.04f, 0f) * grip);
        u.Rigid("hand.L", Ball(MaterialSlot.Energy, r, 12), At(0f, 0.15f + (r * 0.45f), 0f) * grip);
        if (elite)
        {
            u.Rigid("hand.L", Torus.Of(MaterialSlot.Crystal, r * 1.48f, 0.024f, 16, 6).Moved(Rot(65f)),
                At(0f, 0.15f + (r * 0.45f), 0f) * grip);
        }
        if (champion)
        {
            u.Rigid("hand.L", Torus.Of(MaterialSlot.Gold, r * 1.68f, 0.022f, 16, 6).Moved(Rot(-55f, 35f, 0f)),
                At(0f, 0.15f + (r * 0.45f), 0f) * grip);
        }
    }
}
