using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static MutedStyles;

/// <summary>
/// Void Assassin (Void enemy): a lean hooded assassin in dark wrapped leathers, dark boots, and a short tattered
/// capelet under a deep long-tailed cowl, two hot-magenta eyes burning in the dark shadow hollow. Both elbows flare
/// clearly outward from the torso with plated gauntlets unmistakably gripping twin curved lavender-grey void blades.
/// Elite adds dusk-violet plates over the hood, shoulders, forearms and shins with plated chest straps and longer
/// glowing-edged void scimitars; champion keeps all elite armor, upgrades to longer signature blades with crimson
/// guards, and crowns the hood with an inverted Void horn crown.
/// </summary>
public static partial class Designs
{
    private static UnitBuild VoidAssassin(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        float girth = elite ? 1.1f : 1f;
        var u = new UnitBuild(Ual, UnitFaction.Void)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Hide), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Armor, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Paint(MaterialSlot.Gunmetal, ["foot.L", "foot.R", "toe.L", "toe.R"])
            .Bones(1f, 0.68f, "shoulder.L", "shoulder.R")
            .Bones(0.95f * girth, 1f, "spine.001", "spine.002", "spine.003")
            .Bones(1.02f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.06f * girth, 1f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.1f, 1.1f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#241930")))
            .Style(MaterialSlot.Hide, SurfaceStyle.Matte(Rgb.FromHex("#423154")))
            .Style(MaterialSlot.Armor, SurfaceStyle.Satin(Rgb.FromHex("#745f8c")))
            .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#a898bf")))
            .Style(MaterialSlot.Bone, SurfaceStyle.Satin(Rgb.FromHex("#c4b2d8")))
            .Style(MaterialSlot.Trim, SurfaceStyle.Matte(Rgb.FromHex("#d0405e")))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Metal(Rgb.FromHex("#322a3a")))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0c0a14")))
            .Style(MaterialSlot.Energy, Capped("#ff3a8a"))
            .Glow(Rgb.FromHex("#ff3a8a"))
            .Backdropped(Rgb.FromHex("#180c22"))
            .Scaled(0.95f * tier.Size());
        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 42f, headOn: true);
        AssassinGuard(u);
        AttachAssassinGear(u, tier, elite, king);
        return u;
    }

    private static void AttachAssassinGear(UnitBuild u, Tier tier, bool elite, bool king)
    {
        Seat hood = Seat.On("head").Resized(new Vector3(0, 1.5f, 0), elite ? 1.24f : 1.16f);
        u.With(
            new DeepCowl
            {
                Seat = hood, Shadow = MaterialSlot.Abyss, Rim = MaterialSlot.Hide,
                Band = elite ? MaterialSlot.Armor : null,
                Tail = elite ? 1.35f : 1.2f,
                Plating = elite ? MaterialSlot.Armor : null,
                MantleDepth = 0.94f, MantleWidth = 0.74f, MantleSweep = 225f,
            },
            Faces.VoidCowl() with { Seat = hood },
            new Cuirass { Plate = MaterialSlot.Hide, Trim = MaterialSlot.Gunmetal, Belt = MaterialSlot.Gunmetal,
                Width = 0.8f },
            new CrossedStraps { Leather = MaterialSlot.Gunmetal, Plates = elite ? MaterialSlot.Armor : null,
                Standoff = 0.044f, Width = 0.8f, Girth = 1.45f },
            new Cape { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Cloth, Collar = false, Torn = true,
                Hem = 0.72f, Flare = 1.35f },
            new LimbPlate { Span = new(0.5f, 1.02f), Radii = new(0.064f, 0.058f),
                Plate = MaterialSlot.Gunmetal, Rim = MaterialSlot.Gunmetal },
            new Gauntlets { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Gunmetal });
        if (elite)
        {
            u.With(
                new DomePauldrons { Seat = Seat.On("shoulder.L"), Plate = MaterialSlot.Armor, Size = 0.92f },
                new ShinGuards { Plate = MaterialSlot.Armor, Works = MaterialSlot.Gunmetal,
                    Knees = MaterialSlot.Armor, Sweep = 210f, Girth = 1.12f });
        }
        u.With([.. AssassinBlades(u, tier)]);
        if (king)
        {
            u.With(new VoidHornCrown { Seat = hood, Anchor = new Vector3(0f, 1.75f, -0.02f), Size = 1.22f });
        }
    }

    private static void AssassinGuard(UnitBuild u)
    {
        Vector3 chest = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) / 2f;
        foreach (float side in new[] { 1f, -1f })
        {
            string arm = side > 0f ? ".L" : ".R";
            Vector3 shoulder = Limbs.Head(u, "upper_arm" + arm);
            float rise = ScreenPlane.Lift(u, shoulder - chest) - 0.32f;
            Vector3 fist = shoulder + ScreenPlane.Mirrored(u, side, 0.28f, rise) + (ScreenPlane.Toward(u) * 0.24f);
            Limbs.Reach(u, arm, fist, ScreenPlane.Mirrored(u, side, 0.45f, -0.55f));
        }
    }

    private static VoidBlade[] AssassinBlades(UnitBuild u, Tier tier) =>
        [.. new[] { 1f, -1f }.Select(side => new VoidBlade
        {
            Hand = side > 0f ? "hand.L" : "hand.R",
            Point = ScreenPlane.Mirrored(u, side, 0.72f, -0.7f),
            Face = ScreenPlane.Toward(u),
            CurveSide = -side,
            Length = tier switch { Tier.Champion => 0.62f, Tier.Elite => 0.52f, _ => 0.42f },
            Width = tier switch { Tier.Champion => 0.11f, Tier.Elite => 0.095f, _ => 0.08f },
            Blade = MaterialSlot.Plate,
            Edge = tier >= Tier.Elite ? MaterialSlot.Energy : null,
            Guard = tier == Tier.Champion ? MaterialSlot.Trim : MaterialSlot.Armor,
            Haft = MaterialSlot.Gunmetal,
        })];
}
