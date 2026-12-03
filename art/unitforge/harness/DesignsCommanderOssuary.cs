using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Kaelen, The Reef Symbiont (<c>commander_ossuary</c>): a gaunt reef-symbiont commander wearing an imposing
/// bleached bone-and-chitin closed helm with a glowing lime visor slit crowned by coral antlers, wrapped in a wide
/// collar-mantle of mauve anemone tentacles with glowing lime tips, weathered shell and coral-bone plates over a
/// ragged fin-scalloped plum membrane robe, planting a tall coral crozier cradling a glowing spore pod while his
/// right hand casts lime spores. Elite thickens and widens the mantle, spreads coral-bone plates to his shoulders
/// and thighs, and encrusts the crozier with barnacles; champion grows his short coral brow spurs into a wide
/// staghorn coral crown with glowing tips and crowns the crozier with a second fork and spore tips over a torn
/// membrane cloak.
/// </summary>
public static partial class Designs
{
    private static UnitBuild CommanderOssuary(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        float girth = elite ? 1.12f : 1f;
        var u = OssuaryPalette(new UnitBuild(Ual, UnitFaction.Ossuary))
            .Standing("Spell_Simple_Idle_Loop", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Skin, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Paint(MaterialSlot.Armor, "thigh.L", "thigh.R", "shin.L", "shin.R", "foot.L", "foot.R", "toe.L", "toe.R")
            .Bone("head", 1.08f, 1.08f)
            .Bones(0.88f * girth, 1.03f, "spine.001", "spine.002")
            .Bones(0.92f * girth, 1.04f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(0.90f * girth, 1.03f, "thigh.L", "thigh.R", "shin.L", "shin.R")
            .Scaled(1.15f * tier.Size());
        ChestSquare.Level(u);
        TokenStance.Square(u, knees: 16f, headOn: true);
        KaelenPose(u);
        u.With(
            new BoneHelm { Carapace = MaterialSlot.Plate, Trim = MaterialSlot.Armor, Crest = false },
            Faces.BoneVisor(BoneHelm.Visor),
            new CoralCrown { Height = king ? 0.32f : 0.10f, Thickness = king ? 0.023f : 0.017f, Branched = king,
                Band = MaterialSlot.Armor, Tip = king ? MaterialSlot.Energy : null, BrowY = 1.79f },
            new AnemoneMantle { Girth = elite ? 1.24f : 0.9f, Reach = king ? 1.18f : elite ? 1.08f : 0.85f },
            new Breastplate { Plate = MaterialSlot.Armor, Trim = MaterialSlot.Armor, Keel = null,
                Plackart = elite ? MaterialSlot.Plate : null },
            new ScallopedSkirt { Hem = elite ? 0.25f : 0.32f, Apron = 0.62f,
                Flare = king ? 1.48f : elite ? 1.32f : 1.16f, Buckle = MaterialSlot.Plate },
            new LimbPlate { Bone = "forearm.L", Span = new(0.15f, 0.85f), Radii = new(0.056f, 0.044f),
                Plate = MaterialSlot.Plate, Rim = MaterialSlot.Armor },
            new LimbPlate { Bone = "shin.L", Span = new(0.12f, 0.88f), Radii = new(0.072f, 0.058f),
                Plate = MaterialSlot.Plate, Rim = MaterialSlot.Armor },
            new CoralCrozier { Hand = "hand.L", Aim = new(0.22f, 1f, 0.08f), Length = king ? 2.18f : 2.02f,
                Pod = elite ? 0.105f : 0.082f, Barnacles = elite, Crowned = king },
            new PalmOrb { Hand = "hand.R", Radius = elite ? 0.05f : 0.042f });
        if (elite) KaelenElite(u);
        if (king) u.With(new Cape { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Collar = false, Hem = 0.22f,
            Torn = true, Flare = 1.72f, BackOffset = 0.055f });
        return u;
    }

    /// <summary>
    /// Poses Kaelen's right casting arm toward the enemy and opens his left staff arm slightly clear of the head.
    /// </summary>
    private static void KaelenPose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.62f, -0.76f, 0.2f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.38f, -0.1f, 0.9f));
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.55f, -0.68f, 0.35f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.55f, 0.42f, 0.72f));
        Hands.Curl(u, "hand.R", 22f);
    }

    /// <summary>
    /// Elite coral-bone shoulder domes sitting symmetrically in front of the mantle, plus thigh cuisses.
    /// </summary>
    private static void KaelenElite(UnitBuild u) => u.With(
        new DomePauldrons { Seat = Seat.On("shoulder.L").Then(At(0.01f, 0.01f, 0.035f)), Plate = MaterialSlot.Plate,
            Size = 1.0f },
        new LimbPlate { Bone = "thigh.L", Span = new(0.18f, 0.84f), Radii = new(0.088f, 0.074f),
            Plate = MaterialSlot.Plate, Rim = MaterialSlot.Armor });
}
