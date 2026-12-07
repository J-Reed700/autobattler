using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Void Stalker (<c>nether_void_stalker</c>): a chitinous Act 5 Void Dimension mantis-scorpion rift predator on
/// <see cref="InsectRig"/>. Escalates cleanly from a sleek dark-obsidian mantis-stalker with glowing scythes and
/// barbed tail (Standard), to a horned rift-reaper with raised armored scorpion tail, swept dorsal crest, and
/// twin-edged glowing scythes (Elite), to an Abyssal Mantis-Scorpion Apex (Champion) crowned with bold swept-back
/// bone horns, huge forward-sweeping rift-scythes, sleek dark dorsal fins, six crisp obsidian spider legs, and a
/// towering wide-arched scorpion tail cradling a glowing overhead crescent singularity stinger.
/// </summary>
public static partial class Designs
{
    private static InsectPlan VoidStalkerPlan => new()
    {
        Height = 0.44f,
        Tail = -0.94f,
        Waist = -0.14f,
        Chest = 0.08f,
        Neck = 0.58f,
        Snout = 0.90f,
        Span = 0.16f,
        Pairs = [(0.34f, 34f), (-0.02f, 16f), (-0.30f, -36f)],
        Knee = V(0.42f, 0.70f),
        Ankle = V(0.66f, 0.28f),
        Toe = V(0.78f, 0f),
        Brow = new Vector3(0.08f, 0.50f, 0.74f),
        Feeler = new Vector3(0.14f, 0.78f, 0.82f),
    };

