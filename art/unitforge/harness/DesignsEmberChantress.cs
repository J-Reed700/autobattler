using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Solar Chantress: a slim veiled mystic in a layered deep-purple dancer's robe flowing over her legs, a long veil
/// draped from her head to her heels, a sheer cloth mouth-veil over her lower face beneath glowing umbral eyes, and
/// twin rigid war-fans held open symmetrically at her sides like burning solar wings. Elite laces a violet plated
/// bodice with a gold pointed stomacher over her waist, adds forearm bracers, a gilded brow circlet and metal-shod
/// gold fan ribs; champion crowns her veiled head with an eclipse corona and tips both war-fans with burning solar
/// flame rays.
/// </summary>
public static partial class Designs
{
    private static UnitBuild EclipseEmberChantress(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        var head = new HumanHead { Cut = HairCut.Crop, Female = true };
        var u = new UnitBuild(Ual, UnitFaction.Eclipse)
            .Standing("Idle_Loop", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Skin, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Paint(MaterialSlot.Cloth, "neck")
            .Bone("head", 1.06f, 1.06f)
            .Bones(0.92f, 1f, "spine.001", "spine.002")
            .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#e8d8b0")))
            .Style(MaterialSlot.Trim, Dulled("#f0c050", 0.16f))
            .Style(MaterialSlot.Lava, Capped("#ff7a1a"))
            .Style(MaterialSlot.Skin, HumanHead.Flesh("#d49a74"))
            .Style(MaterialSlot.Hair, SurfaceStyle.Matte(Rgb.FromHex("#241438")))
            .Scaled(0.95f * tier.Size());
        ChestSquare.Level(u);
        TokenStance.Square(u, headOn: true);
        ChantressPose(u);
        u.With(head, VeiledEyes,
            new Hood { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim },
            new TwirlSkirt { Layers = [MaterialSlot.Cloth, MaterialSlot.Hide], Drop = 0.56f, Step = 0.16f,
                Flare = 0.24f, Sash = MaterialSlot.Trim },
            new Cape { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Collar = false, Hem = 0.24f,
                Flare = king ? 1.95f : elite ? 1.72f : 1.15f },
            new GiltCuffs { Along = 0.86f, Size = new(0.044f, 0.046f), Metal = MaterialSlot.Trim,
                Bracer = elite ? MaterialSlot.Armor : null });
        MouthVeil(u, elite);
        u.With([.. ChantressFans(u, tier)]);
        if (elite) u.With(new Bodice { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim },
            new LamedPauldrons { Material = MaterialSlot.Armor });
        if (king) u.With(new Corona { Centre = new Vector3(0f, 1.72f, -0.22f), Radius = 0.19f, Long = 0.13f,
            Short = 0.08f });
        return u;
    }

    private static void ChantressPose(UnitBuild u)
    {
        Vector3 chest = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) / 2f;
        foreach (float side in new[] { 1f, -1f })
        {
            string arm = side > 0f ? ".L" : ".R";
            Vector3 shoulder = Limbs.Head(u, "upper_arm" + arm);
            float rise = ScreenPlane.Lift(u, shoulder - chest) - 0.04f;
            Vector3 fist = shoulder + ScreenPlane.Mirrored(u, side, 0.34f, rise) + (ScreenPlane.Toward(u) * 0.18f);
            Limbs.Reach(u, arm, fist, ScreenPlane.Mirrored(u, side, 0.3f, -1f));
        }
    }

    private static IEnumerable<WarFan> ChantressFans(UnitBuild u, Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        foreach (float side in new[] { 1f, -1f })
        {
            yield return new WarFan
            {
                Hand = side > 0f ? "hand.L" : "hand.R",
                Point = ScreenPlane.Mirrored(u, side, 0.72f, 0.68f),
                Face = ScreenPlane.Toward(u),
                Radius = king ? 0.35f : elite ? 0.32f : 0.25f,
                Span = king ? 150f : elite ? 144f : 112f,
                Ribs = elite ? MaterialSlot.Trim : MaterialSlot.Plate,
                Rays = king,
            };
        }
    }

    private static void MouthVeil(UnitBuild u, bool elite)
    {
        Vector2[] veil = [V(0.095f, 1.49f), V(0.102f, 1.58f), V(0.104f, 1.674f)];
        u.Rigid("head", Shell(MaterialSlot.Hide, veil, 0.012f, 154f, new(1f, 1.06f), 90f, 14), Id);
        if (elite) u.Rigid("head", Shell(MaterialSlot.Trim, [V(0.112f, 1.765f), V(0.106f, 1.792f)], 0.014f, 160f,
            new(1f, 1.12f), 90f, 14), At(0f, 0f, -0.028f));
    }

    private static FaceSet VeiledEyes
    {
        get
        {
            var ink = Stamp.Palette(('h', "#241438"), ('k', "#180c24"), ('g', "#d47aff"), ('G', "#f6ebff"));
            Stamp near = Stamp.Mirrored(ink, 1, "hhh,", "kGg,");
            Stamp small = Stamp.Mirrored(ink, 0, "kG,");
            return new FaceSet([new FaceMark(new Vector3(0f, 1.706f, 0.082f), Vector3.UnitZ, near, Small: small,
                Skin: MaterialSlot.Skin, Reach: 0.08f)]);
        }
    }
}
