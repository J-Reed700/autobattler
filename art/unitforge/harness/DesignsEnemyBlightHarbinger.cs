using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Blighted Eclipse Harbinger (<c>enemy_blight_harbinger</c>): a sinister plague-vestment herald hovering above the
/// battlefield in tattered dark vestments with corroded verdigris-bronze armor, hanging censer chains, a deep hooded
/// bone plague-beak helm, and an exposed skeletal ribcage cuirass. Grips a tall upright crooked bone-and-bronze
/// blight censer-staff cleanly on the left while conjuring a roaring emerald blight flame in its raised right claw.
/// Elite expands into flared layered bronze pauldrons with bone shoulder-spines, a high jagged collar, swept bone
/// helm horns, a barbed censer-crook, and a ringed blight flame; Champion drapes a billowing torn plague mantle,
/// crowns the bronze-diademed cowl with a clean symmetric tiered bone-antler crown, and rings the censer-staff
/// with a gilded halo and roaring toxic fire.
/// </summary>
public static partial class Designs
{
    private static UnitBuild EnemyBlightHarbinger(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float girth = elite ? 1.08f : 1f;
        var u = StyleBlightEclipse(new UnitBuild(Ual, UnitFaction.Eclipse))
            .Standing("Spell_Simple_Idle_Loop", 0.3f)
            .Body(["head", "thigh.L", "thigh.R", "shin.L", "shin.R", "foot.L", "foot.R", "toe.L", "toe.R"],
                ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Abyss, "neck")
            .Paint(MaterialSlot.Bone, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(0.95f * girth, 1.05f, "spine.001", "spine.002", "spine.003")
            .Bones(0.98f * girth, 1.03f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.12f, 1.12f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Style(MaterialSlot.Armor, Dulled("#487866", 0.12f))
            .Style(MaterialSlot.Trim, Dulled("#d2a648", 0.12f))
            .Style(MaterialSlot.Bone, TwoTone.Of("#e2d7bc", 0.10f, 0.04f))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#1e2426")))
            .Scaled(1.06f * tier.Size());

        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 12f, headOn: true);
        u.Lifted(u.Lift + 0.07f);
        HarbingerPose(u);
        AttachHarbingerHead(u, elite, champion);
        AttachHarbingerVestments(u, elite, champion);
        AttachHarbingerShouldersAndRibs(u, elite, champion);
        AttachHarbingerStaff(u, elite, champion);
        AttachHarbingerFocus(u, elite, champion);
        return u;
    }

    private static void HarbingerPose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Vector3 toward = ScreenPlane.Toward(u);
        Vector3 shR = Limbs.Head(u, "upper_arm.R"), shL = Limbs.Head(u, "upper_arm.L");
        // Right hand plants the upright censer-staff cleanly on screen-left.
        Limbs.Reach(u, ".R", shR + ScreenPlane.Mirrored(u, -1f, 0.36f, -0.22f) + (toward * 0.20f),
            ScreenPlane.Mirrored(u, -1f, 0.44f, -0.72f));
        // Left hand extends outward-up on screen-right, cradling conjured blight fire.
        Limbs.Reach(u, ".L", shL + ScreenPlane.Mirrored(u, 1f, 0.42f, -0.06f) + (toward * 0.24f),
            ScreenPlane.Mirrored(u, 1f, 0.46f, -0.64f));
        Hands.Curl(u, "hand.L", 44f);
    }

    private static void AttachHarbingerHead(UnitBuild u, bool elite, bool champion)
    {
        const float EyeY = 1.698f;
        u.With(
            new DeepCowl
            {
                Cloth = MaterialSlot.Cloth, Rim = MaterialSlot.Armor, Hem = MaterialSlot.Trim,
                Band = elite ? MaterialSlot.Trim : MaterialSlot.Bone,
                Plating = elite ? MaterialSlot.Armor : null,
                MantleSweep = 225f, Tail = 1.15f,
            },
            Faces.ExpCowlEyes(new Vector3(0f, EyeY, DeepCowl.EyeDepth(0f, EyeY)), "#46ff3c", "#8cff68"));

        // Tapered pale bone plague-beak respirator tucked cleanly below the burning eyes.
        Matrix4x4 mask = ViewerFrame.On(u, "head", new Vector3(0f, 1.628f, 0f));
        Vector2[] jawMask = [V(-0.048f, 0.028f), V(0.048f, 0.028f), V(0.032f, -0.022f), V(0f, -0.052f), V(-0.032f, -0.022f)];
        u.Rigid("head", Slab(MaterialSlot.Bone, 0.054f, 0.008f, jawMask), At(0f, 0f, 0.068f) * mask);
        u.Rigid("head", Spike(MaterialSlot.Bone, 0.034f, 0.115f, 5), Rot(122f, 0f, 0f) * At(0f, 0.010f, 0.078f) * mask);
        if (!elite)
        {
            u.Rigid("head", Box(MaterialSlot.Bone, 0.076f, 0.016f, 0.030f, 0.004f), At(0f, 0.024f, 0.084f) * mask);
            return;
        }
        u.Rigid("head", Box(MaterialSlot.Trim, 0.092f, 0.016f, 0.032f, 0.004f), At(0f, 0.024f, 0.088f) * mask);
        if (!champion)
        {
            u.With(new HornCrown
            {
                BrowY = 1.778f, Height = 0.25f, Span = 0.23f,
                Horn = MaterialSlot.Bone, Glow = null,
            });
            return;
        }
        AttachHarbingerAntlerCrown(u);
    }

