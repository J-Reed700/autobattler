using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// Chitin legs on every numbered leg of a hand-written walker (see <see cref="LegBones"/>): a femur swelling out of the
/// hip to a knobbed knee, a tibia tapering down to the ankle and a blunt toe on the ground (a hooked claw is under a
/// pixel at board size). Thin and dark, so a crawler's legs read as a fringe of jointed lines round its shell; plan the
/// knee outside the shell's edge, or the femur and knee hide under it and the legs read as posts. The house rim light
/// still edges each one where it leans toward the light, as it edges every unit's limbs.
/// </summary>
public sealed record JointedLegs : IPart
{
    /// <summary>The femur's radius at its thickest.</summary>
    public float Femur { get; init; } = 0.03f;

    /// <summary>The tibia's radius at the knee; it tapers to the ankle.</summary>
    public float Tibia { get; init; } = 0.022f;

    /// <summary>First leg number to draw (1 up; set 3 when front legs are replaced by scythes or claws).</summary>
    public int Start { get; init; } = 1;

    public MaterialSlot Slot { get; init; } = MaterialSlot.Gunmetal;

    /// <summary>Optional armour shell plated over the upper femur segments.</summary>
    public MaterialSlot? Armour { get; init; }

    /// <summary>Optional trim joint caps on the knees.</summary>
    public MaterialSlot? Trim { get; init; }

    public void Attach(UnitBuild u)
    {
        for (int k = Start; k <= LegBones.Count(u.Rig); k++)
        {
            string thigh = LegBones.Thigh(k), shin = LegBones.Shin(k), foot = LegBones.Foot(k);
            Vector3 hip = u.Rig.Head[u.Rig[thigh]], knee = u.Rig.Head[u.Rig[shin]],
                ankle = u.Rig.Head[u.Rig[foot]], toe = u.Rig.Tail[u.Rig[foot]];
            u.Rigid(thigh, Tube(Slot, [hip, Vector3.Lerp(hip, knee, 0.55f), knee],
                [Femur * 0.7f, Femur, Femur * 0.75f], 7), Id);
            if (Armour is { } plate)
            {
                Vector3 a = Vector3.Lerp(hip, knee, 0.18f), b = Vector3.Lerp(hip, knee, 0.82f);
                u.Rigid(thigh, Tube(plate, [a + new Vector3(0f, Femur * 0.35f, 0f),
                    b + new Vector3(0f, Femur * 0.3f, 0f)],
                    [Femur * 1.15f, Femur * 0.95f], 6, flatten: 0.65f, up: Vector3.UnitY), Id);
            }
            u.Rigid(shin, Ball(Trim ?? Slot, Femur * (Trim is null ? 0.95f : 1.12f), 8), At(knee));
            u.Rigid(shin, Tube(Slot, [knee, ankle], [Tibia, Tibia * 0.6f], 6), Id);
            u.Rigid(foot, Tube(Slot, [ankle, toe], [Tibia * 0.6f, Tibia * 0.45f], 5), Id);
        }
    }
}
