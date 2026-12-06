using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// Null Inquisitor (<c>enemy_null_inquisitor</c>): a commanding Null-Reaper Concord high-inquisitor on <c>Ual</c>.
/// Clad in matte obsidian-black plate and flowing dark inquisitor robes framed by an imposing silver-trimmed
/// collared mantle, wearing a stark silver faceless mask pierced by a burning crimson-violet slit beneath a spiked
/// iron halo crown, and wielding a grand null-executioner scythe-glaive in the right hand. Elite broadens the spiked
/// halo with a crimson inner void ring, raises a taller fanned collar and heavier 3-lame pauldrons, adds a barbed
/// crimson-cored scythe-glaive, and channels a levitating crimson judgment orb in the left hand; Champion crowns him
/// with a colossal blazing sovereign iron halo, twin spiked obsidian shoulder fins, a sweeping silver-lined grand
/// mantle cape, and a towering double-edged blazing executioner great-scythe-glaive.
/// </summary>
public static partial class Designs
{
    private static UnitBuild EnemyNullInquisitor(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float armLen = champion ? 1.36f : elite ? 1.32f : 1.28f;
        float armThick = champion ? 1.26f : elite ? 1.20f : 1.14f;
        float spineLen = champion ? 1.18f : elite ? 1.14f : 1.10f;
        var u = NullReaperPalette(new UnitBuild(Ual, UnitFaction.Void))
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Bone, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Paint(MaterialSlot.Plate, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bone("spine.001", champion ? 1.14f : elite ? 1.10f : 1.06f, spineLen)
            .Bones(champion ? 1.28f : elite ? 1.22f : 1.14f, spineLen, "spine.002", "spine.003")
            .Bones(champion ? 1.18f : elite ? 1.14f : 1.10f, champion ? 1.26f : elite ? 1.20f : 1.14f,
                "shoulder.L", "shoulder.R")
            .Bones(armThick, armLen, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(champion ? 1.10f : elite ? 1.06f : 1.04f, champion ? 1.20f : elite ? 1.14f : 1.08f,
                "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.34f, 1.34f, "hand.L", "hand.R")
            .Bones(1.58f, 1.38f, [.. Hands.Digits("hand.L"), .. Hands.Digits("hand.R")])
            .Scaled(1.14f * tier.Size());

        u.Tilt("spine.001", -5f).Tilt("spine.002", -4f);
        AlignChest(u);
        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 12f, headOn: true);
        NullInquisitorPose(u);
        AttachNullInquisitorGarb(u, elite, champion);
        AttachNullInquisitorHaloAndGlaive(u, elite, champion);
        return u;
    }

    private static void NullInquisitorPose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        // Extend BOTH arms generously outward clear of the black cloak so arms, silver armor, and bright hands pop!
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.72f, -0.68f, 0.10f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.88f, 0.06f, 0.46f));
        Hands.Curl(u, "hand.R", 72f);
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.88f, -0.48f, 0.06f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.95f, 0.20f, 0.22f));
        Hands.Curl(u, "hand.L", 22f);
    }

    private static void AttachNullInquisitorGarb(UnitBuild u, bool elite, bool champion)
    {
        u.With(
            new FacelessMask { Mask = MaterialSlot.Plate, Backing = MaterialSlot.Cloth },
            Faces.NullMaskSlit(),
            new Robe
            {
                Top = 1.40f, Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim,
                Sash = MaterialSlot.Armor, Buckle = MaterialSlot.Energy,
            },
            new Breastplate
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Keel = null,
                Width = champion ? 1.14f : elite ? 1.08f : 1.02f,
                Plackart = elite ? MaterialSlot.Gunmetal : null,
                PlackartTrim = false,
            },
            new PlatePauldrons
            {
                Seat = Seat.On("shoulder.L"),
                Offset = new(0.018f, 0.024f, 0f),
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim,
                Lames = elite ? 2 : 1, Size = champion ? 1.06f : elite ? 0.98f : 0.90f, Tip = 28f,
            },
            new LimbPlate
            {
                Bone = "upper_arm.L",
                Span = new(0.16f, 0.88f),
                Radii = champion ? new(0.078f, 0.070f) : elite ? new(0.074f, 0.066f) : new(0.070f, 0.062f),
                Plate = MaterialSlot.Bone, Rim = MaterialSlot.Trim,
            },
            new Gauntlets
            {
                Sides = Sides.Both,
                Plate = MaterialSlot.Plate, Trim = MaterialSlot.Trim,
                Size = champion ? 1.18f : elite ? 1.14f : 1.08f,
                Couter = MaterialSlot.Trim,
                Banded = false, ClosedCuff = true, HandPlate = true,
            },
            new Cape
            {
                Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Collar = false,
                Hem = 0.14f, Torn = champion, Flare = champion ? 1.76f : elite ? 1.52f : 1.34f,
            });
        AttachInquisitorFanCollar(u, elite, champion);
        AttachNullInquisitorUpgrades(u, elite, champion);
    }

    private static void AttachInquisitorFanCollar(UnitBuild u, bool elite, bool champion)
    {
        // Viewer-aligned fan collar seated cleanly behind the spiked halo plane so neither side clips the ring.
        float scale = champion ? 1.24f : elite ? 1.12f : 0.96f;
        float thickness = elite ? 0.030f : 0.024f;
        float h = 0.14f + (0.11f * scale), r = 0.155f + (0.095f * scale);
        Vector2[] profile = [V(0.155f, 0f), V(0.18f, 0.08f), V(r - 0.018f, h - 0.05f), V(r, h)];
        Matrix4x4 frame = ViewerFrame.On(u, "spine.003", new Vector3(0f, 1.44f, 0f), behind: 0.11f);
        u.Rigid("spine.003", Shell(MaterialSlot.Armor, profile, thickness, 148f, new(1.1f, 0.78f), 270f, 18), frame);
        u.Rigid("spine.003", Shell(MaterialSlot.Trim, [V(r - 0.006f, h - 0.028f), V(r + 0.004f, h + 0.006f)],
            thickness + 0.006f, 152f, new(1.1f, 0.78f), 270f, 18), frame);
    }

    private static void AttachNullInquisitorUpgrades(UnitBuild u, bool elite, bool champion)
    {
        if (elite)
        {
            // Hover the glowing crimson judgment orb strictly ABOVE the outstretched left hand so the hand stays clear.
            Vector3 palm = Vector3.Lerp(u.Rig.Head[u.Rig["hand.L"]], u.Rig.Head[u.Rig["f_middle.01.L"]], 0.65f);
            float rad = champion ? 0.102f : 0.082f;
            Matrix4x4 orbFrame = At(0.02f, rad + 0.11f, 0f) * LimbFrame.Square(u, "hand.L", palm,
                ScreenPlane.Toward(u), Vector3.UnitY);
            u.Rigid("hand.L", Ball(MaterialSlot.Energy, rad, 12), orbFrame);
            float ringR = rad * 1.38f;
            Vector3[] ringPts = [.. Enumerable.Range(0, 21).Select(k =>
            {
                float a = MathF.Tau * k / 20f;
                return new Vector3(ringR * MathF.Cos(a), ringR * MathF.Sin(a) * 0.35f, ringR * MathF.Sin(a) * 0.94f);
            })];
            u.Rigid("hand.L", Tube(MaterialSlot.Trim, ringPts, 0.011f, 6), orbFrame);
        }
        if (!champion) return;
        Matrix4x4 sh = Symmetry.ChestFrame(u, 1.50f, -0.15f);
        Symmetry.Pair(u, "spine.003", [
            Slab(MaterialSlot.Armor, 0.054f, 0.010f,
                V(0.20f, -0.02f), V(0.40f, 0.10f), V(0.47f, 0.34f), V(0.27f, 0.22f)),
            Spike(MaterialSlot.Trim, 0.028f, 0.19f, 5).Moved(Rot(0f, 0f, -34f) * At(0.42f, 0.26f, 0f)),
        ], Id, sh);
    }

    private static void AttachNullInquisitorHaloAndGlaive(UnitBuild u, bool elite, bool champion)
    {
        // Signature spiked iron halo crown on every tier, seated cleanly behind the mask and in front of the collar.
        AttachSpikedIronHalo(u, new Vector3(0f, 1.80f, 0f), behind: 0.08f,
            radius: champion ? 0.34f : elite ? 0.27f : 0.22f,
            spikes: champion ? 9 : elite ? 7 : 5,
            spikeLen: champion ? 0.21f : elite ? 0.15f : 0.12f,
            innerCrimson: elite);
        if (champion)
        {
            Matrix4x4 halo = ViewerFrame.On(u, "head", new Vector3(0f, 1.80f, 0f), behind: 0.10f);
            u.Rigid("head", Faceted.Band(MaterialSlot.Crystal, 28, 90f, 0.36f, 0.42f, -0.018f, 0.018f),
                Rot(90f) * halo);
        }

        // Grand null-executioner scythe-glaive gripped in hand.R and planted cleanly on the floor.
        Vector3 aim = Vector3.Normalize(new Vector3(-0.14f, 1f, 0.10f));
        Matrix4x4 fist = Hands.Grip(u, "hand.R", aim);
        Matrix4x4.Invert(fist, out Matrix4x4 toFist);
        Vector3 grip = StanceSpace.Posed(u, "hand.R", fist.Translation);
        Vector3 foot = grip - (aim * (grip.Y / aim.Y));
        float Along(Vector3 stance) => Vector3.Transform(StanceSpace.Unposed(u, "hand.R", stance), toFist).Y;
        float below = Along(foot);
        float top = Along(foot + (aim * (champion ? 2.02f : elite ? 1.88f : 1.74f)));

        float[] ys = [below, -0.07f, -0.055f, 0.055f, 0.07f, top];
        float[] rs = [0.026f, 0.026f, 0.015f, 0.015f, 0.027f, 0.032f];
        u.Rigid("hand.R", Tube(MaterialSlot.Gunmetal, [.. ys.Select(y => new Vector3(0f, y, 0f))], rs, 8), fist);
        u.Rigid("hand.R", Cyl(MaterialSlot.Trim, 0.036f, 0.06f, 8), At(0f, top - 0.22f, 0f) * fist);

        Matrix4x4 head = LimbFrame.Square(u, "hand.R", Vector3.Transform(new Vector3(0f, top, 0f), fist),
            ScreenPlane.Toward(u), aim);
        AttachInquisitorScytheGlaiveHead(u, head, elite, champion);
    }

    private static void AttachInquisitorScytheGlaiveHead(UnitBuild u, Matrix4x4 head, bool elite, bool champion)
    {
        float s = champion ? 1.28f : elite ? 1.12f : 1f;
        // Bolster socket + soaring glaive spear-tip + grand sweeping executioner scythe blade.
        u.Rigid("hand.R", Cyl(MaterialSlot.Trim, 0.048f * s, 0.09f, 8), head);
        u.Rigid("hand.R", Spike(MaterialSlot.Plate, 0.042f * s, 0.36f * s, 5), At(0f, 0.06f, 0f) * head);
        if (elite) u.Rigid("hand.R", Ball(MaterialSlot.Energy, 0.052f * s, 10), At(0f, 0.03f, 0.032f) * head);

        float sweep = 0.44f * s, drop = 0.56f * s;
        Vector2[] scythe =
        [
            V(-0.02f, 0.045f), V(-sweep * 0.36f, 0.085f), V(-sweep * 0.78f, 0.02f),
            V(-sweep * 1.06f, -drop * 0.18f), V(-sweep * 1.08f, -drop * 0.48f),
            V(-sweep * 0.84f, -drop * 0.78f), V(-sweep * 0.40f, -drop * 0.96f),
            V(-sweep * 0.64f, -drop * 0.66f), V(-sweep * 0.70f, -drop * 0.36f),
            V(-sweep * 0.48f, -drop * 0.14f), V(-sweep * 0.20f, -0.04f), V(0.02f, -0.035f),
        ];
        Array.Reverse(scythe);
        u.Rigid("hand.R", Slab(MaterialSlot.Plate, 0.028f, 0.008f, scythe), head);

        Vector3[] edge =
        [
            new(-sweep * 0.22f, -0.04f, 0f), new(-sweep * 0.48f, -drop * 0.14f, 0f),
            new(-sweep * 0.70f, -drop * 0.36f, 0f), new(-sweep * 0.64f, -drop * 0.66f, 0f),
            new(-sweep * 0.40f, -drop * 0.96f, 0f),
        ];
        u.Rigid("hand.R", Tube(MaterialSlot.Energy, edge, champion ? 0.024f : 0.018f, 6, 0.55f, Vector3.UnitZ), head);
        AttachInquisitorScytheExtras(u, head, sweep, s, elite, champion);
    }

    private static void AttachInquisitorScytheExtras(
        UnitBuild u, Matrix4x4 head, float sweep, float s, bool elite, bool champion)
    {
        if (elite)
        {
            Vector2[] barb = [V(0.02f, 0.04f), V(0.24f * s, 0.12f), V(0.14f * s, -0.04f), V(0.02f, -0.04f)];
            u.Rigid("hand.R", Slab(MaterialSlot.Armor, 0.024f, 0.006f, barb), head);
        }
        if (champion)
        {
            // Secondary lower outward executioner crescent blade sweeping left, clear of the face.
            Vector2[] lower =
            [
                V(-0.02f, -0.18f), V(-sweep * 0.56f, -0.22f), V(-sweep * 0.82f, -0.46f),
                V(-sweep * 0.46f, -0.74f), V(-sweep * 0.54f, -0.46f), V(-sweep * 0.28f, -0.28f),
                V(0.02f, -0.24f),
            ];
            Array.Reverse(lower);
            u.Rigid("hand.R", Slab(MaterialSlot.Armor, 0.024f, 0.006f, lower), head);
            Vector3[] lowerEdge =
            [
                new(-sweep * 0.28f, -0.28f, 0f), new(-sweep * 0.54f, -0.46f, 0f),
                new(-sweep * 0.46f, -0.74f, 0f),
            ];
            u.Rigid("hand.R", Tube(MaterialSlot.Energy, lowerEdge, 0.022f, 6, 0.55f, Vector3.UnitZ), head);
        }
    }
}