    private static void AttachHarbingerAntlerCrown(UnitBuild u)
    {
        // Clean, symmetric, uncluttered tiered bone-antler crown on Champion (zero flame clutter competing with horns).
        Matrix4x4 crown = ViewerFrame.On(u, "head", new Vector3(0f, 1.775f, 0f), 0.01f);
        Vector2[] diadem = [V(-0.095f, -0.016f), V(0.095f, -0.016f), V(0.055f, 0.038f), V(0f, 0.064f), V(-0.055f, 0.038f)];
        u.Rigid("head", Slab(MaterialSlot.Trim, 0.024f, 0.005f, diadem), At(0f, 0.006f, 0.092f) * crown);
        Vector3[] main = [
            new(0.082f, 0.000f, 0f), new(0.185f, 0.016f, 0f),
            new(0.285f, 0.145f, 0f), new(0.305f, 0.290f, 0f), new(0.255f, 0.405f, 0f),
        ];
        Vector3[] tine = [
            new(0.215f, 0.068f, 0f), new(0.185f, 0.175f, 0f), new(0.145f, 0.275f, 0f),
        ];
        Symmetry.Pair(u, "head", [
            Cyl(MaterialSlot.Trim, 0.032f, 0.026f, 8).Moved(Rot(0f, 0f, -78f) * At(0.115f, 0.004f, 0f)),
            Tube(MaterialSlot.Bone, main, [0.028f, 0.026f, 0.022f, 0.015f, 0.005f], 7, 0.65f, Vector3.UnitZ),
            Tube(MaterialSlot.Bone, tine, [0.018f, 0.013f, 0.005f], 6, 0.65f, Vector3.UnitZ),
        ], Id, crown);
    }

    private static void AttachHarbingerVestments(UnitBuild u, bool elite, bool champion)
    {
        u.With(
            new Robe
            {
                Top = 1.44f, Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim,
                Sash = MaterialSlot.Armor, Buckle = MaterialSlot.Trim, Sleeves = Sides.None,
            },
            new Tabard
            {
                Cloth = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Belt = null,
                Top = 1.02f, Hem = 0.24f, Sweep = 62f,
            },
            new LimbPlate
            {
                Bone = "forearm.L", Span = new(0.18f, 0.86f), Radii = new(0.066f, 0.054f),
                Plate = MaterialSlot.Armor, Rim = MaterialSlot.Trim,
            });

        // External skeletal ribcage bars over a recessed dark chest cavity with glowing emerald heart-slit.
        Matrix4x4 chest = Symmetry.ChestFrame(u, 1.25f, 0.135f);
        u.Rigid("spine.003", Box(MaterialSlot.Abyss, 0.19f, 0.25f, 0.055f, 0.012f), chest);
        u.Rigid("spine.003", Box(MaterialSlot.Energy, elite ? 0.038f : 0.026f, 0.15f, 0.036f, 0.008f),
            At(0f, 0f, 0.022f) * chest);
        u.Rigid("spine.003", Box(MaterialSlot.Bone, 0.030f, 0.24f, 0.032f, 0.006f), At(0f, 0f, 0.034f) * chest);
        foreach (float ry in new[] { 0.075f, 0f, -0.075f })
        {
            Vector3[] rib = [new(0.016f, ry, 0.038f), new(0.090f, ry + 0.012f, 0.028f), new(0.145f, ry - 0.012f, -0.020f)];
            Symmetry.Pair(u, "spine.003", Tube(MaterialSlot.Bone, rib, [0.015f, 0.016f, 0.013f], 6), Id, chest);
        }

        // Hanging glowing plague vials on corroded bronze clasps at the waist.
        Matrix4x4 waist = Symmetry.ChestFrame(u, 0.96f, 0.135f, "hips");
        Symmetry.Pair(u, "hips", [
            Cyl(MaterialSlot.Trim, 0.024f, 0.028f, 8).Moved(At(0.135f, 0.02f, 0f)),
            Ball(MaterialSlot.Energy, 0.032f, 0.046f, 0.032f, 8, 6).Moved(At(0.135f, -0.036f, 0f)),
        ], Id, waist);
    }

