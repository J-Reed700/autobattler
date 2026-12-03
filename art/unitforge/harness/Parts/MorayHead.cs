using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A predatory moray eel skull and hinged jaw for quadrupeds on <see cref="BeastRig"/>: a narrow bleached skull cap
/// over a dark hide muzzle, swept-back fin crests, curved upper and lower bone fangs framing an uninterrupted
/// pitch-black abyssal maw cavity from front teeth back to the jaw hinge, plus optional horned brow visor and sweeping
/// bone skull-crest horns for apex tiers. Pin <see cref="Faces.Moray"/> to the same <see cref="Seat"/>.
/// </summary>
public sealed record MorayHead : IPart
{
    public Seat Seat { get; init; } = Seat.On("head");

    public string JawBone { get; init; } = "jaw";

    /// <summary>Adds a heavy horned bone visor brow plate over the skull and eyes.</summary>
    public bool BrowVisor { get; init; }

    /// <summary>Adds massive sweeping twin bone skull-crest horns crowning the head (champion upgrade).</summary>
    public bool CrownHorns { get; init; }

    public MaterialSlot Hide { get; init; } = MaterialSlot.Hide;

    public MaterialSlot SkullPlate { get; init; } = MaterialSlot.Plate;

    public MaterialSlot Tooth { get; init; } = MaterialSlot.Bone;

    public MaterialSlot Fin { get; init; } = MaterialSlot.Trim;

    public MaterialSlot Maw { get; init; } = MaterialSlot.Abyss;

    public void Attach(UnitBuild u)
    {
        Skull(u);
        Jaw(u);
        if (BrowVisor) AttachBrowVisor(u);
        if (CrownHorns) AttachCrownHorns(u);
    }

    private void Skull(UnitBuild u)
    {
        Seat.Rigid(u, Ball(Hide, 0.090f, 0.078f, 0.108f, 12, 7), At(0, 1.008f, 0.645f));
        Seat.Rigid(u, Ball(SkullPlate, 0.080f, 0.056f, 0.096f, 12, 6), At(0, 1.036f, 0.665f));
        Vector3[] snout = [new(0, 1.008f, 0.68f), new(0, 0.992f, 0.79f), new(0, 0.974f, 0.89f), new(0, 0.962f, 0.965f)];
        Seat.Rigid(u, Shape.Sweep(Hide, snout, [0.068f, 0.056f, 0.044f, 0.030f], [0.046f, 0.038f, 0.030f, 0.020f], 10,
            Vector3.UnitY), Id);
        Vector3[] crest = [new(0, 1.036f, 0.70f), new(0, 1.016f, 0.81f), new(0, 0.996f, 0.91f), new(0, 0.980f, 0.96f)];
        Seat.Rigid(u, Shape.Sweep(SkullPlate, crest, [0.054f, 0.042f, 0.030f, 0.020f], [0.024f, 0.019f, 0.015f, 0.011f],
            8, Vector3.UnitY), Id);
        Seat.Pair(u, Box(Hide, 0.036f, 0.024f, 0.058f, 0.008f).Moved(Rot(-10f, 0f, -18f)), At(0.056f, 1.032f, 0.725f));
        Vector3[] palate = [new(0, 0.976f, 0.64f), new(0, 0.966f, 0.76f), new(0, 0.954f, 0.86f), new(0, 0.946f, 0.93f)];
        Seat.Rigid(u, Shape.Sweep(Maw, palate, [0.054f, 0.044f, 0.034f, 0.022f], [0.026f, 0.022f, 0.018f, 0.014f], 8,
            Vector3.UnitY), Id);
        Seat.Rigid(u, Box(Maw, 0.088f, 0.095f, 0.14f, 0.006f), At(0f, 0.948f, 0.715f));
        UpperTeeth(u);
        Vector3[] earFin = [new(0.062f, 1.05f, 0.63f), new(0.088f, 1.11f, 0.54f), new(0.095f, 1.16f, 0.44f)];
        Seat.Pair(u, Tube(Tooth, earFin, [0.020f, 0.014f, 0.006f], 6), Id);
        Seat.Pair(u, Slab(Fin, 0.010f, 0.003f, V(-0.02f, 0f), V(0.05f, 0.02f), V(0.02f, 0.14f)).Moved(Rot(-55f, 18f,
            -20f)), At(0.065f, 1.055f, 0.61f));
    }

