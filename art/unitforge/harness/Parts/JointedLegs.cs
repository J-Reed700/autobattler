using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// Chitin legs on every numbered leg of a hand-written walker (see <see cref="LegBones"/>): a femur swelling out of the
/// hip to a knobbed knee, a tibia tapering down to the ankle and a blunt toe on the ground (a hooked claw is under a pixel
/// at board size). Thin and dark, so a crawler's legs read as a fringe of jointed lines round its shell; plan the knee
/// outside the shell's edge, or the femur and knee hide under it and the legs read as posts. The house rim light still
/// edges each one where it leans toward the light, as it edges every unit's limbs.
/// </summary>
public sealed record JointedLegs : IPart
{
    /// <summary>The femur's radius at its thickest.</summary>
    public float Femur { get; init; } = 0.03f;

    /// <summary>The tibia's radius at the knee; it tapers to the ankle.</summary>
    public float Tibia { get; init; } = 0.022f;

    public MaterialSlot Slot { get; init; } = MaterialSlot.Gunmetal;

    public void Attach(UnitBuild u)
    {
        for (int k = 1; k <= LegBones.Count(u.Rig); k++)
        {
            string thigh = LegBones.Thigh(k), shin = LegBones.Shin(k), foot = LegBones.Foot(k);
            Vector3 hip = u.Rig.Head[u.Rig[thigh]], knee = u.Rig.Head[u.Rig[shin]], ankle = u.Rig.Head[u.Rig[foot]], toe = u.Rig.Tail[u.Rig[foot]];
            u.Rigid(thigh, Tube(Slot, [hip, Vector3.Lerp(hip, knee, 0.55f), knee], [Femur * 0.7f, Femur, Femur * 0.75f], 7), Id);
            u.Rigid(shin, Ball(Slot, Femur * 0.95f, 8), At(knee));
            u.Rigid(shin, Tube(Slot, [knee, ankle], [Tibia, Tibia * 0.6f], 6), Id);
            u.Rigid(foot, Tube(Slot, [ankle, toe], [Tibia * 0.6f, Tibia * 0.45f], 5), Id);
        }
    }
}
