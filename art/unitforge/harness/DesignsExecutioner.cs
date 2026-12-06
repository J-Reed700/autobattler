using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;

/// <summary>
/// Temporal Assassin: a lean executioner in a deep pointed cowl, its face lost in shadow but for two narrow glowing
/// eyes in the hollow. A steel guillotine cleaver rests edge-up on its left shoulder in a teal gauntlet, while the
/// mechanical right arm hangs at its side, a little clear of the apron, the brass fist clenched. Crossed leather straps
/// ride its chest over a leather apron, and the cowl stays soft cloth at every tier. Each tier carries its own cleaver:
/// a short plain headsman's cleaver; then a long guillotine blade with a slanted glowing edge and a gilt-ringed port,
/// with the elite's plated straps, heavier arm and a clock dial buckling the straps; then the champion's longest blade,
/// its whole bevel glowing and a gear rack cut along its back, under a gilt diadem of five clock hands standing round
/// the cowl's brow.
/// </summary>
public static partial class Designs
{
    private static UnitBuild TemporalExecutioner(Tier tier)
    {
        var u = new UnitBuild(Ual, UnitFaction.Chrono)
            .Standing("Sword_Idle", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Style(MaterialSlot.Plate, SurfaceStyle.Metal(Rgb.FromHex("#b4c0c4")))
            .Style(MaterialSlot.Trim, TwoTone.Of("#dfb250", 0.08f, 0.04f))
            .Scaled(tier.Size());
        ChestSquare.Level(u);
        AlignChest(u);
        TokenStance.Square(u, headOn: true);
        Limbs.Aim(u, "upper_arm.L", new Vector3(0.78f, -0.50f, 0.32f));
        Limbs.Aim(u, "forearm.L", new Vector3(0.28f, 0.92f, 0.22f));
        Limbs.Reach(u, ".R", Limbs.Head(u, "upper_arm.R") + new Vector3(-0.22f, -0.47f, 0.08f),
            new Vector3(-0.4f, 0f, -1f));
        Hands.Curl(u, "hand.R", 80f);
        u.Paint(MaterialSlot.Gunmetal, ["shin.L", "shin.R", "foot.L", "foot.R", "toe.L", "toe.R"]);
        u.Paint(MaterialSlot.Plate, Hands.Of("hand.L"));
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        u.With(new DeepCowl { Tail = king ? 0f : 1f }, Faces.Executioner(),
            new CyberArm { Mass = elite ? 1.2f : 1f, Fist = MaterialSlot.Plate },
            new Tabard
            {
                Cloth = MaterialSlot.Hide, Trim = MaterialSlot.Cloth, Belt = MaterialSlot.Gunmetal,
                Top = 1.05f, Hem = 0.5f, Sweep = 80f,
            },
            new CrossedStraps
            {
                Centered = true, Standoff = 0.024f, Girth = 1.26f, Width = 0.96f,
                Plates = elite ? MaterialSlot.Armor : null,
            }, Cleaver(tier));
        if (elite)
        {
            u.With(new ClockDial
            {
                Seat = Seat.On("spine.002"), Centre = new Vector3(0, 1.15f, 0.17f), Facing = Vector3.UnitZ,
                Radius = 0.08f, Ticks = false, Hour = null, Needles = true, Face = MaterialSlot.Armor,
                Centered = true,
            });
        }
        if (king) u.With(new HandDiadem { Count = 5, Length = 0.14f });
        return u;
    }

    /// <summary>
    /// The tier's cleaver: short and plain with a steel edge; long with a glowing edge and a ringed port; longest, its
    /// bevel glowing and a gear rack along its back, so each step shows in the blade's outline as well as its colour.
    /// </summary>
    private static GuillotineCleaver Cleaver(Tier tier) => tier switch
    {
        Tier.Standard => new GuillotineCleaver
        {
            Length = 0.8f, Heel = 0.16f, Tip = 0.26f, Port = null, Edge = MaterialSlot.Bone,
        },
        Tier.Elite => new GuillotineCleaver { Length = 1f, Tip = 0.36f },
        _ => new GuillotineCleaver
        {
            Length = 1.15f, Tip = 0.42f, Port = 0.07f, Bevel = MaterialSlot.Energy, Rack = 7,
        },
    };
}
