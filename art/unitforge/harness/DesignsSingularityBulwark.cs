using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Singularity Bulwark (<c>enemy_singularity_bulwark</c>): a hulking dark-steel and glowing cyan-and-violet
/// singularity-shielded heavy enemy guardian on <c>Ual</c>. Stands straight behind a heavy dark-steel slab shield
/// split by a burning cyan-and-violet singularity rift, with articulated plated arms and bright steel gauntlets
/// gripping a heavy mace/warhammer/singularity maul in the left fist. Elite thickens the frame, adds a third
/// pauldron lame, chest plackart, heavy sabatons, doubled slab-shield backing with a glowing boss, and upgrades the
/// mace to a heavy warhammer; Champion wields a massive violet-and-cyan singularity maul and raises a glowing
/// hardlight-violet singularity hex halo over the dark-steel greathelm.
/// </summary>
public static partial class Designs
{
    private static UnitBuild SingularityBulwark(Tier tier)
    {
        bool elite = tier >= Tier.Elite;
        float girth = elite ? 1.15f : 1f;
        var u = new UnitBuild(Ual, UnitFaction.Aegis)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Gunmetal), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Plate, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Paint(MaterialSlot.Armor, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.10f * girth, 1f, "spine.001", "spine.002", "spine.003")
            .Bones(1.10f, 1.52f, "shoulder.L", "shoulder.R")
            .Bones(1.24f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.20f * girth, 1f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.16f, 1.16f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Tilt("spine.001", -8f).Tilt("spine.002", -8f).Tilt("spine.003", -6f)
            .Style(MaterialSlot.Gunmetal, TwoTone.Of("#2c3446", 0.08f, 0.05f))
            .Style(MaterialSlot.Armor, TwoTone.Of("#445274", 0.10f, 0.06f))
            .Style(MaterialSlot.Plate, TwoTone.Of("#929eb8", 0.09f, 0.05f))
            .Style(MaterialSlot.Trim, TwoTone.Of("#9e7cd8", 0.10f, 0.06f))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#1e243a")))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#080610")))
            .Style(MaterialSlot.Energy, SurfaceStyle.Glow(Rgb.FromHex("#0a7a96")))
            .Style(MaterialSlot.Crystal, SurfaceStyle.Glow(Rgb.FromHex("#481690")))
            .Style(MaterialSlot.Stone, SurfaceStyle.Glow(Rgb.FromHex("#481690")))
            .Glow(Rgb.FromHex("#44e8ff"))
            .Backdropped(Rgb.FromHex("#0e1828"))
            .Scaled(1.18f * tier.Size());

        AlignChest(u);
        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 16f, headOn: true);
        SingularityBulwarkGuard(u);
        AttachBulwarkKit(u, tier, elite);
        return u;
    }

    private static void SingularityBulwarkGuard(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.56f, -0.80f, 0.10f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.14f, -0.22f, 0.96f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.56f, -0.80f, 0.12f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.42f, -0.16f, 0.89f));
    }

    private static void AttachBulwarkKit(UnitBuild u, Tier tier, bool elite)
    {
        u.With(
            new Greathelm
            {
                Metal = MaterialSlot.Gunmetal, Trim = MaterialSlot.Plate, Hem = MaterialSlot.Abyss,
                VisorSweep = elite ? 102f : 116f, Slit = MaterialSlot.Abyss,
                Glare = ("#44e8ff", "#e8fbff"), Squared = true,
            },
            new Breastplate { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Width = 1.24f, Keel = null,
                Plackart = elite ? MaterialSlot.Plate : null },
            new PlatePauldrons { Offset = new(0.032f, -0.015f, 0f), Plate = MaterialSlot.Gunmetal,
                Trim = MaterialSlot.Trim, Lames = elite ? 3 : 2, Size = elite ? 0.96f : 0.90f, Tip = 34f },
            new LimbPlate { Bone = "forearm.L", Span = new Vector2(0.16f, 0.82f), Radii = new Vector2(0.072f, 0.058f),
                Plate = MaterialSlot.Armor, Rim = MaterialSlot.Trim },
            new BoxTassets { Plate = MaterialSlot.Armor, Edge = MaterialSlot.Trim, Lames = elite ? 3 : 2 },
            new Greaves { Plate = MaterialSlot.Gunmetal, Trim = MaterialSlot.Armor,
                Knee = MaterialSlot.Plate, Pointed = true, Sabatons = elite ? 1.25f : 1f },
            SingularityBulwarkWeapon(tier),
            SingularitySlabShield(tier));

        if (tier != Tier.Champion) return;
        u.With(new HexHalo
        {
            Centre = new Vector3(0f, 1.72f, -0.14f), Face = new Vector3(0.45f, 0f, 0.9f),
            Radius = 0.36f, Span = 112f, Shard = 0.074f, Plate = MaterialSlot.Crystal, Inlay = MaterialSlot.Energy,
            Band = MaterialSlot.Trim, Edge = MaterialSlot.Trim, Lean = 25f, Upright = true,
        });
    }

    private static IPart SingularityBulwarkWeapon(Tier tier)
    {
        Vector3 aim = new(0.46f, 0.90f, 0.22f);
        return tier switch
        {
            Tier.Standard => new FlangedMace
            {
                Hand = "hand.L", Aim = aim, Heft = 1.45f, Flanges = 8,
                Head = MaterialSlot.Plate, Core = MaterialSlot.Energy, Grip = MaterialSlot.Gunmetal,
            },
            Tier.Elite => new LongHammer
            {
                Hand = "hand.L", Aim = aim, Strike = Vector3.UnitX, Haft = 0.64f, Head = 0.30f, Beak = 0.14f,
                Metal = MaterialSlot.Gunmetal, Shaft = MaterialSlot.Plate, Mitt = MaterialSlot.Plate,
            },
            _ => new LongHammer
            {
                Hand = "hand.L", Aim = aim, Strike = Vector3.UnitX, Haft = 0.72f, Head = 0.36f, Beak = 0.18f,
                Metal = MaterialSlot.Gunmetal, Bands = MaterialSlot.Trim, CoreBand = MaterialSlot.Energy,
                Shaft = MaterialSlot.Plate, Mitt = MaterialSlot.Plate,
            },
        };
    }

    private static TowerShield SingularitySlabShield(Tier tier)
    {
        bool elite = tier >= Tier.Elite;
        bool champion = tier == Tier.Champion;
        Vector2[] rift =
        [
            V(0f, 0.34f), V(0.08f, 0.08f), V(0.03f, -0.02f),
            V(0.06f, -0.34f), V(0f, -0.44f), V(-0.07f, -0.14f), V(-0.02f, 0.04f),
        ];
        return new TowerShield
        {
            Hand = "hand.R", Face = new Vector3(-0.36f, 0f, 1f),
            Width = champion ? 0.62f : (elite ? 0.58f : 0.52f),
            Height = champion ? 1.38f : 1.30f,
            Shift = -0.04f, Standoff = 0.08f, Lattice = null,
            Board = MaterialSlot.Gunmetal,
            Rim = elite ? MaterialSlot.Trim : MaterialSlot.Armor,
            RimWidth = elite ? 0.056f : 0.046f,
            Backing = elite ? MaterialSlot.Armor : null,
            Overhang = 0.032f,
            Rift = rift,
            Burn = champion ? MaterialSlot.Energy : MaterialSlot.Crystal,
            Crust = MaterialSlot.Crystal,
            Boss = elite ? MaterialSlot.Energy : null,
            BossSize = champion ? 0.135f : 0.11f,
        };
    }
}
