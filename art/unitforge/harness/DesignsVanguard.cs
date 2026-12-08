using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Rendering;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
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
            Hammer(tier));
        if (elite) u.With(new DomePauldrons { Size = king ? 1.42f : 1.22f });
        AttachVanguardBellWheel(u, elite, king);
        return u;
    }

    /// <summary>
    /// Attaches the dorsal bell wheel in the orthographic camera's exact picture plane so the ring projects as a true
    /// perfect circle on every tier, with iron lining and 8 gear teeth on Elite+ and a crowning clock dial on Champion.
    /// </summary>
    private static void AttachVanguardBellWheel(UnitBuild u, bool elite, bool king)
    {
        const float Radius = 0.42f, Wrap = 75f * MathF.PI / 180f;
        float band = elite ? 0.060f : 0.048f, top = king ? 2.34f : 2.26f, drop = king ? 0.05f : 0f;
        float hub = top - Radius - (band * 0.5f), pitch = CameraAngle.ThreeQuarter.PitchDegrees;
        Matrix4x4 upright = ViewerFrame.On(u, "spine.003", new Vector3(0f, hub, 0f), behind: 0.30f);
        Matrix4x4 plane = Rot(-pitch, 0f, 0f) * upright;
        u.Rigid("spine.003", Slab(MaterialSlot.Trim, elite ? 0.056f : 0.044f, 0.010f,
            VanguardRing(Radius + (band * 0.5f), Radius - (band * 0.5f), Wrap)), plane);
        if (elite) AttachVanguardBracing(u, plane, Radius, band, Wrap);
        AttachVanguardBell(u, upright, Radius - (band * 0.5f), drop);
        if (king) AttachVanguardCrownDial(u, plane, Radius + (band * 0.25f));
    }

    private static void AttachVanguardBracing(UnitBuild u, Matrix4x4 plane, float radius, float band, float wrap)
    {
        const int Teeth = 8;
        const float Stand = 0.07f, Root = 0.03f;
        float inner = radius - (band * 0.5f), r = radius + (band * 0.5f) + ((Stand - Root) * 0.5f);
        u.Rigid("spine.003", Slab(MaterialSlot.Gunmetal, 0.064f, 0.008f,
            VanguardRing(inner + 0.01f, inner - 0.045f, wrap)), plane);
        for (int k = 0; k < Teeth; k++)
        {
            float a = -wrap + ((MathF.PI + (2f * wrap)) * (k + 0.5f) / Teeth);
            Matrix4x4 tooth = Matrix4x4.CreateRotationZ(a - (MathF.PI * 0.5f)) * At(r * MathF.Cos(a), r * MathF.Sin(a), 0f);
            u.Rigid("spine.003", Box(MaterialSlot.Trim, 0.09f, Stand + Root, 0.048f, 0.01f), tooth * plane);
        }
    }

    private static void AttachVanguardBell(UnitBuild u, Matrix4x4 upright, float crownY, float drop)
    {
        Vector2 bell = new(0.11f, 0.22f);
        Vector2[] body =
        [
            V(0f, -0.92f), V(1.00f, -0.92f), V(0.86f, -0.78f), V(0.64f, -0.58f),
            V(0.54f, -0.34f), V(0.50f, -0.14f), V(0.38f, -0.02f), V(0f, 0.01f),
        ];
        Vector2[] lip = [V(1.01f, -0.95f), V(0.95f, -0.83f)];
        float pRad = CameraAngle.ThreeQuarter.PitchDegrees * MathF.PI / 180f;
        Vector3 crownAt = new(0f, crownY * MathF.Cos(pRad), -crownY * MathF.Sin(pRad));
        float shackleH = 0.05f + drop;
        Matrix4x4 hang = At(crownAt.X, crownAt.Y - 0.045f - drop, crownAt.Z) * upright;
        u.Rigid("spine.003", Cyl(MaterialSlot.Gunmetal, 0.022f, shackleH, 8),
            At(crownAt.X, crownAt.Y - (shackleH * 0.5f) + 0.01f, crownAt.Z) * upright);
        u.Rigid("spine.003", Shape.Lathe(MaterialSlot.Gold, [.. body.Select(p => p * bell)], 16, smoothProfile: true), hang);
        u.Rigid("spine.003", Shell(MaterialSlot.Trim, [.. lip.Select(p => p * bell)], 0.012f, 360f, null, 90f, 16), hang);
        u.Rigid("spine.003", Ball(MaterialSlot.Trim, bell.X * 0.30f, 10), At(0f, -bell.Y * 0.96f, 0f) * hang);
    }

    private static void AttachVanguardCrownDial(UnitBuild u, Matrix4x4 plane, float crownR)
    {
        const float R = 0.135f;
        Matrix4x4 dial = At(0f, crownR, 0.025f) * plane;
        u.Rigid("spine.003", Cyl(MaterialSlot.Trim, R + 0.022f, 0.020f, 32, bevel: 0.002f).Moved(Rot(90f)),
            At(0f, 0f, -0.002f) * dial);
        Vector2[] disc = [.. Enumerable.Range(0, 32).Select(k => k * MathF.Tau / 32f)
            .Select(a => V(R * MathF.Cos(a), R * MathF.Sin(a)))];
        u.Rigid("spine.003", Shape.Inlay(MaterialSlot.Cloth, disc, 0.004f), At(0f, 0f, 0.011f) * dial);
        float hw = MathF.Max(0.011f, R * 0.085f), tw = hw * 0.84f;
        u.Rigid("spine.003", Shape.Inlay(MaterialSlot.Energy, [V(-hw, 0f), V(hw, 0f), V(tw, R * 0.54f), V(-tw, R * 0.54f)], 0.004f),
            At(0f, 0f, 0.015f) * Matrix4x4.CreateRotationZ(-MathF.PI * 0.5f) * dial);
        u.Rigid("spine.003", Shape.Inlay(MaterialSlot.Energy, [V(-hw, 0f), V(hw, 0f), V(tw, R * 0.72f), V(-tw, R * 0.72f)], 0.004f),
            At(0f, 0f, 0.015f) * dial);
        u.Rigid("spine.003", Cyl(MaterialSlot.Trim, R * 0.14f, 0.008f, 12, bevel: 0.002f).Moved(Rot(90f)),
            At(0f, 0f, 0.018f) * dial);
    }

    private static Vector2[] VanguardRing(float outer, float inner, float wrap)
    {
        const int Steps = 36;
        IEnumerable<Vector2> Curve(float r, bool forward) => Enumerable.Range(0, Steps + 1)
            .Select(k => -wrap + ((forward ? k : Steps - k) * (MathF.PI + (2f * wrap)) / Steps))
            .Select(a => V(r * MathF.Cos(a), r * MathF.Sin(a)));
        return [.. Curve(outer, true), .. Curve(inner, false)];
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
