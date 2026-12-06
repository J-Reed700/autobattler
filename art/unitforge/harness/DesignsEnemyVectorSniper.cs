using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Sdf;

/// <summary>
/// Chrono-Vector Sniper (<c>enemy_vector_sniper</c>): a long-coated temporal marksman in a wind-swept gunmetal trench
/// coat over slate aero-plate, wearing a mono-optic chrono scope helm with a glowing electric-cyan optic lens, both
/// elbows flared clearly outside the torso to aim an extended rail-chrono sniper rifle. Elite adds armoured dome
/// pauldrons, shin guards, a helmet crown ridge, armoured rifle shroud, and extra glowing temporal coils; Champion
/// mounts a dorsal chrono-telemetry pack with a syndicate vector banner, frames the scope helm with a gilded
/// targeting halo, and upgrades to an extended triple-coil rail-chrono sniper rifle.
/// </summary>
public static partial class Designs
{
    private static UnitBuild EnemyVectorSniper(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float girth = elite ? 1.08f : 1f;
        var u = StyleChronoVector(new UnitBuild(Ual, UnitFaction.Chrono))
            .Standing("Pistol_Aim_Neutral", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Hide), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Hide, ["thigh.L", "thigh.R", "shin.L", "shin.R",
                "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R"])
            .Paint(MaterialSlot.Plate, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Paint(MaterialSlot.Gunmetal, ["foot.L", "foot.R", "toe.L", "toe.R"])
            .Bones(1.00f * girth, 1f, "spine.001", "spine.002", "spine.003")
            .Bones(1.08f * girth, 1.04f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.04f * girth, 1f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.22f, 1.22f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Scaled(1.00f * tier.Size());

        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 14f, headOn: true);
        Vector3 aim = AimVectorSniperRifle(u);
        AttachVectorSniperKit(u, tier, elite, champion, girth, aim);
        return u;
    }

    private static Vector3 AimVectorSniperRifle(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.76f, -0.58f, 0.18f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(-0.20f, 0.08f, 0.84f));
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.62f, -0.72f, 0.25f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.42f, 0.14f, 0.78f));
        return Vector3.Normalize(new Vector3(-1f, 0.04f, 0.08f));
    }

    private static void AttachVectorSniperKit(
        UnitBuild u,
        Tier tier,
        bool elite,
        bool champion,
        float girth,
        Vector3 aim)
    {
        u.With(
            new RespiratorHelm
            {
                Metal = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Works = MaterialSlot.Gunmetal,
                Opening = MaterialSlot.Abyss, Filters = false, Monoeye = true, Ridge = elite,
            },
            Faces.VectorMonoOptic(),
            new LongCoat
            {
                Cloth = MaterialSlot.Cloth, Char = MaterialSlot.Abyss, Opening = 68f, Kick = 24f,
                Belt = MaterialSlot.Gunmetal, Buckle = MaterialSlot.Trim, Girth = girth,
            },
            new Cuirass
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Belt = null, Width = 0.86f,
            },
            new Gauntlets { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim, HandPlate = false },
            VectorSniperRifle(tier, aim));

        if (elite)
        {
            u.With(
                new DomePauldrons { Seat = Seat.On("shoulder.L"), Plate = MaterialSlot.Armor, Size = 1.12f },
                new ShinGuards
                {
                    Plate = MaterialSlot.Armor, Works = MaterialSlot.Gunmetal,
                    Knees = MaterialSlot.Trim, Sweep = 210f, Girth = 1.14f,
                });
        }
        if (!champion) return;
        u.With(
            new TelemetryPack
            {
                Mount = new Vector3(0f, 1.36f, -0.21f), AntennaLength = 0.76f,
                Pack = MaterialSlot.Armor, Works = MaterialSlot.Gunmetal, Glow = MaterialSlot.Energy,
                Armored = MaterialSlot.Plate,
                Banner = new PoleBanner
                {
                    Width = 0.20f, Height = 0.34f, Cloth = MaterialSlot.Cloth,
                    Bar = MaterialSlot.Trim, Charge = MaterialSlot.Trim,
                },
            },
            new ClockHalo
            {
                Centre = new Vector3(0f, 1.74f, -0.22f), Radius = 0.24f,
                Quarters = true, Hands = null,
            });
    }

    private static PlasmaRifle VectorSniperRifle(Tier tier, Vector3 aim) => tier switch
    {
        Tier.Champion => new PlasmaRifle
        {
            Aim = aim, Length = 1.24f, Rings = 3,
            Receiver = MaterialSlot.Gunmetal, Barrel = MaterialSlot.Plate,
            Shroud = MaterialSlot.Armor, Trim = MaterialSlot.Trim,
            HeatSink = MaterialSlot.Trim, Core = MaterialSlot.Energy, Muzzle = MaterialSlot.Lava,
        },
        Tier.Elite => new PlasmaRifle
        {
            Aim = aim, Length = 1.16f, Rings = 2,
            Receiver = MaterialSlot.Gunmetal, Barrel = MaterialSlot.Plate,
            Shroud = MaterialSlot.Armor, Trim = MaterialSlot.Trim,
            HeatSink = MaterialSlot.Trim, Core = MaterialSlot.Energy, Muzzle = MaterialSlot.Lava,
        },
        _ => new PlasmaRifle
        {
            Aim = aim, Length = 1.08f, Rings = 1,
            Receiver = MaterialSlot.Gunmetal, Barrel = MaterialSlot.Plate,
            HeatSink = MaterialSlot.Trim, Core = MaterialSlot.Energy, Muzzle = MaterialSlot.Lava,
        },
    };
}
