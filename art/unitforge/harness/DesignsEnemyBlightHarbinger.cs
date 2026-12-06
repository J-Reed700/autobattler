using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// Blighted Eclipse Harbinger (<c>enemy_blight_harbinger</c>): a tall hovering eclipsed bone-herald floating in a
/// tattered obsidian-and-gold split robe above hidden legs, with a skeletal herald skull inside a high eclipse hood,
/// a shattered blackened sun-halo behind the head, and both hands outstretched symmetrically cradling twin glowing
/// emerald and toxic-gold blight orbs. Elite adds bone-and-verdigris winged shoulder mantles, a gilded rib cuirass,
/// orbiting bone rings around the blight orbs, and wider shattered sun-rays; Champion adds sweeping lower mantle
/// panels, a towering fractured double eclipse corona with emerald spikes, and blazing twin blight orbs.
/// </summary>
public static partial class Designs
{
    private static UnitBuild EnemyBlightHarbinger(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        float girth = elite ? 1.06f : 1f;
        var u = StyleBlightEclipse(new UnitBuild(Ual, UnitFaction.Eclipse))
            .Standing("Spell_Simple_Idle_Loop", 0.3f)
            .Body([
                "head", "thigh.L", "thigh.R", "shin.L", "shin.R", "foot.L", "foot.R", "toe.L", "toe.R",
                .. Hands.Of("hand.L"), .. Hands.Of("hand.R"),
            ], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Abyss, "neck")
            .Bones(0.92f * girth, 1.06f, "spine.001", "spine.002", "spine.003")
            .Bones(0.96f * girth, 1.04f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Scaled(1.06f * tier.Size());

        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 12f, headOn: true);
        u.Lifted(u.Lift + 0.14f);
        BlightHarbingerPose(u);
        AttachBlightHarbingerBody(u, elite, champion);
        AttachBlightHarbingerOrbsAndHalo(u, elite, champion);
        return u;
    }

