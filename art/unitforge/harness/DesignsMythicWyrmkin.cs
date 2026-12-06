using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Wyrmkin Pyrolancer (<c>mythic_wyrmkin</c>): a tall Dreadwyrm Brood draconic caster/buffer on <c>Ual</c>.
/// A horned reptilian draconid pyromancer with a protruding fanged dragon snout, swept bat-dragon wing crests,
/// clawed draconic hands, a sweeping barbed dragon tail, and dark obsidian-and-crimson ritual robes, wielding a
/// dragon-claw crucible pyrolance. Elite flares magma-veined ember wings, a molten off-hand ember orb, a molten-tipped
/// barbed tail, and dragon-wing halberd blades; Champion raises a blazing draconic crest crown, soaring molten-ribbed
/// wings, a tattered crimson-and-gold mantle cape, and a towering blazing triple-pronged crucible halberd.
/// </summary>
public static partial class Designs
{
    private static UnitBuild MythicWyrmkin(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        var fireRamp = new RampStyle(4, 0.30f, 0.06f, 16f, 1.28f);
        var u = new UnitBuild(Ual, UnitFaction.Forge)
            .Standing("Spell_Simple_Idle_Loop", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Hide))
            .Paint(MaterialSlot.Hide, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bones(0.94f, 1.06f, "spine.001", "spine.002", "spine.003")
            .Bones(0.96f, 1.04f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Style(MaterialSlot.Hide, TwoTone.Of("#241b26", 0.09f, 0.04f))
            .Style(MaterialSlot.Cloth, TwoTone.Of("#361a24", 0.10f, 0.04f))
            .Style(MaterialSlot.Armor, TwoTone.Of("#58282c", 0.10f, 0.05f))
            .Style(MaterialSlot.Plate, TwoTone.Of("#966c4a", 0.10f, 0.05f))
            .Style(MaterialSlot.Trim, TwoTone.Of("#e0a43c", 0.10f, 0.06f))
            .Style(MaterialSlot.Gunmetal, TwoTone.Of("#4c4652", 0.08f, 0.04f))
            .Style(MaterialSlot.Bone, TwoTone.Of("#e2d4b8", 0.09f, 0.04f))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0e0812")))
            .Style(MaterialSlot.Energy, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#ff7a1a"), fireRamp), 0f, 1f, true))
            .Style(MaterialSlot.Lava, Ember("#ffd25a"))
            .Glow(Rgb.FromHex("#ff8c1a"))
            .Backdropped(Rgb.FromHex("#241010"))
            .Scaled(1.06f * tier.Size());

        TokenStance.Square(u, knees: 14f, headOn: true);
        Hands.Curl(u, "hand.R", 52f);
        AttachWyrmkinGarb(u, elite, champion);
        AttachWyrmkinHead(u, elite, champion);
        AttachWyrmkinPyrolance(u, elite, champion);
        return u;
    }

    private static void AttachWyrmkinGarb(UnitBuild u, bool elite, bool champion)
    {
        u.With(
            new Robe { Top = 1.44f, Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Sash = MaterialSlot.Armor },
            new Capelet { Cloth = MaterialSlot.Armor, Trim = MaterialSlot.Trim });

        // Draconic wing-fin crests sprouting cleanly from the back/shoulders (escalating T1 -> T2 -> T3).
        AttachWyrmkinWingsAndTail(u, elite, champion);
        AttachWyrmkinClawedHands(u, elite, champion);

        if (elite)
        {
            u.With(
                new DomePauldrons { Screen = true, Plate = MaterialSlot.Trim, Size = 1.02f },
                new PalmOrb
                {
                    Hand = "hand.R",
                    Radius = champion ? 0.078f : 0.062f,
                    Offset = new Vector3(0f, 0.115f, 0.095f),
                    Material = MaterialSlot.Lava,
                    Ring = MaterialSlot.Trim,
                });
        }
        if (champion)
        {
            u.With(new Cape
            {
                Cloth = MaterialSlot.Armor, Trim = MaterialSlot.Trim, Collar = false,
                Hem = 0.22f, Torn = true, Flare = 1.72f,
            });
        }
    }

    private static void AttachWyrmkinWingsAndTail(UnitBuild u, bool elite, bool champion)
    {
        // Swept bat-dragon wings / ember-wing fin crests rising behind the shoulders.
        Matrix4x4 back = Symmetry.ChestFrame(u, 1.44f, -0.11f);
        float span = champion ? 0.72f : elite ? 0.56f : 0.40f;
        float lift = champion ? 0.44f : elite ? 0.32f : 0.22f;
        Vector3 sh = new(0.14f, 0.0f, 0f);
        Vector3 apex = sh + new Vector3(span * 0.68f, lift, -0.04f);
        Vector3 outer = sh + new Vector3(span, lift * 0.14f, -0.02f);
        Vector3 lower = sh + new Vector3(span * 0.60f, -0.22f, -0.03f);
        Vector3[] spar = new Curve(sh, sh + new Vector3(span * 0.30f, lift * 0.65f, -0.02f),
            apex - new Vector3(0.05f, -0.03f, 0f), apex).Path(5);
        Vector2 arc1 = Vector2.Lerp(V(sh.X, sh.Y), V((apex.X + outer.X) * 0.5f, (apex.Y + outer.Y) * 0.5f), 0.80f);
        Vector2 arc2 = Vector2.Lerp(V(sh.X, sh.Y), V((outer.X + lower.X) * 0.5f, (outer.Y + lower.Y) * 0.5f), 0.80f);

        Shape membrane = Slab(MaterialSlot.Armor, 0.026f, 0.006f,
            V(sh.X, sh.Y), V(spar[2].X, spar[2].Y), V(apex.X, apex.Y), arc1,
            V(outer.X, outer.Y), arc2, V(lower.X, lower.Y), V(sh.X + 0.02f, sh.Y - 0.18f))
            .Moved(At(0f, 0f, -0.02f));
        Shape wingArm = Tube(MaterialSlot.Hide, spar, [0.036f, 0.030f, 0.024f, 0.018f, 0.012f], 6);
        Shape wingClaw = Spike(MaterialSlot.Bone, 0.020f, champion ? 0.18f : elite ? 0.14f : 0.10f, 5)
            .Moved(Rot(0f, 0f, -28f) * At(apex));
        Symmetry.Pair(u, "spine.003", [membrane, wingArm, wingClaw], Id, back);

        if (elite)
        {
            Vector3[] magmaRib = [Vector3.Lerp(sh, apex, 0.45f) with { Z = 0.015f },
                Vector3.Lerp(sh, outer, 0.60f) with { Z = 0.015f }, outer with { Z = 0.015f }];
            Symmetry.Pair(u, "spine.003", [
                Tube(MaterialSlot.Energy, magmaRib, [0.020f, 0.018f, 0.012f], 6),
                Spike(MaterialSlot.Bone, 0.018f, 0.13f, 5).Moved(Rot(0f, 0f, -68f) * At(outer)),
            ], Id, back);
        }
        if (champion)
        {
            Vector3[] lowRib = [(sh + new Vector3(0.06f, -0.08f, 0.015f)),
                Vector3.Lerp(sh, lower, 0.58f) with { Z = 0.015f }, lower with { Z = 0.015f }];
            Symmetry.Pair(u, "spine.003", Tube(MaterialSlot.Lava, lowRib, [0.020f, 0.016f, 0.012f], 6), Id, back);
        }

        // Sweeping scaled dragon tail curving cleanly out behind the lower robes to screen-left.
        Matrix4x4 hips = ViewerFrame.On(u, "hips", new Vector3(0f, 0.62f, -0.10f));
        float tailLen = champion ? 1.25f : elite ? 1.12f : 1f;
        Vector3[] tail = new Curve(
            new(0f, 0f, 0f),
            new(-0.26f * tailLen, -0.22f, -0.10f),
            new(-0.50f * tailLen, -0.24f, -0.02f),
            new(-0.62f * tailLen, 0.06f * tailLen, 0.06f)).Path(7);
        u.Rigid("hips", Tube(MaterialSlot.Hide, tail,
            [0.074f, 0.064f, 0.054f, 0.044f, 0.036f, 0.028f, 0.018f], 8), hips);
        for (int k = 2; k <= 5; k += 2)
        {
            u.Rigid("hips", Spike(MaterialSlot.Bone, 0.018f, 0.095f, 5),
                Rot(0f, 0f, 22f) * At(tail[k] + new Vector3(0f, 0.032f, 0f)) * hips);
        }

        // Barbed dragon tail spade (molten-tipped on Elite/Champion).
        Vector3 tip = tail[^1];
        Vector2[] spade = [V(0f, -0.02f), V(-0.09f, 0.07f), V(-0.02f, 0.22f), V(0.08f, 0.07f)];
        u.Rigid("hips", Slab(elite ? MaterialSlot.Trim : MaterialSlot.Armor, 0.034f, 0.006f, spade),
            Rot(0f, 0f, 16f) * At(tip) * hips);
        if (elite)
        {
            u.Rigid("hips", Ball(MaterialSlot.Lava, champion ? 0.056f : 0.042f, 8),
                At(tip + new Vector3(-0.01f, 0.09f, 0.025f)) * hips);
        }
        if (champion)
        {
            u.Rigid("hips", Flame(MaterialSlot.Energy, tip + new Vector3(-0.02f, 0.14f, 0.02f),
                new Vector3(-0.35f, 1f, 0.06f), Vector3.UnitZ, 0.24f, 0.056f), hips);
        }
    }

    private static void AttachWyrmkinClawedHands(UnitBuild u, bool elite, bool champion)
    {
        float len = champion ? 0.082f : elite ? 0.072f : 0.062f;
        foreach (string side in new[] { ".R", ".L" })
        {
            string hand = "hand" + side;
            int idx = u.Rig[hand];
            Vector3 origin = Vector3.Lerp(u.Rig.Head[idx], u.Rig.Tail[idx], 0.65f);
            Matrix4x4 hFrame = LimbFrame.Square(u, hand, origin, ScreenPlane.Toward(u), Vector3.UnitY);
            float sx = side == ".R" ? -1f : 1f;
            foreach (float dy in new[] { -0.022f, 0f, 0.022f })
            {
                u.Rigid(hand, Spike(MaterialSlot.Bone, 0.012f, len, 4),
                    Rot(105f, 0f, sx * 14f) * At(sx * 0.022f, dy, 0.024f) * hFrame);
            }
        }
    }

    private static void AttachWyrmkinHead(UnitBuild u, bool elite, bool champion)
    {
        float g = champion ? 1.14f : elite ? 1.08f : 1.03f;
        Matrix4x4 head = ViewerFrame.On(u, "head", new Vector3(0f, 1.71f, 0.02f));

        // Unmistakable elongated reptilian dragon skull & flared cheek frills (no generic human hood/helm).
        Vector2[] skullWedge =
        [
            V(-0.155f * g, 0.065f * g), V(-0.105f * g, 0.150f * g), V(0f, 0.168f * g),
            V(0.105f * g, 0.150f * g), V(0.155f * g, 0.065f * g), V(0.125f * g, -0.045f * g),
            V(0.082f * g, -0.092f * g), V(-0.082f * g, -0.092f * g), V(-0.125f * g, -0.045f * g),
        ];
        u.Rigid("head", Slab(MaterialSlot.Hide, 0.21f * g, 0.020f, skullWedge), head);

        // Fierce V-slanted dark draconic brow ridges + swept pointed scaly cheek-fins (keeps gold eyes popping).
        MaterialSlot browSlot = elite ? MaterialSlot.Plate : MaterialSlot.Armor;
        Symmetry.Pair(u, "head", [
            Slab(browSlot, 0.135f * g, 0.012f,
                V(0.012f * g, 0.070f * g), V(0.170f * g, 0.138f * g),
                V(0.182f * g, 0.068f * g), V(0.024f * g, 0.042f * g))
                .Moved(At(0f, 0.008f * g, 0.066f * g)),
            Spike(MaterialSlot.Armor, 0.042f * g, 0.165f * g, 5)
                .Moved(Rot(-12f, 0f, -66f) * At(0.125f * g, 0.018f * g, 0.01f)),
            Spike(MaterialSlot.Bone, 0.020f * g, (elite ? 0.15f : 0.11f) * g, 5)
                .Moved(Rot(-10f, 0f, -82f) * At(0.135f * g, -0.028f * g, 0.02f)),
        ], Id, head);

        // Deep dark eye trench + fierce slanted fiery-gold dragon eyes.
        u.Rigid("head", Box(MaterialSlot.Abyss, 0.205f * g, 0.078f * g, 0.095f * g, 0.010f),
            At(0f, 0.032f * g, 0.114f * g) * head);
        Matrix4x4 eyeAt = At(0f, 0.034f * g, 0.165f * g) * head;
        u.With(Faces.DreadwyrmEyes(eyeAt.Translation, Vector3.TransformNormal(Vector3.UnitZ, head))
            with { Seat = Seat.On("head") });

        // Protruding dark-scaled dragon snout, deep ember maw, crisp white fangs, and pointed lower jaw.
        Vector2[] upperSnout =
        [
            V(-0.118f * g, -0.012f * g), V(-0.068f * g, 0.016f * g), V(0.068f * g, 0.016f * g),
            V(0.118f * g, -0.012f * g), V(0.092f * g, -0.056f * g), V(-0.092f * g, -0.056f * g),
        ];
        u.Rigid("head", Slab(MaterialSlot.Hide, 0.19f * g, 0.014f, upperSnout),
            At(0f, -0.014f * g, 0.132f * g) * head);
        u.Rigid("head", Box(MaterialSlot.Armor, 0.048f * g, 0.026f * g, 0.165f * g, 0.007f),
            Rot(10f, 0f, 0f) * At(0f, -0.006f * g, 0.162f * g) * head);
        Symmetry.Pair(u, "head", Ball(MaterialSlot.Abyss, 0.016f * g, 0.012f * g, 0.016f * g, 6, 4)
            .Moved(At(0.044f * g, -0.030f * g, 0.226f * g)), Id, head);

        u.Rigid("head", Box(MaterialSlot.Abyss, 0.150f * g, 0.090f * g, 0.135f * g, 0.010f),
            At(0f, -0.086f * g, 0.114f * g) * head);
        u.Rigid("head", Ball(MaterialSlot.Energy,
            (champion ? 0.054f : 0.042f) * g, 0.036f * g, 0.060f * g, 8, 5),
            At(0f, -0.088f * g, 0.150f * g) * head);

        Vector2[] lowerJaw =
        [
            V(-0.100f * g, -0.116f * g), V(0.100f * g, -0.116f * g),
            V(0.060f * g, -0.172f * g), V(-0.060f * g, -0.172f * g),
        ];
        u.Rigid("head", Slab(MaterialSlot.Hide, 0.155f * g, 0.012f, lowerJaw),
            Rot(12f) * At(0f, 0f, 0.122f * g) * head);
        Symmetry.Pair(u, "head", [
            Spike(MaterialSlot.Bone, 0.020f * g, 0.076f * g, 5)
                .Moved(Rot(176f, 0f, -8f) * At(0.066f * g, -0.046f * g, 0.210f * g)),
            Spike(MaterialSlot.Bone, 0.016f * g, 0.062f * g, 5)
                .Moved(Rot(12f, 0f, 6f) * At(0.048f * g, -0.128f * g, 0.192f * g)),
        ], Id, head);

        // Sweeping outward-curved dragon horns (angled dramatically back & wide, not straight sticks).
        float h = champion ? 1.38f : elite ? 1.18f : 1f;
        Vector3[] horn = new Curve(
            new(0.085f * g, 0.085f * g, -0.01f),
            new(0.20f * h, 0.15f * h, -0.06f),
            new(0.32f * h, 0.27f * h, -0.12f),
            new(0.26f * h, 0.39f * h, -0.12f)).Path(5);
        Symmetry.Pair(u, "head", Tube(MaterialSlot.Bone, horn,
            [0.036f, 0.030f, 0.022f, 0.015f, 0.008f], 7), Id, head);

        if (champion)
        {
            // Raised draconic ember crest crown seated cleanly above the brow (clear of the staff).
            Vector2[] crestCrown = [V(-0.14f, 0f), V(-0.18f, 0.16f), V(-0.07f, 0.10f), V(0f, 0.30f),
                V(0.07f, 0.10f), V(0.18f, 0.16f), V(0.14f, 0f)];
            u.Rigid("head", Slab(MaterialSlot.Trim, 0.044f, 0.010f, crestCrown),
                At(0f, 0.125f * g, -0.01f) * head);
            u.Rigid("head", Flame(MaterialSlot.Energy, new Vector3(0f, 0.26f * g, -0.02f),
                new Vector3(0f, 1f, -0.12f), Vector3.UnitZ, 0.24f, 0.062f), head);
        }
    }

    private static void AttachWyrmkinPyrolance(UnitBuild u, bool elite, bool champion)
    {
        // Tall dragon-claw crucible staff gripped in hand.L, angled slightly out for crisp silhouette separation.
        Vector3 aim = Vector3.Normalize(new Vector3(champion ? 0.20f : 0.14f, 1f, 0.08f));
        Matrix4x4 fist = Hands.Grip(u, "hand.L", aim);
        Matrix4x4.Invert(fist, out Matrix4x4 toFist);
        Vector3 grip = StanceSpace.Posed(u, "hand.L", fist.Translation);
        Vector3 foot = grip - (aim * (grip.Y / aim.Y));
        float Along(Vector3 stance) => Vector3.Transform(StanceSpace.Unposed(u, "hand.L", stance), toFist).Y;
        float below = Along(foot);
        float top = Along(foot + (aim * (champion ? 1.88f : elite ? 1.76f : 1.66f)));

        float[] ys = [below, -0.07f, -0.055f, 0.055f, 0.07f, top];
        float[] rs = [0.024f, 0.024f, 0.015f, 0.015f, 0.026f, 0.030f];
        u.Rigid("hand.L", Tube(MaterialSlot.Gunmetal, [.. ys.Select(y => new Vector3(0f, y, 0f))], rs, 8), fist);
        u.Rigid("hand.L", Cyl(MaterialSlot.Trim, 0.044f, 0.055f, 8), At(0f, top - 0.02f, 0f) * fist);

        Matrix4x4 head = LimbFrame.Square(u, "hand.L", Vector3.Transform(new Vector3(0f, top, 0f), fist),
            ScreenPlane.Toward(u), aim);
        AttachWyrmkinCrucibleHead(u, head, elite, champion);
    }

    private static void AttachWyrmkinCrucibleHead(UnitBuild u, Matrix4x4 head, bool elite, bool champion)
    {
        float orbR = champion ? 0.095f : elite ? 0.080f : 0.068f;
        u.Rigid("hand.L", Ball(MaterialSlot.Lava, orbR, 10), At(0f, 0.13f, 0f) * head);
        // Sweeping dragon-claw talons gripping the blazing fire orb.
        Symmetry.Pair(u, "hand.L", [
            Tube(MaterialSlot.Bone,
                [new(0.03f, 0.0f, 0f), new(orbR * 1.55f, 0.09f, 0.02f), new(orbR * 1.15f, 0.25f, 0.03f)],
                [0.026f, 0.022f, 0.010f], 6),
            Tube(MaterialSlot.Trim,
                [new(0.02f, 0.02f, -0.02f), new(orbR * 1.25f, 0.14f, -0.02f), new(orbR * 0.72f, 0.27f, 0f)],
                [0.022f, 0.018f, 0.008f], 6),
        ], Id, head);
        float bladeH = champion ? 0.44f : elite ? 0.36f : 0.30f;
        float bladeW = champion ? 0.11f : elite ? 0.088f : 0.072f;
        Vector2[] spear = [V(0f, 0.19f), V(bladeW, 0.29f), V(0f, 0.19f + bladeH), V(-bladeW, 0.29f)];
        u.Rigid("hand.L", Slab(MaterialSlot.Energy, 0.024f, 0.006f, spear), head);
        if (elite)
        {
            Shape dragonWingBlade = Slab(MaterialSlot.Armor, 0.024f, 0.006f,
                V(orbR * 1.15f, 0.04f), V(orbR * 2.65f, 0.18f), V(orbR * 2.10f, 0.34f), V(orbR * 1.05f, 0.22f));
            Symmetry.Pair(u, "hand.L", dragonWingBlade, Id, head);
        }
        if (champion)
        {
            Symmetry.Pair(u, "hand.L", Flame(MaterialSlot.Energy, new Vector3(orbR * 1.9f, 0.25f, 0f),
                new Vector3(0.35f, 1f, 0f), Vector3.UnitZ, 0.26f, 0.056f), Id, head);
        }
    }
}
