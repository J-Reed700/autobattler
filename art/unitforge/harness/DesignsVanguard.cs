using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static MutedStyles;

/// <summary>
/// Aion Aegis: a massive time-knight planted wide, its bucket helm sunk between the shoulders, a gilt keel down its
/// face parting the eye slit over a dark gorget line, and a great gilt wheel carried upright on its back and centred
/// behind the helm, a bronze bell with a narrow waist flaring to its lip, one thin glowing ring round the lip, hung in
/// the wheel's crown with clear sky between it and the helm, and a long hammer cocked high beside its right shoulder in
/// a champagne gauntlet. A dulled teal cuirass carries a raised clock dial whose glowing needles make an L, over a
/// mid-teal cloth apron between tassets of two tall plates, the same on both legs. Every metal is dulled so no glint
/// rivals the eyes, and every glow capped below their white cores. Each tier carries its own hammer, a steel head with
/// a gilt-capped lit face on a dark haft: a bell hammer; a warhammer with a spiked back; and the champion's, ringed
/// with a gilt gear. The elite raises a plain gorget for the helm to sink into, swells the pauldrons and braces the
/// wheel with an iron lining and eight big gear teeth; the champion sets a clock-face disc on the wheel's crown above
/// the bell, one broad needle at about one o'clock on a gilt hub.
/// </summary>
public static partial class Designs
{
    private static UnitBuild ChronoVanguard(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        const float wheelShift = -0.09f;
        var u = new UnitBuild(Ual, UnitFaction.Chrono)
            .Standing("Sword_Attack", 0.08f)
            .Faced(18f)
            .Body(["head"], ("M_Main", MaterialSlot.Armor), ("M_Joints", MaterialSlot.Gunmetal))
            .Bones(1.25f, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.15f, 1f, "spine.001", "spine.002", "spine.003", "shin.L", "shin.R")
            .Bones(1.38f, 1f, "thigh.L", "thigh.R")
            .Bones(1.35f, 1f, [.. Hands.Digits("hand.L"), .. Hands.Digits("hand.R")])
            .Bone("neck", 1.15f, 0.35f)
            .Style(MaterialSlot.Armor, Dulled("#3f8a86"))
            .Style(MaterialSlot.Trim, Dulled("#e0b452"))
            .Style(MaterialSlot.Plate, Dulled("#d2c49a", 0.07f))
            .Style(MaterialSlot.Gold, Dulled("#b07a2a", 0.2f))
            .Style(MaterialSlot.Stone, Dulled("#a3b4b8", 0.14f))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#2d6066")))
            .Style(MaterialSlot.Energy, Capped("#50f6b3"))
            .Scaled(tier.Size());
        Planted(u);
        u.Paint(MaterialSlot.Plate, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")]);
        u.With(new KeelHelm { Hem = MaterialSlot.Abyss }, Faces.Keel(),
            new DialCuirass { Collar = elite ? MaterialSlot.Gunmetal : null }, new BoxTassets(),
            new Tabard { Top = 1f, Hem = 0.52f, Sweep = 36f, Trim = MaterialSlot.Gunmetal,
                Belt = MaterialSlot.Gunmetal },
            new BellWheel { Bronze = MaterialSlot.Gold, Mouth = MaterialSlot.Trim, Clapper = MaterialSlot.Trim,
                Braced = elite, Shift = wheelShift, Top = king ? 2.30f : 2.24f, Drop = king ? 0.04f : 0f },
            Hammer(tier));
        if (elite) u.With(new DomePauldrons { Size = king ? 1.42f : 1.22f });
        if (king)
        {
            u.With(new ClockDial
            {
                Centre = new Vector3(wheelShift, 2.35f, -0.20f), Radius = 0.135f, Hour = 90f, Minute = 0f,
                Needles = true, Hub = 0.14f, Ticks = false,
                Face = MaterialSlot.Cloth, Hands = MaterialSlot.Energy,
            });
        }
        return u;
    }

    /// <summary>
    /// The tier's hammer, each step showing in the head's outline: a bell hammer capped in gold at both faces; a longer
    /// warhammer whose back face is a spike; and the champion's, longer again, with a gilt gear wheel round its head.
    /// </summary>
    private static LongHammer Hammer(Tier tier)
    {
        var hammer = new LongHammer { Hand = "hand.R", Metal = MaterialSlot.Stone, Shaft = MaterialSlot.Gunmetal,
            Aim = new Vector3(-0.75f, 0.62f, -0.5f), Strike = new Vector3(-1f, 0, 0), Haft = 0.7f, Head = 0.25f };
        return tier switch
        {
            Tier.Standard => hammer,
            Tier.Elite => hammer with { Haft = 0.78f, Head = 0.28f, Beak = 0.14f },
            _ => hammer with { Haft = 0.85f, Head = 0.34f, Beak = 0.15f, CoreBand = MaterialSlot.Energy },
        };
    }

    /// <summary>
    /// The knight's stance: torso upright over the wide-planted legs, the right fist at the shoulder a fist's width out
    /// from the helm, the legs and head squared to the viewer.
    /// </summary>
    private static void Planted(UnitBuild u)
    {
        foreach (string bone in new[] { "spine.001", "spine.002", "spine.003" }) Limbs.Aim(u, bone, new Vector3(0, 1f,
            0.04f));
        Limbs.Aim(u, "neck", new Vector3(0, 1f, 0.1f));
        Limbs.Reach(u, ".R", new Vector3(-0.42f, 1.2f, 0.12f), new Vector3(-1f, -0.6f, 0.2f));
        TokenStance.Square(u, headOn: true);
        Hands.Curl(u, "hand.L", 75f);
    }
}