    private static void BlightHarbingerPose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Vector3 chest = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) * 0.5f;
        Vector3 toward = ScreenPlane.Toward(u);
        foreach (float side in new[] { 1f, -1f })
        {
            string arm = side > 0f ? ".L" : ".R";
            Vector3 sh = Limbs.Head(u, "upper_arm" + arm);
            float lift = ScreenPlane.Lift(u, sh - chest);
            // Lower the wrist slightly so the cupped skeletal hand sits clearly UNDERNEATH each hovering blight orb.
            Vector3 wrist = sh + ScreenPlane.Mirrored(u, side, 0.44f, -0.22f + lift) + (toward * 0.24f);
            Limbs.Reach(u, arm, wrist, ScreenPlane.Mirrored(u, side, 0.42f, -0.78f));
            Hands.Curl(u, "hand" + arm, 35f);
            Limbs.Aim(u, "hand" + arm, ScreenPlane.Mirrored(u, side, 0.48f, -0.08f) + (toward * 0.65f));
        }
    }

    private static void AttachBlightHarbingerBody(UnitBuild u, bool elite, bool champion)
    {
        Seat skull = Seat.On("head").Resized(new Vector3(0f, 1.66f, 0.02f), 0.94f);
        u.With(
            new Hood { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim },
            new SkullHead { Seat = skull, Material = MaterialSlot.Bone },
            Faces.Skull("#74ff4a", "#e8ffbe") with { Seat = skull },
            new SplitRobe
            {
                Solar = MaterialSlot.Cloth, Umbral = MaterialSlot.Armor,
                SolarTrim = MaterialSlot.Trim, UmbralTrim = MaterialSlot.Gold,
                Sash = MaterialSlot.Abyss, Top = 1.08f, Armoured = false,
            },
            new Bodice { Plate = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Point = elite ? 0.14f : 0.08f },
            new HighCollar
            {
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Trim,
                Height = champion ? 1.64f : elite ? 1.58f : 1.52f, Flare = 1.12f,
            });
        // Skeletal bone ribcage bars standing proud across the obsidian chest.
        Matrix4x4 chest = Symmetry.ChestFrame(u, 1.24f, 0.135f);
        u.Rigid("spine.003", Box(MaterialSlot.Bone, 0.036f, 0.24f, 0.030f, 0.006f), chest);
        for (int k = 0; k < 3; k++)
        {
            float y = 0.08f - (k * 0.08f), w = 0.12f - (k * 0.015f);
            Symmetry.Pair(u, "spine.003", Box(MaterialSlot.Bone, w, 0.028f, 0.028f, 0.006f),
                Rot(0f, 0f, -10f) * At(0.02f + (w * 0.5f), y, 0f), chest);
        }
        if (!elite) return;
        Matrix4x4 shFrame = Symmetry.ChestFrame(u, 1.48f, -0.02f);
        float ws = champion ? 1.28f : 1.05f;
        Vector2[] wing = [V(0.14f, -0.04f), V(0.36f * ws, 0.08f), V(0.44f * ws, 0.26f * ws), V(0.24f * ws, 0.16f * ws),
            V(0.14f, 0.08f)];
        Symmetry.Pair(u, "spine.003", [
            Slab(MaterialSlot.Armor, 0.048f, 0.010f, wing),
            Dome(MaterialSlot.Bone, 0.12f, 0.095f, seg: 12, lip: 0.018f).Moved(Rot(0f, 0f, -16f) * At(0.22f, 0.01f, 0.01f)),
        ], Id, shFrame);
        if (!champion) return;
        u.With(new Cape
        {
            Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Collar = false,
            Hem = 0.24f, Torn = true, Flare = 1.88f, Panels = 2,
        });
    }

    private static void AttachBlightHarbingerOrbsAndHalo(UnitBuild u, bool elite, bool champion)
    {
        float orbR = champion ? 0.125f : elite ? 0.108f : 0.090f;
        Vector3 across = ScreenPlane.Across(u), toward = ScreenPlane.Toward(u);
        foreach (float side in new[] { 1f, -1f })
        {
            string hand = side > 0f ? "hand.L" : "hand.R";
            MaterialSlot orbSlot = side > 0f ? MaterialSlot.Energy : MaterialSlot.Crystal;
            // Build a viewer-aligned upright frame anchored cleanly at the wrist so the cupped skeletal hand
            // sits unmistakably UNDERNEATH each hovering blight orb across all 3 tiers.
            Vector3 wristPos = StanceSpace.Posed(u, hand, u.Rig.Head[u.Rig[hand]]);
            Vector3 palmPos = wristPos + (across * (side * (orbR * 0.52f))) + new Vector3(0f, -0.025f, 0f) + (toward * 0.02f);
            var world = new Matrix4x4(
                across.X, across.Y, across.Z, 0f,
                0f, 1f, 0f, 0f,
                toward.X, toward.Y, toward.Z, 0f,
                palmPos.X, palmPos.Y, palmPos.Z, 1f);
            Matrix4x4 cradle = StanceSpace.Unposed(u, hand, world);

            // Flared gold-and-bone robe sleeve cuff enclosing the wrist cleanly behind the cupped hand.
            u.Rigid(hand, Cyl(MaterialSlot.Cloth, 0.056f, 0.068f, 10),
                Rot(0f, 0f, 90f) * At(-side * (orbR * 0.92f), 0.015f, -0.02f) * cradle);
            u.Rigid(hand, Cyl(MaterialSlot.Trim, 0.058f, 0.028f, 10),
                Rot(0f, 0f, 90f) * At(-side * (orbR * 0.64f), 0.012f, -0.015f) * cradle);
            // Skeletal wrist stem + cupped crescent bone palm directly under the orb + dark Abyss shadow liner
            // separating the pale bone hand cleanly from the bright green orb above it.
            u.Rigid(hand, Box(MaterialSlot.Bone, orbR * 0.62f, 0.036f, 0.044f, 0.012f),
                At(-side * (orbR * 0.36f), -0.008f, -0.005f) * cradle);
            u.Rigid(hand, Box(MaterialSlot.Bone, orbR * 1.48f, 0.042f, orbR * 0.86f, 0.016f),
                At(0f, -0.022f, 0.012f) * cradle);
            u.Rigid(hand, Box(MaterialSlot.Abyss, orbR * 1.18f, 0.022f, orbR * 0.64f, 0.008f),
                At(0f, 0.012f, 0.014f) * cradle);
            // Four widely spaced upturned curved skeletal claw fingers cradling the lower hemisphere of the orb.
            foreach (float fx in new[] { -1.04f, -0.38f, 0.38f, 1.04f })
            {
                bool outer = MathF.Abs(fx) > 0.7f;
                float x0 = fx * orbR * 0.62f;
                float x1 = fx * orbR * (outer ? 1.24f : 0.96f);
                float zOff = (outer ? 0.22f : 0.68f) * orbR;
                float tipY = orbR * (outer ? 0.92f : 0.56f);
                Vector3[] finger =
                [
                    new(x0, -0.024f, zOff * 0.40f),
                    new(x1, tipY * 0.48f, zOff * 0.92f),
                    new(x1 * (outer ? 0.90f : 0.94f), tipY, zOff * 0.74f),
                ];
                u.Rigid(hand, Tube(MaterialSlot.Bone, finger, [0.020f, 0.016f, 0.010f], 6), cradle);
            }

            // Glowing blight orb hovering cleanly ABOVE and INSIDE the cupped skeletal fingers (zero rods crossing it!).
            Matrix4x4 orbFrame = At(0f, orbR * 1.18f, 0.005f) * cradle;
            u.Rigid(hand, Ball(orbSlot, orbR, 12), orbFrame);
            if (elite && !champion)
            {
                // Subtle floating emerald energy wisp rising cleanly from the TOP of each Elite orb.
                u.Rigid(hand, Flame(orbSlot, new Vector3(0f, orbR * 0.72f, 0f), new Vector3(side * 0.14f, 1f, 0f),
                    Vector3.UnitZ, 0.14f, 0.044f), orbFrame);
            }
            if (champion)
            {
                // Blazing Champion blight flame rising from the top of the orb + slender bone-gold crescent ABOVE/BEHIND it.
                u.Rigid(hand, Flame(orbSlot, new Vector3(0f, orbR * 0.65f, 0f), new Vector3(side * 0.18f, 1f, 0f),
                    Vector3.UnitZ, 0.25f, 0.062f), orbFrame);
                Vector3[] crownArc = [.. Enumerable.Range(0, 9).Select(k =>
                {
                    float a = (0.18f + (0.64f * k / 8f)) * MathF.PI, r = orbR * 1.38f;
                    return new Vector3(r * MathF.Cos(a), r * MathF.Sin(a), -orbR * 0.45f);
                })];
                u.Rigid(hand, Tube(MaterialSlot.Trim, crownArc, 0.016f, 6), orbFrame);
            }
        }
        AttachBrokenSunHalo(u, elite, champion);
    }

    /// <summary>Shattered blackened sun-halo behind the head with jagged offset rays and toxic-emerald fissure rim.</summary>
    private static void AttachBrokenSunHalo(UnitBuild u, bool elite, bool champion)
    {
        Matrix4x4 frame = ViewerFrame.On(u, "head", new Vector3(0f, 1.78f, 0f), 0.22f);
        float r = champion ? 0.30f : elite ? 0.25f : 0.21f;
        // Two fractured blackened eclipse halves with a glowing toxic crack line between them.
        Vector2[] leftHalf = [V(-0.02f, -r), V(-r * 0.72f, -r * 0.70f), V(-r, 0f), V(-r * 0.72f, r * 0.72f),
            V(-0.02f, r), V(-0.05f, 0.04f)];
        Vector2[] rightHalf = [V(0.02f, -r * 0.94f), V(0.05f, -0.02f), V(0.02f, r * 0.94f),
            V(r * 0.72f, r * 0.68f), V(r, 0.04f), V(r * 0.72f, -r * 0.68f)];
        u.Rigid("head", Slab(MaterialSlot.Abyss, 0.020f, 0.004f, leftHalf), frame);
        u.Rigid("head", Slab(MaterialSlot.Abyss, 0.020f, 0.004f, rightHalf), frame);
        u.Rigid("head", Box(MaterialSlot.Energy, 0.032f, r * 1.85f, 0.024f, 0.004f), Rot(0f, 0f, -8f) * frame);
        int rays = champion ? 10 : elite ? 8 : 6;
        for (int k = 0; k < rays; k++)
        {
            if (k == 2 && !champion) continue; // Missing shattered ray gap for broken silhouette.
            float a = (MathF.Tau * k / rays) + 0.18f;
            float len = (k % 2 == 0 ? 0.16f : 0.11f) * (champion ? 1.32f : elite ? 1.14f : 1f);
            MaterialSlot slot = k % 2 == 0 ? MaterialSlot.Trim : MaterialSlot.Bone;
            Shape ray = Slab(slot, 0.016f, 0.003f, V(-0.038f, 0f), V(0.038f, 0f), V(0.010f, len), V(-0.010f, len));
            u.Rigid("head", ray.Moved(Matrix4x4.CreateRotationZ(a - (MathF.PI / 2f)) * At((r - 0.01f) * MathF.Cos(a),
                (r - 0.01f) * MathF.Sin(a), -0.004f)), frame);
        }
    }
}
