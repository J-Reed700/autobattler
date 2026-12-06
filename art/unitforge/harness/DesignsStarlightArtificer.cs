using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;

/// <summary>
/// Starlight Artificer (Forge): an old, stooped, white-bearded star-smith in a red work shirt, leather apron and belt,
/// carrying a boxy blackened furnace on his back, dark enough that his white hair and beard stand out against it: a
/// lid, a gold band, a barred grate glowing molten on its side, and a straight stack beside his head breathing flame.
/// His raised fist holds his hammer, which changes at every tier: a plain iron cross-peen; then a heavier sledge capped
/// in gold, with long tongs in his other hand, held flat to the viewer so both jaws show, pinching the end of a glowing
/// bar, iron pauldrons, an iron-plated bib, a bronze lid on the furnace and iron forge gauntlets in place of the
/// standard's leather bracers; then his blackened star sledge, pinched into an hourglass between gold-capped faces with
/// an ember four-point star standing out past it, heavier bronze pauldrons, a larger furnace and a tall circlet of
/// gold stars.
/// </summary>
public static partial class Designs
{
    private static UnitBuild StarlightArtificer(Tier tier)
    {
        var head = new HumanHead { Age = Age.Old, Beard = BeardCut.Full, Cut = HairCut.Crop };
        var u = new UnitBuild(Ual, UnitFaction.Forge)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Cloth))
            .Paint(MaterialSlot.Skin, "forearm.L", "forearm.R")
            .Paint(MaterialSlot.Hide, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Paint(MaterialSlot.Abyss,
                "thigh.L", "thigh.R", "shin.L", "shin.R", "foot.L", "foot.R", "toe.L", "toe.R")
            .Bone("head", 1.1f, 1.1f)
            .Bones(0.9f, 1f, "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R")
            .Bones(1.15f, 1.15f, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Tilt("spine.002", 4f).Tilt("spine.003", 6f).Tilt("neck", -10f)
            .Style(MaterialSlot.Skin, HumanHead.Flesh("#cf9470"))
            .Style(MaterialSlot.Hair, SurfaceStyle.Matte(Rgb.FromHex("#e8e4dc")))
            .Style(MaterialSlot.Cloth, SurfaceStyle.Matte(Rgb.FromHex("#7a2e1e")))
            .Style(MaterialSlot.Hide, SurfaceStyle.Satin(Rgb.FromHex("#5e3420")))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#2e2420")))
            .Style(MaterialSlot.Bone, SurfaceStyle.Satin(Rgb.FromHex("#c4c0b8")))
            .Style(MaterialSlot.Gunmetal, SurfaceStyle.Satin(Rgb.FromHex("#3e3a3a")))
            .Style(MaterialSlot.Armor, SurfaceStyle.Satin(Rgb.FromHex("#8a5a3c")))
            .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#6a6460")))
            .Style(MaterialSlot.Trim, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#f0b440"), RampStyle.Metal with { HighlightLift = 0.12f }),
                0f, 8f, false))
            .Style(MaterialSlot.Gold, new SurfaceStyle(
                PaletteRamp.Create(Rgb.FromHex("#e0b040"), RampStyle.Metal with { HighlightLift = 0.14f }),
                0f, 8f, false))
            .Style(MaterialSlot.Wood, SurfaceStyle.Matte(Rgb.FromHex("#7a5434")))
            .Style(MaterialSlot.Crystal, SurfaceStyle.Satin(Rgb.FromHex("#da8038")))
            .Style(MaterialSlot.Lava, Kit.Ember("#ff7a1a"))
            .Glow(Rgb.FromHex("#ff8a2a"))
            .Backdropped(Rgb.FromHex("#2a140c"))
            .Scaled(tier.Size());
        TokenStance.Square(u);
        OutfitArtificer(u, head, tier);
        return u;
    }

    /// <summary>Equips the artificer's furnace, apron, hammer, tongs, pauldrons and star crown per tier.</summary>
    private static void OutfitArtificer(UnitBuild u, HumanHead head, Tier tier)
    {
        bool veteran = tier >= Tier.Elite, champion = tier == Tier.Champion;
        if (veteran) Posing.Mirror(u, ".R", "spine.003", "shoulder");
        u.With(head, Faces.Human(head, "#e8e4dc", compact: true),
            new SmithApron { Plates = veteran ? MaterialSlot.Plate : null }, new ToolBelt(),
            new FurnacePack
            {
                Body = MaterialSlot.Gunmetal, Jacket = veteran ? MaterialSlot.Armor : null,
                Size = champion ? 1.24f : veteran ? 1.12f : 0.98f,
                Stack = champion ? 0.34f : veteran ? 0.26f : 0.22f,
            },
            ArtificerHammer(tier),
            veteran ? new SmithGauntlets() : new SmithGauntlets { Iron = MaterialSlot.Wood });
        if (veteran)
        {
            u.With(new SmithTongs { Reach = champion ? 0.4f : 0.36f, Bar = champion ? 0.2f : 0.16f },
                new PlatePauldrons
                {
                    Seat = Seat.On("shoulder.L").Then(Matrix4x4.CreateTranslation(0, -0.035f, 0)),
                    Plate = champion ? MaterialSlot.Armor : MaterialSlot.Plate,
                    Trim = MaterialSlot.Gold, Lames = champion ? 2 : 1,
                    Size = champion ? 0.96f : 0.85f, Tip = 36f,
                });
        }
        else Hands.Curl(u, "hand.L", 85f);
        if (champion) AttachArtificerHelm(u);
    }

    /// <summary>Clean dark-iron master smith's open-face forge helm with gold brow trim and centered star crest.</summary>
    private static void AttachArtificerHelm(UnitBuild u)
    {
        Matrix4x4 brow = ViewerFrame.On(u, "head", new Vector3(0f, 1.775f, 0f), behind: -0.01f);
        u.Rigid("head", Kit.Dome(MaterialSlot.Gunmetal, 0.096f, 0.092f, 360f, new(1f, 1.04f), 90f, 20),
            Kit.At(0f, 1.755f, -0.004f));
        u.Rigid("head", Kit.Shell(MaterialSlot.Gold,
            [Kit.V(0.098f, 1.738f), Kit.V(0.100f, 1.768f)], 0.012f, 360f, new(1f, 1.04f), 90f, 20),
            Kit.At(0f, 0f, -0.004f));
        u.Rigid("head", Stars.FourPoint(MaterialSlot.Gold, 0.072f, 0.018f, 0.36f),
            Kit.At(0f, 0.052f, 0.096f) * brow);
    }

    /// <summary>
    /// The raised hammer: a plain iron cross-peen; a gold-capped sledge on the elite; a blackened star sledge on the
    /// champion.
    /// </summary>
    private static SmithHammer ArtificerHammer(Tier tier)
    {
        Vector3 aim = new(-0.3f, 1f, 0.45f);
        return tier switch
        {
            Tier.Champion => new SmithHammer
            {
                Aim = aim, Haft = 0.52f, Head = 0.3f, Block = 0.125f, Peen = false, Waist = 0.6f,
                Metal = MaterialSlot.Gunmetal, Bands = MaterialSlot.Gold, Star = MaterialSlot.Lava,
            },
            Tier.Elite => new SmithHammer
            {
                Aim = aim, Haft = 0.46f, Head = 0.24f, Block = 0.095f, Peen = false, Bands = MaterialSlot.Gold,
            },
            _ => new SmithHammer { Aim = aim },
        };
    }
}
