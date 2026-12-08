using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Eclipse Pyromancer (<c>eclipse_pyromancer</c>): an Eclipse Order solar mage who visibly ages and ascends across
/// tiers while conjuring solar fire in his raised right palm and bearing an escalating sun-staff in his left hand.
/// Standard is a young, clean-shaven pyromancer in gilded violet robes and deep hood cradling a blazing solar flame
/// orb and crescent sun-staff; Elite ages into a seasoned auburn-bearded pyromancer with crimson high collar, layered
/// gilded shoulder-wings, crimson half-cloak, ringed solar flame orb, and closed sun-wheel staff; Champion becomes a
/// venerable long-white-bearded Solar Archmage crowned by a grand eclipsed sunburst halo, sweeping full crimson-and-gold
/// war-cloak, gilded archmage vestments, roaring dual-ringed palm solar vortex, and a golden corona arch-staff.
/// </summary>
public static partial class Designs
{
    private static UnitBuild SolarArcanist(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        string hairHex = king ? "#ece6da" : elite ? "#5c2e1e" : "#44241c";
        var u = PyromancerPalette(new UnitBuild(Ual, UnitFaction.Eclipse)
            .Standing("Spell_Simple_Idle_Loop", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Armor))
            .Paint(MaterialSlot.Skin, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bone("head", 1.12f, 1.12f)
            .Bones(king ? 1.04f : elite ? 0.99f : 0.94f, 1f, "spine.001", "spine.002", "spine.003")
            .Bones(1.22f, 1f, "upper_arm.L", "upper_arm.R")
            .Scaled(1.06f * tier.Size()), hairHex);
        TokenStance.Square(u, headOn: true);
        PyromancerPose(u);
        PyromancerHeadAndRobes(u, tier, hairHex);
        PyromancerPalmFire(u, elite, king);
        PyromancerStaff(u, elite, king);
        if (elite) PyromancerEliteAndChampion(u, king);
        return u;
    }

    private static UnitBuild PyromancerPalette(UnitBuild u, string hairHex) => u
        .Style(MaterialSlot.Armor, SurfaceStyle.Satin(Rgb.FromHex("#482c84")))
        .Style(MaterialSlot.Cloth, SurfaceStyle.Satin(Rgb.FromHex("#3d2274")))
        .Style(MaterialSlot.Hide, SurfaceStyle.Matte(Rgb.FromHex("#653a98")))
        .Style(MaterialSlot.Stone, new SurfaceStyle(
            PaletteRamp.Create(Rgb.FromHex("#96203a"), RampStyle.Material with { HighlightLift = 0.12f }),
            0.08f, 8f, false))
        .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#3c3650")))
        .Style(MaterialSlot.Trim, Dulled("#f4c450", 0.14f))
        .Style(MaterialSlot.Gold, Dulled("#e6b23e", 0.14f))
        .Style(MaterialSlot.Lava, Ember("#ff7a1c"))
        .Style(MaterialSlot.Energy, Capped("#ffe066"))
        .Style(MaterialSlot.Skin, HumanHead.Flesh("#d29a70"))
        .Style(MaterialSlot.Hair, SurfaceStyle.Matte(Rgb.FromHex(hairHex)))
        .Glow(Rgb.FromHex("#ff9c34"))
        .Backdropped(Rgb.FromHex("#231236"));

