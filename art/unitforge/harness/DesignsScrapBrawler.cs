using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Scrapyard Brawler (Neutral / Forge): a pit fighter standing square in oxblood cargo trousers and heavy boots,
/// wearing a welded iron mask with glowing orange visor lenses over a dark hood, a leather waist skirt over the hips,
/// a salvaged rubber tyre arched over his left shoulder, a chain-wrapped left fist held forward in a clear brawler
/// guard with visible forearm and wrist, and a heavy pneumatic scrap-maul in rust-bronze, hazard stripes and exposed
/// hydraulic rams gripped in his right fist. The elite welds an iron plackart over the torso, bolts tassets over the
/// thighs, caps the right shoulder in iron plate, reinforces the chain fist, bolts metal tread onto the tyre pauldron,
/// and upgrades to a heavier maul with an armoured ram shield; the champion crowns the mask with a mohawk of five
/// rebar spikes and caps the maul in gold with twin exhaust stacks.
/// </summary>
public static partial class Designs
{
    private static UnitBuild ScrapyardBrawler(Tier tier)
    {
        bool veteran = tier >= Tier.Elite, champion = tier == Tier.Champion;
        var head = new HumanHead { Skin = MaterialSlot.Abyss, Hair = MaterialSlot.Abyss, Cut = HairCut.Bald };
        var u = new UnitBuild(Ual, UnitFaction.Forge)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Abyss, "neck", "head")
            .Paint(MaterialSlot.Skin, ["upper_arm.L", "forearm.L", "upper_arm.R", "forearm.R",
                .. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Paint(MaterialSlot.Gunmetal, "foot.L", "foot.R", "toe.L", "toe.R")
            .Bones(1.22f, 1f, "spine.001", "spine.002", "spine.003")
            .Bones(1.24f, 1f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.16f, 1f, "upper_arm.L", "forearm.L", "upper_arm.R", "forearm.R")
            .Bones(1.18f, 1.18f, "hand.L", "hand.R")
            .Bones(1.45f, 1.18f, [.. Hands.Digits("hand.L"), .. Hands.Digits("hand.R")])
            .Style(MaterialSlot.Skin, HumanHead.Flesh("#c4845e"))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#1e1a1c")))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#7a2e1e")))
            .Style(MaterialSlot.Hide, SurfaceStyle.Satin(Rgb.FromHex("#3a2824")))
            .Style(MaterialSlot.Armor, SurfaceStyle.Metal(Rgb.FromHex("#8a5a3c")))
            .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#7a7470")))
            .Style(MaterialSlot.Trim, SurfaceStyle.Metal(Rgb.FromHex("#f0b440")))
            .Style(MaterialSlot.Gold, SurfaceStyle.Satin(Rgb.FromHex("#e0b040")))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Metal(Rgb.FromHex("#3e3a3a")))
            .Style(MaterialSlot.Bone, SurfaceStyle.Satin(Rgb.FromHex("#2c2420")))
            .Style(MaterialSlot.Lava, Kit.Ember("#ff7a1a"))
            .Glow(Rgb.FromHex("#ff8a2a"))
            .Backdropped(Rgb.FromHex("#2a140c"))
            .Scaled(tier.Size() * 1.05f);
        TokenStance.Square(u, knees: 12f, headOn: true);
        BrawlerGuard(u);
        AttachBrawlerKit(u, head, veteran, champion);
        return u;
    }

    /// <summary>
    /// Clean brawler guard: level collarbones, left arm held forward-out with visible forearm and clenched fist, right
    /// arm bent outward at the elbow to grip the raised scrap-maul handle cleanly.
    /// </summary>
    private static void BrawlerGuard(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.52f, -0.82f, 0.18f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.46f, 0.32f, 0.83f));
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.56f, -0.8f, 0.16f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.48f, 0.36f, 0.8f));
    }

    /// <summary>
    /// Attaches mask, hood cap, armour, skirt, tyre pauldron, chain fist, scrap maul and champion crest.
    /// </summary>
    private static void AttachBrawlerKit(UnitBuild u, HumanHead head, bool veteran, bool champion)
    {
        u.With(head, new WelderMask { Strap = MaterialSlot.Abyss }, Faces.BrawlerVisor(),
            new Breastplate { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Keel = null,
                Plackart = veteran ? MaterialSlot.Plate : null, PlackartTrim = false },
            new Tabard { Top = 1.05f, Hem = 0.72f, Sweep = 64f, Depth = 0.88f, Cloth = MaterialSlot.Hide,
                Trim = MaterialSlot.Armor, Belt = null },
            new TyrePauldron { Rubber = MaterialSlot.Hide, Strap = MaterialSlot.Armor, Size = veteran ? 1.15f : 1f,
                Armoured = veteran },
            new LimbPlate { Bone = "shin.L", Span = new(0.45f, 1.02f), Radii = new(0.072f, 0.064f),
                Plate = MaterialSlot.Bone, Rim = MaterialSlot.Armor },
            new LimbPlate { Bone = "forearm.L", Span = new(0.18f, 0.74f), Radii = new(0.064f, 0.056f),
                Plate = MaterialSlot.Hide, Rim = MaterialSlot.Trim },
            new ChainWrap { Hand = "hand.L", Metal = MaterialSlot.Gunmetal,
                Trim = veteran ? MaterialSlot.Armor : null, Reinforced = veteran },
            new ScrapMaul { Hand = "hand.R", Aim = new(-0.36f, 0.88f, 0.22f), Roll = 18f,
                Haft = champion ? 0.48f : veteran ? 0.45f : 0.42f,
                Heavy = veteran, Size = champion ? 1.06f : 1f, Gilt = champion ? MaterialSlot.Gold : null });
        u.Rigid("head", Dome(MaterialSlot.Abyss, 0.098f, 0.082f, seg: 16), At(0, 1.766f, -0.004f));
        if (veteran)
        {
            Matrix4x4 cap = Rot(0, 0, -28f) * At(0.2f, 1.46f, -0.065f) * Mirror;
            u.Rigid("shoulder.R", Dome(MaterialSlot.Plate, 0.135f, 0.105f, seg: 16, lip: 0.025f), cap);
            u.Rigid("shoulder.R", Shell(MaterialSlot.Trim, [V(0.132f, -0.027f), V(0.138f, -0.004f)], 0.012f, 360f, null,
                90f, 16), cap);
            u.With(new BoxTassets { Plate = MaterialSlot.Plate, Edge = MaterialSlot.Trim, Belt = MaterialSlot.Hide,
                Lames = 1 },
                new KneePlates { Material = MaterialSlot.Plate });
        }
        if (champion) u.With(new SpikeCrest { Crown = new(0, 1.79f, -0.004f), Height = 0.25f,
            Metal = MaterialSlot.Plate, Trim = MaterialSlot.Gold });
    }
}
