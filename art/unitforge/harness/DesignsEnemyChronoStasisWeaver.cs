using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Stasis Weaver (<c>enemy_chrono_stasis_weaver</c>): a hooded Chrono/Flux temporal mage on <c>Ual</c> in a deep-teal
/// robe and champagne overskirt, deep cowl with glowing mint eyes, open casting hands channeling a floating golden
/// and cyan hourglass-ring chronometer focus flanked by drifting glowing cyan time shards. Elite adds a teal bodice
/// and dome pauldrons, plated hood brow, double-ringed chronometer focus, and four time shards; Champion drapes a
/// sweeping deep-teal cloak, raises a quarter-marked clock halo behind the hood, and expands the stasis focus into a
/// triple-ringed chronometer with six orbiting time shards.
/// </summary>
public static partial class Designs
{
    private static UnitBuild EnemyChronoStasisWeaver(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float girth = elite ? 1.08f : 1f;
        var u = StyleStasisWeaver(new UnitBuild(Ual, UnitFaction.Chrono))
            .Standing("Spell_Simple_Idle_Loop", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Cloth, "neck")
            .Paint(MaterialSlot.Gunmetal, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(1f, 0.86f, "shoulder.L", "shoulder.R")
            .Bones(0.90f * girth, 1.04f, "spine.001", "spine.002", "spine.003")
            .Bones(0.92f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(0.94f * girth, 1.04f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Scaled(1.04f * tier.Size());

        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 14f, headOn: true);
        StasisWeaverPose(u);
        AttachStasisWeaverAttire(u, elite, champion);
        AttachStasisFocusAndShards(u, elite, champion);
        return u;
    }

    private static UnitBuild StyleStasisWeaver(UnitBuild u) => u
        .Style(MaterialSlot.Armor, Dulled("#3f8a86"))
        .Style(MaterialSlot.Plate, SurfaceStyle.Matte(Rgb.FromHex("#d2c49a")))
        .Style(MaterialSlot.Trim, Dulled("#e0b452"))
        .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#1f4a52")))
        .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#4a5a60")))
        .Style(MaterialSlot.Skin, HumanHead.Flesh("#d8a482"))
        .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#081214")))
        .Style(MaterialSlot.Energy, Capped("#78ffe0"))
        .Style(MaterialSlot.Crystal, SurfaceStyle.Glow(Rgb.FromHex("#b0ffec")))
        .Glow(Rgb.FromHex("#78ffe0"))
        .Backdropped(Rgb.FromHex("#0f2428"));

    private static void StasisWeaverPose(UnitBuild u)
    {
        Vector3 chest = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) * 0.5f;
        Vector3 toward = ScreenPlane.Toward(u);
        foreach (float side in new[] { 1f, -1f })
        {
            string arm = side > 0f ? ".L" : ".R";
            Vector3 sh = Limbs.Head(u, "upper_arm" + arm);
            float lift = ScreenPlane.Lift(u, sh - chest);
            float dy = side > 0f ? -0.06f : -0.18f;
            float dx = side > 0f ? 0.36f : 0.30f;
            Vector3 fist = sh + ScreenPlane.Mirrored(u, side, dx, dy + lift) + (toward * 0.28f);
            Limbs.Reach(u, arm, fist, ScreenPlane.Mirrored(u, side, 0.36f, -0.68f));
            if (side > 0f) continue;
            Limbs.Aim(u, "hand" + arm, ScreenPlane.Mirrored(u, side, 0.30f, 0.80f) + (toward * 0.30f));
            Hands.Curl(u, "hand" + arm, 18f);
        }
    }

    private static void AttachStasisWeaverAttire(UnitBuild u, bool elite, bool champion)
    {
        u.With(
            new DeepCowl
            {
                Cloth = MaterialSlot.Cloth, Rim = MaterialSlot.Armor, Hem = MaterialSlot.Trim,
                Shadow = MaterialSlot.Abyss, Tail = champion ? 0f : 0.72f,
                Band = elite ? MaterialSlot.Trim : null, Plating = elite ? MaterialSlot.Armor : null,
                MantleSweep = 235f,
            },
            Faces.Executioner("#5fffd0", "#e6fff6"),
            new Robe { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Sash = elite ? null : MaterialSlot.Armor,
                Buckle = elite ? null : MaterialSlot.Trim, Sleeves = Sides.Both },
            new Tabard { Cloth = MaterialSlot.Plate, Trim = MaterialSlot.Trim, Belt = null,
                Top = 0.96f, Hem = 0.48f, Sweep = 52f, Depth = 0.94f });
        if (elite)
        {
            u.With(new Bodice { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Point = 0.05f },
                new DomePauldrons { Seat = Seat.On("shoulder.L"), Screen = true,
                    Plate = MaterialSlot.Armor, Size = 1.06f },
                new Gauntlets { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim });
        }
        else
        {
            u.With(new GiltCuffs());
        }
        if (elite && !champion)
        {
            u.With(new ClockHalo { Centre = new Vector3(0f, 1.72f, -0.22f), Radius = 0.21f,
                Quarters = false, Hands = null });
        }
        if (!champion) return;
        u.With(
            new Cape { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Collar = false,
                Hem = 0.16f, Flare = 1.85f },
            new ClockHalo { Centre = new Vector3(0f, 1.74f, -0.22f), Radius = 0.25f,
                Quarters = true, Hands = null });
    }

    private static void AttachStasisFocusAndShards(UnitBuild u, bool elite, bool champion)
    {
        Matrix4x4 fist = Hands.Grip(u, "hand.L", new Vector3(0.08f, 1f, 0.12f));
        Matrix4x4 head = StanceSpace.TurnedToward(u, "hand.L", fist, ScreenPlane.Toward(u));
        float r = champion ? 0.145f : elite ? 0.135f : 0.125f;
        u.Rigid("hand.L", Cyl(MaterialSlot.Gunmetal, 0.020f, 0.32f, 8), At(0f, 0.06f, 0f) * fist);
        u.Rigid("hand.L", Cyl(MaterialSlot.Trim, 0.028f, 0.040f, 8), At(0f, -0.10f, 0f) * fist);
        Matrix4x4 focus = At(0f, 0.21f + r, 0f) * head;
        u.Rigid("hand.L", Torus.Of(MaterialSlot.Trim, r, 0.026f, 22, 8).Moved(Rot(90f)), focus);
        u.Rigid("hand.L", Tube(MaterialSlot.Energy, [new(0f, -r * 0.72f, 0f), new(0f, 0f, 0f),
            new(0f, r * 0.72f, 0f)], [r * 0.56f, 0.032f, r * 0.56f], 8), focus);
        foreach (float sy in new[] { -1f, 1f })
        {
            u.Rigid("hand.L", Cyl(MaterialSlot.Trim, r * 0.54f, 0.034f, 10),
                At(0f, sy * r * 0.80f, 0f) * focus);
        }

        if (elite)
        {
            u.Rigid("hand.L", Torus.Of(MaterialSlot.Energy, r + 0.032f, 0.024f, 24, 8).Moved(Rot(90f)),
                At(0f, 0f, -0.012f) * focus);
        }
        if (champion)
        {
            u.Rigid("hand.L", Torus.Of(MaterialSlot.Trim, r + 0.064f, 0.024f, 26, 8).Moved(Rot(90f)),
                At(0f, 0f, -0.020f) * focus);
        }
        AttachDriftingShards(u, elite, champion);
    }

    private static void AttachDriftingShards(UnitBuild u, bool elite, bool champion)
    {
        Matrix4x4 palmR = ViewerFrame.On(u, "hand.R", u.Rig.Head[u.Rig["hand.R"]]);
        Shape shard = Tube(MaterialSlot.Energy,
            [new(0f, -0.068f, 0f), new(0f, 0f, 0f), new(0f, 0.068f, 0f)],
            [0.022f, 0.052f, 0.022f], 8);
        u.Rigid("hand.R", shard, At(0f, 0.12f, 0.06f) * palmR);

        if (!elite) return;
        float haloR = champion ? 0.25f : 0.21f;
        Matrix4x4 halo = ViewerFrame.On(u, "head", new Vector3(0f, champion ? 1.74f : 1.72f, -0.22f));
        Symmetry.Pair(u, "head", shard, At(haloR, 0.06f, 0.02f), halo);
        if (champion) Symmetry.Pair(u, "head", shard, At(haloR * 0.68f, haloR * 0.84f, 0.02f), halo);
    }
}
