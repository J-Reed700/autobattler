using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Chrono Rift Weaver (<c>chrono_rift_weaver</c>): a regal chronomancer mage standing upright in richly layered
/// sea-teal and burnished-brass vestments over a floor-length split robe, escalating cleanly in headgear across tiers
/// while gripping a gilded Chrono Harp-Staff in the left hand and weaving a glowing temporal rift-orb in the right
/// palm. Standard wears layered teal-and-brass robes, single-lame pauldrons, a gold-trimmed collar, a modest teal/slate
/// acolyte hooded cowl framing a dark-bronze/slate lower mask with narrow glowing cyan eyes and thin bronze brow-trim
/// (no crown or halo), and a Chrono Harp-Staff; Elite upgrades to a sculpted brushed-silver and gold arcane visor-helm
/// with an angular gold brow-chevron, cheek-plates, and a swept gold crescent diadem cradling a cyan chrono-gem inside
/// a clean gilded-and-cyan circular halo, alongside dual-lame pauldrons, hip tassets, split mage-cloak, and an orb
/// catalyst ring; Champion crowns the silhouette with an ornate silver-and-gold sovereign visor-helm featuring a deeply
/// contoured dark face-plate, flared gold cheek-wings, and a commanding multi-spired gold chrono-crown cradling a
/// bright cyan prism gem centered cleanly inside a single crisp golden-and-cyan cardinal astrolabe ring.
/// </summary>
public static partial class Designs
{
    private static UnitBuild SlipstreamWeaver(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        var u = WeaverPalette(new UnitBuild(Ual, UnitFaction.Chrono)
            .Standing("Idle_Loop", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Cloth, "neck")
            .Paint(MaterialSlot.Gold, [.. Hands.Of("hand.L")])
            .Paint(MaterialSlot.Gold, [.. Hands.Of("hand.R")])
            .Bones(king ? 1.14f : elite ? 1.10f : 1.04f, 1.05f, "spine.001")
            .Bones(king ? 1.20f : elite ? 1.14f : 1.08f, 1.06f, "spine.002", "spine.003")
            .Bones(king ? 1.10f : elite ? 1.06f : 1.02f, king ? 1.16f : elite ? 1.10f : 1.04f, "shoulder.L", "shoulder.R")
            .Bones(king ? 1.14f : elite ? 1.08f : 1.04f, 1.06f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(king ? 1.12f : elite ? 1.08f : 1.04f, 1.06f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.16f, 1.14f, "hand.L", "hand.R")
            .Bones(1.20f, 1.08f, [.. Hands.Digits("hand.L"), .. Hands.Digits("hand.R")])
            .Scaled(1.12f * tier.Size()));
        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 10f, headOn: true);
        WeaverPose(u, elite, king);
        WeaverMaskAndCrown(u, elite, king);
        WeaverVestments(u, elite, king);
        WeaverChestSigil(u, elite, king);
        WeaverChronoAstrolabe(u, elite, king);
        WeaverStaffAndOrb(u, elite, king);
        return u;
    }

    private static UnitBuild WeaverPalette(UnitBuild u) => u
        .Style(MaterialSlot.Armor, Dulled("#266c76", 0.14f))
        .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#163a44")))
        .Style(MaterialSlot.Plate, Dulled("#e4dcc2", 0.12f))
        .Style(MaterialSlot.Stone, Dulled("#c8d2dc", 0.16f))
        .Style(MaterialSlot.Hide, Dulled("#645a4a", 0.18f))
        .Style(MaterialSlot.Trim, Dulled("#e2b24a", 0.14f))
        .Style(MaterialSlot.Gold, Dulled("#f0c65e", 0.14f))
        .Style(MaterialSlot.Gunmetal, Dulled("#30424c", 0.10f))
        .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0a1418")))
        .Style(MaterialSlot.Energy, Capped("#52faff"))
        .Glow(Rgb.FromHex("#52faff"))
        .Backdropped(Rgb.FromHex("#0c242b"));

