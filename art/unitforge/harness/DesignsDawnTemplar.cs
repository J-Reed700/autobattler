using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Dawn Templar: a broad heroic solar knight in violet plate edged in ivory and gold under an ivory great-helm with a
/// glowing cross-slit visor, looking straight out, planting a tall sunrise-topped standard upright in his right fist
/// while his left rests on the hilt of a sheathed sword at his hip. Elite thickens his plate with an ivory plackart,
/// three-lame pauldrons, rerebraces, a plated tabard, and upgrades the standard with an armoured sleeve, gilded shaft
/// bands and a spear finial; champion adds a full eclipse corona behind the helm and unfurls a twin-tailed purple
/// banner beneath the blazing sun standard.
/// </summary>
public static partial class Designs
{
    private static UnitBuild EclipseDawnTemplar(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        float girth = elite ? 1.15f : 1f;
        var u = new UnitBuild(Ual, UnitFaction.Eclipse)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Gunmetal), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Armor, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(1.16f * girth, 1f, "spine.001", "spine.002", "spine.003")
            .Bones(1.22f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.14f * girth, 1f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.1f, 1.1f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#e8d8b0")))
            .Style(MaterialSlot.Trim, Dulled("#f0c050", 0.16f))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#3c3450")))
            .Style(MaterialSlot.Lava, Capped("#ff7a1a"))
            .Scaled(1.2f * tier.Size());
        TokenStance.Square(u, headOn: true);
        TemplarGuard(u);
        u.With(TemplarHelm, TemplarVisor,
            new Breastplate { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Plate, Keel = null,
                Plackart = elite ? MaterialSlot.Plate : null },
            new PlatePauldrons { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Plate, Lames = elite ? 3 : 2,
                Size = elite ? 1.06f : 0.96f },
            new Gauntlets { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim,
                Couter = elite ? MaterialSlot.Armor : null },
            new Tassets { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Armor, Size = 0.96f, Tabard = null },
            new Tabard { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Belt = null, Top = 1.02f, Hem = 0.62f,
                Sweep = 58f, Depth = 0.88f, Plated = elite ? MaterialSlot.Armor : null },
            new Greaves { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Knee = MaterialSlot.Plate,
                Pointed = true, Sabatons = elite ? 1.25f : 1f },
            TemplarStandard(tier));
        if (!elite) u.Soft(Slab(MaterialSlot.Trim, 0.012f, 0.003f, Polygons.Regular(12, 0.045f)), At(0f, 0.82f, 0.165f),
            "hips", "thigh.L", "thigh.R");
        if (elite) u.With(new Rerebraces { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Armor });
        SheathedSword(u);
        if (king) u.With(new Corona { Centre = new Vector3(0f, 1.72f, -0.22f), Radius = 0.21f, Long = 0.15f,
            Short = 0.09f });
        return u;
    }

    private static void TemplarGuard(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.52f, -0.84f, 0.06f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.82f, -0.05f, 0.52f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.58f, -0.80f, 0.02f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.42f, -0.42f, 0.80f));
    }

    private static Greathelm TemplarHelm => new()
    {
        Metal = MaterialSlot.Plate, Hem = MaterialSlot.Gunmetal, Trim = MaterialSlot.Trim,
        Slit = MaterialSlot.Abyss, Tee = true, Visor = 0.034f, VisorSweep = 104f, Brow = 0.008f, Flare = 0.1f,
    };

    private static FaceSet TemplarVisor
    {
        get
        {
            var ink = Stamp.Palette(('G', "#f6f8ff"), ('g', "#c496ff"));
            Stamp near = Stamp.Mirrored(ink, 0, "gGG.");
            Stamp small = Stamp.Mirrored(ink, 0, "GG");
            return new FaceSet([new FaceMark(new Vector3(0f, 1.715f, 0.128f), Vector3.UnitZ, near, Small: small,
                Skin: MaterialSlot.Abyss, Reach: 0.08f)]);
        }
    }

    private static SunriseStandard TemplarStandard(Tier tier) => tier switch
    {
        Tier.Standard => new SunriseStandard { Length = 1.88f, SunRadius = 0.15f, Rays = 7, RayLength = 0.095f },
        Tier.Elite => new SunriseStandard { Length = 1.94f, SunRadius = 0.17f, Rays = 7, RayLength = 0.115f,
            Sleeve = MaterialSlot.Armor, Finial = MaterialSlot.Trim },
        _ => new SunriseStandard { Length = 1.98f, SunRadius = 0.185f, Rays = 9, RayLength = 0.125f,
            Sleeve = MaterialSlot.Armor, Finial = MaterialSlot.Trim, Banner = MaterialSlot.Cloth },
    };

    private static void SheathedSword(UnitBuild u)
    {
        Matrix4x4 fist = Hands.Grip(u, "hand.L", new Vector3(-0.18f, 0.92f, 0.34f));
        u.Rigid("hand.L", Tube(MaterialSlot.Hide, [new(0f, -0.08f, 0f), new(0f, 0.08f, 0f)], 0.016f, 7), fist);
        u.Rigid("hand.L", Cyl(MaterialSlot.Trim, 0.028f, 0.022f, 12).Moved(Rot(90f)), At(0f, 0.105f, 0f) * fist);
        u.Rigid("hand.L", Box(MaterialSlot.Trim, 0.18f, 0.024f, 0.028f, 0.006f), At(0f, -0.09f, 0f) * fist);
        u.Rigid("hand.L", Slab(MaterialSlot.Hide, 0.026f, 0.006f, V(-0.036f, -0.1f), V(0.036f, -0.1f), V(0.026f,
            -0.68f), V(0f, -0.74f), V(-0.026f, -0.68f)), fist);
        u.Rigid("hand.L", Slab(MaterialSlot.Trim, 0.028f, 0.004f, V(-0.028f, -0.66f), V(0.028f, -0.66f), V(0f, -0.75f)),
            fist);
    }
}
