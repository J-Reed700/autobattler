using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Ironclad Ram (<c>enemy_ironclad_ram</c>, Ironclad Crucible Vanguard): a horned ironclad juggernaut bruiser in
/// heavy forged iron and molten orange-gold trim with a sloped furnace brow helm crowned by curved iron ram horns and
/// a glowing amber visor slit, bracing a heavy armored siege gauntlet on the right arm while wielding a brutal forged
/// iron bearded greataxe in the left hand. Elite adds massive anvil pauldrons, a furnace chest plackart, 2-lame box
/// tassets, molten knuckle-ram plating, brass-banded horns, and upgrades to a massive double-bitted forged siege
/// greataxe with a heated furnace cutting edge; Champion mounts twin blazing furnace exhaust stacks behind the
/// shoulders, double anvil pauldrons, a central iron brow spike, a heavy scorched battle cape, and a colossal
/// volcanic-iron Behemoth Executioner Greataxe with sweeping twin hooked blades and molten-orange rune edges.
/// </summary>
public static partial class Designs
{
    private static UnitBuild EnemyIroncladRam(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float waist = champion ? 1.26f : elite ? 1.20f : 1.14f;
        float chest = champion ? 1.42f : elite ? 1.34f : 1.24f;
        float spineLen = champion ? 1.22f : elite ? 1.16f : 1.10f;
        float arm = champion ? 1.40f : elite ? 1.30f : 1.16f;
        float armLen = champion ? 1.28f : elite ? 1.22f : 1.14f;
        float leg = champion ? 1.36f : elite ? 1.28f : 1.18f;
        float legLen = champion ? 1.24f : elite ? 1.18f : 1.12f;
        float hand = champion ? 1.38f : elite ? 1.32f : 1.26f;
        var u = new UnitBuild(Ual, UnitFaction.Forge)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Gunmetal, "thigh.L", "thigh.R")
            .Paint(MaterialSlot.Plate, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bone("spine.001", waist, spineLen)
            .Bones(chest, spineLen, "spine.002", "spine.003")
            .Bones(champion ? 1.26f : elite ? 1.20f : 1.14f, champion ? 1.30f : elite ? 1.24f : 1.16f,
                "shoulder.L", "shoulder.R")
            .Bones(arm, armLen, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(leg, legLen, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Bones(hand, hand, "hand.L", "hand.R")
            .Bones(1.56f, 1.28f, [.. Hands.Digits("hand.L"), .. Hands.Digits("hand.R")])
            .Style(MaterialSlot.Armor, TwoTone.Of("#464a54", 0.08f, 0.04f))
            .Style(MaterialSlot.Plate, TwoTone.Of("#9096a6", 0.08f, 0.04f))
            .Style(MaterialSlot.Bone, TwoTone.Of("#c2c8d4", 0.06f, 0.04f))
            .Style(MaterialSlot.Gunmetal, TwoTone.Of("#2b2d35", 0.08f, 0.04f))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#2c1e1c")))
            .Style(MaterialSlot.Hide, SurfaceStyle.Matte(Rgb.FromHex("#4e3426")))
            .Style(MaterialSlot.Trim, TwoTone.Of("#e29634", 0.08f, 0.04f))
            .Style(MaterialSlot.Gold, TwoTone.Of("#f2b444", 0.08f, 0.04f))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0e0c10")))
            .Style(MaterialSlot.Lava, Kit.Ember("#ff7a1a"))
            .Style(MaterialSlot.Energy, Capped("#ffb43a"))
            .Glow(Rgb.FromHex("#ff8822"))
            .Backdropped(Rgb.FromHex("#28140c"))
            .Scaled((champion ? 1.46f : elite ? 1.36f : 1.16f) * tier.Size());

        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 12f, headOn: true);
        IroncladRamPose(u);
        AttachIroncladRamKit(u, elite, champion);
        return u;
    }

    private static void IroncladRamPose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.68f, -0.72f, 0.14f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.82f, 0.10f, 0.56f));
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.58f, -0.78f, 0.18f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.46f, 0.12f, 0.88f));
        Hands.Curl(u, "hand.L", 78f);
        Hands.Curl(u, "hand.R", 78f);
    }

    private static void AttachIroncladRamKit(UnitBuild u, bool elite, bool champion)
    {
        AttachRamArmor(u, elite, champion);
        MaterialSlot trim = champion ? MaterialSlot.Gold : MaterialSlot.Trim;
        u.With(
            new LimbPlate
            {
                Bone = "upper_arm.L",
                Span = new(0.16f, 0.90f),
                Radii = champion ? new(0.088f, 0.080f) : elite ? new(0.080f, 0.072f) : new(0.070f, 0.064f),
                Plate = MaterialSlot.Armor, Rim = trim,
            },
            new Gauntlets
            {
                Sides = Sides.Left, Plate = MaterialSlot.Armor,
                Trim = trim,
                Size = champion ? 1.24f : elite ? 1.16f : 1.02f,
                Couter = elite ? trim : null,
                Banded = elite, ClosedCuff = true, HandPlate = true,
            },
            new PistonFist
            {
                Side = ".R",
                Size = champion ? 1.28f : elite ? 1.18f : 1.00f,
                Fist = MaterialSlot.Plate, Piston = MaterialSlot.Gunmetal, Casing = MaterialSlot.Armor,
                Trim = trim,
                Coils = elite ? MaterialSlot.Lava : null, HeavyGauntlet = champion,
            });
        if (elite)
        {
            // Heavy armored forearm sleeve on the battering-ram arm so its girth matches the jacked bicep & fist.
            int k = u.Rig["forearm.R"];
            Vector3 elbow = u.Rig.Head[k], axis = Vector3.Normalize(u.Rig.Tail[k] - elbow);
            float len = Vector3.Distance(elbow, u.Rig.Tail[k]);
            Vector3 front = Vector3.Normalize(Vector3.UnitZ - (axis * axis.Z)), side = Vector3.Cross(axis, front);
            var along = new Matrix4x4(side.X, side.Y, side.Z, 0, axis.X, axis.Y, axis.Z, 0,
                front.X, front.Y, front.Z, 0, elbow.X, elbow.Y, elbow.Z, 1);
            float rTop = champion ? 0.084f : 0.076f, rBot = champion ? 0.076f : 0.068f;
            u.Rigid("forearm.R", Shell(MaterialSlot.Armor, [V(rTop, len * 0.06f), V(rBot, len * 0.72f)],
                0.012f, 360f, null, 90f, 14), along);
            u.Rigid("forearm.R", Shell(trim, [V(rTop + 0.005f, len * 0.06f), V(rTop + 0.004f, len * 0.16f)],
                0.012f, 360f, null, 90f, 14), along);
        }
        AttachRamHorns(u, elite, champion);
        u.With(elite
            ? new AnvilPauldrons
            {
                Plate = MaterialSlot.Armor,
                Horns = trim,
                Offset = champion ? new(0.068f, 0.024f, 0f) : new(0.058f, 0.016f, 0f),
                Double = champion, Size = champion ? 1.08f : 0.98f,
            }
            : new DomePauldrons { Screen = true, Plate = MaterialSlot.Armor, Size = 0.98f });
        AttachIroncladGreataxe(u, elite, champion);
        if (champion) AttachRamFurnaceExhausts(u);
    }

    private static void AttachRamArmor(UnitBuild u, bool elite, bool champion) => u.With(
        new Greathelm
        {
            Metal = MaterialSlot.Armor, Trim = champion ? MaterialSlot.Gold : MaterialSlot.Trim, Hem = MaterialSlot.Gunmetal,
            Flat = true, Dome = 0.74f, Drop = 0.96f, Flare = 0.14f, Ridge = false, Brow = 0.022f,
            Tee = false, Visor = 0.034f, VisorSweep = 104f, Slit = MaterialSlot.Abyss, Recess = MaterialSlot.Abyss,
        },
        Faces.CrucibleVisor(),
        new Breastplate
        {
            Plate = MaterialSlot.Armor, Trim = champion ? MaterialSlot.Gold : MaterialSlot.Trim,
            Width = champion ? 1.24f : elite ? 1.16f : 1.08f,
            BoldCollar = elite, Keel = null,
            Plackart = elite ? MaterialSlot.Plate : null, PlackartTrim = champion,
        },
        new BoxTassets
        {
            Plate = MaterialSlot.Armor, Edge = champion ? MaterialSlot.Gold : MaterialSlot.Trim,
            Belt = MaterialSlot.Gunmetal, Lames = champion ? 3 : elite ? 2 : 1,
            Width = champion ? 1.04f : elite ? 0.98f : 0.92f,
            Offset = champion ? 0.016f : elite ? 0.012f : 0.006f,
        },
        new Greaves
        {
            Plate = MaterialSlot.Armor, Trim = champion ? MaterialSlot.Gold : MaterialSlot.Trim,
            Knee = champion ? MaterialSlot.Gold : MaterialSlot.Plate,
            Pointed = champion, Sabatons = champion ? 1.30f : elite ? 1.22f : 1.10f,
            Girth = champion ? 1.20f : elite ? 1.16f : 1.08f,
        });

    private static void AttachIroncladGreataxe(UnitBuild u, bool elite, bool champion)
    {
        Vector3 aim = Vector3.Normalize(new Vector3(0.28f, 0.95f, 0.14f));
        Matrix4x4 fist = Hands.Grip(u, "hand.L", aim);
        float below = champion ? 0.74f : elite ? 0.72f : 0.70f;
        float above = champion ? 0.65f : elite ? 0.64f : 0.64f;
        float rShaft = champion ? 0.036f : elite ? 0.034f : 0.032f;
        float[] ys = [-below, -0.075f, -0.06f, 0.06f, 0.075f, above];
        float[] rs = [rShaft, rShaft, 0.018f, 0.018f, rShaft, rShaft * 1.18f];
        u.Rigid("hand.L", Tube(MaterialSlot.Gunmetal, [.. ys.Select(y => new Vector3(0f, y, 0f))], rs, 8), fist);

        // Reinforced flanged pommel & riveted brass/gold shaft collars.
        MaterialSlot trim = champion ? MaterialSlot.Gold : MaterialSlot.Trim;
        u.Rigid("hand.L", Cyl(trim, rShaft * 1.60f, 0.072f, 8), At(0f, -below + 0.02f, 0f) * fist);
        u.Rigid("hand.L", Spike(MaterialSlot.Plate, rShaft * 1.32f, champion ? 0.14f : 0.13f, 6),
            Rot(0f, 0f, 180f) * At(0f, -below, 0f) * fist);
        foreach (float by in elite ? new[] { -0.34f, 0.22f, above - 0.18f } : new[] { -0.32f, 0.22f, above - 0.18f })
        {
            u.Rigid("hand.L", Cyl(trim, rShaft * 1.42f, 0.052f, 8), At(0f, by, 0f) * fist);
        }

        Matrix4x4 head = LimbFrame.Square(u, "hand.L", Vector3.Transform(new Vector3(0f, above - 0.04f, 0f), fist),
            ScreenPlane.Toward(u), aim);
        AttachGreataxeHead(u, head, trim, elite, champion);
    }

    private static void AttachGreataxeHead(
        UnitBuild u, Matrix4x4 head, MaterialSlot trim, bool elite, bool champion)
    {
        float s = champion ? 1.44f : elite ? 1.36f : 1.30f;
        // Heavy riveted iron socket block + towering forged crown-spike.
        u.Rigid("hand.L", Box(MaterialSlot.Gunmetal, 0.125f * s, 0.25f * s, 0.092f, 0.014f), head);
        u.Rigid("hand.L", Box(trim, 0.142f * s, 0.048f * s, 0.102f, 0.008f), At(0f, 0.105f * s, 0f) * head);
        u.Rigid("hand.L", Box(trim, 0.142f * s, 0.048f * s, 0.102f, 0.008f), At(0f, -0.105f * s, 0f) * head);
        u.Rigid("hand.L", Spike(MaterialSlot.Plate, 0.048f * s, champion ? 0.18f * s : elite ? 0.18f * s : 0.18f * s, 5),
            At(0f, 0.10f * s, 0f) * head);
        if (champion)
        {
            u.Rigid("hand.L", Spike(MaterialSlot.Lava, 0.032f * s, 0.11f * s, 5), At(0f, 0.17f * s, 0f) * head);
            u.Rigid("hand.L", Ball(MaterialSlot.Lava, 0.072f, 10), At(0f, 0f, 0.042f) * head);
        }
        else if (elite)
        {
            u.Rigid("hand.L", Ball(MaterialSlot.Lava, 0.054f, 8), At(0f, 0f, 0.040f) * head);
        }

        // Primary outer sweeping bearded executioner axe blade (huge & brutal across ALL tiers!).
        AttachGreataxeBit(u, head, side: 1f, s, trim, elite, champion, moltenEdge: elite);
        if (elite)
        {
            // Ferocious twin-crescent double-bitted forged siege greataxe at Elite & Champion (inner bit scaled to clear helm).
            AttachGreataxeBit(u, head, side: -1f, s * (champion ? 0.80f : 0.74f), trim, elite, champion,
                moltenEdge: true);
        }
        else
        {
            // T1 brutal forged iron back-beak / armor-piercing spike counterweight.
            Vector2[] beak =
            [
                V(-0.04f, 0.10f * s), V(-0.28f * s, 0.05f * s), V(-0.22f * s, -0.09f * s), V(-0.04f, -0.10f * s),
            ];
            u.Rigid("hand.L", Slab(MaterialSlot.Plate, 0.038f, 0.008f, beak), head);
            u.Rigid("hand.L", Box(trim, 0.24f * s, 0.032f * s, 0.044f, 0.006f),
                At(0.17f * s, 0.02f * s, 0f) * head);
        }
    }

    private static void AttachGreataxeBit(
        UnitBuild u, Matrix4x4 head, float side, float s, MaterialSlot trim,
        bool elite, bool champion, bool moltenEdge)
    {
        // Sweeping bearded hooked axe silhouette: thick forged dark-iron cheek + bright beveled cutting edge.
        Vector2[] cheek =
        [
            V(side * 0.04f, 0.11f * s),
            V(side * 0.20f * s, 0.20f * s),
            V(side * 0.36f * s, 0.28f * s),
            V(side * 0.44f * s, 0.10f * s),
            V(side * 0.42f * s, -0.14f * s),
            V(side * 0.31f * s, -0.34f * s),
            V(side * 0.16f * s, -0.22f * s),
            V(side * 0.04f, -0.13f * s),
        ];
        if (side < 0f) Array.Reverse(cheek);
        u.Rigid("hand.L", Slab(champion ? MaterialSlot.Armor : MaterialSlot.Plate, 0.034f, 0.008f, cheek), head);

        // Sweeping beveled cutting edge band along the outer crescent (honed steel at T1, molten furnace at T2/T3).
        Vector2[] edge =
        [
            V(side * 0.29f * s, 0.24f * s),
            V(side * 0.39f * s, 0.31f * s),
            V(side * 0.49f * s, 0.10f * s),
            V(side * 0.47f * s, -0.16f * s),
            V(side * 0.35f * s, -0.38f * s),
            V(side * 0.27f * s, -0.31f * s),
            V(side * 0.38f * s, -0.13f * s),
            V(side * 0.40f * s, 0.09f * s),
        ];
        if (side < 0f) Array.Reverse(edge);
        MaterialSlot edgeMat = moltenEdge ? MaterialSlot.Lava : MaterialSlot.Bone;
        u.Rigid("hand.L", Slab(edgeMat, 0.024f, 0.005f, edge), head);

        if (elite)
        {
            // Brass/gold furnace reinforcement rib across the cheek.
            u.Rigid("hand.L", Box(trim, 0.24f * s, 0.034f * s, 0.044f, 0.006f),
                At(side * 0.17f * s, 0.02f * s, 0f) * head);
        }
        if (champion)
        {
            // Hot golden-amber inner molten rune vein glowing inside the dark iron cheek!
            Vector2[] vein =
            [
                V(side * 0.21f * s, 0.12f * s), V(side * 0.34f * s, 0.16f * s),
                V(side * 0.38f * s, 0.00f), V(side * 0.31f * s, -0.18f * s),
                V(side * 0.20f * s, -0.12f * s), V(side * 0.29f * s, 0.00f),
            ];
            if (side < 0f) Array.Reverse(vein);
            u.Rigid("hand.L", Slab(MaterialSlot.Energy, 0.040f, 0.004f, vein), head);
        }
    }

    private static void AttachRamHorns(UnitBuild u, bool elite, bool champion)
    {
        Matrix4x4 head = ViewerFrame.On(u, "head", new Vector3(0f, 1.77f, 0.01f));
        float reach = champion ? 1.28f : elite ? 1.14f : 1f;
        Vector3[] horn =
        [
            new(0.085f, 0.01f, 0f),
            new(0.17f * reach, 0.05f * reach, 0.03f),
            new(0.24f * reach, 0.14f * reach, 0.06f),
            new(0.21f * reach, 0.24f * reach, 0.04f),
        ];
        Symmetry.Pair(u, "head", Tube(MaterialSlot.Plate, horn, [0.036f, 0.030f, 0.022f, 0.008f], 8), Id, head);
        if (elite)
        {
            Symmetry.Pair(u, "head", Cyl(MaterialSlot.Gold, 0.036f, 0.040f, 8).Moved(Rot(0f, 0f, -45f)),
                At(0.15f * reach, 0.04f * reach, 0.03f), head);
        }
        if (champion)
        {
            u.Rigid("head", Spike(MaterialSlot.Gold, 0.048f, 0.21f, 6), At(0f, 0.05f, 0.02f) * head);
        }
    }

    private static void AttachRamFurnaceExhausts(UnitBuild u)
    {
        Matrix4x4 back = Symmetry.ChestFrame(u, 1.48f, -0.14f);
        Symmetry.Pair(u, "spine.003", Cyl(MaterialSlot.Gunmetal, 0.050f, 0.44f, 10).Moved(Rot(0f, 0f, -18f)),
            At(0.22f, 0.24f, -0.04f), back);
        Symmetry.Pair(u, "spine.003", Ball(MaterialSlot.Lava, 0.054f, 8), At(0.29f, 0.45f, -0.04f), back);
        u.With(new Cape
        {
            Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Gold,
            Torn = false, Hem = 0.22f, HemHeight = 0.050f, Flare = 1.98f, BackOffset = 0.04f,
        });
    }
}
