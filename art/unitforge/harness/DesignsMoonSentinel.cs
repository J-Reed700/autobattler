using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static MutedStyles;

/// <summary>
/// Umbral Warden: a bulked eclipse knight in violet plate edged in ivory and gold, standing square behind a tall
/// ivory crescent-moon tower shield whose upper horn rises past his squared keel-helm, his crescent moon axe held in
/// his left fist clear of his flank. Elite thickens the plate with an ivory plackart, three-lame pauldrons,
/// rerebraces, a plated tabard, adds a dark backing and gold moon-boss to the shield, and upgrades the weapon to a
/// spiked double-bitted crescent axe; champion crowns the helm with an umbral eclipse corona and ignites the twin
/// crescent blades with glowing umbral edges.
/// </summary>
public static partial class Designs
{
    private static UnitBuild EclipseMoonSentinel(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        float girth = elite ? 1.15f : 1f;
        var u = new UnitBuild(Ual, UnitFaction.Eclipse)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Gunmetal), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Armor, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(1.18f * girth, 1f, "spine.001", "spine.002", "spine.003")
            .Bones(1.18f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.14f * girth, 1f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.12f, 1.12f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#e8d8b0")))
            .Style(MaterialSlot.Trim, SurfaceStyle.Satin(Rgb.FromHex("#f0c050")))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#3c3450")))
            .Style(MaterialSlot.Crystal, Capped("#b978ff"))
            .Scaled(1.25f * tier.Size());
        TokenStance.Square(u, headOn: true);
        WardenGuard(u);
        u.With(new KeelHelm { Metal = MaterialSlot.Armor, Gilt = MaterialSlot.Trim, Hem = MaterialSlot.Gunmetal },
            Faces.Keel("#d47aff", "#f6f0ff"),
            new Breastplate { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Plate, Keel = null,
                Plackart = elite ? MaterialSlot.Plate : null },
            new PlatePauldrons { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Plate, Lames = elite ? 3 : 2,
                Size = elite ? 0.98f : 0.92f },
            new Gauntlets { Sides = Sides.Left, Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim },
            new Gauntlets { Sides = Sides.Right, Plate = MaterialSlot.Armor, Trim = MaterialSlot.Armor },
            new Tassets { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Armor, Size = 0.98f, Tabard = null },
            new Tabard { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Belt = null, Top = 1.02f, Hem = 0.62f,
                Sweep = 58f, Depth = 0.88f, Plated = elite ? MaterialSlot.Armor : null },
            new Greaves { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Knee = MaterialSlot.Plate,
                Pointed = true, Sabatons = elite ? 1.25f : 1f },
            WardenShield(elite), WardenAxe(tier));
        if (elite) u.With(new Rerebraces { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Armor });
        if (king) u.With(new Corona { Centre = new Vector3(0f, 1.74f, -0.22f), Radius = 0.21f,
            Rim = MaterialSlot.Energy, Long = 0.15f, Short = 0.09f });
        return u;
    }

    private static void WardenGuard(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.46f, -0.88f, 0.14f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.22f, -0.05f, 0.97f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.64f, -0.76f, 0.12f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.84f, -0.16f, 0.52f));
    }

    private static CrescentShield WardenShield(bool elite) => new()
    {
        Hand = "hand.R", Face = new Vector3(-0.38f, 0f, 1f),
        Height = elite ? 1.44f : 1.36f, Width = elite ? 0.62f : 0.56f, Belly = elite ? 0.38f : 0.34f,
        Shift = 0.08f, Lift = 0.12f, Standoff = 0.08f,
        Backing = elite ? MaterialSlot.Gunmetal : null, Boss = elite ? MaterialSlot.Trim : null,
    };

    private static CrescentAxe WardenAxe(Tier tier) => tier switch
    {
        Tier.Standard => new CrescentAxe { Hand = "hand.L", Aim = new Vector3(0.7f, 0.65f, 0.28f),
            Facing = new Vector3(0.45f, 0f, 0.89f), Haft = 0.62f, Span = 0.32f, Reach = 0.19f },
        Tier.Elite => new CrescentAxe { Hand = "hand.L", Aim = new Vector3(0.7f, 0.65f, 0.28f),
            Facing = new Vector3(0.45f, 0f, 0.89f), Haft = 0.68f, Span = 0.35f, Reach = 0.21f, Double = true,
            SpikeTop = true },
        _ => new CrescentAxe { Hand = "hand.L", Aim = new Vector3(0.74f, 0.61f, 0.28f), Facing = new Vector3(0.45f, 0f,
            0.89f), Haft = 0.75f, Span = 0.41f, Reach = 0.21f, Blade = MaterialSlot.Crystal, Double = true,
            SpikeTop = true },
    };
}
