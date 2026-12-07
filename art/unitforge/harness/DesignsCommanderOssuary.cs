using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Kaelen, Ossuary Commander (<c>commander_ossuary</c>): a tall, straight-standing Necromancer Sovereign clad in
/// long flowing dark plum-obsidian robes beneath a sculpted bone-rib cuirass and symmetrical bone-edged pauldrons,
/// wearing a menacing crowned bleached-bone sovereign helm with burning emerald eyes. His right casting hand
/// cradles a blazing emerald soul-flame orb in an open bone gauntlet while his left hand plants a commanding
/// Ossuary Bone-Staff / Lich Crozier straight beside him. Elite rises into an Armored Lich Lord with a taller
/// spiked bone crown, a sweeping bone-spiked mantle, a tattered royal robe-cape, and an ornate emerald-flaming
/// Bone Sovereign Staff; Champion ascends as the Ossuary Sovereign crowned with grand symmetric bone antlers, a
/// glowing emerald necro-halo behind the head, full tattered royal cape, and a colossal crowned Necro-Staff.
/// </summary>
public static partial class Designs
{
    private static UnitBuild CommanderOssuary(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        float girth = king ? 1.12f : elite ? 1.06f : 1f;
        var u = OssuaryCommanderPalette(new UnitBuild(Ual, UnitFaction.Ossuary))
            .Standing("Spell_Simple_Idle_Loop", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Bone, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Paint(MaterialSlot.Armor, "thigh.L", "thigh.R", "shin.L", "shin.R", "foot.L", "foot.R", "toe.L", "toe.R")
            .Bone("head", 1.10f, 1.10f)
            .Bones(0.94f * girth, 1.04f, "spine.001", "spine.002", "spine.003")
            .Bones(0.96f * girth, 1.04f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(0.94f * girth, 1.03f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.16f, 1.16f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Scaled(1.14f * tier.Size());
        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 16f, headOn: true);
        OssuaryCommanderPose(u);
        AttachOssuaryHelmAndCrown(u, elite, king);
        AttachOssuaryRobesAndRibs(u, girth, elite, king);
        AttachOssuaryBoneStaff(u, elite, king);
        AttachOssuarySoulOrb(u, elite, king);
        return u;
    }

    private static UnitBuild OssuaryCommanderPalette(UnitBuild u) => u
        .Style(MaterialSlot.Bone, TwoTone.Of("#ece4cc", 0.10f, 0.04f))
        .Style(MaterialSlot.Plate, TwoTone.Of("#dcd2b8", 0.10f, 0.04f))
        .Style(MaterialSlot.Armor, TwoTone.Of("#463c56", 0.10f, 0.04f))
        .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#2f1a3c")))
        .Style(MaterialSlot.Hide, SurfaceStyle.Matte(Rgb.FromHex("#442556")))
        .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#241e2e")))
        .Style(MaterialSlot.Trim, SurfaceStyle.Metal(Rgb.FromHex("#d4ab4e")))
        .Style(MaterialSlot.Gold, SurfaceStyle.Metal(Rgb.FromHex("#ecc462")))
        .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0a0710")))
        .Style(MaterialSlot.Energy, Capped("#62ff4c"))
        .Glow(Rgb.FromHex("#62ff4c"))
        .Backdropped(Rgb.FromHex("#141a18"));

    private static void OssuaryCommanderPose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.86f, -0.48f, 0.14f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.84f, -0.10f, 0.52f));
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.60f, -0.66f, 0.30f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.56f, 0.36f, 0.74f));
        Hands.Curl(u, "hand.L", 72f);
        Hands.Curl(u, "hand.R", 24f);
    }

    private static void AttachOssuaryHelmAndCrown(UnitBuild u, bool elite, bool king)
    {
        u.With(
            new BoneHelm { Carapace = MaterialSlot.Bone, Trim = MaterialSlot.Armor, Recess = MaterialSlot.Abyss,
                Flare = 0.18f, Crest = false },
            Faces.BoneVisor(BoneHelm.Visor, "#62ff4c", "#ebffd8"));

        if (king)
        {
            u.With(new CoralCrown
            {
                Coral = MaterialSlot.Bone, Band = MaterialSlot.Gold, Tip = MaterialSlot.Energy,
                Height = 0.34f, Thickness = 0.023f, Branched = true, BrowY = 1.79f,
            });
            Matrix4x4 halo = ViewerFrame.On(u, "head", new Vector3(0f, 1.84f, 0f), 0.22f);
            u.Rigid("head", Torus.Of(MaterialSlot.Energy, 0.36f, 0.026f, 28, 8).Moved(Rot(90f)), halo);
            u.Rigid("head", Torus.Of(MaterialSlot.Gold, 0.30f, 0.016f, 24, 6).Moved(Rot(90f)),
                At(0f, 0f, 0.01f) * halo);
            return;
        }

        u.With(new CoralCrown
        {
            Coral = MaterialSlot.Bone, Band = elite ? MaterialSlot.Trim : MaterialSlot.Armor,
            Tip = elite ? MaterialSlot.Energy : null,
            Height = elite ? 0.18f : 0.10f, Thickness = elite ? 0.020f : 0.017f,
            Branched = false, BrowY = 1.79f,
        });
    }

    private static void AttachOssuaryRobesAndRibs(UnitBuild u, float girth, bool elite, bool king)
    {
        u.With(
            new Breastplate { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Bone, Keel = null,
                Plackart = elite ? MaterialSlot.Armor : null, PlackartTrim = elite },
            new ScallopedSkirt { Cloth = MaterialSlot.Cloth, Belt = elite ? MaterialSlot.Trim : MaterialSlot.Armor,
                Buckle = MaterialSlot.Bone, Hem = king ? 0.18f : elite ? 0.22f : 0.28f,
                Apron = 0.44f, Flare = king ? 1.56f : elite ? 1.38f : 1.22f },
            new Tabard { Top = 1.02f, Hem = king ? 0.22f : 0.30f, Sweep = 42f, Cloth = MaterialSlot.Hide,
                Trim = king ? MaterialSlot.Gold : MaterialSlot.Trim, Belt = null },
            new Gauntlets { Sides = Sides.Both, Plate = MaterialSlot.Armor, Trim = MaterialSlot.Bone,
                Size = elite ? 1.08f : 1.00f, ClosedCuff = true },
            new LimbPlate { Bone = "shin.L", Span = new(0.10f, 0.88f), Radii = new(0.074f, 0.058f),
                Plate = MaterialSlot.Plate, Rim = MaterialSlot.Armor },
            new PlatePauldrons { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Bone,
                Lames = king ? 3 : elite ? 2 : 1, Size = king ? 1.18f : elite ? 1.06f : 0.90f,
                Offset = new Vector3(0.018f, 0.014f, 0.012f) });

        AttachOssuaryRibcageAndMantle(u, girth, elite, king);
    }

    private static void AttachOssuaryRibcageAndMantle(UnitBuild u, float girth, bool elite, bool king)
    {
        Matrix4x4 chest = Symmetry.ChestFrame(u, 1.30f, 0.190f + ((girth - 1f) * 0.12f), "spine.002");
        u.Rigid("spine.002", Box(MaterialSlot.Abyss, 0.19f, 0.24f, 0.05f, 0.014f), chest);
        u.Rigid("spine.002", Slab(MaterialSlot.Energy, 0.044f, 0.005f,
            [V(0f, 0.10f), V(0.042f, 0.01f), V(0f, -0.105f), V(-0.042f, 0.01f)]), At(0f, 0f, 0.024f) * chest);
        foreach (float dy in new[] { 0.078f, 0f, -0.078f })
        {
            Vector3[] rib = [new(0.028f, dy, 0.040f), new(0.108f, dy + 0.014f, 0.032f), new(0.185f, dy - 0.01f, -0.02f)];
            Symmetry.Pair(u, "spine.002", Tube(MaterialSlot.Bone, rib, [0.016f, 0.019f, 0.014f], 7), Id, chest);
        }

        if (!elite) return;
        u.With(
            new HighCollar { Plate = MaterialSlot.Armor, Trim = king ? MaterialSlot.Gold : MaterialSlot.Bone,
                Height = king ? 1.66f : 1.58f, Flare = king ? 1.34f : 1.20f,
                Width = king ? 1.22f : 1.12f, Sweep = 166f },
            new Cape { Cloth = MaterialSlot.Cloth, Trim = king ? MaterialSlot.Gold : MaterialSlot.Trim,
                Collar = false, Torn = true, Hem = king ? 0.14f : 0.24f,
                Flare = king ? 2.02f : 1.66f, Sweep = king ? 204f : 172f, BackOffset = 0.05f });

        Matrix4x4 sh = Symmetry.ChestFrame(u, 1.50f, -0.02f);
        float len = king ? 0.24f : 0.16f;
        Symmetry.Pair(u, "spine.003", Spike(MaterialSlot.Bone, 0.026f, len, 6).Moved(Rot(0f, 0f, -34f)),
            At(0.25f, 0.04f, 0f), sh);
        if (!king) return;
        Symmetry.Pair(u, "spine.003", Spike(MaterialSlot.Bone, 0.022f, 0.19f, 6).Moved(Rot(0f, 0f, -64f)),
            At(0.30f, -0.01f, 0f), sh);
    }

    private static void AttachOssuaryBoneStaff(UnitBuild u, bool elite, bool king)
    {
        Vector3 aim = Vector3.Normalize(new Vector3(0.10f, 1f, 0.08f));
        float len = king ? 2.24f : elite ? 2.12f : 2.02f;
        u.With(new CoralCrozier
        {
            Hand = "hand.L",
            Aim = aim,
            Length = len,
            Pod = king ? 0.118f : elite ? 0.102f : 0.086f,
            Coral = MaterialSlot.Bone,
            Crust = elite ? MaterialSlot.Trim : MaterialSlot.Armor,
            Spore = MaterialSlot.Energy,
            Barnacles = elite,
            Crowned = king,
        });
        if (!elite) return;
        Matrix4x4 fist = Hands.Grip(u, "hand.L", aim);
        u.Rigid("hand.L", Cyl(king ? MaterialSlot.Gold : MaterialSlot.Trim, 0.042f, 0.07f, 10, 0.008f),
            At(0f, 0.30f, 0f) * fist);
        if (!king) return;
        // Graceful curved bone-and-emerald necro-scythe blade sweeping cleanly outward from the sovereign crook.
        Vector3 grip = StanceSpace.Posed(u, "hand.L", fist.Translation);
        float topY = (len - 0.24f) - (grip.Y / aim.Y);
        Matrix4x4 head = StanceSpace.TurnedToward(u, "hand.L", At(0f, topY + 0.16f, 0f) * fist, ScreenPlane.Toward(u));
        Vector2[] scythe =
        [
            V(0.02f, 0.14f), V(0.18f, 0.16f), V(0.32f, 0.08f), V(0.40f, -0.08f),
            V(0.36f, -0.26f), V(0.24f, -0.38f), V(0.28f, -0.20f), V(0.26f, -0.04f),
            V(0.16f, 0.05f), V(0.02f, 0.06f),
        ];
        u.Rigid("hand.L", Slab(MaterialSlot.Bone, 0.024f, 0.005f, scythe), head);
        Vector3[] glowEdge =
        [
            new(0.16f, 0.04f, 0f), new(0.26f, -0.04f, 0f),
            new(0.28f, -0.20f, 0f), new(0.24f, -0.37f, 0f),
        ];
        u.Rigid("hand.L", Tube(MaterialSlot.Energy, glowEdge, [0.014f, 0.015f, 0.013f, 0.007f], 6), head);
    }

    private static void AttachOssuarySoulOrb(UnitBuild u, bool elite, bool king)
    {
        float r = king ? 0.082f : elite ? 0.068f : 0.056f;
        u.With(new PalmOrb
        {
            Hand = "hand.R",
            Material = MaterialSlot.Energy,
            Radius = r,
            Offset = new Vector3(0f, 0.01f, 0.075f),
            Ring = king ? MaterialSlot.Gold : elite ? MaterialSlot.Trim : null,
        });
    }
}