    private static void PyromancerPose(UnitBuild u)
    {
        // Raise screen-left casting arm cleanly outward and forward-up so the open palm cradles conjured solar fire.
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.66f, -0.68f, 0.28f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.54f, 0.24f, 0.80f));
        Hands.Curl(u, "hand.R", 38f);
    }

    private static void PyromancerHeadAndRobes(UnitBuild u, Tier tier, string hairHex)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        var head = new HumanHead
        {
            Cut = HairCut.Bald,
            Beard = king ? BeardCut.Long : elite ? BeardCut.Full : BeardCut.None,
            Age = king ? Age.Old : elite ? Age.Prime : Age.Young,
        };
        u.With(
            new Hood { Cloth = king ? MaterialSlot.Stone : MaterialSlot.Hide, Trim = MaterialSlot.Trim },
            head,
            Faces.Human(head, hairHex, compact: true),
            new Robe { Cloth = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Buckle = MaterialSlot.Trim, Top = 1.45f });

        // Clean sculpted solar chest clasp centered on the head/beard/belt screen midline across all tiers.
        float cy = elite ? 1.35f : 1.29f;
        float cz = elite ? 0.205f : 0.180f;
        string chestBone = elite ? "spine.003" : "spine.002";
        Matrix4x4 chest = CenteredPyroChest(u, cy, cz, chestBone);
        float r = king ? 0.082f : elite ? 0.072f : 0.064f;
        u.Rigid(chestBone, Slab(MaterialSlot.Gold, 0.032f, 0.005f, Polygons.Regular(8, r)), chest);
        u.Rigid(chestBone, Stars.FourPoint(MaterialSlot.Lava, r * 0.84f, 0.040f, 0.34f), chest);
        if (!elite)
        {
            // T1 tailored gilded shoulder caps so Standard reads layered and distinct.
            Matrix4x4 sh = Symmetry.ChestFrame(u, 1.45f, 0.01f, "spine.003");
            Symmetry.Pair(u, "spine.003", [
                Dome(MaterialSlot.Hide, 0.098f, 0.066f, seg: 14, lip: 0.020f).Moved(Rot(0, 0, -24f) * At(0.22f, 0f, 0f)),
                Box(MaterialSlot.Trim, 0.11f, 0.022f, 0.11f, 0.005f).Moved(Rot(0, 0, -24f) * At(0.24f, -0.028f, 0f)),
            ], Id, sh);
        }
    }

    private static Matrix4x4 CenteredPyroChest(UnitBuild u, float y, float forward, string bone)
    {
        Matrix4x4 chest = Symmetry.ChestFrame(u, y, forward, bone);
        Vector3 headAt = StanceSpace.Posed(u, "head", new Vector3(0f, 1.72f, 0.12f));
        Vector3 mid = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) * 0.5f;
        return At(Vector3.Dot(headAt - mid, ScreenPlane.Across(u)), 0f, 0f) * chest;
    }

    private static void PyromancerPalmFire(UnitBuild u, bool elite, bool king)
    {
        // Blazing conjured solar fire orb + upward dancing flames cleanly hovering right above the raised open palm.
        Matrix4x4 palm = ViewerFrame.On(u, "hand.R", u.Rig.Place("hand.R", 1.05f, Vector3.Zero).Translation);
        float coreR = king ? 0.096f : elite ? 0.082f : 0.068f;
        float flameH = king ? 0.28f : elite ? 0.22f : 0.16f;
        Matrix4x4 orb = At(-0.01f, 0.10f, 0.05f) * palm;
        u.Rigid("hand.R", Ball(MaterialSlot.Lava, coreR, 12), orb);
        u.Rigid("hand.R", Ball(MaterialSlot.Energy, coreR * 0.66f, 10), At(0f, 0f, coreR * 0.42f) * orb);
        u.Rigid("hand.R", Flame(MaterialSlot.Lava, new(0f, coreR * 0.4f, 0f), Vector3.UnitY,
            Vector3.UnitZ, flameH, coreR * 0.90f), orb);
        u.Rigid("hand.R", Flame(MaterialSlot.Energy, new(0f, coreR * 0.45f, 0.02f), Vector3.UnitY,
            Vector3.UnitZ, flameH * 0.68f, coreR * 0.56f), orb);
        if (!elite) return;

        // Orbiting golden arcane astrolabe ring around the conjured flame on Elite -> twin crossed rings on Champion.
        u.Rigid("hand.R", Torus.Of(MaterialSlot.Gold, coreR * 1.48f, 0.018f, 20, 6).Moved(Rot(68f, 0f, 24f)), orb);
        if (king)
        {
            u.Rigid("hand.R", Torus.Of(MaterialSlot.Trim, coreR * 1.62f, 0.016f, 20, 6).Moved(Rot(68f, 0f, -26f)), orb);
        }
    }

    private static void PyromancerStaff(UnitBuild u, bool elite, bool king)
    {
        Vector3 staffAim = king ? new(0.18f, 1f, 0.08f) : new(0.14f, 1f, 0.1f);
        u.With(new SunStaff
        {
            Aim = staffAim,
            Head = elite ? StaffHead.Ring : StaffHead.Crescent,
            Shaft = king ? MaterialSlot.Gold : MaterialSlot.Gunmetal,
            Sun = MaterialSlot.Lava,
            SunRadius = 0.072f,
            RingSunRadius = king ? 0.098f : 0.082f,
            ArcRadius = king ? 0.182f : 0.150f,
            Rays = 8,
            RingRays = 8,
            Face = ScreenPlane.Toward(u),
        });
        if (!elite) return;
        Matrix4x4 fist = StanceSpace.TurnedToward(u, "hand.L", Hands.Grip(u, "hand.L", staffAim),
            ScreenPlane.Toward(u));
        float topY = king ? 0.79f : 0.76f;
        u.Rigid("hand.L", Flame(MaterialSlot.Lava, new(0f, topY, 0f), Vector3.UnitY,
            Vector3.UnitZ, king ? 0.22f : 0.15f, king ? 0.064f : 0.046f), fist);
        if (!king) return;
        // Bold golden cardinal solar wings flanking the Champion Archmage staff wheel (clean silhouette, zero speckle).
        foreach (float s in new[] { -1f, 1f })
        {
            Vector2[] fin = [V(s * 0.17f, 0.56f), V(s * 0.28f, 0.61f), V(s * 0.17f, 0.66f)];
            if (s < 0f) Array.Reverse(fin);
            u.Rigid("hand.L", Slab(MaterialSlot.Gold, 0.028f, 0.005f, fin), fist);
        }
    }

    private static void PyromancerEliteAndChampion(UnitBuild u, bool king)
    {
        u.With(
            new Capelet { Cloth = MaterialSlot.Stone, Trim = MaterialSlot.Trim },
            new HighCollar
            {
                Plate = MaterialSlot.Stone, Trim = MaterialSlot.Trim,
                Height = king ? 1.65f : 1.61f, Flare = king ? 1.34f : 1.24f, Sweep = 142f,
            },
            new Cape
            {
                Cloth = MaterialSlot.Stone, Trim = MaterialSlot.Trim, Collar = false,
                Hem = king ? 0.14f : 0.42f, Flare = king ? 1.92f : 1.50f,
                Sweep = king ? 192f : 160f, BackOffset = king ? 0.055f : 0.02f,
                HemHeight = king ? 0.055f : 0.036f,
            });
        PyromancerPauldrons(u, king);
        if (!king) return;

        // Champion grand eclipsed sunburst halo built cleanly in ViewerFrame with crisp bold gold & lava rays.
        Matrix4x4 halo = ViewerFrame.On(u, "spine.003", new Vector3(0f, 1.71f, 0f), behind: 0.22f);
        u.Rigid("spine.003", Torus.Of(MaterialSlot.Gold, 0.265f, 0.034f, 28, 8).Moved(Rot(90f)), halo);
        for (int k = 0; k < 12; k++)
        {
            float a = MathF.Tau * k / 12f;
            float len = k % 2 == 0 ? 0.175f : 0.11f;
            MaterialSlot mat = k % 2 == 0 ? MaterialSlot.Gold : MaterialSlot.Lava;
            Shape ray = Slab(mat, 0.028f, 0.006f, V(-0.042f, 0f), V(0.042f, 0f), V(0f, len));
            u.Rigid("spine.003", ray.Moved(Matrix4x4.CreateRotationZ(a - (MathF.PI / 2f))
                * At(0.265f * MathF.Cos(a), 0.265f * MathF.Sin(a), 0f)), halo);
        }
    }

    private static void PyromancerPauldrons(UnitBuild u, bool king)
    {
        // Sculpted gilded solar pauldrons seated symmetrically flush on both shoulders over the crimson mantle.
        Matrix4x4 chest = Symmetry.ChestFrame(u, king ? 1.485f : 1.475f, 0.155f, "spine.003");
        float dx = king ? 0.244f : 0.228f;
        float dr = king ? 0.128f : 0.114f, dh = king ? 0.082f : 0.072f;
        Vector2 domePlan = new(1f, 1.05f);
        Symmetry.Pair(u, "spine.003", [
            Dome(MaterialSlot.Gold, dr, dh, ellipse: domePlan, seg: 16, lip: 0.032f)
                .Moved(Rot(0, 0, -22f) * At(dx, 0f, 0f)),
            Shell(MaterialSlot.Trim, [V(dr - 0.004f, -0.036f), V(dr + 0.012f, -0.024f),
                V(dr + 0.012f, -0.004f), V(dr - 0.004f, 0.004f)], 0.016f, 360f, domePlan, 90f, 16)
                .Moved(Rot(0, 0, -22f) * At(dx, 0f, 0f)),
            Shell(MaterialSlot.Gold, [V(dr * 0.88f, -0.068f), V(dr * 0.96f, -0.030f)],
                0.014f, 220f, domePlan, 90f, 14)
                .Moved(Rot(0, 0, -22f) * At(dx + 0.012f, 0f, 0f)),
        ], Id, chest);
    }
}
