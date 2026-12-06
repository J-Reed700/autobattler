using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// Blighted Eclipse Archon (<c>enemy_blight_archon</c>): an imposing high-archon clad in skeletal gilded plate and
/// verdigris greaves, wearing a horned bone-and-gold eclipse mask beneath a grand toxic-gold sunburst crown, and
/// wielding a massive corrupted crescent glaive in the right hand. Elite adds double-lamed gilded pauldrons, a high
/// collar, rerebraces, an off-hand corrupted crescent shield, and a double-bitted toxic-edged crescent glaive;
/// Champion sweeps a regal tattered obsidian-and-gold cape, expands the grand sunburst crown with towering gilded
/// rays and thicker crescent horns, and upgrades to a massive blazing double-crescent archon glaive.
/// </summary>
public static partial class Designs
{
    private static UnitBuild EnemyBlightArchon(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float girth = elite ? 1.08f : 1f;
        var u = StyleBlightEclipse(new UnitBuild(Ual, UnitFaction.Eclipse))
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Cloth, "neck")
            .Paint(MaterialSlot.Trim, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(1.06f * girth, 1.04f, "spine.001", "spine.002", "spine.003")
            .Bones(1.08f * girth, 1.02f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.06f * girth, 1.04f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.16f, 1.16f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Scaled(1.14f * tier.Size());

        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 14f, headOn: true);
        BlightArchonPose(u);
        AttachBlightArchonKit(u, elite, champion);
        return u;
    }

    private static void BlightArchonPose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.56f, -0.78f, 0.16f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.46f, 0.08f, 0.88f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.58f, -0.78f, 0.16f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.52f, -0.06f, 0.84f));
        Hands.Curl(u, "hand.L", 72f);
    }

    private static void AttachBlightArchonKit(UnitBuild u, bool elite, bool champion)
    {
        Vector3 glaiveAim = new(-0.20f, 1f, 0.14f);
        u.With(
            new CrescentHeaddress
            {
                Frame = MaterialSlot.Abyss, Mask = MaterialSlot.Bone,
                Horn = MaterialSlot.Trim, Band = MaterialSlot.Gold, Edge = MaterialSlot.Trim,
                Thickness = champion ? 1.16f : elite ? 1.06f : 0.94f,
                HornReach = champion ? 1.02f : elite ? 0.96f : 0.88f,
                BrowCrest = elite,
            },
            Faces.BlightEclipseMask(CrescentHeaddress.EyeLine),
            new Breastplate
            {
                Plate = MaterialSlot.Gold, Trim = MaterialSlot.Bone, Width = 1.06f, Keel = null,
                Plackart = MaterialSlot.Armor,
            },
            new PlatePauldrons
            {
                Plate = MaterialSlot.Gold, Trim = MaterialSlot.Bone, Lames = elite ? 2 : 1,
                Size = champion ? 1.14f : elite ? 1.04f : 0.92f, Tip = 32f,
            },
            new Gauntlets { Plate = MaterialSlot.Gold, Trim = MaterialSlot.Bone, ClosedCuff = true },
            new Tassets
            {
                Plate = MaterialSlot.Gold, Trim = MaterialSlot.Bone, Belt = MaterialSlot.Trim,
                Size = 0.92f, Tabard = MaterialSlot.Cloth,
            },
            new Greaves
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Knee = MaterialSlot.Bone,
                Pointed = true, Sabatons = elite ? 1.18f : 1f,
            },
            new Corona
            {
                Centre = new Vector3(0f, 1.82f, -0.26f),
                Radius = champion ? 0.30f : elite ? 0.25f : 0.20f,
                Disc = MaterialSlot.Abyss, Rim = MaterialSlot.Energy, Rays = MaterialSlot.Trim,
                RayCount = champion ? 12 : elite ? 10 : 8,
                Long = champion ? 0.24f : elite ? 0.17f : 0.12f,
                Short = champion ? 0.14f : elite ? 0.10f : 0.07f,
            },
            new CrescentAxe
            {
                Hand = "hand.R",
                Aim = glaiveAim,
                Facing = ScreenPlane.Toward(u),
                Haft = champion ? 0.98f : elite ? 0.86f : 0.74f,
                Span = champion ? 0.50f : elite ? 0.42f : 0.34f,
                Reach = champion ? 0.28f : elite ? 0.24f : 0.20f,
                Shaft = MaterialSlot.Gunmetal,
                Blade = MaterialSlot.Bone,
                Fittings = MaterialSlot.Trim,
                Double = elite,
                Edge = MaterialSlot.Energy,
                SpikeTop = true,
            });
        // Grounded polearm lower shaft extension so the crescent head reads as a massive glaive.
        Matrix4x4 grip = Hands.Grip(u, "hand.R", glaiveAim);
        u.Rigid("hand.R", Tube(MaterialSlot.Gunmetal, [new(0f, -0.78f, 0f), new(0f, -0.14f, 0f)],
            [0.022f, 0.022f], 8), grip);
        u.Rigid("hand.R", Spike(MaterialSlot.Trim, 0.026f, 0.12f, 6), Rot(0f, 0f, 180f) * At(0f, -0.78f, 0f) * grip);
        AttachBlightArchonUpgrades(u, elite, champion);
    }

    private static void AttachBlightArchonUpgrades(UnitBuild u, bool elite, bool champion)
    {
        if (elite)
        {
            u.With(
                new HighCollar { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Height = 1.58f, Flare = 1.08f },
                new Rerebraces { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim },
                new CrescentShield
                {
                    Hand = "hand.L", Face = new Vector3(0.32f, 0f, 1f),
                    Height = champion ? 1.18f : 0.98f, Width = champion ? 0.46f : 0.38f,
                    Belly = champion ? 0.28f : 0.24f, Shift = -0.02f, Lift = 0.04f, Standoff = 0.06f,
                    Board = MaterialSlot.Armor, Rim = MaterialSlot.Trim,
                    Glow = MaterialSlot.Energy, Backing = MaterialSlot.Abyss, Boss = MaterialSlot.Bone,
                });
        }
        if (!champion) return;
        u.With(new Cape
        {
            Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Collar = false,
            Hem = 0.22f, Torn = true, Flare = 1.88f, Panels = 2,
        });
    }
}
