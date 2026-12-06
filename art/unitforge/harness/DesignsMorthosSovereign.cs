using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Thalassa, Reef Sovereign (<c>morthos_ossuary_sovereign</c>): a tall, regal reef queen hovering slightly over a
/// layered jellyfish skirt under a branching coral crown with lime tips, her arms swept gracefully downward like
/// fins draped in mauve webbed fin-sleeves, wearing a bleached shell bodice trimmed in gold and a floor-length
/// fluted tendril veil behind her. Elite extends her shell bodice into shoulder domes and a deeper gold stomacher
/// while thickening and widening the fin sleeves and crown; champion doubles her coral crown into a towering
/// wide-spaced staghorn crest and widens the veil into a billowing jellyfish cloak with a glowing lime rim.
/// </summary>
public static partial class Designs
{
    private static UnitBuild MorthosOssuarySovereign(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        float girth = elite ? 1.1f : 1f;
        var u = OssuaryPalette(new UnitBuild(Ual, UnitFaction.Ossuary))
            .Standing("Idle_Loop", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Hide))
            .Paint(MaterialSlot.Skin, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Paint(MaterialSlot.Hide, "thigh.L", "thigh.R", "shin.L", "shin.R", "foot.L", "foot.R", "toe.L", "toe.R")
            .Bone("head", 1.06f, 1.06f)
            .Bones(0.90f * girth, 1.04f, "spine.001", "spine.002", "spine.003")
            .Bones(0.88f * girth, 1.06f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(0.92f * girth, 1.04f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Scaled(1.20f * tier.Size());
        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 10f, headOn: true);
        u.Lifted(u.Lift + 0.06f);
        SovereignPose(u);
        var head = new HumanHead { Cut = HairCut.Long, Female = true, Hair = MaterialSlot.Cloth };
        u.With(head, Faces.Sovereign(head),
            new CoralCrown { Height = king ? 0.36f : elite ? 0.24f : 0.18f, Thickness = king ? 0.023f : 0.019f,
                Branched = king, Tip = MaterialSlot.Energy, BrowY = 1.785f },
            new TendrilVeil { Width = king ? 1.38f : elite ? 1.08f : 0.92f,
                LitRim = king ? MaterialSlot.Energy : null },
            new Bodice { Plate = MaterialSlot.Plate, Trim = MaterialSlot.Gold, Point = elite ? 0.15f : 0.1f },
            new TwirlSkirt { Waist = new(0, 0.99f, 0), WaistSize = new(0.165f, 0.135f), Layers = [MaterialSlot.Trim,
                MaterialSlot.Hide, MaterialSlot.Cloth], Drop = 0.60f, Step = 0.11f,
                Flare = king ? 0.34f : elite ? 0.28f : 0.24f, Swell = 0.04f, Sash = null },
            new FinSleeves { Scale = king ? 1.26f : elite ? 1.16f : 1f, Tip = king ? MaterialSlot.Energy : null });
        if (elite) u.With(new DomePauldrons { Seat = Seat.On("upper_arm.L").Then(At(0f, 0.015f, 0.02f)),
            Plate = MaterialSlot.Plate, Size = 1.04f });
        return u;
    }

    /// <summary>Sweeps Thalassa's arms gracefully wide and downward like aquatic fins.</summary>
    private static void SovereignPose(UnitBuild u)
    {
        Vector3 chest = (Limbs.Head(u, "upper_arm.L") + Limbs.Head(u, "upper_arm.R")) / 2f;
        foreach (float side in new[] { 1f, -1f })
        {
            string arm = side > 0f ? ".L" : ".R";
            Vector3 shoulder = Limbs.Head(u, "upper_arm" + arm);
            float rise = ScreenPlane.Lift(u, shoulder - chest) - 0.16f;
            Vector3 fist = shoulder + ScreenPlane.Mirrored(u, side, 0.44f, rise) + (ScreenPlane.Toward(u) * 0.1f);
            Limbs.Reach(u, arm, fist, ScreenPlane.Mirrored(u, side, 0.2f, -1f));
            Hands.Curl(u, "hand" + arm, 15f);
        }
    }
}
