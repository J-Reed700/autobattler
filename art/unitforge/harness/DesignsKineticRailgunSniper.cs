using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;

/// <summary>
/// Kinetic Railgun Sniper (<c>enemy_kinetic_railgun_sniper</c>): a lean crimson-and-gunmetal Kinetic marksman with
/// an optic rangefinder visor, dorsal capacitor pack, and an oversized twin-rail electromagnetic sniper rifle fired
/// across both fists with glowing fiery orange rail coils and muzzle brake.
/// </summary>
public static partial class Designs
{
    private static UnitBuild KineticRailgunSniper(Tier tier)
    {
        bool elite = tier >= Tier.Elite;
        var plasma = new SurfaceStyle(
            PaletteRamp.Create(Rgb.FromHex("#ff8844"),
                new RampStyle(Steps: 2, ShadowDrop: 0.04f, HighlightLift: 0.03f, HueShiftDegrees: 0f, ChromaScale: 1f)),
            0f, 1f, true);
        var u = new UnitBuild(Ual, UnitFaction.Kinetic)
            .Standing("Pistol_Aim_Neutral", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Gunmetal), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Plate, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(1.06f, 1.02f, "spine.001", "spine.002", "spine.003")
            .Bones(1.02f, 1.12f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.14f, 1.06f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.14f, 1.10f, "hand.L", "hand.R")
            .Bones(1.44f, 1.12f, [.. Hands.Digits("hand.L"), .. Hands.Digits("hand.R")])
            .Glow(Rgb.FromHex("#ff6a3a"))
            .Style(MaterialSlot.Armor, MutedStyles.Dulled("#a8423e"))
            .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#c8ccd4")))
            .Style(MaterialSlot.Trim, MutedStyles.Dulled("#ee9a3a"))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#363844")))
            .Style(MaterialSlot.Gunmetal, MutedStyles.Dulled("#4a4e5a"))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0a0c12")))
            .Style(MaterialSlot.Energy, plasma)
            .Scaled(tier.Size());
        TokenStance.Square(u, headOn: true);
        RailAim(u);
        AttachSniperKit(u, tier, elite);
        return u;
    }

    /// <summary>Equips tactical armor, dorsal capacitor pack, sniper rifle, and tier crests/cloaks.</summary>
    private static void AttachSniperKit(UnitBuild u, Tier tier, bool elite)
    {
        AttachSniperArmor(u, tier, elite);
        u.With(
            new CapacitorPack
            {
                Mount = new Vector3(0f, elite ? 1.46f : 1.42f, -0.20f),
                Casing = MaterialSlot.Gunmetal, Fin = MaterialSlot.Armor, Seam = MaterialSlot.Energy,
                Size = tier switch
                {
                    Tier.Standard => new Vector3(0.24f, 0.30f, 0.11f),
                    Tier.Elite => new Vector3(0.32f, 0.40f, 0.14f),
                    _ => new Vector3(0.38f, 0.46f, 0.16f),
                },
                Fins = tier == Tier.Standard ? 2 : 3,
                Armour = elite ? MaterialSlot.Armor : null,
            },
            SniperCannon(tier, elite));
        if (elite) u.With(new BladeCrest { Metal = MaterialSlot.Trim, Height = tier == Tier.Champion ? 0.24f : 0.17f });
        if (tier == Tier.Champion)
        {
            u.With(new Cape
            {
                Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim,
                Sweep = 120f, Panels = 2, Hem = 0.42f,
            });
        }
    }

    /// <summary>Equips optic helm, crimson chestplate, dome pauldrons, vambrace, tassets, and greaves.</summary>
    private static void AttachSniperArmor(UnitBuild u, Tier tier, bool elite) => u.With(
        new Greathelm
        {
            Metal = MaterialSlot.Gunmetal, Trim = MaterialSlot.Trim, Hem = MaterialSlot.Armor,
            Dome = 0.92f, Drop = 0.90f, Brow = 0.01f, Ridge = false, Tee = false,
            Visor = 0.032f, VisorSweep = 104f, Slit = MaterialSlot.Abyss,
            Glare = ("#ff6a3a", "#ffe6c8"), Squared = true,
        },
        new Breastplate
        {
            Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Keel = null,
            Plackart = elite ? MaterialSlot.Gunmetal : null,
        },
        new DomePauldrons
        {
            Screen = true, Plate = MaterialSlot.Armor, RightPlate = MaterialSlot.Gunmetal,
            Size = tier switch { Tier.Standard => 0.92f, Tier.Elite => 1.08f, _ => 1.20f },
        },
        new LimbPlate
        {
            Bone = "forearm.L", Span = new(0.16f, 0.78f), Radii = new(0.058f, 0.048f),
            Plate = MaterialSlot.Gunmetal, Rim = MaterialSlot.Trim,
        },
        new Tassets
        {
            Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Tabard = MaterialSlot.Cloth,
            Size = 0.92f,
        },
        new Greaves
        {
            Plate = MaterialSlot.Gunmetal, Trim = MaterialSlot.Trim, Knee = MaterialSlot.Armor,
            Pointed = true,
        });

    /// <summary>Oversized twin-rail sniper cannon scaling sharply in length, coils, and muzzle shroud.</summary>
    private static TwinRailCannon SniperCannon(Tier tier, bool elite) => new()
    {
        Hand = "hand.L",
        Fore = "hand.R",
        Aim = new Vector3(-1f, 0.24f, 0.06f),
        Length = tier switch { Tier.Standard => 1.14f, Tier.Elite => 1.36f, _ => 1.56f },
        Rear = 0.28f,
        Gap = elite ? 0.21f : 0.185f,
        Coils = 3 + (int)tier,
        Rails = MaterialSlot.Gunmetal,
        Trim = MaterialSlot.Trim,
        Channel = MaterialSlot.Energy,
        Shroud = elite ? MaterialSlot.Armor : null,
        Brake = true,
    };
}
