using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Mycelial Harvester (<c>plague_harvester</c>): a hulking hunched fungal giant wearing a steep, ribbed fungal-chitin
/// bell helm over a dark face hollow with two narrow glowing lime eyes, dragging a hooked bone scythe in its right
/// fist while its clawed left arm hangs low, wrapped in bone mycelium cables and weathered shell plates over a
/// tattered root-tendril plum skirt. Elite thickens the hulk, adds weathered shell breastplate, shoulder domes,
/// thigh plates, reinforced helm collar, cheek guards and temple horns, and a barbed scythe blade; champion adds a
/// ring of five lime-tipped stinkhorn spires rising from the bell apex, a torn membrane cloak and a blighted glowing
/// edge on the scythe.
/// </summary>
public static partial class Designs
{
    private static UnitBuild PlagueHarvester(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        float girth = elite ? 1.16f : 1f;
        var u = OssuaryPalette(new UnitBuild(Ual, UnitFaction.Ossuary))
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Armor, "thigh.L", "thigh.R", "shin.L", "shin.R", "foot.L", "foot.R", "toe.L", "toe.R")
            .Paint(MaterialSlot.Hide, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(1.22f * girth, 1f, "spine.001", "spine.002", "spine.003")
            .Bones(1.20f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.18f * girth, 1f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.22f, 1.22f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bone("neck", 1.2f, 0.5f)
            .Tilt("spine.002", 8f).Tilt("spine.003", 10f)
            .Scaled(1.35f * tier.Size());
        TokenStance.Square(u, knees: 24f, headOn: true);
        HarvesterPose(u);
        u.With(
            new FungalBellHelm { Width = 1.05f, Reinforced = elite, Stinkhorns = king },
            Faces.FungalHood(FungalBellHelm.Hollow + new Vector3(0, 0, 0.095f)),
            new Breastplate { Plate = elite ? MaterialSlot.Armor : MaterialSlot.Hide, Trim = MaterialSlot.Armor,
                Keel = null, Plackart = elite ? MaterialSlot.Armor : null },
            new ScallopedSkirt { Hem = 0.28f, Apron = 0.58f, Flare = king ? 1.4f : 1.2f, Belt = MaterialSlot.Armor },
            new LimbPlate { Bone = "forearm.L", Span = new(0.15f, 0.85f), Radii = new(0.082f, 0.068f),
                Plate = MaterialSlot.Armor, Rim = MaterialSlot.Bone },
            new LimbPlate { Bone = "shin.L", Span = new(0.12f, 0.88f), Radii = new(0.086f, 0.070f),
                Plate = MaterialSlot.Armor, Rim = MaterialSlot.Bone },
            new HookScythe { Hand = "hand.R", Aim = new(-0.21f, 0.96f, 0.16f), Swing = new(-0.96f, 0f, 0.28f),
                Below = 0.54f, Above = 0.77f, Blade = elite ? new(0.56f, 0.38f) : new(0.48f, 0.34f),
                Glow = MaterialSlot.Energy, Barbed = elite, Blighted = king });
        HarvesterMycelium(u, elite);
        if (elite) HarvesterElite(u);
        if (king) u.With(new Cape { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Collar = false, Hem = 0.24f,
            Torn = true, Flare = 1.65f });
        return u;
    }

    /// <summary>Poses the heavy scythe arm clear of the leg and hangs the clawed left arm low and wide.</summary>
    private static void HarvesterPose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.56f, -0.8f, 0.16f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.46f, -0.32f, 0.82f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.45f, -0.88f, 0.12f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.28f, -0.68f, 0.62f));
        Hands.Curl(u, "hand.L", 40f);
    }

    /// <summary>
    /// Continuous bone mycelium collar draped over the shoulders above the plackart with a glowing spore node.
    /// </summary>
    private static void HarvesterMycelium(UnitBuild u, bool elite)
    {
        Vector3[] collar =
        [
            new(-0.14f, 1.48f, 0.02f), new(-0.11f, 1.38f, 0.19f), new(0f, 1.32f, 0.22f),
            new(0.11f, 1.38f, 0.19f), new(0.14f, 1.48f, 0.02f),
        ];
        u.Soft(Tube(MaterialSlot.Bone, collar, 0.028f, 8), Id, "spine.003", "spine.002");
        u.Soft(Ball(MaterialSlot.Energy, elite ? 0.046f : 0.042f, 10), At(0.09f, 1.36f, 0.205f), "spine.003");
    }

    /// <summary>Elite weathered shell shoulder domes and thigh cuisses.</summary>
    private static void HarvesterElite(UnitBuild u) => u.With(
        new DomePauldrons { Seat = Seat.On("shoulder.L"), Plate = MaterialSlot.Armor, Size = 1.22f },
        new LimbPlate { Bone = "thigh.L", Span = new(0.18f, 0.84f), Radii = new(0.105f, 0.088f),
            Plate = MaterialSlot.Armor, Rim = MaterialSlot.Bone });
}
