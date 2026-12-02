using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;

/// <summary>
/// Impulse Skitter (`kinetic_thruster_drone`): a low six-legged crimson-and-gunmetal beetle drone on InsectRig facing
/// left, with an aerodynamic swept crimson wedge carapace and orange racing stripe, armored articulated gunmetal
/// legs, forward steel mandible prongs flanking a glowing optic slit, and an oversized flared steel thruster bell
/// blazing with an orange-hot exhaust plume at the rear. Elite bolts layered steel armour plates over the carapace,
/// armours the leg femurs and thickens the thruster cowl; Champion raises a swept crimson-and-orange dorsal tail fin.
/// </summary>
public static partial class Designs
{
    private static InsectPlan SkitterDrone => new()
    {
        Height = 0.34f,
        Tail = -0.78f,
        Waist = -0.18f,
        Chest = 0.26f,
        Neck = 0.54f,
        Snout = 0.82f,
        Span = 0.20f,
        Pairs = [(0.24f, 8f), (-0.02f, 0f), (-0.28f, -14f)],
        Knee = V(0.36f, 0.28f),
        Ankle = V(0.54f, 0.06f),
        Toe = V(0.62f, 0f),
        Brow = new Vector3(0.08f, 0.34f, 0.72f),
        Feeler = new Vector3(0.12f, 0.44f, 0.82f),
    };

    private static UnitBuild ImpulseSkitter(Tier tier)
    {
        bool elite = tier >= Tier.Elite, champion = tier == Tier.Champion;
        var rig = new InsectRig(SkitterDrone);
        var u = new UnitBuild(rig, UnitFaction.Kinetic)
            .Faced(-28f)
            .Style(MaterialSlot.Armor, TwoTone.Of("#a8423e", 0.08f, 0.06f))
            .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#c8ccd4")))
            .Style(MaterialSlot.Trim, SurfaceStyle.Metal(Rgb.FromHex("#ee9a3a")))
            .Style(MaterialSlot.Gunmetal, TwoTone.Of("#484c58", 0.06f, 0.06f))
            .Style(MaterialSlot.Abyss, SurfaceStyle.Matte(Rgb.FromHex("#0c0a14")))
            .Style(MaterialSlot.Energy, Ember("#ff6a3a"))
            .Style(MaterialSlot.Lava, Ember("#ff4a1a"))
            .Glow(Rgb.FromHex("#ff6a3a"))
            .Backdropped(Rgb.FromHex("#2c1416"))
            .Scaled(0.55f * tier.Size());

        u.With(
            new ThrusterCarapace { Armoured = elite, TailFin = champion },
            new JointedLegs
            {
                Femur = elite ? 0.062f : 0.052f,
                Tibia = elite ? 0.044f : 0.038f,
                Armour = elite ? MaterialSlot.Armor : null,
                Trim = elite ? MaterialSlot.Plate : null,
            },
            Faces.DroneOptic() with { Seat = Seat.On("head") });
        return u;
    }
}
