using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Deep Caller (<c>mythic_deep_caller</c>): an eerie Leviathan Abyss siren/caster on <c>Ual</c>.
/// Draped in flowing deep-indigo finned robes, wearing a pale coral-bone crest crown over a shadowed abyssal siren
/// visage with bioluminescent cyan eyes, wielding a glowing abyssal rift-trident in the left hand and channeling a
/// swirling teal-magenta vortex-conch in the right. Elite flares aquatic shoulder fins, branches the coral crown,
/// and upgrades the trident with an orbiting rift ring; Champion sweeps a tattered bioluminescent fin-cloak, raises
/// a radiant cyan-magenta undertow halo behind the coral crown, and upgrades to a colossal abyssal trident.
/// </summary>
public static partial class Designs
{
    private static UnitBuild MythicDeepCaller(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        var cyanRamp = new RampStyle(3, 0.20f, 0.04f, 6f, 1.25f);
        var magentaRamp = new RampStyle(3, 0.22f, 0.04f, 6f, 1.25f);
        var u = new UnitBuild(Ual, UnitFaction.Void)
            .Standing("Spell_Simple_Idle_Loop", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Hide))
            .Paint(MaterialSlot.Bone, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(0.90f, 1.06f, "spine.001", "spine.002", "spine.003")
            .Bones(0.92f, 1.04f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Style(MaterialSlot.Cloth, TwoTone.Of("#1c2046", 0.10f, 0.04f))
            .Style(MaterialSlot.Hide, TwoTone.Of("#2c3866", 0.10f, 0.05f))
            .Style(MaterialSlot.Armor, TwoTone.Of("#3a2e64", 0.10f, 0.05f))
            .Style(MaterialSlot.Bone, TwoTone.Of("#cfe0e4", 0.10f, 0.04f))
            .Style(MaterialSlot.Trim, TwoTone.Of("#6888a4", 0.10f, 0.05f))
            .Style(MaterialSlot.Gunmetal, TwoTone.Of("#262b48", 0.09f, 0.04f))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#070614")))
            .Style(MaterialSlot.Energy, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#28f0e8"), cyanRamp), 0f, 1f, true))
            .Style(MaterialSlot.Crystal, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#e838b8"), magentaRamp), 0f, 1f, true))
            .Glow(Rgb.FromHex("#28f0e8"))
            .Backdropped(Rgb.FromHex("#0e1026"))
            .Scaled(1.05f * tier.Size());

        TokenStance.Square(u, knees: 14f, headOn: true);
        Hands.Curl(u, "hand.R", 52f);
        AttachDeepCallerGarbAndHead(u, elite, champion);
        AttachDeepCallerTridentAndConch(u, elite, champion);
        return u;
    }

    private static void AttachDeepCallerGarbAndHead(UnitBuild u, bool elite, bool champion)
    {
        // Flowing deep-indigo finned robes + pale coral-bone crest crown over dark siren visage.
        u.With(
            new Robe
            {
                Top = 1.44f, Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Energy,
                Sash = MaterialSlot.Armor, Buckle = MaterialSlot.Crystal,
            },
            new CoralCrown
            {
                Coral = MaterialSlot.Bone,
                Band = MaterialSlot.Trim,
                Tip = elite ? MaterialSlot.Energy : MaterialSlot.Crystal,
                Height = champion ? 0.24f : elite ? 0.18f : 0.14f,
                Thickness = elite ? 0.024f : 0.020f,
                Branched = elite,
            });

        // Shadowed abyssal siren head with pale aquatic cheek fins and glowing cyan eyes.
        Matrix4x4 head = ViewerFrame.On(u, "head", new Vector3(0f, 1.68f, 0f));
        u.Rigid("head", Ball(MaterialSlot.Hide, 0.120f, 0.138f, 0.128f, 12, 8), head);
        u.Rigid("head", Box(MaterialSlot.Abyss, 0.155f, 0.068f, 0.072f, 0.010f), At(0f, 0.018f, 0.092f) * head);
        Symmetry.Pair(u, "head", Slab(MaterialSlot.Energy, 0.022f, 0.005f,
            V(0.10f, -0.02f), V(0.22f, 0.06f), V(0.18f, -0.08f), V(0.09f, -0.06f)),
            At(0f, 0f, -0.01f), head);

        Matrix4x4 eyeAt = At(0f, 0.020f, 0.132f) * head;
        u.With(Faces.AbyssalEyes(eyeAt.Translation) with { Seat = Seat.On("head") });

        AttachDeepCallerFinsAndHalo(u, head, elite, champion);
    }

    private static void AttachDeepCallerFinsAndHalo(UnitBuild u, Matrix4x4 head, bool elite, bool champion)
    {
        Matrix4x4 chest = Symmetry.ChestFrame(u, 1.44f, -0.02f);
        float finScale = champion ? 1.50f : elite ? 1.32f : 1f;
        Shape shoulderFin = Slab(MaterialSlot.Hide, 0.038f, 0.008f,
            V(0.12f, -0.08f), V(0.38f * finScale, 0.02f), V(0.46f * finScale, 0.20f * finScale),
            V(0.28f * finScale, 0.16f * finScale), V(0.14f, 0.06f));
        Shape finEdge = Tube(MaterialSlot.Energy,
            [new(0.14f, 0.05f, 0.015f), new(0.30f * finScale, 0.13f * finScale, 0.015f),
                new(0.44f * finScale, 0.19f * finScale, 0.015f)],
            [0.018f, 0.016f, 0.012f], 6);
        Symmetry.Pair(u, "spine.003", [shoulderFin, finEdge], Id, chest);
        if (elite)
        {
            u.With(new Capelet { Cloth = MaterialSlot.Hide, Trim = MaterialSlot.Energy });
            Matrix4x4 hip = Symmetry.ChestFrame(u, 0.96f, -0.04f, bone: "hips");
            Shape hipFin = Slab(MaterialSlot.Armor, 0.036f, 0.008f,
                V(0.18f, 0.08f), V(0.40f, -0.04f), V(0.36f, -0.30f), V(0.20f, -0.22f));
            Symmetry.Pair(u, "hips", hipFin, Id, hip);
        }
        if (!champion) return;
        u.With(new Cape
        {
            Cloth = MaterialSlot.Armor, Trim = MaterialSlot.Energy, Collar = false,
            Hem = 0.22f, Torn = true, Flare = 1.76f,
        });
        Matrix4x4 halo = At(0f, 0.16f, -0.06f) * head;
        u.Rigid("head", Faceted.Band(MaterialSlot.Crystal, 26, 90f, 0.24f, 0.285f, -0.016f, 0.016f),
            Rot(90f) * halo);
        Symmetry.Pair(u, "head", [
            Ball(MaterialSlot.Energy, 0.044f, 8).Moved(At(0.26f, 0.04f, 0.01f)),
            Spike(MaterialSlot.Energy, 0.028f, 0.18f, 5).Moved(Rot(0f, 0f, -45f) * At(0.20f, 0.20f, 0f)),
        ], Id, halo);
    }

    private static void AttachDeepCallerTridentAndConch(UnitBuild u, bool elite, bool champion)
    {
        // Glowing abyssal vortex-conch held in the right palm, channeling swirling teal-magenta energy.
        u.With(new PalmOrb
        {
            Hand = "hand.R",
            Radius = champion ? 0.095f : elite ? 0.078f : 0.064f,
            Offset = new Vector3(0f, 0.115f, 0.095f),
            Material = MaterialSlot.Crystal,
            Ring = MaterialSlot.Energy,
        });

        // Tall abyssal rift-trident gripped in hand.L and planted cleanly on the hex floor.
        Vector3 aim = Vector3.Normalize(new Vector3(0.14f, 1f, 0.08f));
        Matrix4x4 fist = Hands.Grip(u, "hand.L", aim);
        Matrix4x4.Invert(fist, out Matrix4x4 toFist);
        Vector3 grip = StanceSpace.Posed(u, "hand.L", fist.Translation);
        Vector3 foot = grip - (aim * (grip.Y / aim.Y));
        float Along(Vector3 stance) => Vector3.Transform(StanceSpace.Unposed(u, "hand.L", stance), toFist).Y;
        float below = Along(foot);
        float top = Along(foot + (aim * (champion ? 1.88f : elite ? 1.76f : 1.66f)));

        float[] ys = [below, -0.07f, -0.055f, 0.055f, 0.07f, top];
        float[] rs = [0.024f, 0.024f, 0.015f, 0.015f, 0.026f, 0.030f];
        u.Rigid("hand.L", Tube(MaterialSlot.Bone, [.. ys.Select(y => new Vector3(0f, y, 0f))], rs, 8), fist);

        Matrix4x4 head = LimbFrame.Square(u, "hand.L", Vector3.Transform(new Vector3(0f, top, 0f), fist),
            ScreenPlane.Toward(u), aim);
        AttachTridentHead(u, head, elite, champion);
    }

    private static void AttachTridentHead(UnitBuild u, Matrix4x4 head, bool elite, bool champion)
    {
        float s = champion ? 1.26f : elite ? 1.12f : 1f;
        u.Rigid("hand.L", Box(MaterialSlot.Bone, 0.26f * s, 0.044f, 0.038f, 0.008f), At(0f, 0.04f, 0f) * head);
        u.Rigid("hand.L", Ball(MaterialSlot.Crystal, 0.058f * s, 9), At(0f, 0.06f, 0.01f) * head);
        u.Rigid("hand.L", Spike(MaterialSlot.Energy, 0.040f * s, 0.36f * s, 5), At(0f, 0.08f, 0f) * head);
        Vector3[] prong = [new(0.11f * s, 0.04f, 0f), new(0.15f * s, 0.16f * s, 0f), new(0.11f * s, 0.34f * s, 0f)];
        Symmetry.Pair(u, "hand.L", [
            Tube(MaterialSlot.Bone, prong, [0.026f, 0.022f, 0.010f], 6),
            Ball(MaterialSlot.Energy, 0.028f * s, 7).Moved(At(prong[^1])),
        ], Id, head);
        if (elite)
        {
            u.Rigid("hand.L", Torus.Of(MaterialSlot.Energy, 0.145f * s, 0.022f, 18, 6).Moved(Rot(90f)),
                At(0f, 0.18f * s, -0.01f) * head);
        }
        if (champion)
        {
            Symmetry.Pair(u, "hand.L", Flame(MaterialSlot.Crystal, new Vector3(0.13f * s, 0.28f * s, 0f),
                new Vector3(0.35f, 1f, 0f), Vector3.UnitZ, 0.26f, 0.056f), Id, head);
        }
    }
}
