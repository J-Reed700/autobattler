using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Seraphina, Solar Vanguard (legendary): a tall, heroic winged Aegis shield-paladin in cobalt plate, navy sun
/// tabard and gold solar gorget under a white closed helm with swept brass brow-wings and a burning cyan visor line,
/// two fans of four hardlight blade-feathers sweeping up behind her. Weapon and shield progression escalates sharply:
/// Standard carries a flame-edged arming sword and sunburst kite shield; Elite widens the shoulders, adds gilded
/// multi-lame pauldrons, tassets and plackart, and upgrades to an ornate gilded solar broadsword and reinforced
/// gold-rimmed sunburst crest shield; Champion crowns her with a gilded hardlight hex halo, broadens her heroic
/// shoulders, and equips a blazing celestial sun-greatsword and grand gilded winged seraph crest shield.
/// </summary>
public static partial class Designs
{
    private static UnitBuild SeraphinaSolarVanguard(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        UnitBuild u = SeraphinaBuild(tier, elite, king);
        u.With(SeraphinaKit(tier, elite, king));
        SeraphinaAttachWeapons(u, tier);
        if (elite) u.With(SeraphinaEliteArmour);
        if (king) u.With(SeraphinaHalo);
        return u;
    }

    private static UnitBuild SeraphinaBuild(Tier tier, bool elite, bool king)
    {
        float girth = elite ? 1.12f : 1f;
        var u = new UnitBuild(Ual, UnitFaction.Aegis)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Gunmetal), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Armor, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones((king ? 1.14f : elite ? 1.10f : 1.06f) * girth, 1.02f, "spine.002", "spine.003")
            .Bones(0.95f * girth, 1f, "spine.001")
            .Bones(king ? 1.14f : elite ? 1.10f : 1f, king ? 1.28f : elite ? 1.22f : 1f, "shoulder.L", "shoulder.R")
            .Bones(1.04f * girth, 1.02f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.05f * girth, 1.06f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(1.08f, 1.08f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Style(MaterialSlot.Stone, Hardlight.Style)
            .Scaled(1.18f * tier.Size());
        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 16f, headOn: true);
        SeraphinaPose(u, elite);
        return u;
    }

    private static IPart[] SeraphinaKit(Tier tier, bool elite, bool king) =>
    [
        SeraphinaHelm,
        Faces.VisorLine(1.72f),
        new HelmWings(),
        new Breastplate
        {
            Keel = null,
            Trim = MaterialSlot.Gold,
            Plackart = elite ? MaterialSlot.Armor : null,
            Width = king ? 1.24f : elite ? 1.16f : 1f,
        },
        new SolarGorget(),
        new PlatePauldrons
        {
            Plate = MaterialSlot.Plate,
            Trim = MaterialSlot.Gold,
            Lames = elite ? 3 : 2,
            Size = king ? 1.24f : elite ? 1.16f : 0.95f,
            Tip = elite ? 34f : 28f,
            Offset = king ? new Vector3(0.086f, 0.016f, 0f) : elite ? new Vector3(0.070f, 0.012f, 0f) : default,
        },
        new Gauntlets { Trim = MaterialSlot.Armor, Couter = elite ? MaterialSlot.Armor : null },
        new Tabard
        {
            Top = 1.02f, Hem = 0.56f, Sweep = 64f, Depth = 0.88f,
            Trim = MaterialSlot.Trim, Belt = MaterialSlot.Gold, Star = false,
        },
        new Greaves { Trim = MaterialSlot.Gold, Knee = MaterialSlot.Armor, Pointed = true,
            Sabatons = elite ? 1.2f : 1f },
        new HardlightWings { Scale = king ? 1.10f : elite ? 1.06f : 1f },
    ];

    private static IPart[] SeraphinaEliteArmour =>
    [
        new Rerebraces { Trim = MaterialSlot.Gold },
        new Tassets { Size = 0.9f, Trim = MaterialSlot.Gold, Tabard = null },
    ];

    private static HexHalo SeraphinaHalo => new()
    {
        Centre = new Vector3(0f, 1.82f, -0.14f),
        Face = new Vector3(0.45f, 0f, 0.9f),
        Count = 5,
        Radius = 0.32f,
        Span = 104f,
        Shard = 0.066f,
        Lean = 24f,
        Upright = true,
        Plate = MaterialSlot.Stone,
        Inlay = null,
        Edge = MaterialSlot.Gold,
        EdgeWidth = 0.022f,
        Band = MaterialSlot.Gold,
    };

