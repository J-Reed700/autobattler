using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static MutedStyles;

/// <summary>
/// Paradox Marksman: a lean hooded sniper standing square, a long over-under rifle raised to the shoulder in both fists
/// and aimed out to the picture's left, the stock at the shoulder and the head down behind the scope: two stacked
/// barrels, the upper ringed in glowing coils, a stock sloping back to the shoulder and an hourglass scope on top. A
/// deep teal cowl hides the face but for two narrow glowing eyes, a deep-teal cape hangs down the back, a gilt belt
/// cinches the coat and teal braces plate the shins. The elite plates the stock and the hood, plates the chest, bands
/// the hood in gilt and rings the barrel with more coils; the champion keeps all of it and raises a back pole flying an
/// hourglass pennant.
/// </summary>
public static partial class Designs
{
    private static UnitBuild ParadoxMarksman(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        var u = new UnitBuild(Ual, UnitFaction.Chrono).Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Hide), ("M_Joints", MaterialSlot.Gunmetal))
            .Style(MaterialSlot.Hide, SurfaceStyle.Matte(Rgb.FromHex("#2f5c64")))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#1f4a52")))
            .Style(MaterialSlot.Armor, Dulled("#3f8a86"))
            .Style(MaterialSlot.Trim, Dulled("#e0b452"))
            .Style(MaterialSlot.Energy, Capped("#4fe8b8"))
            .Style(MaterialSlot.Crystal, Capped("#7cf0c2"))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Metal(Rgb.FromHex("#5a6c74")))
            .Scaled(tier.Size());
        ChestSquare.Level(u);
        TokenStance.Square(u);
        Vector3 aim = AimRifle(u);
        u.Paint(MaterialSlot.Gunmetal, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")]);
        u.Paint(MaterialSlot.Armor, ["shin.L", "shin.R", "foot.L", "foot.R", "toe.L", "toe.R"]);
        u.With(new DeepCowl { Tail = 1f, Band = elite ? MaterialSlot.Trim : null }, Faces.Executioner(),
            new Tabard { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Armor, Belt = MaterialSlot.Trim, Top = 1.1f,
                Hem = 0.6f, Sweep = 56f },
            new Cape
            {
                Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Cloth,
                Hem = elite ? 0.42f : 0.52f, Flare = elite ? 1.75f : 1.25f,
            },
            new ShinGuards { Knees = elite ? MaterialSlot.Armor : null, Sweep = 200f },
            new OverUnderRifle
            {
                Aim = aim, Hand = "hand.L", Fore = "hand.R", Length = elite ? 1.24f : 1f,
                Coils = elite ? 4 : 3, Scope = elite ? 1.38f : 1f, Plating = elite ? MaterialSlot.Armor : null,
            });
        var mast = new ArcMast { Mount = new Vector3(-0.1f, 1.36f, -0.2f), Length = 0.8f, Rings = 0, Tines = 0.02f,
            Pack = new Vector3(0.05f, 0.1f, 0.04f) };
        if (elite)
        {
            u.With(
                new Cuirass { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Belt = MaterialSlot.Trim,
                    Width = 0.9f },
                new DomePauldrons { Size = 0.98f, Screen = true });
        }
        if (king) u.With(mast, new PoleBanner { Bone = mast.Bone, Hang = mast.Top(u), Lean = mast.Lean, Clear = 0.09f,
            Width = 0.2f, Height = 0.3f, Cloth = MaterialSlot.Cloth, Charge = MaterialSlot.Trim });
        return u;
    }

    /// <summary>
    /// The rifle raised to the shoulder: the trigger fist (left arm) at the picture's right and the support fist (right
    /// arm) out toward the picture's left, both on one horizontal line mirrored in the picture plane, the elbows hung
    /// low. Returns the line.
    /// </summary>
    private static Vector3 AimRifle(UnitBuild u)
    {
        Vector3 chest = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) / 2f;
        Vector3 toward = ScreenPlane.Toward(u) * 0.3f;
        Vector3 rear = chest + ScreenPlane.Mirrored(u, 1f, 0.12f, 0.02f) + toward;
        Vector3 front = chest + ScreenPlane.Mirrored(u, -1f, 0.45f, 0.02f) + toward;
        Limbs.Reach(u, ".L", rear, ScreenPlane.Mirrored(u, 1f, 0.2f, -0.6f));
        Limbs.Reach(u, ".R", front, ScreenPlane.Mirrored(u, -1f, 0.2f, -0.6f));
        return Vector3.Normalize(front - rear);
    }
}
