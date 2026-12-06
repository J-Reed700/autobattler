using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Slip Stalker (<c>enemy_chrono_slip_stalker</c>): an agile masked Chrono/Reaper phase-assassin on <c>Ual</c> clad in
/// dark chrono-leather and teal armor plates, crouching in a wide slasher stance wielding reverse-grip twin glowing
/// temporal daggers angled outward and down. Elite adds layered teal shoulder pauldrons, forearm bracers, leather
/// tassets, and longer notched temporal blades; Champion crowns the masked helm with a swept brass vector crest,
/// drapes a tattered dark chrono-leather cloak, and upgrades to cup-guarded glowing temporal great-daggers.
/// </summary>
public static partial class Designs
{
    private static UnitBuild EnemyChronoSlipStalker(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float girth = elite ? 1.08f : 1f;
        var u = StyleSlipStalker(new UnitBuild(Ual, UnitFaction.Chrono))
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Hide), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Cloth, "neck")
            .Paint(MaterialSlot.Cloth, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(0.96f * girth, 1f, "spine.001", "spine.002", "spine.003")
            .Bones(0.96f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(0.98f * girth, 1f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.06f, 1.06f, "hand.L", "hand.R")
            .Bones(1.16f, 1.04f, [.. Hands.Digits("hand.L"), .. Hands.Digits("hand.R")])
            .Tilt("spine.001", 6f).Tilt("spine.002", 6f)
            .Scaled(0.96f * tier.Size());

        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 36f, headOn: true);
        SlipStalkerPose(u);
        AttachSlipStalkerKit(u, tier, elite, champion);
        return u;
    }

    private static UnitBuild StyleSlipStalker(UnitBuild u) => u
        .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#182428")))
        .Style(MaterialSlot.Hide, SurfaceStyle.Matte(Rgb.FromHex("#2e3d42")))
        .Style(MaterialSlot.Armor, Dulled("#3c7874"))
        .Style(MaterialSlot.Plate, SurfaceStyle.Matte(Rgb.FromHex("#d2c49a")))
        .Style(MaterialSlot.Trim, Dulled("#e0b452"))
        .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#445058")))
        .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#081214")))
        .Style(MaterialSlot.Energy, Capped("#5fffd0"))
        .Glow(Rgb.FromHex("#5fffd0"))
        .Backdropped(Rgb.FromHex("#0f2428"));

    private static void SlipStalkerPose(UnitBuild u)
    {
        Vector3 chest = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) * 0.5f;
        Vector3 toward = ScreenPlane.Toward(u);
        foreach (float side in new[] { 1f, -1f })
        {
            string arm = side > 0f ? ".L" : ".R";
            Vector3 sh = Limbs.Head(u, "upper_arm" + arm);
            float lift = ScreenPlane.Lift(u, sh - chest);
            Vector3 fist = sh + ScreenPlane.Mirrored(u, side, 0.34f, -0.34f + lift) + (toward * 0.16f);
            Limbs.Reach(u, arm, fist, ScreenPlane.Mirrored(u, side, 0.50f, -0.34f));
            Hands.Curl(u, "hand" + arm, 75f);
        }
    }

    private static void AttachSlipStalkerKit(UnitBuild u, Tier tier, bool elite, bool champion)
    {
        u.With(
            new Greathelm
            {
                Metal = MaterialSlot.Hide, Trim = MaterialSlot.Trim, Hem = MaterialSlot.Cloth,
                Flat = false, Dome = 0.86f, Drop = 0.94f, Flare = -0.18f, Ridge = false,
                Brow = 0.006f, Tee = false, Visor = 0.026f, VisorSweep = 88f,
                Slit = MaterialSlot.Abyss, Recess = MaterialSlot.Abyss,
            },
            Faces.StraightVisor(),
            new Cuirass { Plate = MaterialSlot.Hide, Trim = MaterialSlot.Trim, Belt = MaterialSlot.Trim,
                Width = 0.88f },
            new CrossedStraps { Standoff = 0.042f, Width = 0.86f, Girth = 1.45f },
            new GiltCuffs(),
            new ShinGuards { Plate = MaterialSlot.Armor, Works = MaterialSlot.Gunmetal,
                Knees = elite ? MaterialSlot.Trim : null, Sweep = 210f, Girth = 1.2f });

        u.With([.. SlipStalkerDaggers(u, tier, elite, champion)]);

        if (elite)
        {
            u.With(
                new PlatePauldrons { Seat = Seat.On("shoulder.L"), Plate = MaterialSlot.Armor,
                    Trim = MaterialSlot.Trim, Lames = 2, Size = 0.88f, Tip = 36f, Droop = 44f },
                new LimbPlate { Bone = "forearm.L", Span = new(0.16f, 0.80f), Radii = new(0.062f, 0.052f),
                    Plate = MaterialSlot.Armor, Rim = MaterialSlot.Trim },
                new BoxTassets { Plate = MaterialSlot.Hide, Edge = MaterialSlot.Trim, Lames = 1 });
        }
        if (!champion) return;
        u.With(
            new VectorCrest { Metal = MaterialSlot.Armor, Edge = MaterialSlot.Trim, Height = 0.15f },
            new Cape { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Collar = false,
                Hem = 0.34f, Torn = true, Flare = 1.65f });
    }

    private static LongKnife[] SlipStalkerDaggers(UnitBuild u, Tier tier, bool elite, bool champion)
    {
        Vector2[] notched = [V(1f, 0f), V(1.1f, 0.65f), V(0.75f, 0.75f), V(0f, 1f), V(-0.85f, 0.78f),
            V(-0.9f, 0f)];
        return [.. new[] { 1f, -1f }.Select(side => new LongKnife
        {
            Hand = side > 0f ? "hand.L" : "hand.R",
            Point = ScreenPlane.Mirrored(u, side, 0.34f, -0.94f) + (ScreenPlane.Toward(u) * 0.10f),
            Face = ScreenPlane.Toward(u),
            Blade = champion ? new(0.54f, 0.13f) : elite ? new(0.43f, 0.105f) : new(0.34f, 0.085f),
            Outline = elite ? notched : LongKnife.Knife,
            Thickness = elite ? 0.022f : 0.018f,
            Steel = MaterialSlot.Energy,
            Fuller = elite ? MaterialSlot.Plate : null,
            Fittings = MaterialSlot.Trim,
            Guard = 0.075f,
            Grip = MaterialSlot.Plate,
            Cup = 0f,
        })];
    }
}
