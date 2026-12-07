using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// Brood Conduit (<c>enemy_brood_conduit</c>): a tall spindly Swarm-Flux insectoid relay-caste on <c>Ual</c>.
/// Features an elongated dark-teal chitin frame, an angular insectoid head with luminous electric-cyan eyes and tall
/// forked bio-electric antennae, a pulsing violet chest capacitor-sac cradled in ribbed chitin armor, crackling flux
/// tendrils sweeping from the back, a forked bio-electric relay staff gripped in the right hand, and a crackling
/// cyan-violet flux orb channeled in the left. Elite adds flared chitin shoulder cowls, an electric arc bridging the
/// forked antennae, a second pair of crackling dorsal tendrils, and a ringed twin-prong relay staff; Champion crowns
/// the antennae with a soaring bio-electric arc-halo, unfurls three pairs of grand crackling flux tendrils, adds
/// flared hip chitin skirts, and upgrades to a blazing triple-ring capacitor staff.
/// </summary>
public static partial class Designs
{
    private static UnitBuild EnemyBroodConduit(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float girth = elite ? 1.06f : 1f;
        var u = SwarmFluxPalette(new UnitBuild(Ual, UnitFaction.Ossuary))
            .Standing("Spell_Simple_Idle_Loop", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Hide), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Bone, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(0.84f * girth, 1.08f, "spine.001", "spine.002", "spine.003")
            .Bones(0.82f * girth, 1.04f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(0.86f * girth, 1.08f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Scaled(1.06f * tier.Size());

        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 22f, headOn: true);
        ConduitPose(u);
        AttachBroodConduitHead(u, elite, champion);
        AttachBroodConduitBodyAndTendrils(u, elite, champion);
        AttachBroodConduitStaffAndOrb(u, elite, champion);
        return u;
    }

    private static void ConduitPose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Vector3 chest = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) / 2f;
        Limbs.Reach(u, ".R", chest + ScreenPlane.Mirrored(u, -1f, 0.40f, -0.04f) + (ScreenPlane.Toward(u) * 0.24f),
            ScreenPlane.Mirrored(u, -1f, 0.28f, -0.72f));
        Limbs.Reach(u, ".L", chest + ScreenPlane.Mirrored(u, 1f, 0.38f, -0.06f) + (ScreenPlane.Toward(u) * 0.26f),
            ScreenPlane.Mirrored(u, 1f, 0.28f, -0.72f));
        Hands.Curl(u, "hand.L", 46f);
    }

    private static void AttachBroodConduitHead(UnitBuild u, bool elite, bool champion)
    {
        Matrix4x4 head = ViewerFrame.On(u, "head", new Vector3(0f, 1.70f, 0f));
        Vector2[] cranium =
        [
            V(-0.125f, 0.04f), V(-0.088f, 0.135f), V(0f, 0.165f),
            V(0.088f, 0.135f), V(0.125f, 0.04f), V(0.082f, -0.06f),
            V(0.036f, -0.125f), V(-0.036f, -0.125f), V(-0.082f, -0.06f),
        ];
        u.Rigid("head", Slab(MaterialSlot.Armor, 0.17f, 0.022f, cranium), head);
        u.Rigid("head", Box(MaterialSlot.Abyss, 0.168f, 0.072f, 0.078f, 0.010f), At(0f, 0.032f, 0.080f) * head);
        Vector3 eyeAt = Vector3.Transform(new Vector3(0f, 0.034f, 0.124f), head);
        Vector3 eyeNorm = Vector3.Normalize(Vector3.TransformNormal(Vector3.UnitZ, head));
        u.With(Faces.BroodVisorEyes(eyeAt, eyeNorm) with { Seat = Seat.On("head") });

        // Mandible pincers flanking the lower chin.
        Symmetry.Pair(u, "head", Spike(MaterialSlot.Bone, 0.020f, 0.075f, 5).Moved(Rot(155f, 0f, -18f)),
            At(0.048f, -0.105f, 0.062f), head);
        AttachBroodConduitAntennae(u, head, elite, champion);
    }

    private static void AttachBroodConduitAntennae(UnitBuild u, Matrix4x4 head, bool elite, bool champion)
    {
        // Tall forked bio-electric antennae rising cleanly in ViewerFrame.
        float h = champion ? 1.38f : elite ? 1.18f : 1f;
        Vector3[] stem = [new(0.065f, 0.13f, 0f), new(0.135f * h, 0.28f * h, 0f), new(0.19f * h, 0.44f * h, 0f)];
        Vector3[] fork = [new(0.135f * h, 0.28f * h, 0f), new(0.075f * h, 0.42f * h, 0f)];
        Symmetry.Pair(u, "head", [
            Tube(MaterialSlot.Plate, stem, [0.024f, 0.020f, 0.014f], 6),
            Tube(MaterialSlot.Trim, fork, [0.018f, 0.012f], 6),
            Ball(MaterialSlot.Energy, 0.032f * h, 8).Moved(At(stem[^1])),
            Ball(MaterialSlot.Crystal, 0.024f * h, 7).Moved(At(fork[^1])),
        ], Id, head);

        if (elite)
        {
            Vector3 tip = stem[^1];
            Vector3[] arc =
            [
                new(-tip.X, tip.Y, 0f), new(-tip.X * 0.35f, tip.Y + 0.08f, 0f),
                new(tip.X * 0.35f, tip.Y - 0.03f, 0f), new(tip.X, tip.Y, 0f),
            ];
            u.Rigid("head", Tube(MaterialSlot.Energy, arc, [0.014f, 0.022f, 0.022f, 0.014f], 6), head);
        }
        if (champion)
        {
            Matrix4x4 halo = At(0f, 0.22f, -0.05f) * head;
            u.Rigid("head", Faceted.Band(MaterialSlot.Crystal, 24, 90f, 0.25f, 0.295f, -0.016f, 0.016f),
                Rot(90f) * halo);
        }
    }

    private static void AttachBroodConduitBodyAndTendrils(UnitBuild u, bool elite, bool champion)
    {
        // Ribbed chitin chest housing a glowing violet capacitor-sac.
        Matrix4x4 chest = Symmetry.ChestFrame(u, 1.32f, 0.02f, "spine.002");
        u.Rigid("spine.002", Box(MaterialSlot.Armor, 0.28f, 0.30f, 0.22f, 0.024f), chest);
        u.Rigid("spine.002", Ball(MaterialSlot.Crystal, 0.088f, 0.118f, 0.072f, 12, 8),
            At(0f, 0.01f, 0.112f) * chest);
        Symmetry.Pair(u, "spine.002", [
            Box(MaterialSlot.Plate, 0.044f, 0.24f, 0.046f, 0.008f).Moved(At(0.095f, 0.01f, 0.105f)),
            Box(MaterialSlot.Trim, 0.12f, 0.026f, 0.048f, 0.006f).Moved(At(0.09f, 0.08f, 0.102f)),
            Box(MaterialSlot.Trim, 0.12f, 0.026f, 0.048f, 0.006f).Moved(At(0.09f, -0.06f, 0.102f)),
        ], Id, chest);

        // Chitin loincloth/tassets & leg plates so the spindly silhouette reads armored insectoid, not mannequin.
        u.With(new Tassets { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Plate, Tabard = MaterialSlot.Cloth,
            Size = elite ? 1.06f : 0.96f });
        u.With(new ShinGuards { Plate = MaterialSlot.Armor, Works = MaterialSlot.Gunmetal,
            Knees = MaterialSlot.Plate, Sweep = 210f, Girth = 1.02f });

        AttachBroodConduitShouldersAndTendrils(u, elite, champion);
    }

    private static void AttachBroodConduitShouldersAndTendrils(UnitBuild u, bool elite, bool champion)
    {
        Matrix4x4 shoulder = Symmetry.ChestFrame(u, 1.48f, -0.02f);
        float sw = elite ? 1.24f : 1f;
        Shape cowl = Slab(MaterialSlot.Armor, 0.056f, 0.012f,
            V(0.14f, -0.04f), V(0.34f * sw, 0.04f), V(0.38f * sw, 0.18f * sw), V(0.18f, 0.12f));
        Symmetry.Pair(u, "spine.003", cowl, Id, shoulder);
        if (elite)
        {
            Symmetry.Pair(u, "spine.003", Spike(MaterialSlot.Bone, 0.028f, 0.16f, 5).Moved(Rot(0f, 0f, -24f)),
                At(0.24f * sw, 0.16f * sw, -0.02f), shoulder);
        }

        // Crackling dorsal flux tendrils sweeping out cleanly behind the torso.
        AttachBroodConduitTendrils(u, elite, champion);
    }

    private static void AttachBroodConduitTendrils(UnitBuild u, bool elite, bool champion)
    {
        Matrix4x4 back = Symmetry.ChestFrame(u, 1.38f, -0.10f);
        int pairs = champion ? 3 : elite ? 2 : 1;
        for (int k = 0; k < pairs; k++)
        {
            float dy = (k - ((pairs - 1) * 0.5f)) * 0.22f;
            float spread = 0.56f + (k * 0.10f);
            Vector3[] tendril =
            [
                new(0.10f, dy * 0.4f, 0f),
                new(0.34f, dy + 0.14f, -0.04f),
                new(spread, dy + 0.06f, -0.02f),
                new(spread + 0.12f, dy + 0.22f, 0.02f),
            ];
            MaterialSlot glow = k % 2 == 0 ? MaterialSlot.Energy : MaterialSlot.Crystal;
            Symmetry.Pair(u, "spine.003", [
                Tube(MaterialSlot.Plate, tendril, [0.028f, 0.024f, 0.018f, 0.012f], 6),
                Ball(glow, 0.036f, 8).Moved(At(tendril[^1])),
            ], Id, back);
        }
        if (champion)
        {
            Matrix4x4 hip = Symmetry.ChestFrame(u, 0.98f, -0.04f, "hips");
            Shape skirt = Slab(MaterialSlot.Armor, 0.042f, 0.008f,
                V(0.16f, 0.06f), V(0.40f, -0.06f), V(0.34f, -0.34f), V(0.18f, -0.22f));
            Symmetry.Pair(u, "hips", skirt, Id, hip);
        }
    }

    private static void AttachBroodConduitStaffAndOrb(UnitBuild u, bool elite, bool champion)
    {
        u.With(new PalmOrb
        {
            Hand = "hand.L",
            Radius = champion ? 0.095f : elite ? 0.078f : 0.064f,
            Offset = new Vector3(0f, 0.105f, 0.090f),
            Material = MaterialSlot.Crystal,
            Ring = MaterialSlot.Energy,
        });

        // Bio-electric relay prong staff gripped in hand.R and planted cleanly on the floor.
        Vector3 aim = Vector3.Normalize(new Vector3(-0.14f, 1f, 0.10f));
        Matrix4x4 fist = Hands.Grip(u, "hand.R", aim);
        Matrix4x4.Invert(fist, out Matrix4x4 toFist);
        Vector3 grip = StanceSpace.Posed(u, "hand.R", fist.Translation);
        Vector3 foot = grip - (aim * (grip.Y / aim.Y));
        float Along(Vector3 stance) => Vector3.Transform(StanceSpace.Unposed(u, "hand.R", stance), toFist).Y;
        float below = Along(foot);
        float top = Along(foot + (aim * (champion ? 1.94f : elite ? 1.80f : 1.66f)));

        float[] ys = [below, -0.07f, -0.055f, 0.055f, 0.07f, top];
        float[] rs = [0.024f, 0.024f, 0.015f, 0.015f, 0.025f, 0.028f];
        u.Rigid("hand.R", Tube(MaterialSlot.Armor, [.. ys.Select(y => new Vector3(0f, y, 0f))], rs, 8), fist);

        Matrix4x4 head = LimbFrame.Square(u, "hand.R", Vector3.Transform(new Vector3(0f, top, 0f), fist),
            ScreenPlane.Toward(u), aim);
        AttachConduitStaffHead(u, head, elite, champion);
    }

    private static void AttachConduitStaffHead(UnitBuild u, Matrix4x4 head, bool elite, bool champion)
    {
        float s = champion ? 1.26f : elite ? 1.12f : 1f;
        u.Rigid("hand.R", Cyl(MaterialSlot.Trim, 0.044f * s, 0.06f, 8), head);
        u.Rigid("hand.R", Ball(MaterialSlot.Crystal, 0.068f * s, 10), At(0f, 0.16f * s, 0f) * head);
        Vector3[] prong = [new(0.04f, 0.02f, 0f), new(0.14f * s, 0.16f * s, 0f), new(0.10f * s, 0.34f * s, 0f)];
        Symmetry.Pair(u, "hand.R", [
            Tube(MaterialSlot.Bone, prong, [0.024f, 0.020f, 0.010f], 6),
            Ball(MaterialSlot.Energy, 0.028f * s, 7).Moved(At(prong[^1])),
        ], Id, head);
        if (elite)
        {
            u.Rigid("hand.R", Torus.Of(MaterialSlot.Energy, 0.145f * s, 0.022f, 18, 6).Moved(Rot(90f)),
                At(0f, 0.18f * s, 0f) * head);
        }
        if (champion)
        {
            u.Rigid("hand.R", Spike(MaterialSlot.Energy, 0.036f, 0.28f, 5), At(0f, 0.28f * s, 0f) * head);
            u.Rigid("hand.R", Torus.Of(MaterialSlot.Crystal, 0.20f * s, 0.020f, 20, 6).Moved(Rot(90f)),
                At(0f, 0.18f * s, -0.01f) * head);
        }
    }
}