    private static void WeaverPose(UnitBuild u, bool elite, bool king)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Vector3 upperL = king ? new(0.86f, -0.50f, 0.16f)
            : elite ? new(0.76f, -0.62f, 0.16f) : new(0.58f, -0.78f, 0.16f);
        Vector3 foreL = king ? new(0.88f, -0.02f, 0.46f)
            : elite ? new(0.82f, -0.04f, 0.54f) : new(0.66f, -0.06f, 0.74f);
        Reach.Aim(u, "upper_arm.L", "shoulder.L", upperL);
        Reach.Aim(u, "forearm.L", "upper_arm.L", foreL);
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.68f, -0.70f, 0.18f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.66f, 0.14f, 0.72f));
        Hands.Curl(u, "hand.R", 42f);
    }

    private static void WeaverMaskAndCrown(UnitBuild u, bool elite, bool king)
    {
        if (!elite) { WeaverAcolyteHood(u); return; }
        if (!king) { WeaverEliteHelm(u); return; }
        WeaverChampionCrownHelm(u);
    }

    private static void WeaverAcolyteHood(UnitBuild u)
    {
        // Tier 1: Modest teal/slate hooded cowl framing a dark-bronze/slate lower mask, narrow cyan eye slit, no crown.
        Vector2 plan = new(1.04f, 1.14f);
        Vector2[] hood = [V(0.118f, 1.545f), V(0.128f, 1.635f), V(0.128f, 1.73f), V(0.118f, 1.785f),
            V(0.095f, 1.825f), V(0.056f, 1.855f), V(0.014f, 1.872f)];
        Vector2[] brow = [V(0.122f, 1.755f), V(0.118f, 1.785f), V(0.095f, 1.825f), V(0.056f, 1.855f), V(0.014f, 1.872f)];
        u.Rigid("head", Shell(MaterialSlot.Cloth, hood, 0.018f, 224f, plan, 270f, 20), At(0f, 0f, -0.008f));
        u.Rigid("head", Shell(MaterialSlot.Cloth, brow, 0.018f, 144f, plan, 90f, 14), At(0f, 0f, -0.008f));
        u.Rigid("head", Tube(MaterialSlot.Cloth, [new(0f, 1.81f, -0.06f), new(0f, 1.78f, -0.14f), new(0f, 1.69f, -0.19f)],
            [0.062f, 0.044f, 0.018f], 8), Id);
        u.Rigid("head", Ball(MaterialSlot.Abyss, 0.098f, 0.126f, 0.116f, 16, 10), At(0f, 1.672f, 0.014f));
        // Sleek dark-bronze / muted-slate lower half-mask below the narrow eye slit + thin bronze brow-trim.
        Vector2[] mask = [V(0.080f, 1.564f), V(0.100f, 1.618f), V(0.105f, 1.678f)];
        u.Rigid("head", Shell(MaterialSlot.Hide, mask, 0.015f, 140f, new(1f, 1.15f), 90f, 16), At(0f, 0f, 0.008f));
        u.Rigid("head", Shell(MaterialSlot.Gunmetal, [V(0.098f, 1.632f), V(0.106f, 1.682f)], 0.014f, 136f, new(1f, 1.15f), 90f, 16), At(0f, 0f, 0.010f));
        u.Rigid("head", Shell(MaterialSlot.Trim, [V(0.118f, 1.746f), V(0.122f, 1.766f)], 0.014f, 140f, plan, 90f, 16), At(0f, 0f, 0.004f));
        Vector3[] cowlRim = [new(0.102f, 1.555f, 0.046f), new(0.114f, 1.65f, 0.058f),
            new(0.102f, 1.735f, 0.074f), new(0.062f, 1.764f, 0.104f), new(0f, 1.772f, 0.118f)];
        u.Rigid("head", Tube(MaterialSlot.Armor, [.. cowlRim, .. cowlRim.Reverse().Skip(1).Select(p => p with { X = -p.X })], 0.014f, 7), Id);
        u.With(Faces.ExpVisorEyes(new Vector3(0f, 1.712f, 0.128f), "#52faff", "#ecffff"));
    }

    private static void WeaverEliteHelm(UnitBuild u)
    {
        // Tier 2: Sculpted brushed-silver & gold arcane helm, angular gold brow-chevron, cheek-plates, crescent diadem + cyan gem.
        Vector2[] helmProfile = [V(0.080f, 1.558f), V(0.100f, 1.612f), V(0.110f, 1.685f), V(0.112f, 1.745f),
            V(0.104f, 1.805f), V(0.078f, 1.845f), V(0.036f, 1.864f), V(0f, 1.868f)];
        u.Rigid("head", Shape.Lathe(MaterialSlot.Stone, helmProfile, 22, smoothProfile: true, radii: new(1f, 1.15f)), At(0f, 0f, 0.003f));
        u.Rigid("head", Shell(MaterialSlot.Abyss, [V(0.116f, 1.688f), V(0.118f, 1.738f)], 0.015f, 122f, new(1f, 1.15f), 90f, 18), At(0f, 0f, 0.003f));
        u.Rigid("head", Shell(MaterialSlot.Gold, [V(0.084f, 1.556f), V(0.094f, 1.584f)], 0.015f, 220f, new(1f, 1.15f), 90f, 18), At(0f, 0f, 0.004f));
        u.With(Faces.ExpVisorEyes(new Vector3(0f, 1.712f, 0.136f), "#52faff", "#ecffff"));

        Matrix4x4 head = ViewerFrame.On(u, "head", new Vector3(0f, 1.74f, 0f));
        Vector2[] veil = [V(-0.132f, -0.20f), V(0.132f, -0.20f), V(0.122f, 0.06f), V(0f, 0.12f), V(-0.122f, 0.06f)];
        u.Rigid("head", Slab(MaterialSlot.Cloth, 0.042f, 0.010f, veil), At(0f, 0f, -0.09f) * head);
        // Sharp angular gold brow-chevron dipping cleanly over the nose bridge.
        Vector2[] chevron = [V(-0.124f, 0.048f), V(0f, -0.016f), V(0.124f, 0.048f), V(0.116f, 0.076f), V(0f, 0.018f), V(-0.116f, 0.076f)];
        u.Rigid("head", Slab(MaterialSlot.Gold, 0.030f, 0.005f, chevron), At(0f, 0f, 0.118f) * head);
        // Crisp sculpted silver cheek-plates with gold temple rims framing the dark visor.
        foreach (float s in new[] { -1f, 1f })
        {
            Vector2[] cheek = [V(s * 0.052f, -0.130f), V(s * 0.116f, -0.088f), V(s * 0.122f, -0.024f), V(s * 0.074f, -0.056f)];
            if (s < 0f) Array.Reverse(cheek);
            u.Rigid("head", Slab(MaterialSlot.Stone, 0.032f, 0.006f, cheek), At(0f, 0f, 0.100f) * head);
            u.Rigid("head", Tube(MaterialSlot.Gold, [new(s * 0.118f, -0.086f, 0.106f), new(s * 0.124f, -0.018f, 0.106f)], 0.010f, 6), head);
        }
        // Refined swept gold crescent diadem cradling a cyan chrono-gem in a dark-gold bezel at brow center.
        Vector3[] diadem = [new(0.034f, 0.054f, 0.092f), new(0.112f, 0.078f, 0.048f),
            new(0.174f, 0.158f, 0.012f), new(0.146f, 0.232f, 0.004f)];
        float[] dr = [0.018f, 0.020f, 0.015f, 0.006f];
        u.Rigid("head", Tube(MaterialSlot.Gold, diadem, dr, 8), head);
        u.Rigid("head", Tube(MaterialSlot.Gold, diadem, dr, 8), Mirror * head);
        u.Rigid("head", Ball(MaterialSlot.Abyss, 0.036f, 0.044f, 0.024f, 10, 6), At(0f, 0.072f, 0.112f) * head);
        u.Rigid("head", Ball(MaterialSlot.Energy, 0.025f, 0.032f, 0.022f, 10, 6), At(0f, 0.072f, 0.124f) * head);
    }

    private static void WeaverChampionCrownHelm(UnitBuild u)
    {
        // Tier 3: Ornate silver-and-gold sovereign crown-helm, dark contoured face-plate, cheek-wings, multi-spired crown + prism gem.
        Vector2[] crownDome = [V(0.082f, 1.556f), V(0.104f, 1.610f), V(0.114f, 1.682f), V(0.114f, 1.745f),
            V(0.100f, 1.796f), V(0.072f, 1.826f), V(0.032f, 1.840f), V(0f, 1.844f)];
        u.Rigid("head", Shape.Lathe(MaterialSlot.Stone, crownDome, 22, smoothProfile: true, radii: new(1f, 1.12f)), At(0f, 0f, 0.003f));
        // Deeply contoured dark face-plate + Abyss ocular channel + gleaming gold crown circlet.
        u.Rigid("head", Shell(MaterialSlot.Gunmetal, [V(0.086f, 1.560f), V(0.108f, 1.618f), V(0.118f, 1.688f)],
            0.016f, 152f, new(1f, 1.16f), 90f, 18), At(0f, 0f, 0.005f));
        u.Rigid("head", Shell(MaterialSlot.Abyss, [V(0.118f, 1.684f), V(0.120f, 1.742f)], 0.016f, 134f, new(1f, 1.16f), 90f, 18), At(0f, 0f, 0.005f));
        u.Rigid("head", Shell(MaterialSlot.Gold, [V(0.115f, 1.746f), V(0.112f, 1.786f)], 0.016f, 360f, new(1f, 1.14f), 90f, 22), At(0f, 0f, 0.003f));
        u.With(Faces.ExpVisorEyes(new Vector3(0f, 1.712f, 0.138f), "#52faff", "#ecffff"));

        Matrix4x4 head = ViewerFrame.On(u, "head", new Vector3(0f, 1.74f, 0f));
        Vector2[] veil = [V(-0.140f, -0.22f), V(0.140f, -0.22f), V(0.130f, 0.06f), V(0f, 0.12f), V(-0.130f, 0.06f)];
        u.Rigid("head", Slab(MaterialSlot.Cloth, 0.044f, 0.010f, veil), At(0f, 0f, -0.09f) * head);
        // Sculpted sovereign gold brow-chevron & chin-keel framing the dark face-plate.
        Vector2[] brow = [V(-0.130f, 0.046f), V(0f, -0.018f), V(0.130f, 0.046f), V(0.120f, 0.078f), V(0f, 0.022f), V(-0.120f, 0.078f)];
        u.Rigid("head", Slab(MaterialSlot.Gold, 0.032f, 0.005f, brow), At(0f, 0f, 0.120f) * head);
        u.Rigid("head", Slab(MaterialSlot.Gold, 0.024f, 0.004f, V(-0.024f, -0.174f), V(0.024f, -0.174f), V(0.014f, -0.060f), V(-0.014f, -0.060f)),
            At(0f, 0f, 0.116f) * head);
        WeaverChampionCrownDetails(u, head);
    }

    private static void WeaverChampionCrownDetails(UnitBuild u, Matrix4x4 head)
    {
        // Sleek swept gold temple cheek-wings + razor-sharp multi-spired gold chrono-crown cradling a dark-bezeled cyan star prism.
        foreach (float s in new[] { -1f, 1f })
        {
            Vector2[] cheekWing = [V(s * 0.096f, -0.110f), V(s * 0.168f, -0.040f), V(s * 0.225f, 0.088f),
                V(s * 0.165f, 0.045f), V(s * 0.106f, -0.038f)];
            if (s < 0f) Array.Reverse(cheekWing);
            u.Rigid("head", Slab(MaterialSlot.Gold, 0.024f, 0.004f, cheekWing), At(0f, 0f, 0.056f) * head);
            Vector2[] sideSpire = [V(s * 0.078f, 0.072f), V(s * 0.130f, 0.074f), V(s * 0.198f, 0.200f),
                V(s * 0.188f, 0.308f), V(s * 0.138f, 0.218f)];
            if (s < 0f) Array.Reverse(sideSpire);
            u.Rigid("head", Slab(MaterialSlot.Gold, 0.026f, 0.005f, sideSpire), At(0f, 0f, 0.042f) * head);
        }
        // Commanding tall tapered central gold spire + dark Abyss jewel bezel + blazing cyan prism star in front of dome.
        Vector2[] centerSpire = [V(-0.064f, 0.058f), V(0.064f, 0.058f), V(0.044f, 0.205f), V(0f, 0.376f), V(-0.044f, 0.205f)];
        u.Rigid("head", Slab(MaterialSlot.Gold, 0.032f, 0.005f, centerSpire), At(0f, 0f, 0.102f) * head);
        Vector2[] bezel = [V(0f, 0.064f), V(0.054f, 0.140f), V(0f, 0.218f), V(-0.054f, 0.140f)];
        u.Rigid("head", Slab(MaterialSlot.Abyss, 0.026f, 0.004f, bezel), At(0f, 0f, 0.124f) * head);
        u.Rigid("head", Ball(MaterialSlot.Energy, 0.034f, 0.056f, 0.032f, 10, 6), At(0f, 0.140f, 0.140f) * head);
    }

    private static void WeaverVestments(UnitBuild u, bool elite, bool king)
    {
        u.With(
            new SplitRobe { Solar = MaterialSlot.Armor, Umbral = MaterialSlot.Cloth,
                SolarTrim = MaterialSlot.Gold, UmbralTrim = MaterialSlot.Trim,
                Sash = MaterialSlot.Gold, Top = 1.04f, Armoured = false },
            new Breastplate { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Gold, Keel = null,
                Width = king ? 1.10f : elite ? 1.05f : 1.00f, BoldCollar = elite,
                Plackart = elite ? MaterialSlot.Cloth : null, PlackartTrim = elite },
            new PlatePauldrons { Plate = MaterialSlot.Gold, Trim = MaterialSlot.Plate,
                Lames = elite ? 2 : 1, Size = king ? 1.04f : elite ? 0.98f : 0.92f, Tip = 28f,
                Offset = king ? new Vector3(0.024f, 0.012f, -0.006f)
                    : elite ? new Vector3(0.020f, 0.011f, -0.005f) : new Vector3(0.016f, 0.010f, -0.004f) },
            new Gauntlets { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Gold,
                Size = king ? 1.10f : elite ? 1.04f : 0.98f, Banded = elite, ClosedCuff = true, HandPlate = false },
            new Greaves { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Gold, Knee = MaterialSlot.Gold,
                Pointed = elite, Girth = 1.06f, Sabatons = 1.10f },
            new HighCollar { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Gold,
                Height = 1.48f, Flare = 1.04f, Sweep = 148f });
        if (!elite) return;
        u.With(
            new BoxTassets { Plate = MaterialSlot.Armor, Edge = MaterialSlot.Gold,
                Lames = king ? 2 : 1, Width = king ? 0.96f : 0.90f, Offset = 0.012f },
            new Cape { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Gold, Collar = false,
                Hem = king ? 0.14f : 0.20f, Flare = king ? 1.92f : 1.56f,
                Panels = 2, Sweep = king ? 195f : 165f, BackOffset = 0.05f });
    }

    private static void WeaverChestSigil(UnitBuild u, bool elite, bool king)
    {
        Matrix4x4 chest = Symmetry.ChestFrame(u, 1.33f, king ? 0.232f : elite ? 0.220f : 0.208f, "spine.002");
        float r = king ? 0.112f : elite ? 0.098f : 0.086f;
        u.Rigid("spine.002", Torus.Of(MaterialSlot.Gold, r, 0.020f, 20, 7).Moved(Rot(90f)), chest);
        u.Rigid("spine.002", Slab(MaterialSlot.Abyss, 0.034f, 0.004f, Polygons.Regular(8, r * 0.82f)), chest);
        Vector2[] hourglass = [V(-r * 0.50f, r * 0.62f), V(r * 0.50f, r * 0.62f), V(r * 0.14f, 0f),
            V(r * 0.50f, -r * 0.62f), V(-r * 0.50f, -r * 0.62f), V(-r * 0.14f, 0f)];
        u.Rigid("spine.002", Slab(MaterialSlot.Energy, 0.044f, 0.004f, hourglass), chest);
    }

    private static void WeaverChronoAstrolabe(UnitBuild u, bool elite, bool king)
    {
        if (!elite) return;
        Matrix4x4 halo = ViewerFrame.On(u, "head", new Vector3(0f, king ? 1.86f : 1.84f, 0f), behind: king ? 0.24f : 0.22f);
        if (!king)
        {
            u.Rigid("head", Torus.Of(MaterialSlot.Gold, 0.385f, 0.019f, 32, 8).Moved(Rot(90f)), halo);
            u.Rigid("head", Torus.Of(MaterialSlot.Energy, 0.305f, 0.012f, 28, 7).Moved(Rot(90f)),
                At(0f, 0f, 0.008f) * halo);
            return;
        }
        u.Rigid("head", Torus.Of(MaterialSlot.Gold, 0.46f, 0.022f, 36, 9).Moved(Rot(90f)), halo);
        u.Rigid("head", Torus.Of(MaterialSlot.Energy, 0.37f, 0.013f, 32, 7).Moved(Rot(90f)),
            At(0f, 0f, 0.008f) * halo);
        for (int k = 0; k < 4; k++)
        {
            u.Rigid("head", Spike(MaterialSlot.Gold, 0.022f, 0.092f, 4),
                At(0f, 0.46f, 0f) * Rot(0f, 0f, k * 90f) * halo);
        }
    }

    private static void WeaverStaffAndOrb(UnitBuild u, bool elite, bool king)
    {
        Vector3 aim = king ? new(0.16f, 0.98f, 0.08f)
            : elite ? new(0.15f, 0.98f, 0.09f) : new(0.14f, 0.98f, 0.10f);
        u.With(
            new ChronoHarpStaff { Hand = "hand.L", Aim = aim, Face = ScreenPlane.Toward(u),
                Length = king ? 2.12f : elite ? 2.02f : 1.90f,
                HeadSize = king ? new Vector2(0.38f, 0.50f) : elite ? new Vector2(0.36f, 0.46f) : new Vector2(0.32f, 0.42f),
                FrameRadius = king ? 0.022f : 0.020f, Shaft = MaterialSlot.Gunmetal, Frame = MaterialSlot.Trim,
                Corners = MaterialSlot.Gold, Light = MaterialSlot.Energy, Backing = MaterialSlot.Abyss,
                Sleeve = elite ? MaterialSlot.Armor : null, Ornate = false },
            new PalmOrb { Hand = "hand.R", Material = MaterialSlot.Energy,
                Radius = king ? 0.084f : elite ? 0.070f : 0.058f });
        if (!elite) return;
        Vector3 orbPos = u.Rig.Place("hand.R", 1.1f, new Vector3(0f, 0f, 0.05f)).Translation;
        Matrix4x4 orbFrame = ViewerFrame.On(u, "hand.R", orbPos);
        u.Rigid("hand.R", Torus.Of(MaterialSlot.Gold, king ? 0.132f : 0.110f, 0.020f, 20, 7).Moved(Rot(90f)), orbFrame);
    }
}
