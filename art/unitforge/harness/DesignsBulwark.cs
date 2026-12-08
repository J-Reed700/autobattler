using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;

/// <summary>
/// Aegis Bulwark: a hulking, broad-shouldered knight in cobalt plate edged in gold under a great-helm whose T-visor
/// burns cyan, looking straight out, planted behind a grounded tower shield of white hex tiles in a steel rim, a steel
/// flanged mace raised in his other fist. The elite doubles the shield's slab, gilds its rim, bolts a gold boss to its
/// middle, adds plate and trades the mace for a war hammer with a dark steel head, gold-capped face and back spike; the
/// champion lights the lattice between the tiles with hardlight, swings a great maul with a hardlight head and raises
/// an arc of hardlight hex shards over the helm.
/// </summary>
public static partial class Designs
{
    private static UnitBuild AegisBulwark(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        float girth = elite ? 1.15f : 1f;
        var u = new UnitBuild(Ual, UnitFaction.Aegis)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Gunmetal), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Armor, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(1.26f * girth, 1f, "spine.001")
            .Bones(1.34f * girth, 1f, "spine.002", "spine.003")
            .Bones(1.16f * girth, 1.36f, "shoulder.L", "shoulder.R")
            .Bones(1.14f * girth, 1.36f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.22f * girth, 1f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.15f, 1.15f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Style(MaterialSlot.Crystal, SurfaceStyle.Glow(Rgb.FromHex("#066f80")))
            .Style(MaterialSlot.Stone, Hardlight.Style)
            .Scaled(tier.Size());
        ChestSquare.Level(u);
        TokenStance.Square(u, headOn: true);
        BulwarkGuard(u);
        BulwarkKit(u, tier, elite, king);
        return u;
    }

    private static void BulwarkKit(UnitBuild u, Tier tier, bool elite, bool king)
    {
        u.With(new Greathelm { VisorSweep = elite ? 100f : 118f },
            new Breastplate { Keel = null, Width = king ? 1.36f : elite ? 1.30f : 1.24f },
            new PlatePauldrons
            {
                Lames = elite ? 3 : 2,
                Size = king ? 0.98f : elite ? 0.95f : 0.90f,
                Tip = 34f,
                Offset = new Vector3(0.016f, 0.014f, 0f),
            },
            new Rerebraces { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Armor },
            new Gauntlets { Trim = MaterialSlot.Armor },
            new Tassets(), new Greaves { Sabatons = elite ? 1.25f : 1f, Knee = MaterialSlot.Armor },
            BulwarkWeapon(tier), BulwarkShield(tier));
        if (king)
        {
            u.With(new HexHalo { Centre = new Vector3(0f, 1.7f, -0.12f), Face = new Vector3(0.45f, 0f, 0.9f),
                Radius = 0.33f, Span = 100f, Shard = 0.068f, Plate = MaterialSlot.Stone, Inlay = null,
                Band = MaterialSlot.Trim, Lean = 25f, Upright = true });
        }
    }

    /// <summary>
    /// The guard: the collarbones squared and both upper arms hanging out at the same angle, the shield fist forward at
    /// the waist, the weapon fist raised out clear of the pauldron, closed in a plate mitt.
    /// </summary>
    private static void BulwarkGuard(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.45f, -0.88f, 0.15f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.2f, -0.1f, 1f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.64f, -0.76f, 0.08f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.88f, 0.24f, 0.16f));
    }

    /// <summary>
    /// The weapon, a new one each tier: a steel flanged mace, a steel war hammer capped in gold, then a great maul with
    /// a hardlight head.
    /// </summary>
    private static IPart BulwarkWeapon(Tier tier)
    {
        Vector3 aim = new(0.42f, 1f, -0.10f);
        return tier switch
        {
            Tier.Standard => new FlangedMace { Hand = "hand.L", Aim = aim, Heft = 1.4f, Head = MaterialSlot.Plate,
                Grip = MaterialSlot.Gunmetal },
            Tier.Elite => new LongHammer { Hand = "hand.L", Aim = aim, Strike = Vector3.UnitX, Haft = 0.62f,
                Head = 0.30f, Beak = 0.13f, Metal = MaterialSlot.Gunmetal, Shaft = MaterialSlot.Plate,
                Mitt = MaterialSlot.Armor },
            _ => new LongHammer { Hand = "hand.L", Aim = aim, Strike = Vector3.UnitX, Haft = 0.64f, Head = 0.36f,
                Metal = MaterialSlot.Stone, Shaft = MaterialSlot.Plate, Mitt = MaterialSlot.Armor },
        };
    }

    /// <summary>
    /// The tower shield: white hex tiles over a dark lattice in a steel rim; the elite's is doubled, rimmed in gold and
    /// bossed; the champion's lattice burns with hardlight.
    /// </summary>
    private static TowerShield BulwarkShield(Tier tier)
    {
        bool elite = tier >= Tier.Elite;
        return new TowerShield
        {
            Hand = "hand.R", Face = new Vector3(-0.4f, 0f, 1f),
            Width = elite ? 0.64f : 0.58f, Height = elite ? 1.60f : 1.55f, Shift = 0.12f, Cell = 0.16f,
            Lattice = tier == Tier.Champion ? MaterialSlot.Crystal : MaterialSlot.Gunmetal,
                Rim = elite ? MaterialSlot.Trim : MaterialSlot.Gunmetal,
            RimWidth = elite ? 0.055f : 0.045f, Backing = elite ? MaterialSlot.Gunmetal : null,
                Boss = elite ? MaterialSlot.Trim : null, BossSize = 0.13f,
        };
    }
}
