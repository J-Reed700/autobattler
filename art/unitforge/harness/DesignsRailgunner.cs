using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;

/// <summary>
/// Astral Railgunner: a slim, long-limbed gunner in a navy long coat with its tails kicked out behind, white plate over
/// the shoulders and cobalt knee plates, under a closed white helm whose visor burns cyan, looking straight out. An
/// open twin-rail cannon half again as long as he is rides at his hip, angled up toward the enemy: its stock at his
/// side, the rear fist on the pistol grip and the front fist on a fore-grip, its channel burning cyan between brass
/// coil rings, and a finned capacitor pack rides his back.
/// </summary>
public static partial class Designs
{
    private static UnitBuild Railgunner(Tier tier)
    {
        bool elite = tier >= Tier.Elite;
        var u = new UnitBuild(Ual, UnitFaction.Aegis)
            .Standing("Pistol_Aim_Neutral", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Gunmetal), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Armor, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(1.12f, 1f, "spine.001", "spine.002", "spine.003")
            .Bones(1.02f, 1.12f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.22f, 1.06f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.14f, 1.10f, "hand.L", "hand.R")
            .Bones(1.44f, 1.12f, [.. Hands.Digits("hand.L"), .. Hands.Digits("hand.R")])
            .Style(MaterialSlot.Crystal, SurfaceStyle.Glow(Rgb.FromHex("#066f80")))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#3a5a94")))
            .Style(MaterialSlot.Armor, SurfaceStyle.Satin(Rgb.FromHex("#5f86b0")))
            .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#c9d3dc")))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#4a5262")))
            .Style(MaterialSlot.Trim, MutedStyles.Dulled("#d8a948"))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0a1018")))
            .Style(MaterialSlot.Stone, Hardlight.Style)
            .Scaled(tier.Size());
        TokenStance.Square(u, headOn: true);
        RailAim(u);
        u.With(new Greathelm { Metal = MaterialSlot.Plate, Trim = MaterialSlot.Armor, Flat = true, Dome = 0.85f,
            Brow = 0.01f, Ridge = false, Tee = false, Visor = 0.036f, Slit = MaterialSlot.Abyss,
            Glare = ("#5ff2ff", "#e5fffc"), Squared = true },
            new Breastplate { Keel = null, Trim = MaterialSlot.Trim, Plackart = elite ? MaterialSlot.Plate : null },
            new LongCoat { Char = null, Kick = 26f, Opening = 14f, Girth = 1.2f, Belt = null },
            new PlatePauldrons { Plate = MaterialSlot.Plate, Lames = elite ? 3 : 2, Size = elite ? 1.12f : 0.98f },
            new Gauntlets { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Gunmetal, ClosedCuff = true, HandPlate = false },
            new Greaves { Trim = MaterialSlot.Gunmetal, Knee = MaterialSlot.Armor, Pointed = true },
            new CapacitorPack
            {
                Mount = new Vector3(0f, elite ? 1.60f : 1.56f, -0.2f), Fin = MaterialSlot.Gunmetal,
                Casing = MaterialSlot.Armor, Seam = MaterialSlot.Stone,
                Size = elite ? new Vector3(0.36f, 0.46f, 0.16f) : new Vector3(0.24f, 0.30f, 0.11f),
                Fins = elite ? 3 : 2, Armour = elite ? MaterialSlot.Plate : null,
            },
            new TwinRailCannon
            {
                Hand = "hand.L", Fore = "hand.R", Aim = RailLine,
                Gap = elite ? 0.22f : 0.195f,
                Length = tier switch { Tier.Standard => 0.98f, Tier.Elite => 1.24f, _ => 1.38f },
                Rear = 0.24f, Shroud = elite ? MaterialSlot.Armor : null, Brake = elite,
                Coils = 2 + (int)tier, Channel = MaterialSlot.Stone,
            });
        if (tier == Tier.Champion) u.With(RailBanner);
        return u;
    }

    /// <summary>
    /// The champion's war banner: a white field charged with the cobalt hex, on a pole rising well over the helm.
    /// </summary>
    private static BackPole RailBanner => new()
    {
        Mount = new Vector3(-0.1f, 1.3f, -0.2f), Lean = new Vector3(-0.12f, 1f, 0f), Length = 0.98f,
        Banner = new PoleBanner { Width = 0.24f, Height = 0.4f, Cloth = MaterialSlot.Plate,
            Charge = MaterialSlot.Armor },
    };

    private static Vector3 RailLine => new(-1f, 0.3f, 0f);

    /// <summary>
    /// The stance: the collarbones squared, the rear fist at the hip on the pistol grip, the front arm reaching out
    /// along the barrel to the fore-grip.
    /// </summary>
    private static void RailAim(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.46f, -0.82f, 0.24f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(-0.18f, -0.18f, 0.96f));
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.62f, -0.68f, 0.34f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.80f, 0.10f, 0.56f));
    }
}