    private static UnitBuild NetherVoidStalker(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        var magRamp = new RampStyle(3, 0.24f, 0.02f, 6f, 1.32f);
        var cyanRamp = new RampStyle(3, 0.24f, 0.02f, 5f, 1.28f);
        var u = new UnitBuild(new InsectRig(VoidStalkerPlan), UnitFaction.Void)
            .Standing(ProceduralRig.Idle, 0f)
            .Faced(-28f)
            .Tilt("chest", champion ? -32f : elite ? -30f : -28f)
            .Tilt("head", champion ? 28f : elite ? 26f : 24f)
            .Style(MaterialSlot.Gunmetal, TwoTone.Of("#130d24", 0.10f, 0.04f))
            .Style(MaterialSlot.Hide, TwoTone.Of("#24153e", 0.10f, 0.05f))
            .Style(MaterialSlot.Armor, TwoTone.Of("#462872", 0.11f, 0.05f))
            .Style(MaterialSlot.Plate, TwoTone.Of("#7f56b4", 0.10f, 0.05f))
            .Style(MaterialSlot.Bone, TwoTone.Of("#e8e0f6", 0.10f, 0.04f))
            .Style(MaterialSlot.Trim, TwoTone.Of("#b45cff", 0.12f, 0.05f))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#05020b")))
            .Style(MaterialSlot.Energy, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#f01e84"), magRamp), 0f, 1f, true))
            .Style(MaterialSlot.Crystal, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#38ecff"), cyanRamp), 0f, 1f, true))
            .Glow(Rgb.FromHex("#ff2e93"))
            .Backdropped(Rgb.FromHex("#10071b"))
            .Scaled(0.90f * tier.Size());

        AttachVoidStalkerLegs(u, elite, champion);
        AttachVoidStalkerCarapace(u, elite, champion);
        AttachVoidStalkerTail(u, elite, champion);
        AttachVoidStalkerHead(u, elite, champion);
        AttachVoidStalkerScythes(u, elite, champion);
        AttachVoidStalkerDorsalCrest(u, elite, champion);
        return u;
    }

    private static void AttachVoidStalkerLegs(UnitBuild u, bool elite, bool champion)
    {
        float g = champion ? 1.10f : elite ? 1.05f : 1f;
        for (int k = 3; k <= 6; k++)
        {
            string thigh = LegBones.Thigh(k), shin = LegBones.Shin(k), foot = LegBones.Foot(k);
            AttachOneSpiderLeg(u, thigh, shin, foot,
                [u.Rig.Head[u.Rig[thigh]], u.Rig.Head[u.Rig[shin]], u.Rig.Head[u.Rig[foot]], u.Rig.Tail[u.Rig[foot]]],
                g, elite);
        }

        // Front-flank grounded spider leg pair anchoring the anterior thorax (6 crisp legs total).
        foreach (float side in (float[])[1f, -1f])
        {
            float kneeY = side > 0f ? 0.62f : 0.52f;
            AttachOneSpiderLeg(u, "body", "body", "body", [
                new(0.16f * side, 0.44f, 0.08f), new(0.52f * side, kneeY, 0.34f),
                new(0.70f * side, 0.24f, 0.46f), new(0.82f * side, 0f, 0.52f),
            ], g * 0.96f, elite);
        }
    }

    private static void AttachOneSpiderLeg(
        UnitBuild u, string thigh, string shin, string foot, Vector3[] j, float g, bool elite)
    {
        Vector3 hip = j[0], knee = j[1], ankle = j[2], toe = j[3];
        Vector3 tDir = Vector3.Normalize(knee - hip);
        Vector3 sDir = Vector3.Normalize(ankle - knee);
        Vector3 guardDir = Vector3.Normalize(tDir - sDir + new Vector3(0f, 0.72f, 0f));

        u.Rigid(thigh, Tube(MaterialSlot.Gunmetal, [hip, Vector3.Lerp(hip, knee, 0.55f), knee],
            [0.044f * g, 0.054f * g, 0.040f * g], 7), Id);
        u.Rigid(shin, Ball(MaterialSlot.Armor, 0.046f * g, 7), At(knee));
        // Sculpted angled obsidian-to-violet knee-guard hood (no noisy glowing knee orbs).
        u.Rigid(shin, Tube(elite ? MaterialSlot.Plate : MaterialSlot.Armor,
            [Vector3.Lerp(hip, knee, 0.68f) + new Vector3(0f, 0.022f, 0f),
                knee + (guardDir * (0.028f * g)), knee + (guardDir * (0.088f * g))],
            [0.022f * g, 0.032f * g, 0.009f], 5), Id);

        u.Rigid(shin, Tube(MaterialSlot.Gunmetal, [knee, Vector3.Lerp(knee, ankle, 0.55f), ankle],
            [0.042f * g, 0.034f * g, 0.026f * g], 7), Id);

        // Graceful curved obsidian-to-violet arachnid claw/talon foot instead of a blunt peg.
        Vector3 outXZ = new(toe.X - ankle.X, 0f, toe.Z - ankle.Z);
        Vector3 outDir = outXZ.LengthSquared() > 0.0001f ? Vector3.Normalize(outXZ) : new Vector3(MathF.Sign(toe.X), 0f, 0f);
        Vector3 midFoot = Vector3.Lerp(ankle, toe, 0.56f) + (outDir * 0.016f);
        Vector3 clawTip = toe + (outDir * (0.036f * g));
        u.Rigid(foot, Tube(MaterialSlot.Armor, [ankle, midFoot, toe],
            [0.028f * g, 0.022f * g, 0.015f * g], 6), Id);
        u.Rigid(foot, Tube(MaterialSlot.Plate, [Vector3.Lerp(ankle, toe, 0.62f) + (outDir * 0.012f), toe, clawTip],
            [0.019f * g, 0.014f * g, 0.008f], 5), Id);

        if (!elite) return;

        u.Rigid(thigh, Tube(MaterialSlot.Armor,
            [Vector3.Lerp(hip, knee, 0.22f) + new Vector3(0f, 0.026f, 0f), knee + new Vector3(0f, 0.028f, 0f)],
            [0.028f * g, 0.022f * g], 5), Id);
        u.Rigid(shin, Tube(MaterialSlot.Armor,
            [Vector3.Lerp(knee, ankle, 0.14f) + (outDir * 0.018f), Vector3.Lerp(knee, ankle, 0.68f) + (outDir * 0.014f)],
            [0.020f * g, 0.014f * g], 5), Id);
    }

    private static void AttachVoidStalkerCarapace(UnitBuild u, bool elite, bool champion)
    {
        float g = champion ? 1.14f : elite ? 1.07f : 1f;
        Vector3[] thorax = [new(0f, 0.44f, 0f), new(0f, 0.47f, 0.22f), new(0f, 0.49f, 0.44f), new(0f, 0.47f, 0.62f)];
        u.Rigid("chest", Shape.Sweep(MaterialSlot.Hide, thorax,
            [0.102f * g, 0.156f * g, 0.164f * g, 0.092f],
            [0.096f * g, 0.136f * g, 0.144f * g, 0.084f], 12, Vector3.UnitY), Id);

        // Sculpted overlapping chitin rib-plates with subtle violet edge highlight bands.
        for (int k = 0; k < 3; k++)
        {
            float z = 0.14f + (k * 0.16f);
            float w = (0.162f + (k == 1 ? 0.022f : 0f)) * g;
            MaterialSlot plate = k == 1 ? MaterialSlot.Armor : MaterialSlot.Gunmetal;
            u.Rigid("chest", Shell(plate,
                [V(w, -0.068f), V(w * 0.90f, 0.068f)], 0.028f, 230f, new(1f, 0.86f), 90f, 12).Moved(Rot(90f)),
                At(0f, 0.48f, z));
            u.Rigid("chest", Shell(MaterialSlot.Plate,
                [V(w * 1.03f, -0.022f), V(w * 0.99f, 0.016f)], 0.014f, 195f, new(1f, 0.86f), 90f, 10).Moved(Rot(90f)),
                At(0f, 0.485f, z - 0.046f));
        }

        if (!elite) return;
        // Fine recessed glowing void seams nestled cleanly in the clefts between overlapping carapace plates.
        for (int k = 0; k < 2; k++)
        {
            float seamZ = 0.22f + (k * 0.16f);
            float seamW = (0.158f + (k == 0 ? 0.014f : 0.008f)) * g;
            MaterialSlot seamSlot = champion && k == 1 ? MaterialSlot.Crystal : MaterialSlot.Energy;
            u.Rigid("chest", Shell(seamSlot,
                [V(seamW, -0.014f), V(seamW * 0.98f, 0.014f)], 0.012f, 168f, new(1f, 0.86f), 90f, 10).Moved(Rot(90f)),
                At(0f, 0.485f, seamZ));
        }

        // Subtle sculpted layered violet-obsidian pauldron ridge on Elite & Champion (no noisy orbs or white slabs).
        u.Pair("chest", Shell(MaterialSlot.Gunmetal,
            [V(0.122f * g, -0.056f), V(0.106f * g, 0.056f)], 0.024f, 165f, new(1f, 0.80f), 70f, 10)
            .Moved(Rot(90f, 0f, -18f)), At(0.08f * g, 0.495f, 0.34f));
        u.Pair("chest", Shell(MaterialSlot.Plate,
            [V(0.118f * g, -0.032f), V(0.104f * g, 0.036f)], 0.016f, 145f, new(1f, 0.78f), 70f, 10)
            .Moved(Rot(90f, 0f, -18f)), At(0.088f * g, 0.506f, 0.345f));
    }

    private static void AttachVoidStalkerTail(UnitBuild u, bool elite, bool champion)
    {
        float g = champion ? 1.12f : elite ? 1.06f : 1f;
        // Wide, unmistakable scorpion arch leaving generous open dark sky above the thorax on Champion.
        Vector3[] abd = champion
            ? [
                new(0f, 0.44f, -0.06f), new(0f, 0.48f, -0.52f), new(0f, 0.86f, -1.00f),
                new(0f, 1.36f, -1.10f), new(0f, 1.72f, -0.80f), new(0f, 1.82f, -0.34f), new(0f, 1.76f, 0.00f),
            ]
            : elite
            ? [
                new(0f, 0.44f, -0.06f), new(0f, 0.48f, -0.46f), new(0f, 0.76f, -0.88f),
                new(0f, 1.14f, -0.98f), new(0f, 1.38f, -0.76f),
            ]
            : [
                new(0f, 0.44f, -0.06f), new(0f, 0.46f, -0.38f), new(0f, 0.60f, -0.72f), new(0f, 0.82f, -0.94f),
            ];
        float[] rx = Enumerable.Range(0, abd.Length)
            .Select(k => float.Lerp(0.112f, 0.044f, k / (float)(abd.Length - 1)) * g).ToArray();
        u.Rigid("abdomen", Shape.Sweep(MaterialSlot.Gunmetal, abd, rx, rx.Select(r => r * 0.90f).ToArray(), 12, Vector3.UnitY), Id);

        // Sculpted overlapping angled chitin tail-plates aligned along each segment's tangent.
        for (int k = 0; k < abd.Length - 1; k++)
        {
            Vector3 segDir = Vector3.Normalize(abd[k + 1] - abd[k]);
            Vector3 p = Vector3.Lerp(abd[k], abd[k + 1], 0.50f);
            float segR = float.Lerp(rx[k], rx[k + 1], 0.50f);
            float rw = segR * 1.12f;
            MaterialSlot ring = k % 2 == 0 ? MaterialSlot.Armor : MaterialSlot.Hide;
            Matrix4x4 segFrame = Matrix4x4.CreateFromQuaternion(Between(Vector3.UnitY, segDir)) * At(p);
            u.Rigid("abdomen", Ball(ring, rw, rw * 0.82f, rw * 0.96f, 10, 6), segFrame);
            // Crisp violet chitin edge-band beveling each overlapping tail segment.
            u.Rigid("abdomen", Cyl(MaterialSlot.Plate, rw * 0.96f, rw * 0.22f, 10, 0.003f),
                At(0f, rw * 0.34f, 0f) * segFrame);

            if (elite && k < abd.Length - 2)
            {
                // Fine recessed glow seam tucked snugly inside the articulation crease between tail plates.
                MaterialSlot seam = champion && k >= 3 ? MaterialSlot.Crystal : MaterialSlot.Energy;
                u.Rigid("abdomen", Ball(seam, rx[k + 1] * 0.94f, 8), At(abd[k + 1]));
            }

            if (elite && k >= 1)
            {
                // Sleek dark-violet dorsal carapace ridge spikes fanning radially off the outer arch.
                Vector3 archOut = k >= 2
                    ? Vector3.Normalize(new Vector3(0f, segDir.Z, -segDir.Y))
                    : Vector3.Normalize(new Vector3(0f, 0.84f, -0.54f));
                Vector3 spikeAim = Vector3.Normalize((archOut * 0.86f) + (segDir * 0.22f));
                Matrix4x4 spikeRot = Matrix4x4.CreateFromQuaternion(Between(Vector3.UnitY, spikeAim));
                u.Rigid("abdomen", Spike(MaterialSlot.Plate, 0.023f, 0.125f * g, 5),
                    spikeRot * At(p + (archOut * (rw * 0.64f))));
            }
        }

        AttachVoidStalkerStinger(u, abd[^1], Vector3.Normalize(abd[^1] - abd[^2]), g, elite, champion);
    }

    private static void AttachVoidStalkerStinger(UnitBuild u, Vector3 tip, Vector3 tipDir, float g, bool elite, bool champion)
    {
        if (!champion)
        {
            float pitch = elite ? 42f : -42f;
            u.Rigid("abdomen", Ball(MaterialSlot.Armor, 0.056f * g, 8), At(tip));
            u.Rigid("abdomen", Cyl(MaterialSlot.Plate, 0.054f * g, 0.026f, 8, 0.003f),
                Matrix4x4.CreateFromQuaternion(Between(Vector3.UnitY, tipDir)) * At(tip - (tipDir * 0.024f)));
            u.Rigid("abdomen", Spike(MaterialSlot.Bone, 0.036f * g, elite ? 0.31f : 0.21f, 5)
                .Moved(Rot(pitch)), At(tip));
            if (elite)
            {
                u.Rigid("abdomen", Spike(MaterialSlot.Energy, 0.022f, 0.25f, 5)
                    .Moved(Rot(pitch) * At(0f, 0.02f, 0.032f)), At(tip));
            }
            return;
        }

        // Champion: ONE lethal overhead glowing magenta-and-cyan crescent scorpion stinger poised well clear of horns.
        Matrix4x4 stinger = Rot(100f, 0f, 0f) * At(tip);
        u.Rigid("abdomen", Ball(MaterialSlot.Armor, 0.072f, 8), At(tip));
        u.Rigid("abdomen", Cyl(MaterialSlot.Plate, 0.068f, 0.030f, 8, 0.003f),
            Matrix4x4.CreateFromQuaternion(Between(Vector3.UnitY, tipDir)) * At(tip - (tipDir * 0.032f)));
        Vector2[] darkSpine =
        [
            V(-0.04f, -0.02f), V(0.08f, 0.06f), V(0.15f, 0.24f), V(0.10f, 0.46f),
            V(-0.12f, 0.67f), V(0.01f, 0.42f), V(0.04f, 0.20f), V(-0.06f, 0.04f),
        ];
        Vector2[] plateBevel =
        [
            V(0.02f, 0.08f), V(0.10f, 0.24f), V(0.07f, 0.44f), V(-0.04f, 0.56f),
            V(0.03f, 0.40f), V(0.06f, 0.22f),
        ];
        Vector2[] magEdge =
        [
            V(0.02f, 0.08f), V(0.10f, 0.24f), V(0.05f, 0.44f), V(-0.14f, 0.69f),
            V(-0.04f, 0.40f), V(-0.01f, 0.20f),
        ];
        Vector2[] cyanSpine =
        [
            V(0.07f, 0.06f), V(0.17f, 0.24f), V(0.12f, 0.48f), V(-0.09f, 0.66f),
            V(0.06f, 0.44f), V(0.10f, 0.24f),
        ];
        // Faceted diamond venom-core crystal nestled cleanly into the stinger socket instead of a round blob.
        Vector2[] venomSocket = [V(0.03f, 0.11f), V(0.10f, 0.21f), V(0.04f, 0.32f), V(-0.02f, 0.21f)];
        Vector2[] venomCrystal = [V(0.035f, 0.13f), V(0.092f, 0.21f), V(0.040f, 0.30f), V(-0.008f, 0.21f)];
        u.Rigid("abdomen", Slab(MaterialSlot.Gunmetal, 0.040f, 0.007f, darkSpine).Moved(Rot(0f, -90f, 0f)), stinger);
        u.Rigid("abdomen", Slab(MaterialSlot.Plate, 0.045f, 0.004f, plateBevel).Moved(Rot(0f, -90f, 0f)), stinger);
        u.Rigid("abdomen", Slab(MaterialSlot.Energy, 0.032f, 0.005f, magEdge).Moved(Rot(0f, -90f, 0f)), stinger);
        u.Rigid("abdomen", Slab(MaterialSlot.Crystal, 0.030f, 0.004f, cyanSpine).Moved(Rot(0f, -90f, 0f)), stinger);
        u.Rigid("abdomen", Slab(MaterialSlot.Abyss, 0.054f, 0.005f, venomSocket).Moved(Rot(0f, -90f, 0f)), stinger);
        u.Rigid("abdomen", Slab(MaterialSlot.Crystal, 0.062f, 0.005f, venomCrystal).Moved(Rot(0f, -90f, 0f)), stinger);
        u.Rigid("abdomen", Ball(MaterialSlot.Bone, 0.020f, 6), At(0f, 0.22f, 0.036f) * stinger);
    }

    private static void AttachVoidStalkerHead(UnitBuild u, bool elite, bool champion)
    {
        float g = champion ? 1.20f : elite ? 1.10f : 1.02f;
        Vector3[] skull = [new(0f, 0.54f, 0.46f), new(0f, 0.52f, 0.68f), new(0f, 0.47f, 0.90f), new(0f, 0.42f, 1.06f)];
        u.Rigid("head", Shape.Sweep(MaterialSlot.Gunmetal, skull,
            [0.094f * g, 0.144f * g, 0.106f * g, 0.044f],
            [0.072f * g, 0.096f * g, 0.072f * g, 0.036f], 10, Vector3.UnitY), Id);

        // Sleek swept xenomorph crown-ridge with sculpted dorsal bevel trim.
        float crestLen = champion ? 0.48f : elite ? 0.38f : 0.28f;
        Vector2[] crest = [V(-0.04f, 0f), V(0.22f, 0.01f), V(0.08f, 0.13f), V(-crestLen, 0.22f * g), V(-crestLen * 0.56f, 0.06f)];
        u.Rigid("head", Slab(MaterialSlot.Armor, 0.072f * g, 0.012f, crest).Moved(Rot(0f, -90f, 0f)), At(0f, 0.53f, 0.74f));
        u.Rigid("head", Tube(MaterialSlot.Plate,
            [new(0f, 0.54f, 0.94f), new(0f, 0.65f, 0.80f), new(0f, 0.53f + (0.21f * g), 0.74f - (crestLen * 0.96f))],
            [0.016f, 0.022f, 0.011f], 5), Id);

        // Sharper sculpted brow-crest & cheekbone bevel framing the fierce recessed eye socket.
        Vector3[] browRidge = [new(0.040f * g, 0.555f, 0.96f), new(0.115f * g, 0.540f, 0.86f), new(0.128f * g, 0.525f, 0.72f)];
        Vector3[] cheekBevel = [new(0.052f * g, 0.445f, 0.95f), new(0.122f * g, 0.455f, 0.84f), new(0.120f * g, 0.468f, 0.72f)];
        u.Pair("head", Tube(MaterialSlot.Plate, browRidge, [0.015f, 0.020f, 0.014f], 5), Id);
        u.Pair("head", Tube(MaterialSlot.Armor, cheekBevel, [0.016f, 0.020f, 0.015f], 5), Id);

        // Clean piercing focal eye cluster: deep Abyss socket + fierce magenta eye (+ cyan core & crisp catchlight).
        u.Pair("head", Ball(MaterialSlot.Abyss, 0.062f * g, 0.056f * g, 0.092f * g, 8, 6),
            Rot(0f, 24f, 0f) * At(0.086f * g, 0.49f, 0.84f));
        u.Pair("head", Ball(MaterialSlot.Energy, 0.048f * g, 0.034f * g, 0.066f * g, 8, 6),
            Rot(0f, 24f, 0f) * At(0.110f * g, 0.495f, 0.875f));
        if (champion)
        {
            u.Pair("head", Ball(MaterialSlot.Crystal, 0.024f, 0.020f, 0.034f, 6, 5),
                Rot(0f, 24f, 0f) * At(0.122f * g, 0.50f, 0.89f));
        }

        // Crisp dark Abyss maw with subtle recessed void-glow glint + razor-tapered articulated bone mandibles.
        u.Rigid("head", Box(MaterialSlot.Abyss, 0.084f, 0.070f, 0.11f, 0.010f), At(0f, 0.40f, 0.96f));
        u.Rigid("head", Ball(MaterialSlot.Energy, 0.042f, 0.028f, 0.046f, 7, 5), At(0f, 0.395f, 0.995f));
        Vector3[] upperMand = [new(0.056f, 0.43f, 0.92f), new(0.120f * g, 0.42f, 1.09f), new(0.040f, 0.40f, 1.23f)];
        u.Pair("head", Tube(MaterialSlot.Bone, upperMand, [0.028f, 0.022f, 0.010f], 6), Id);
        u.Pair("head", Ball(MaterialSlot.Armor, 0.030f, 6), At(0.058f, 0.428f, 0.92f));
        if (elite)
        {
            Vector3[] lowerMand = [new(0.046f, 0.34f, 0.90f), new(0.102f * g, 0.27f, 1.05f), new(0.038f, 0.27f, 1.16f)];
            u.Pair("head", Tube(MaterialSlot.Bone, lowerMand, [0.022f, 0.018f, 0.009f], 6), Id);
        }

        // 1 clean pair of bold swept-back bone horns on Elite & Champion — razor-tapered with sculpted ridge shading.
        if (!elite) return;
        float hScale = champion ? 1.16f : 0.98f;
        Vector3[] horn = new Curve(
            new(0.072f, 0.55f, 0.72f),
            new(0.21f * hScale, 0.68f * hScale, 0.50f),
            new(0.26f * hScale, 0.80f * hScale, 0.22f),
            new(0.17f * hScale, 0.87f * hScale, 0.00f)).Path(7);
        float baseR = champion ? 0.042f : 0.032f;
        u.Pair("head", Tube(MaterialSlot.Bone, horn,
            [baseR, baseR * 0.90f, baseR * 0.78f, baseR * 0.66f, baseR * 0.54f, baseR * 0.42f, 0.013f], 6), Id);
        // Sculpted dark root collar + clean underside ridge shading giving each horn carved volume.
        u.Pair("head", Ball(MaterialSlot.Armor, baseR * 1.18f, 7), At(horn[0]));
        u.Pair("head", Tube(MaterialSlot.Plate, horn[..5],
            [baseR * 0.56f, baseR * 0.48f, baseR * 0.38f, baseR * 0.28f, baseR * 0.18f], 5)
            .Moved(At(0f, -0.022f, -0.006f)), Id);
    }

    private static void AttachVoidStalkerScythes(UnitBuild u, bool elite, bool champion)
    {
        float s = champion ? 1.22f : elite ? 1.11f : 1f;
        // Held clearly FORWARD and BELOW the head/thorax with crisp separation between left & right scythe blades.
        AttachOneMantisScythe(u, 1f,
            [new(0.15f, 0.40f, 0.36f), new(0.38f * s, 0.28f, 0.60f * s), new(0.46f * s, 0.26f, 0.86f * s)],
            Rot(14f, 16f, -18f), s, elite, champion);
        AttachOneMantisScythe(u, -1f,
            [new(-0.15f, 0.40f, 0.36f), new(-0.34f * s, 0.32f, 0.74f * s), new(-0.38f * s, 0.34f, 1.10f * s)],
            Rot(10f, -10f, 16f), s, elite, champion);
    }

    private static void AttachOneMantisScythe(
        UnitBuild u, float side, Vector3[] arm, Matrix4x4 bladeTilt, float s, bool elite, bool champion)
    {
        Vector3 shoulder = arm[0], elbow = arm[1], wrist = arm[2];
        Vector3 upperDir = Vector3.Normalize(elbow - shoulder);
        Vector3 foreDir = Vector3.Normalize(wrist - elbow);
        Vector3 elbowSpur = Vector3.Normalize(upperDir - foreDir + new Vector3(side * 0.35f, 0.15f, -0.45f));

        u.Rigid("chest", Tube(MaterialSlot.Gunmetal, [shoulder, elbow], [0.062f * s, 0.050f * s], 7), Id);
        u.Rigid("chest", Ball(MaterialSlot.Armor, 0.056f * s, 7), At(elbow));
        u.Rigid("chest", Spike(MaterialSlot.Plate, 0.026f * s, 0.105f * s, 5),
            Matrix4x4.CreateFromQuaternion(Between(Vector3.UnitY, elbowSpur)) * At(elbow));
        u.Rigid("chest", Tube(MaterialSlot.Armor, [elbow, wrist], [0.052f * s, 0.042f * s], 7), Id);
        // Sculpted forearm ridge-bracer and crisp articulated wrist collar anchoring the scythe.
        u.Rigid("chest", Tube(MaterialSlot.Plate,
            [Vector3.Lerp(elbow, wrist, 0.18f) + new Vector3(side * 0.018f, 0.022f, 0f),
                Vector3.Lerp(elbow, wrist, 0.84f) + new Vector3(side * 0.014f, 0.018f, 0f)],
            [0.024f * s, 0.018f * s], 5), Id);
        u.Rigid("chest", Ball(MaterialSlot.Plate, 0.046f * s, 7), At(wrist));

        Matrix4x4 bladeAt = bladeTilt * At(wrist), orient = Rot(0f, side > 0f ? 84f : -84f, 0f);
        float hook = champion ? 1.16f : elite ? 1.08f : 1f;
        Vector2[] darkSickle =
        [
            V(-0.02f, 0.06f), V(0.11f * s, 0.00f), V(0.24f * s * hook, -0.22f * s),
            V(0.20f * s * hook, -0.52f * s), V(-0.12f * s * hook, -0.84f * s),
            V(0.04f * s, -0.50f * s), V(0.08f * s, -0.24f * s), V(-0.04f, -0.04f),
        ];
        // Sculpted mid-blade bevel spine giving the dark obsidian sickle crisp 3D volume.
        Vector2[] bladeSpine =
        [
            V(0.04f * s, -0.02f), V(0.17f * s * hook, -0.22f * s), V(0.13f * s * hook, -0.50f * s),
            V(-0.04f * s * hook, -0.74f * s), V(0.09f * s * hook, -0.48f * s), V(0.12f * s * hook, -0.22f * s),
        ];
        Vector2[] magEdge =
        [
            V(0.03f * s, -0.06f), V(0.09f * s, -0.26f * s), V(0.06f * s, -0.52f * s),
            V(-0.14f * s * hook, -0.90f * s), V(-0.02f * s, -0.50f * s), V(0.00f, -0.22f * s),
        ];
        u.Rigid("chest", Slab(MaterialSlot.Gunmetal, 0.038f, 0.006f, darkSickle).Moved(orient), bladeAt);
        u.Rigid("chest", Slab(MaterialSlot.Armor, 0.046f, 0.005f, bladeSpine).Moved(orient), bladeAt);
        u.Rigid("chest", Slab(MaterialSlot.Energy, 0.028f, 0.005f, magEdge).Moved(orient), bladeAt);

        // Delicate razor serration teeth tucked tightly along the inner cutting edge (sleek, zero clutter).
        Vector2[] toothBases =
        [
            V(0.005f * s, -0.22f * s),
            V(-0.012f * s, -0.42f * s),
            V(-0.056f * s * hook, -0.62f * s),
        ];
        foreach (Vector2 tb in toothBases)
        {
            Vector2[] tooth =
            [
                V(tb.X + (0.022f * s), tb.Y + (0.034f * s)),
                V(tb.X - (0.042f * s), tb.Y - (0.026f * s)),
                V(tb.X + (0.010f * s), tb.Y - (0.034f * s)),
            ];
            u.Rigid("chest", Slab(MaterialSlot.Energy, 0.024f, 0.003f, tooth).Moved(orient), bladeAt);
        }

        if (!elite) return;

        // Crisp cyan outer dorsal edge on Elite & Champion (sleek dual-glow blade, zero cluttered barbs).
        Vector2[] cyanBack =
        [
            V(0.10f * s, 0.00f), V(0.27f * s * hook, -0.22f * s), V(0.23f * s * hook, -0.54f * s),
            V(-0.08f * s * hook, -0.86f * s), V(0.14f * s * hook, -0.50f * s), V(0.16f * s * hook, -0.22f * s),
        ];
        u.Rigid("chest", Slab(MaterialSlot.Crystal, 0.026f, 0.004f, cyanBack).Moved(orient), bladeAt);
    }

    private static void AttachVoidStalkerDorsalCrest(UnitBuild u, bool elite, bool champion)
    {
        // Sleek, dark-armored dorsal spine-fins tucked cleanly along the back curve — NEVER colliding with tail arch or horns.
        float h = champion ? 1.15f : elite ? 0.96f : 0.72f;
        Vector2[] spineFin =
        [
            V(-0.34f, 0f), V(0.18f, 0.02f), V(0.02f, 0.18f * h),
            V(-0.16f, 0.24f * h), V(-0.38f, 0.20f * h), V(-0.28f, 0.06f),
        ];
        u.Rigid("chest", Slab(MaterialSlot.Gunmetal, 0.040f, 0.008f, spineFin).Moved(Rot(0f, -90f, 0f)),
            At(0f, 0.56f, 0.26f));
        if (!elite) return;

        // Restrained swept-back obsidian carapace shoulder-fins hugging the thorax sides.
        float w = champion ? 1.24f : 0.96f;
        Vector2[] flankFin =
        [
            V(0.06f, 0.00f), V(0.32f * w, 0.08f * w), V(0.46f * w, 0.22f * w),
            V(0.22f * w, 0.18f * w), V(0.06f, 0.10f),
        ];
        u.Pair("body", Slab(MaterialSlot.Armor, 0.036f, 0.007f, flankFin).Moved(Rot(-26f, -24f, 0f)),
            At(0.10f, 0.54f, 0.06f));
        if (!champion) return;

        u.Pair("body", Slab(MaterialSlot.Trim, 0.024f, 0.004f,
            V(0.18f, 0.06f), V(0.42f * w, 0.18f * w), V(0.46f * w, 0.22f * w), V(0.22f * w, 0.16f * w))
            .Moved(Rot(-26f, -24f, 0f)), At(0.10f, 0.55f, 0.05f));
    }
}
