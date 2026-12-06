using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Rift Ravager (<c>enemy_rift_ravager</c>): a fierce crimson-and-void armored rift predator/berserker on <c>Ual</c>
/// wielding twin heavy energy cleavers. Thick muscular proportions, crimson plate over pitch-black void wraps, a
/// burning hot-magenta visor greathelm with swept predator horns, and flared arms cleanly gripping heavy wide-bellied
/// rift cleavers. Elite adds heavier girth, a dark-steel chest plackart, three-lame spiked pauldrons, box tassets,
/// reinforced gauntlets, and notched longer energy cleavers; Champion drapes a torn crimson-and-void berserker cloak,
/// crowns the helm with an imposing void-horn and vector crest, and unleashes blazing oversized twin cleavers.
/// </summary>
public static partial class Designs
{
    private static UnitBuild RiftRavager(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float girth = elite ? 1.15f : 1f;
        var u = new UnitBuild(Ual, UnitFaction.Kinetic)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Plate, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Paint(MaterialSlot.Cloth, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.08f * girth, 1f, "spine.001", "spine.002", "spine.003")
            .Bones(1.10f, 1.52f, "shoulder.L", "shoulder.R")
            .Bones(1.18f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.16f * girth, 1f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.16f, 1.10f, "hand.L", "hand.R")
            .Bones(1.44f, 1.12f, [.. Hands.Digits("hand.L"), .. Hands.Digits("hand.R")])
            .Tilt("spine.001", -3f).Tilt("spine.002", -3f).Tilt("spine.003", -2f)
            .Style(MaterialSlot.Armor, TwoTone.Of("#a42434", 0.09f, 0.05f))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#1b1324")))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#443c52")))
            .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#b8b2c6")))
            .Style(MaterialSlot.Trim, TwoTone.Of("#e28c38", 0.08f, 0.05f))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0a0710")))
            .Style(MaterialSlot.Energy, MutedStyles.Capped("#ff3a78"))
            .Glow(Rgb.FromHex("#ff3a78"))
            .Backdropped(Rgb.FromHex("#240c18"))
            .Scaled(1.12f * tier.Size());

        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 16f, headOn: true);
        RavagerGuard(u);
        AttachRavagerKit(u, tier, elite, champion);
        return u;
    }

    private static void RavagerGuard(UnitBuild u)
    {
        Vector3 chest = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) * 0.5f;
        foreach (float side in new[] { 1f, -1f })
        {
            string arm = side > 0f ? ".L" : ".R";
            Vector3 shoulder = Limbs.Head(u, "upper_arm" + arm);
            float rise = ScreenPlane.Lift(u, shoulder - chest) - 0.56f;
            Vector3 fist = shoulder + ScreenPlane.Mirrored(u, side, 0.42f, rise) + (ScreenPlane.Toward(u) * 0.14f);
            Limbs.Reach(u, arm, fist, ScreenPlane.Mirrored(u, side, 0.52f, -0.66f));
            Hands.Curl(u, "hand" + arm, 75f);
        }
    }

    private static void AttachRavagerKit(UnitBuild u, Tier tier, bool elite, bool champion)
    {
        u.With(
            new Greathelm
            {
                Metal = MaterialSlot.Armor, Trim = MaterialSlot.Gunmetal, Flat = true,
                Dome = 0.80f, Drop = 0.96f, Flare = 0.10f, Ridge = false, Brow = 0.008f,
                Visor = 0.032f, VisorSweep = 96f, Tee = false,
                Slit = MaterialSlot.Abyss, Recess = MaterialSlot.Abyss, Hem = MaterialSlot.Gunmetal,
                Glare = ("#ff3a78", "#ffe6f0"), Squared = true,
            },
            new Breastplate
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Width = 1.18f, Keel = null,
                Plackart = elite ? MaterialSlot.Gunmetal : null,
            },
            new PlatePauldrons
            {
                Offset = new(0.025f, -0.025f, 0f), Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim,
                Lames = elite ? 3 : 2, Size = elite ? 0.94f : 0.86f, Tip = 36f,
            },
            new Gauntlets { Plate = MaterialSlot.Gunmetal, Trim = MaterialSlot.Trim, ClosedCuff = true, HandPlate = false },
            new BoxTassets { Plate = MaterialSlot.Armor, Edge = MaterialSlot.Trim, Lames = elite ? 3 : 2 },
            new Greaves
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Gunmetal, Knee = MaterialSlot.Plate,
                Pointed = true, Sabatons = elite ? 1.22f : 1f,
            });

        u.With([.. RavagerCleavers(u, tier, elite, champion)]);

        if (elite)
        {
            u.With(new VoidHornCrown
            {
                Anchor = new Vector3(0f, 1.78f, -0.02f), Size = champion ? 1.32f : 1.08f,
                Horn = MaterialSlot.Plate, Trim = MaterialSlot.Trim,
            });
        }
        if (!champion) return;
        u.With(
            new Cape { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Armor, Collar = false, Hem = 0.42f,
                Torn = true, Flare = 1.62f },
            new FlameBladeCrest { Crown = new Vector3(0f, 1.84f, 0.003f), Metal = MaterialSlot.Trim,
                Height = 0.25f, Lean = 28f });
    }

    private static RiftCleaver[] RavagerCleavers(UnitBuild u, Tier tier, bool elite, bool champion) =>
        [.. new[] { 1f, -1f }.Select(side => new RiftCleaver
        {
            Hand = side > 0f ? "hand.L" : "hand.R",
            Point = ScreenPlane.Mirrored(u, side, 0.72f, -0.72f),
            Face = ScreenPlane.Toward(u),
            EdgeSide = side,
            Length = tier switch { Tier.Champion => 0.68f, Tier.Elite => 0.56f, _ => 0.45f },
            Width = tier switch { Tier.Champion => 0.195f, Tier.Elite => 0.165f, _ => 0.135f },
            Blade = MaterialSlot.Plate,
            Edge = MaterialSlot.Energy,
            Guard = MaterialSlot.Trim,
            Haft = MaterialSlot.Gunmetal,
            Reinforced = elite,
            Blazing = champion,
        })];
}
