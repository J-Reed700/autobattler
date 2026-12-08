using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Slag Juggernaut (Forge enemy): a hulking foundry brute in a quilted slate-blue insulated suit with bronze patches, a
/// flat iron face-cage helm with a glowing slit, heaps of cooled slag with lava seams piled on both shoulders, and a
/// coolant furnace pack on his back. He hoists a foundry maul in one fist, a block of cast iron split by glowing slag
/// seams. Each tier changes the maul and adds mass: a plain iron maul and a thin crust; then a bigger strapped head, a
/// thicker rock crust, a heavier pack and a bronze-banded helm; then a gold-banded maul with a molten core and spiked
/// ends, rock armour piled high on both shoulders, and a massive reinforced furnace greathelm with heavy flared
/// cheekplates, an armored vented brow-ridge and forged bull-horns.
/// </summary>
public static partial class Designs
{
    private static UnitBuild SlagJuggernaut(Tier tier)
    {
        var u = new UnitBuild(Ual, UnitFaction.Forge)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Abyss), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Gunmetal, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Paint(MaterialSlot.Gunmetal, "foot.L", "foot.R", "toe.L", "toe.R")
            .Bones(1.38f, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.42f, 1f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bone("spine.001", 1.18f, 1f).Bone("spine.002", 1.28f, 1f).Bone("spine.003", 1.38f, 1f)
            .Bones(1.2f, 1.2f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Style(MaterialSlot.Hide, SurfaceStyle.Satin(Rgb.FromHex("#80402a")))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Satin(Rgb.FromHex("#5a5c6c")))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Metal(Rgb.FromHex("#3e3a3a")))
            .Style(MaterialSlot.Armor, SurfaceStyle.Metal(Rgb.FromHex("#8a5a3c")))
            .Style(MaterialSlot.Plate, SurfaceStyle.Metal(Rgb.FromHex("#6a6460")))
            .Style(MaterialSlot.Trim, SurfaceStyle.Metal(Rgb.FromHex("#f0b440")))
            .Style(MaterialSlot.Gold, SurfaceStyle.Metal(Rgb.FromHex("#e0b040")))
            .Style(MaterialSlot.Stone, SurfaceStyle.Matte(Rgb.FromHex("#8a7468")))
            .Style(MaterialSlot.Lava, Kit.Ember("#ff7a1a"))
            .Glow(Rgb.FromHex("#ff8a2a"))
            .Style(MaterialSlot.Energy, Kit.Ember("#ffb050"))
            .Backdropped(Rgb.FromHex("#2a140c"))
            .Scaled(tier.Size() * 1.14f);
        AlignChest(u);
        TokenStance.Square(u, headOn: true);
        SlagJuggernautKit(u, tier);
        return u;
    }

    private static void SlagJuggernautKit(UnitBuild u, Tier tier)
    {
        bool veteran = tier >= Tier.Elite, champion = tier == Tier.Champion;
        u.With(SlagJuggernautHelm(tier),
            new Cuirass { Plate = MaterialSlot.Abyss, Trim = MaterialSlot.Armor, Width = 1.24f, Depth = 1.28f, Belt = null },
            new SmithApron { Leather = MaterialSlot.Hide, Bib = false, Plates = null, Width = 1.00f },
            new ToolBelt { Belt = MaterialSlot.Armor, Buckle = MaterialSlot.Gold, Width = 1.24f },
            new Greaves { Plate = MaterialSlot.Abyss, Trim = MaterialSlot.Armor, Knee = MaterialSlot.Armor,
                Sabatons = veteran ? 1.25f : 1.12f },
            new SlagCrust { Seat = Seat.On("shoulder.L"), Offset = new(0.065f, -0.02f, 0.02f),
                Lumps = veteran ? 5 : 3, Size = champion ? 1.35f : 1f },
            new FurnacePack { Body = MaterialSlot.Armor, Lid = MaterialSlot.Armor, Straps = MaterialSlot.Abyss,
                Size = champion ? 1.28f : veteran ? 1.16f : 1.04f },
            JuggernautMaul(tier));
        if (champion) SlagJuggernautChampionHelm(u);
    }

    private static Greathelm SlagJuggernautHelm(Tier tier) => tier switch
    {
        Tier.Champion => new Greathelm
        {
            Metal = MaterialSlot.Plate, Flat = true, Trim = MaterialSlot.Gunmetal, Hem = MaterialSlot.Gunmetal,
            Recess = MaterialSlot.Abyss, Visor = 0.03f, VisorSweep = 128f, Brow = 0.016f, Flare = 0.14f,
        },
        Tier.Elite => new Greathelm
        {
            Metal = MaterialSlot.Plate, Flat = true, Trim = MaterialSlot.Armor, Hem = MaterialSlot.Gunmetal,
            Recess = MaterialSlot.Abyss, Visor = 0.03f, Brow = 0.010f, Flare = 0.06f,
        },
        _ => new Greathelm
        {
            Metal = MaterialSlot.Plate, Flat = true, Trim = MaterialSlot.Gunmetal,
            Recess = MaterialSlot.Abyss, Visor = 0.03f,
        },
    };

    /// <summary>
    /// Champion's reinforced furnace greathelm upgrade: flush beveled V-brow visor guard, flared gold-edged cheekplates,
    /// tapered anvil-ridged iron war-crest with molten forge seam, and sweeping forged bull-horns clear of the chimney.
    /// </summary>
    private static void SlagJuggernautChampionHelm(UnitBuild u)
    {
        Matrix4x4 frame = ViewerFrame.On(u, "head", new Vector3(0f, 1.72f, 0f));
        // Flush beveled forged-iron V-brow plate integrated over the visor with burnished gold brow trim.
        Vector2[] brow = [V(-0.142f, 0.048f), V(0f, 0.032f), V(0.142f, 0.048f), V(0.132f, 0.128f), V(-0.132f, 0.128f)];
        u.Rigid("head", Slab(MaterialSlot.Plate, 0.040f, 0.008f, brow), At(0f, 0f, 0.100f) * frame);
        Vector2[] browTrim = [V(-0.138f, 0.108f), V(0.138f, 0.108f), V(0.128f, 0.132f), V(-0.128f, 0.132f)];
        u.Rigid("head", Slab(MaterialSlot.Gold, 0.048f, 0.005f, browTrim), At(0f, 0f, 0.102f) * frame);
        // Sculpted tapered anvil-ridged war-crest built flush onto the greathelm crown with a molten forge seam.
        Vector2[] crest = [V(-0.072f, 0.118f), V(0.072f, 0.118f), V(0.046f, 0.210f), V(0f, 0.252f), V(-0.046f, 0.210f)];
        u.Rigid("head", Slab(MaterialSlot.Gunmetal, 0.21f, 0.010f, crest), At(0f, 0f, -0.01f) * frame);
        Vector2[] seam = [V(-0.024f, 0.136f), V(0.024f, 0.136f), V(0.014f, 0.205f), V(0f, 0.232f), V(-0.014f, 0.205f)];
        u.Rigid("head", Slab(MaterialSlot.Lava, 0.22f, 0.004f, seam), At(0f, 0f, -0.006f) * frame);
        // Flared reinforced cheekplates and sweeping forged bull-horns with gilded collars, clear of the chimney.
        Vector2[] cheek = [V(0.096f, 0.028f), V(0.152f, 0.006f), V(0.158f, -0.105f), V(0.116f, -0.162f), V(0.090f, -0.138f)];
        Vector3[] horn =
        [
            new(0.108f, 0.076f, 0.010f), new(0.205f, 0.068f, 0.036f),
            new(0.285f, 0.112f, 0.055f), new(0.305f, 0.188f, 0.052f), new(0.285f, 0.238f, 0.042f),
        ];
        Symmetry.Pair(u, "head", [
            Slab(MaterialSlot.Plate, 0.114f, 0.008f, cheek).Moved(At(0f, 0f, 0.024f)),
            Box(MaterialSlot.Gold, 0.020f, 0.116f, 0.120f, 0.004f).Moved(At(0.150f, -0.050f, 0.024f)),
            Cyl(MaterialSlot.Gold, 0.044f, 0.042f, 10).Moved(Rot(0f, 0f, -94f) * At(0.134f, 0.074f, 0.016f)),
            Tube(MaterialSlot.Gunmetal, horn, [0.038f, 0.033f, 0.026f, 0.016f, 0.005f], 8),
        ], Id, frame);
    }

    /// <summary>
    /// The maul: plain iron; a bigger strapped one; then a gold-banded one with a molten core and spiked ends.
    /// </summary>
    private static FoundryMaul JuggernautMaul(Tier tier) => tier switch
    {
        Tier.Champion => new FoundryMaul { Haft = 0.9f, Head = 0.42f, Banded = true, Molten = true,
            Bands = MaterialSlot.Gold },
        Tier.Elite => new FoundryMaul { Haft = 0.82f, Head = 0.36f, Banded = true },
        _ => new FoundryMaul(),
    };
}