    private void UpperTeeth(UnitBuild u)
    {
        Seat.Pair(u, Spike(Tooth, 0.017f, 0.066f, 5).Moved(Rot(166f)), At(0.024f, 0.958f, 0.942f));
        Seat.Pair(u, Spike(Tooth, 0.015f, 0.050f, 5).Moved(Rot(166f)), At(0.034f, 0.962f, 0.870f));
        Seat.Pair(u, Spike(Tooth, 0.014f, 0.040f, 5).Moved(Rot(168f)), At(0.040f, 0.968f, 0.795f));
    }

    private void Jaw(UnitBuild u)
    {
        Seat jaw = Seat.Beside(JawBone);
        Vector3[] line = [new(0, 0.942f, 0.66f), new(0, 0.930f, 0.77f), new(0, 0.918f, 0.87f), new(0, 0.912f, 0.935f)];
        jaw.Rigid(u, Shape.Sweep(Hide, line, [0.060f, 0.046f, 0.034f, 0.024f], [0.028f, 0.024f, 0.019f, 0.014f], 8,
            Vector3.UnitY), Id);
        Vector3[] mawFloor = [new(0, 0.962f, 0.63f), new(0, 0.948f, 0.76f), new(0, 0.934f, 0.86f),
            new(0, 0.924f, 0.924f)];
        jaw.Rigid(u, Shape.Sweep(Maw, mawFloor, [0.048f, 0.038f, 0.028f, 0.018f], [0.024f, 0.022f, 0.018f, 0.014f], 8,
            Vector3.UnitY), Id);
        jaw.Rigid(u, Box(Maw, 0.080f, 0.062f, 0.11f, 0.006f), At(0f, 0.962f, 0.68f));
        jaw.Pair(u, Spike(Tooth, 0.016f, 0.058f, 5).Moved(Rot(-16f)), At(0.022f, 0.930f, 0.922f));
        jaw.Pair(u, Spike(Tooth, 0.014f, 0.044f, 5).Moved(Rot(-16f)), At(0.031f, 0.935f, 0.840f));
    }

    private void AttachBrowVisor(UnitBuild u)
    {
        Vector3[] visor = [new(0, 1.058f, 0.66f), new(0, 1.044f, 0.77f), new(0, 1.024f, 0.88f), new(0, 1.004f, 0.96f)];
        Seat.Rigid(u, Shape.Sweep(SkullPlate, visor, [0.095f, 0.082f, 0.058f, 0.032f],
            [0.026f, 0.022f, 0.018f, 0.012f], 8, Vector3.UnitY), Id);
        Seat.Pair(u, Spike(Tooth, 0.022f, 0.095f, 5).Moved(Rot(-68f, 0f, -24f)), At(0.072f, 1.058f, 0.72f));
        Seat.Pair(u, Box(SkullPlate, 0.038f, 0.046f, 0.082f, 0.008f).Moved(Rot(-12f, 0f, -14f)),
            At(0.068f, 0.996f, 0.68f));
    }

    private void AttachCrownHorns(UnitBuild u)
    {
        Vector3[] horn = new Curve(
            new(0.052f, 1.060f, 0.66f),
            new(0.115f, 1.155f, 0.56f),
            new(0.175f, 1.285f, 0.41f),
            new(0.155f, 1.420f, 0.25f)).Path(8);
        Seat.Pair(u, Tube(Tooth, horn, [0.036f, 0.032f, 0.028f, 0.024f, 0.020f, 0.015f, 0.010f, 0.004f], 7), Id);
        Vector3[] subHorn = new Curve(
            new(0.068f, 1.048f, 0.62f),
            new(0.130f, 1.105f, 0.50f),
            new(0.185f, 1.155f, 0.36f),
            new(0.205f, 1.185f, 0.24f)).Path(6);
        Seat.Pair(u, Tube(SkullPlate, subHorn, [0.024f, 0.020f, 0.016f, 0.012f, 0.008f, 0.003f], 6), Id);
        Seat.Rigid(u, Spike(Tooth, 0.026f, 0.14f, 5).Moved(Rot(-48f)), At(0f, 1.072f, 0.66f));
    }
}