    private static void SeraphinaPose(UnitBuild u, bool elite)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.L", "shoulder.L", elite ? new Vector3(0.58f, -0.78f, 0.22f) : new Vector3(0.42f, -0.85f, 0.28f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", elite ? new Vector3(-0.14f, -0.02f, 0.98f) : new Vector3(-0.22f, 0.1f, 0.96f));
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.55f, -0.78f, 0.25f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.65f, 0.45f, 0.6f));
    }

    private static Greathelm SeraphinaHelm => new()
    {
        Metal = MaterialSlot.Plate,
        Trim = MaterialSlot.Trim,
        Hem = MaterialSlot.Gunmetal,
        Flat = false,
        Dome = 0.92f,
        Drop = 0.9f,
        Ridge = false,
        Tee = false,
        Flare = 0.1f,
        Visor = 0.044f,
        VisorSweep = 88f,
        Recess = MaterialSlot.Gunmetal,
        Slit = MaterialSlot.Abyss,
    };

    private static void SeraphinaAttachWeapons(UnitBuild u, Tier tier)
    {
        if (tier == Tier.Standard)
        {
            u.With(
                new KiteShield
                {
                    Width = 0.46f, Height = 0.86f, Depth = 0.032f,
                    Rim = MaterialSlot.Armor, Mount = new Vector3(0.72f, 1.441f, -0.068f), Standoff = 0.13f,
                },
                new FlameSword { Length = 0.78f, Width = 0.036f, Quillons = 0.135f, Fittings = MaterialSlot.Trim });
            return;
        }
        if (tier == Tier.Elite)
        {
            SeraphinaEliteSword(u);
            SeraphinaEliteShield(u);
            return;
        }
        SeraphinaChampionGreatsword(u);
        SeraphinaChampionShield(u);
    }

    /// <summary>
    /// Elite ornate gilded solar broadsword: wider steel & blazing flame-edge blade with central gold fuller,
    /// swept golden wing-quillons and a glowing cyan solar core set into the hilt.
    /// </summary>
    private static void SeraphinaEliteSword(UnitBuild u)
    {
        Matrix4x4 grip = StanceSpace.TurnedToward(u, "hand.R",
            Hands.Grip(u, "hand.R", new Vector3(-0.52f, 1f, 0.24f)), new Vector3(0.25f, 0f, 1f));
        u.Rigid("hand.R", Tube(MaterialSlot.Hide, [new(0f, -0.13f, 0f), new(0f, 0.09f, 0f)], 0.017f, 7), grip);
        u.Rigid("hand.R", Cyl(MaterialSlot.Gold, 0.040f, 0.028f, 12).Moved(Rot(90f)), At(0f, -0.15f, 0f) * grip);
        Vector2[] guard =
        [
            V(-0.22f, 0.185f), V(-0.11f, 0.125f), V(0f, 0.175f), V(0.11f, 0.125f), V(0.22f, 0.185f),
            V(0.18f, 0.105f), V(0f, 0.068f), V(-0.18f, 0.105f),
        ];
        u.Rigid("hand.R", Slab(MaterialSlot.Gold, 0.034f, 0.006f, guard), grip);
        u.Rigid("hand.R", Ball(MaterialSlot.Energy, 0.028f, 0.028f, 0.028f, 10, 6), At(0f, 0.115f, 0f) * grip);
        const float Root = 0.125f, Tip = 1.04f, Shoulder = 0.87f;
        Vector2[] core = [V(-0.056f, Root), V(0.036f, Root), V(0.028f, Shoulder), V(-0.008f, Tip), V(-0.044f, Shoulder)];
        Vector2[] fuller = [V(-0.032f, Root + 0.02f), V(0.010f, Root + 0.02f), V(0.006f, 0.76f), V(-0.022f, 0.76f)];
        Vector2[] flame =
        [
            V(0.01f, Root), V(0.068f, Root), V(0.098f, 0.28f), V(0.066f, 0.44f),
            V(0.096f, 0.62f), V(0.062f, 0.76f), V(0.072f, Shoulder), V(0.004f, Tip + 0.045f), V(-0.015f, Shoulder),
        ];
        u.Rigid("hand.R", Slab(MaterialSlot.Gunmetal, 0.022f, 0.005f, core), grip);
        u.Rigid("hand.R", Slab(MaterialSlot.Gold, 0.028f, 0.004f, fuller), grip);
        u.Rigid("hand.R", Slab(MaterialSlot.Stone, 0.016f, 0.004f, flame), grip);
    }

    /// <summary>
    /// Champion blazing celestial sun-greatsword: sweeping winged seraph crossguard with radiant star-hub,
    /// broad double-flamed hardlight greatsword blade, gilded solar ricasso spine and blazing cyan fuller.
    /// </summary>
    private static void SeraphinaChampionGreatsword(UnitBuild u)
    {
        Matrix4x4 grip = StanceSpace.TurnedToward(u, "hand.R",
            Hands.Grip(u, "hand.R", new Vector3(-0.46f, 1f, 0.22f)), new Vector3(0.25f, 0f, 1f));
        u.Rigid("hand.R", Tube(MaterialSlot.Hide, [new(0f, -0.17f, 0f), new(0f, 0.09f, 0f)], 0.019f, 8), grip);
        u.Rigid("hand.R", Stars.FourPoint(MaterialSlot.Gold, 0.064f, 0.030f, 0.44f), At(0f, -0.19f, 0f) * grip);
        u.Rigid("hand.R", Ball(MaterialSlot.Energy, 0.024f, 10), At(0f, -0.19f, 0f) * grip);
        Vector2[] wingGuard =
        [
            V(-0.31f, 0.25f), V(-0.18f, 0.145f), V(-0.07f, 0.21f), V(0f, 0.23f), V(0.07f, 0.21f),
            V(0.18f, 0.145f), V(0.31f, 0.25f), V(0.24f, 0.105f), V(0.08f, 0.072f), V(0f, 0.052f),
            V(-0.08f, 0.072f), V(-0.24f, 0.105f),
        ];
        u.Rigid("hand.R", Slab(MaterialSlot.Gold, 0.042f, 0.007f, wingGuard), grip);
        u.Rigid("hand.R", Stars.FourPoint(MaterialSlot.Energy, 0.068f, 0.048f, 0.36f), At(0f, 0.135f, 0f) * grip);
        SeraphinaChampionBlade(u, grip);
    }

    private static void SeraphinaChampionBlade(UnitBuild u, Matrix4x4 grip)
    {
        const float Root = 0.14f, Tip = 1.14f, Shoulder = 0.95f;
        Vector2[] steel = [V(-0.074f, Root), V(0.074f, Root), V(0.056f, Shoulder), V(0f, Tip), V(-0.056f, Shoulder)];
        Vector2[] goldSpine = [V(-0.040f, Root), V(0.040f, Root), V(0.026f, 0.84f), V(0f, 0.92f), V(-0.026f, 0.84f)];
        Vector2[] energyCore = [V(-0.018f, 0.22f), V(0.018f, 0.22f), V(0.012f, 0.80f), V(0f, 0.86f), V(-0.012f, 0.80f)];
        Vector2[] flame =
        [
            V(-0.076f, 0.20f), V(-0.120f, 0.35f), V(-0.084f, 0.50f), V(-0.114f, 0.66f), V(-0.078f, 0.82f),
            V(-0.084f, Shoulder), V(0f, Tip + 0.055f), V(0.084f, Shoulder), V(0.078f, 0.82f),
            V(0.114f, 0.66f), V(0.084f, 0.50f), V(0.120f, 0.35f), V(0.076f, 0.20f),
        ];
        u.Rigid("hand.R", Slab(MaterialSlot.Stone, 0.018f, 0.005f, flame), grip);
        u.Rigid("hand.R", Slab(MaterialSlot.Gunmetal, 0.028f, 0.006f, steel), grip);
        u.Rigid("hand.R", Slab(MaterialSlot.Gold, 0.036f, 0.004f, goldSpine), grip);
        u.Rigid("hand.R", Slab(MaterialSlot.Energy, 0.042f, 0.004f, energyCore), grip);
    }

    /// <summary>
    /// Elite reinforced solar crest shield: broader gold-rimmed sculpted kite shield lowered clear of the shoulder,
    /// with bold 8-point gilded sunburst rays, glowing cyan sun boss and gilded bottom finial.
    /// </summary>
    private static void SeraphinaEliteShield(UnitBuild u)
    {
        Hands.Curl(u, "hand.L", 75f);
        Matrix4x4 board = At(0.025f, -0.19f, 0.15f)
            * LimbFrame.Square(u, "forearm.L", new Vector3(0.72f, 1.441f, -0.068f), new Vector3(0.30f, 0f, 1f), Vector3.UnitY);
        Vector2[] outer =
        [
            V(-0.22f, 0.38f), V(0f, 0.44f), V(0.22f, 0.38f), V(0.30f, 0.22f),
            V(0.21f, -0.22f), V(0f, -0.58f), V(-0.21f, -0.22f), V(-0.30f, 0.22f),
        ];
        Vector2[] inner = [.. outer.Select(p => p * 0.82f)];
        u.Rigid("forearm.L", Slab(MaterialSlot.Gold, 0.054f, 0.010f, outer), board);
        u.Rigid("forearm.L", Slab(MaterialSlot.Plate, 0.044f, 0.006f, inner), At(0f, 0f, 0.022f) * board);
        Matrix4x4 sun = At(0f, 0.03f, 0.046f) * board;
        u.Rigid("forearm.L", Stars.Rose(MaterialSlot.Gold, 8, 0.20f, 0.018f, 0.72f, 0.42f), sun);
        u.Rigid("forearm.L", Dome(MaterialSlot.Energy, 0.084f, 0.040f, seg: 16).Moved(Rot(90f)), At(0f, 0f, 0.010f) * sun);
        u.Rigid("forearm.L", Spike(MaterialSlot.Gold, 0.044f, 0.12f, 4).Moved(Rot(0f, 0f, 180f)), At(0f, -0.56f, 0f) * board);
    }

    /// <summary>
    /// Champion grand gilded seraph tower/crest shield: crowned arched top with swept golden seraph wing-flares
    /// seated clear of the widened left pauldron, three-layer gold/cobalt/white crest body, blazing solar rose and finial.
    /// </summary>
    private static void SeraphinaChampionShield(UnitBuild u)
    {
        Hands.Curl(u, "hand.L", 75f);
        Matrix4x4 board = At(0.035f, -0.22f, 0.16f)
            * LimbFrame.Square(u, "forearm.L", new Vector3(0.72f, 1.441f, -0.068f), new Vector3(0.28f, 0f, 1f), Vector3.UnitY);
        Vector2[] outer =
        [
            V(-0.32f, 0.40f), V(-0.17f, 0.44f), V(0f, 0.54f), V(0.17f, 0.44f), V(0.32f, 0.40f),
            V(0.34f, 0.20f), V(0.24f, -0.24f), V(0f, -0.64f), V(-0.24f, -0.24f), V(-0.34f, 0.20f),
        ];
        Vector2[] cobalt = [.. outer.Select(p => V(p.X * 0.84f, p.Y * 0.86f))];
        Vector2[] field = [.. outer.Select(p => V(p.X * 0.68f, p.Y * 0.72f))];
        u.Rigid("forearm.L", Slab(MaterialSlot.Gold, 0.062f, 0.010f, outer), board);
        u.Rigid("forearm.L", Slab(MaterialSlot.Armor, 0.052f, 0.008f, cobalt), At(0f, 0f, 0.022f) * board);
        u.Rigid("forearm.L", Slab(MaterialSlot.Plate, 0.044f, 0.006f, field), At(0f, 0f, 0.036f) * board);
        Matrix4x4 sun = At(0f, 0.02f, 0.062f) * board;
        u.Rigid("forearm.L", Stars.Rose(MaterialSlot.Gold, 8, 0.23f, 0.020f, 0.74f, 0.40f), sun);
        u.Rigid("forearm.L", Stars.Rose(MaterialSlot.Stone, 8, 0.155f, 0.024f, 0.78f, 0.46f).Moved(Rot(0f, 0f, 22.5f)),
            At(0f, 0f, 0.006f) * sun);
        u.Rigid("forearm.L", Dome(MaterialSlot.Energy, 0.098f, 0.048f, seg: 18).Moved(Rot(90f)), At(0f, 0f, 0.014f) * sun);
        u.Rigid("forearm.L", Spike(MaterialSlot.Gold, 0.050f, 0.14f, 4).Moved(Rot(0f, 0f, 180f)), At(0f, -0.62f, 0f) * board);
    }
}
