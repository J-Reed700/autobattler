using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;

/// <summary>
/// Slag Juggernaut (Forge enemy): a hulking foundry brute in a quilted slate-blue insulated suit with bronze patches, a
/// flat iron face-cage helm with a glowing slit, heaps of cooled slag with lava seams piled on both shoulders, and a
/// coolant furnace pack on his back. He hoists a foundry maul in one fist, a block of cast iron split by glowing slag
/// seams. Each tier changes the maul and adds mass: a plain iron maul and a thin crust; then a bigger strapped head, a
/// thicker rock crust, a heavier pack and a taller cage; then a gold-banded maul with a molten core and spiked ends,
/// rock armour piled high on both shoulders and a fan of gold flame blades standing on the cage helm.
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
        bool veteran = tier >= Tier.Elite, champion = tier == Tier.Champion;
        u.With(new Greathelm { Metal = MaterialSlot.Plate, Flat = true, Trim = MaterialSlot.Gunmetal,
            Recess = MaterialSlot.Abyss, Visor = 0.03f },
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
        if (champion) u.With(new FlameBladeCrest { Crown = new(0, 1.84f, 0.003f), Height = 0.36f, Lean = 42f });
        return u;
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
