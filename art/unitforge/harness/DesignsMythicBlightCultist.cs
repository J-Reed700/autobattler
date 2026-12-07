using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Blight Cultist (<c>mythic_blight_cultist</c>): a sinister Arch-Lich Court curse zealot on <c>Ual</c>.
/// Wears a horned ivory skull-mask inside a dark-violet hood over billowing plague robes, a skull censer strapped
/// at the waist, and a crooked gnarled blight-staff dripping toxic emerald-purple miasma. Elite sweeps larger
/// curved horns from the skull-mask hood, adds bone-plated pauldrons, a plague capelet, a toxic off-hand blight
/// orb, and a spiked crook on the staff; Champion raises a towering horned bone-arch plague crown behind the hood,
/// sweeps a tattered dark-violet cape, hangs twin waist skull censers, and upgrades to a triple-forked miasma staff.
/// </summary>
public static partial class Designs
{
    private static UnitBuild MythicBlightCultist(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        var blightRamp = new RampStyle(3, 0.22f, 0.04f, 6f, 1.25f);
        var miasmaRamp = new RampStyle(3, 0.24f, 0.05f, 8f, 1.25f);
        var u = new UnitBuild(Ual, UnitFaction.Ossuary)
            .Standing("Spell_Simple_Idle_Loop", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Hide))
            .Paint(MaterialSlot.Bone, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(0.95f, 1.02f, "spine.001", "spine.002", "spine.003")
            .Style(MaterialSlot.Cloth, TwoTone.Of("#261d34", 0.10f, 0.04f))
            .Style(MaterialSlot.Hide, TwoTone.Of("#423050", 0.10f, 0.05f))
            .Style(MaterialSlot.Armor, TwoTone.Of("#4d5444", 0.10f, 0.05f))
            .Style(MaterialSlot.Bone, TwoTone.Of("#dfd4b8", 0.10f, 0.04f))
            .Style(MaterialSlot.Trim, TwoTone.Of("#8b729c", 0.10f, 0.05f))
            .Style(MaterialSlot.Gunmetal, TwoTone.Of("#3f3c48", 0.09f, 0.04f))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0a0810")))
            .Style(MaterialSlot.Energy, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#66ff4a"), blightRamp), 0f, 1f, true))
            .Style(MaterialSlot.Crystal, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#a44aff"), miasmaRamp), 0f, 1f, true))
            .Glow(Rgb.FromHex("#66ff4a"))
            .Backdropped(Rgb.FromHex("#141a24"))
            .Scaled(1.03f * tier.Size());

        TokenStance.Square(u, knees: 16f, headOn: true);
        Hands.Curl(u, "hand.R", 52f);
        AttachBlightCultistGarbAndMask(u, elite, champion);
        AttachBlightCrookedStaff(u, elite, champion);
        return u;
    }

    private static void AttachBlightCultistGarbAndMask(UnitBuild u, bool elite, bool champion)
    {
        Seat skull = Seat.On("head").Resized(new Vector3(0f, 1.66f, 0.02f), 0.94f);
        u.With(
            new Hood { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim },
            new SkullHead { Seat = skull, Material = MaterialSlot.Bone },
            Faces.Skull("#66ff4a", "#e8ffd4") with { Seat = skull },
            new Robe
            {
                Top = 1.44f, Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Armor,
                Sash = MaterialSlot.Hide, Buckle = MaterialSlot.Bone,
            });

        // Curved cultist horns sprouting through the skull-mask hood.
        Matrix4x4 head = ViewerFrame.On(u, "head", new Vector3(0f, 1.72f, 0f));
        float h = champion ? 1.42f : elite ? 1.22f : 1f;
        Vector3[] horn = new Curve(
            new(0.085f, 0.05f, 0f), new(0.20f * h, 0.14f * h, -0.02f),
            new(0.25f * h, 0.28f * h, -0.04f), new(0.18f * h, 0.38f * h, -0.04f)).Path(5);
        Symmetry.Pair(u, "head", Tube(MaterialSlot.Bone, horn,
            [0.036f, 0.030f, 0.022f, 0.015f, 0.008f], 7), Id, head);

        // Dangling skull censer at the waist (paired on Champion).
        Matrix4x4 waist = Symmetry.ChestFrame(u, 1.02f, 0.15f, bone: "hips");
        AttachWaistCenserSkull(u, At(0.18f, -0.02f, 0.02f) * waist);
        if (champion) AttachWaistCenserSkull(u, At(-0.18f, -0.02f, 0.02f) * waist);

        if (elite) AttachBlightCultistUpgrades(u, head, champion);
    }

    private static void AttachBlightCultistUpgrades(UnitBuild u, Matrix4x4 head, bool champion)
    {
        u.With(
            new Capelet { Cloth = MaterialSlot.Hide, Trim = MaterialSlot.Bone },
            new DomePauldrons { Screen = true, Plate = MaterialSlot.Armor, Size = 1.14f },
            new SpikedPauldrons { Seat = Seat.On("shoulder.L"), Plate = MaterialSlot.Armor, Fittings = MaterialSlot.Bone },
            new PalmOrb
            {
                Hand = "hand.R",
                Radius = champion ? 0.082f : 0.068f,
                Offset = new Vector3(0f, 0.115f, 0.095f),
                Material = MaterialSlot.Energy,
                Ring = MaterialSlot.Crystal,
            });
        if (!champion) return;
        u.With(new Cape
        {
            Cloth = MaterialSlot.Hide, Trim = MaterialSlot.Energy, Collar = false,
            Hem = 0.22f, Torn = true, Flare = 1.76f,
        });
        Vector3[] arch = new Curve(
            new(0.14f, 0.04f, -0.06f), new(0.36f, 0.20f, -0.08f),
            new(0.32f, 0.44f, -0.06f), new(0.06f, 0.50f, -0.04f)).Path(6);
        Symmetry.Pair(u, "head", [
            Tube(MaterialSlot.Bone, arch, [0.034f, 0.030f, 0.026f, 0.022f, 0.018f, 0.014f], 6),
            Ball(MaterialSlot.Crystal, 0.044f, 8).Moved(At(arch[3])),
        ], Id, head);
        u.Rigid("head", Ball(MaterialSlot.Energy, 0.056f, 8), At(0f, 0.48f, -0.04f) * head);
    }

    private static void AttachWaistCenserSkull(UnitBuild u, Matrix4x4 at)
    {
        u.Rigid("hips", Ball(MaterialSlot.Bone, 0.062f, 0.068f, 0.062f, 9, 6), at);
        u.Rigid("hips", Ball(MaterialSlot.Energy, 0.042f, 0.050f, 0.042f, 8, 5), At(0f, -0.055f, 0.01f) * at);
    }

    private static void AttachBlightCrookedStaff(UnitBuild u, bool elite, bool champion)
    {
        // Crooked gnarled blight-staff with glowing emerald-purple miasma drips hanging solidly from the crook.
        Vector3 aim = Vector3.Normalize(new Vector3(0.14f, 1f, 0.08f));
        Matrix4x4 fist = Hands.Grip(u, "hand.L", aim);
        Matrix4x4.Invert(fist, out Matrix4x4 toFist);
        Vector3 grip = StanceSpace.Posed(u, "hand.L", fist.Translation);
        Vector3 foot = grip - (aim * (grip.Y / aim.Y));
        float Along(Vector3 stance) => Vector3.Transform(StanceSpace.Unposed(u, "hand.L", stance), toFist).Y;
        float below = Along(foot);
        float top = Along(foot + (aim * (champion ? 1.84f : elite ? 1.74f : 1.64f)));

        float[] ys = [below, -0.07f, -0.055f, 0.055f, 0.07f, top];
        float[] rs = [0.024f, 0.024f, 0.015f, 0.015f, 0.027f, 0.032f];
        u.Rigid("hand.L", Tube(MaterialSlot.Gunmetal, [.. ys.Select(y => new Vector3(0f, y, 0f))], rs, 8), fist);

        Matrix4x4 head = LimbFrame.Square(u, "hand.L", Vector3.Transform(new Vector3(0f, top, 0f), fist),
            ScreenPlane.Toward(u), aim);
        AttachBlightCrookHead(u, head, elite, champion);
    }

    private static void AttachBlightCrookHead(UnitBuild u, Matrix4x4 head, bool elite, bool champion)
    {
        float s = champion ? 1.24f : elite ? 1.12f : 1f;
        Vector3[] crook =
        [
            new(0f, -0.02f, 0f), new(-0.07f * s, 0.10f * s, 0f), new(-0.14f * s, 0.24f * s, 0f),
            new(-0.04f * s, 0.36f * s, 0f), new(0.11f * s, 0.32f * s, 0f), new(0.15f * s, 0.18f * s, 0f),
        ];
        u.Rigid("hand.L", Tube(MaterialSlot.Bone, crook, [0.032f, 0.030f, 0.028f, 0.026f, 0.022f, 0.016f], 7), head);
        u.Rigid("hand.L", Ball(MaterialSlot.Energy, 0.088f * s, 0.105f * s, 0.088f * s, 10, 7),
            At(0.01f, 0.18f * s, 0f) * head);
        u.Rigid("hand.L", Tube(MaterialSlot.Crystal,
            [new(0.14f * s, 0.18f * s, 0f), new(0.14f * s, 0.05f, 0f), new(0.14f * s, -0.06f, 0f)],
            [0.026f, 0.022f, 0.034f], 7), head);
        if (elite)
        {
            u.Rigid("hand.L", Spike(MaterialSlot.Bone, 0.030f, 0.22f * s, 5),
                Rot(0f, 0f, 42f) * At(-0.12f * s, 0.24f * s, 0f) * head);
            u.Rigid("hand.L", Ball(MaterialSlot.Crystal, 0.052f, 8), At(-0.04f * s, 0.37f * s, 0.01f) * head);
        }
        if (champion)
        {
            Vector3[] fork = [new(-0.04f * s, 0.34f * s, 0f), new(-0.16f * s, 0.48f * s, 0f), new(0.08f * s, 0.54f * s, 0f)];
            u.Rigid("hand.L", Tube(MaterialSlot.Bone, fork, [0.026f, 0.022f, 0.016f], 6), head);
            u.Rigid("hand.L", Flame(MaterialSlot.Energy, new Vector3(0.02f, 0.36f * s, 0f),
                new Vector3(0.15f, 1f, 0f), Vector3.UnitZ, 0.30f, 0.072f), head);
        }
    }
}