    private static void AttachHarbingerShouldersAndRibs(UnitBuild u, bool elite, bool champion)
    {
        Matrix4x4 sh = Symmetry.ChestFrame(u, 1.44f, 0.01f);
        float pSize = champion ? 1.28f : elite ? 1.14f : 0.96f;
        Symmetry.Pair(u, "spine.003", [
            Dome(MaterialSlot.Armor, 0.125f * pSize, 0.090f * pSize, seg: 14, lip: 0.018f),
            Cyl(MaterialSlot.Trim, 0.128f * pSize, 0.020f, 14).Moved(At(0f, -0.008f, 0f)),
        ], Rot(0f, 0f, -22f) * At(0.21f, 0.042f, 0.01f), sh);
        u.With(new HighCollar
        {
            Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim,
            Height = champion ? 1.63f : elite ? 1.58f : 1.53f, Flare = elite ? 1.18f : 1.08f, Sweep = 165f,
        });

        if (!elite)
        {
            // Sharp angular plague mantle eaves give Standard a crisp silhouette without clutter.
            Vector2[] eave = [V(0.16f, 0.00f), V(0.32f, 0.04f), V(0.35f, 0.12f), V(0.22f, 0.10f), V(0.16f, 0.05f)];
            Symmetry.Pair(u, "spine.003", Slab(MaterialSlot.Armor, 0.036f, 0.006f, eave), Id, sh);
            return;
        }
        // Elite & Champion: layered flared shoulder fins, single crisp bone spur per side, censer chains & torn cape.
        float finW = champion ? 1.14f : 1.00f;
        Vector2[] fin = [V(0.16f, -0.02f), V(0.36f * finW, 0.06f), V(0.42f * finW, 0.20f * finW),
            V(0.24f * finW, 0.14f * finW), V(0.16f, 0.06f)];
        Vector3[] chain = [new(0.26f, -0.03f, 0.04f), new(0.29f, -0.16f, 0.05f), new(0.26f, -0.27f, 0.04f)];
        Symmetry.Pair(u, "spine.003", [
            Slab(MaterialSlot.Armor, 0.044f, 0.008f, fin),
            Spike(MaterialSlot.Bone, 0.028f, champion ? 0.24f : 0.18f, 5)
                .Moved(Rot(0f, 0f, -38f) * At(0.29f * finW, 0.09f, -0.01f)),
            Tube(MaterialSlot.Gunmetal, chain, 0.014f, 6),
            Ball(MaterialSlot.Trim, 0.028f, 8).Moved(At(chain[^1])),
        ], Id, sh);
        u.With(new Cape
        {
            Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Collar = false,
            Hem = champion ? 0.14f : 0.34f, Torn = true, Flare = champion ? 2.22f : 1.64f,
            Panels = champion ? 2 : 1,
        });
    }

    private static void AttachHarbingerStaff(UnitBuild u, bool elite, bool champion)
    {
        // Upright slightly outward-tilted ritual staff standing cleanly clear to screen-left of the antler crown.
        Vector3 aim = Vector3.Normalize(ScreenPlane.Mirrored(u, -1f, 0.14f, 0.99f) + (ScreenPlane.Toward(u) * 0.06f));
        Matrix4x4 fist = Hands.Grip(u, "hand.R", aim);
        float topY = champion ? 0.84f : elite ? 0.78f : 0.70f;
        float[] ys = [-0.94f, -0.07f, -0.05f, 0.05f, 0.07f, topY];
        float[] rs = [0.022f, 0.024f, 0.015f, 0.015f, 0.025f, 0.028f];
        u.Rigid("hand.R", Tube(MaterialSlot.Gunmetal, [.. ys.Select(y => new Vector3(0f, y, 0f))], rs, 8), fist);
        u.Rigid("hand.R", Cyl(MaterialSlot.Trim, 0.036f, 0.10f, 10), At(0f, topY - 0.10f, 0f) * fist);
        u.Rigid("hand.R", Spike(MaterialSlot.Trim, 0.028f, 0.14f, 5).Moved(Rot(180f)), At(0f, -0.94f, 0f) * fist);

        Matrix4x4 head = LimbFrame.Square(u, "hand.R", Vector3.Transform(new Vector3(0f, topY, 0f), fist),
            ScreenPlane.Toward(u), aim);
        AttachHarbingerStaffHead(u, head, elite, champion);
    }

