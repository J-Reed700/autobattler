using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Aurelion, The Starforged (Forge legendary): a tall, radiant knight framed by a wide semicircle of seven extruded
/// gold sun-ray blades inlaid with orange energy behind his shoulders, wearing a smooth gold sun-mask great-helm with a
/// crisp full-width glowing visor line, bronze plate edged in gold, level shoulder pauldrons, and an oxblood tabard
/// bearing a gold four-point star. Both hands clasp his star-cut greatsword planted point-down in front at waist
/// height beside his right leg, keeping his chest plate and tabard star unobstructed. The elite steps the pauldrons
/// up to three lames, stacks overlapping bronze plates behind the tabard star, adds rerebraces, a bronze plackart,
/// box tassets and wider sabatons, and widens the greatsword's blade and star crossguard; the champion flattens the
/// helm dome strictly below a bright gold star crown, opens the 12-o'clock sky inside the ray wing-crest so nothing
/// pokes out of the crown, lights the greatsword's cutting edges with blazing lava, and drapes a cloth-of-gold cloak
/// to the ground.
/// </summary>
public static partial class Designs
{
    private static UnitBuild SolarTitan(Tier tier)
    {
        bool veteran = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float girth = veteran ? 1.12f : 1f;
        var u = new UnitBuild(Ual, UnitFaction.Forge)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Gunmetal), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Hide, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Paint(MaterialSlot.Armor, "thigh.L", "thigh.R")
            .Bones(1.08f * girth, 1.03f, "spine.001", "spine.002", "spine.003")
            .Bones(1.12f * girth, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.12f * girth, 1.04f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.15f, 1.15f, "hand.L", "hand.R")
            .Bones(1.45f, 1.15f, [.. Hands.Digits("hand.L"), .. Hands.Digits("hand.R")])
            .Style(MaterialSlot.Armor, SurfaceStyle.Satin(Rgb.FromHex("#8a5a3c")))
            .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#9ea4aa")))
            .Style(MaterialSlot.Trim, SurfaceStyle.Satin(Rgb.FromHex("#f0b440")))
            .Style(MaterialSlot.Gold, SurfaceStyle.Satin(Rgb.FromHex("#e0b040")))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#7a2e1e")))
            .Style(MaterialSlot.Hide, SurfaceStyle.Satin(Rgb.FromHex("#6e4630")))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Metal(Rgb.FromHex("#3e3a3a")))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#120e12")))
            .Style(MaterialSlot.Lava, Kit.Ember("#ff7a1a"))
            .Style(MaterialSlot.Energy, Kit.Ember("#ff8a2a"))
            .Glow(Rgb.FromHex("#ff8a2a"))
            .Backdropped(Rgb.FromHex("#2a140c"))
            .Scaled(tier.Size() * 1.12f);
        TokenStance.Square(u, headOn: true);
        AurelionPose(u);
        AttachAurelionKit(u, veteran, champion);
        return u;
    }

    /// <summary>
    /// Planted greatsword pose: level collarbones, both upper arms hanging naturally and hands clasping the hilt at
    /// waist height in front of the right hip.
    /// </summary>
    private static void AurelionPose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.35f, -0.76f, 0.55f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(0.10f, -0.40f, 0.91f));
        Vector3 swordDir = Vector3.Normalize(new Vector3(-0.02f, -1f, 0.15f));
        Vector3 rightGrip = StanceSpace.Posed(u, "hand.R", u.Rig.Head[u.Rig["hand.R"]]);
        Vector3 pommelTarget = rightGrip - (swordDir * 0.135f);
        Limbs.Reach(u, ".L", pommelTarget, new Vector3(0.68f, -0.70f, 0.15f));
        Hands.Grip(u, "hand.L", swordDir);
    }

    /// <summary>
    /// Attaches sun-mask helm, sunburst rays, level pauldrons, plate, plated tabard, star-cut greatsword and champion
    /// crown/cloak.
    /// </summary>
    private static void AttachAurelionKit(UnitBuild u, bool veteran, bool champion)
    {
        u.With(
            new Greathelm { Metal = MaterialSlot.Gold, Trim = MaterialSlot.Armor, Hem = MaterialSlot.Gold,
                Dome = champion ? 0.52f : 1f, Brow = 0.004f, Ridge = false, Tee = false,
                Slit = MaterialSlot.Abyss, Visor = 0.028f, VisorSweep = 86f, Recess = MaterialSlot.Abyss },
            Faces.StarVisor(),
            new RayCrest { Gold = MaterialSlot.Gold, Glow = MaterialSlot.Energy, Inner = 0.4f,
                Long = veteran ? 0.78f : 0.72f, Short = veteran ? 0.64f : 0.58f, SkipCentre = champion },
            new Breastplate { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Gold, Keel = null,
                Plackart = veteran ? MaterialSlot.Armor : null, PlackartTrim = false },
            new Tabard { Top = 1.08f, Hem = 0.62f, Sweep = 58f, Depth = 0.94f, Cloth = MaterialSlot.Cloth,
                Trim = MaterialSlot.Gold, Belt = null, Star = true, Plated = veteran ? MaterialSlot.Armor : null },
            new PlatePauldrons { Seat = Seat.On("shoulder.L").Then(At(0.02f, -0.03f, 0)), Plate = MaterialSlot.Armor,
                Trim = MaterialSlot.Gold, Lames = 0, Tip = veteran ? 24f : 36f, Size = veteran ? 1.22f : 0.92f },
            new LimbPlate { Bone = "forearm.L", Span = new(0.08f, 0.88f),
                Radii = new(veteran ? 0.068f : 0.062f, veteran ? 0.056f : 0.052f),
                Plate = MaterialSlot.Armor, Rim = MaterialSlot.Gold },
            new Greaves { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Gold, Knee = MaterialSlot.Gold,
                Pointed = true, Sabatons = veteran ? 1.28f : 1.06f },
            AurelionSword(veteran, champion, ScreenPlane.Toward(u)));
        if (veteran)
        {
            u.With(new Rerebraces { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Gold },
                new BoxTassets { Plate = MaterialSlot.Armor, Edge = MaterialSlot.Gold, Belt = MaterialSlot.Gunmetal,
                    Lames = 1 });
        }
        if (champion)
        {
            u.With(
                new StarCrown { Seat = Seat.On("head").Resized(new(0, 1.76f, 0), 1.42f, new(0, 0.024f, 0)),
                    Tall = 0.115f, Gold = MaterialSlot.Trim },
                new Cape { Cloth = MaterialSlot.Gold, Trim = MaterialSlot.Cloth, Collar = false, BackOffset = 0.045f,
                    Sweep = 118f, Hem = 0.24f, Flare = 1.65f, Panels = 1 });
        }
    }

    private static StarGreatsword AurelionSword(bool veteran, bool champion, Vector3 facing) => new()
    {
        Hand = "hand.R",
        Aim = new(-0.02f, -1f, 0.15f),
        Facing = facing,
        Blade = MaterialSlot.Plate,
        Edge = MaterialSlot.Lava,
        Guard = MaterialSlot.Gold,
        Haft = MaterialSlot.Hide,
        Length = champion ? 0.9f : veteran ? 0.86f : 0.82f,
        Width = champion ? 0.068f : veteran ? 0.062f : 0.052f,
        Quillons = champion ? 0.22f : veteran ? 0.19f : 0.15f,
        StarsCount = champion ? 3 : 2,
        BlazingEdge = champion,
    };
}