    private static void AttachHarbingerStaffHead(UnitBuild u, Matrix4x4 head, bool elite, bool champion)
    {
        // Crooked gnarled bone hook sweeping outward to screen-left, suspending a glowing bronze blight censer.
        float reach = champion ? 0.30f : elite ? 0.26f : 0.22f;
        Vector3[] crook =
        [
            new(0f, -0.02f, 0f), new(0.03f, 0.14f, 0f), new(-reach * 0.42f, 0.28f, 0f),
            new(-reach, 0.22f, 0f), new(-reach * 1.02f, 0.08f, 0f),
        ];
        u.Rigid("hand.R", Tube(MaterialSlot.Bone, crook, [0.028f, 0.026f, 0.024f, 0.020f, 0.014f], 7), head);
        Vector3 tip = crook[^1];
        Vector3 bowlAt = tip + new Vector3(0f, -0.15f, 0f);
        u.Rigid("hand.R", Tube(MaterialSlot.Trim, [tip, bowlAt + new Vector3(0f, 0.05f, 0f)], 0.016f, 6), head);
        float br = champion ? 0.110f : elite ? 0.095f : 0.078f;
        u.Rigid("hand.R", Ball(MaterialSlot.Energy, br * 0.88f, 10), At(bowlAt) * head);
        u.Rigid("hand.R", Dome(MaterialSlot.Trim, br, br * 0.64f, seg: 10, lip: 0.012f).Moved(Rot(180f)),
            At(bowlAt + new Vector3(0f, -br * 0.20f, 0f)) * head);
        u.Rigid("hand.R", Dome(MaterialSlot.Armor, br * 0.90f, br * 0.58f, seg: 10, lip: 0.010f),
            At(bowlAt + new Vector3(0f, br * 0.34f, 0f)) * head);
        if (elite)
        {
            u.Rigid("hand.R", Spike(MaterialSlot.Bone, 0.028f, 0.20f, 5).Moved(Rot(0f, 0f, -22f)),
                At(0.03f, 0.24f, 0f) * head);
            u.Rigid("hand.R", Flame(MaterialSlot.Energy, bowlAt + new Vector3(0f, br * 0.40f, 0f),
                new Vector3(-0.22f, 1f, 0f), Vector3.UnitZ, champion ? 0.30f : 0.20f, 0.058f), head);
        }
        if (champion)
        {
            u.Rigid("hand.R", Torus.Of(MaterialSlot.Trim, br * 1.44f, 0.020f, 16, 6).Moved(Rot(90f)),
                At(bowlAt) * head);
        }
    }

    private static void AttachHarbingerFocus(UnitBuild u, bool elite, bool champion)
    {
        Vector3 across = ScreenPlane.Across(u), toward = ScreenPlane.Toward(u);
        Vector3 wrist = StanceSpace.Posed(u, "hand.L", u.Rig.Head[u.Rig["hand.L"]]);
        Vector3 palm = wrist + (across * 0.045f) + new Vector3(0f, 0.02f, 0f) + (toward * 0.03f);
        Matrix4x4 world = new(
            across.X, across.Y, across.Z, 0f, 0f, 1f, 0f, 0f,
            toward.X, toward.Y, toward.Z, 0f, palm.X, palm.Y, palm.Z, 1f);
        Matrix4x4 frame = StanceSpace.Unposed(u, "hand.L", world);

        // Seated firmly inside the cupped skeletal palm so the focus & flame never float detached.
        float r = champion ? 0.105f : elite ? 0.092f : 0.076f;
        u.Rigid("hand.L", Ball(MaterialSlot.Energy, r, 10), At(0f, r * 0.62f, 0f) * frame);
        u.Rigid("hand.L", Flame(MaterialSlot.Crystal, new Vector3(0f, r * 0.95f, 0f),
            new Vector3(0.14f, 1f, 0f), Vector3.UnitZ, champion ? 0.30f : elite ? 0.22f : 0.14f, 0.058f), frame);
        if (elite)
        {
            u.Rigid("hand.L", Torus.Of(MaterialSlot.Trim, r * 1.38f, 0.018f, 16, 6).Moved(Rot(72f, 0f, 22f)),
                At(0f, r * 0.62f, 0f) * frame);
        }
        if (champion)
        {
            u.Rigid("hand.L", Flame(MaterialSlot.Energy, new Vector3(0.035f, r * 0.90f, 0.01f),
                new Vector3(0.28f, 1f, 0f), Vector3.UnitZ, 0.26f, 0.054f), frame);
        }
    }
}
