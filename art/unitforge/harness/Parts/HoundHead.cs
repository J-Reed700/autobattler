using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A hellhound's head: a broad skull over a long snout, a burning throat, fangs and tusks, swept horns and pointed
/// ears, and a jaw on its own bone. Pin <see cref="Faces.Hound"/> to the same seat. Drawn on the beast rig.
/// </summary>
public sealed record HoundHead : IPart
{
    public Seat Seat { get; init; } = Seat.On("head");

    public string JawBone { get; init; } = "jaw";

    /// <summary>Opens the jaw, in the head's own frame, before the seat's move.</summary>
    public Matrix4x4 JawPose { get; init; } = Matrix4x4.Identity;

    /// <summary>Scales the horns from their roots: longer from elite up.</summary>
    public float Horns { get; init; } = 1f;

    public MaterialSlot Hide { get; init; } = MaterialSlot.Hide;

    /// <summary>Horns, fangs and tusks.</summary>
    public MaterialSlot Horn { get; init; } = MaterialSlot.Bone;

    /// <summary>The inner ears and the tongue.</summary>
    public MaterialSlot Flesh { get; init; } = MaterialSlot.Cloth;

    public MaterialSlot Throat { get; init; } = MaterialSlot.Energy;

    public MaterialSlot Maw { get; init; } = MaterialSlot.Abyss;

    public void Attach(UnitBuild u)
    {
        Skull(u);
        Jaw(u);
    }

    private void Skull(UnitBuild u)
    {
        Seat.Rigid(u, Ball(Hide, 0.102f, 0.086f, 0.104f, 12, 7), At(0, 1.02f, 0.635f));
        Seat.Rigid(u, Box(Hide, 0.18f, 0.034f, 0.058f, 0.015f).Moved(Rot(-14)), At(0, 1.052f, 0.70f));
        Seat.Pair(u, Ball(Hide, 0.058f, 0.052f, 0.07f, 10, 6), At(0.072f, 0.972f, 0.685f));
        Vector3[] snout =
            [new(0, 1.01f, 0.69f), new(0, 0.992f, 0.79f), new(0, 0.978f, 0.875f), new(0, 0.972f, 0.915f)];
        Seat.Rigid(u, Shape.Sweep(Hide, snout, [0.072f, 0.06f, 0.048f, 0.035f],
            [0.048f, 0.041f, 0.034f, 0.025f], 10, Vector3.UnitY), Id);
        Seat.Rigid(u, Ball(Maw, 0.026f, 0.019f, 0.018f, 8, 5), At(0, 0.992f, 0.915f));
        Vector3[] palate =
            [new(0, 0.976f, 0.64f), new(0, 0.968f, 0.75f), new(0, 0.960f, 0.84f), new(0, 0.954f, 0.895f)];
        Seat.Rigid(u, Shape.Sweep(Maw, palate, [0.056f, 0.048f, 0.036f, 0.024f],
            [0.026f, 0.022f, 0.018f, 0.014f], 8, Vector3.UnitY), Id);
        Seat.Rigid(u, Box(Maw, 0.088f, 0.095f, 0.14f, 0.006f), At(0f, 0.946f, 0.705f));
        Seat.Rigid(u, Ball(Throat, 0.022f, 0.018f, 0.02f, 8, 4), At(0, 0.948f, 0.735f));
        Seat.Pair(u, Spike(Horn, 0.015f, 0.068f, 5).Moved(Rot(168)), At(0.035f, 0.960f, 0.875f));
        Seat.Pair(u, Spike(Horn, 0.012f, 0.042f, 5).Moved(Rot(170)), At(0.040f, 0.960f, 0.822f));
        Seat.Pair(u, Spike(Horn, 0.011f, 0.034f, 5).Moved(Rot(170)), At(0.042f, 0.964f, 0.770f));
        Vector3[] horn =
        [
            new(0.05f, 1.075f, 0.665f), new(0.072f, 1.105f, 0.6f), new(0.09f, 1.13f, 0.53f),
            new(0.1f, 1.15f, 0.46f), new(0.098f, 1.19f, 0.405f),
        ];
        Vector3 root = horn[0];
        Seat.Pair(u, Tube(Horn, horn.Select(p => root + ((p - root) * Horns)).ToArray(),
            [0.032f, 0.028f * Horns, 0.022f * Horns, 0.014f * Horns, 0.006f], 7), Id);
        Matrix4x4 ear = Rot(-12, 24, -34);
        Seat.Pair(u, Slab(Hide, 0.014f, 0.005f, V(-0.036f, 0), V(0.036f, 0), V(0.006f, 0.15f))
            .Moved(ear), At(0.085f, 1.06f, 0.6f));
        Seat.Pair(u, Slab(Flesh, 0.004f, 0.001f, V(-0.018f, 0.012f), V(0.018f, 0.012f), V(0.005f, 0.1f))
            .Moved(At(0, 0, 0.009f) * ear), At(0.085f, 1.06f, 0.6f));
    }

    private void Jaw(UnitBuild u)
    {
        Seat jaw = Seat.Beside(JawBone);
        Vector3[] line = [new(0, 0.94f, 0.66f), new(0, 0.93f, 0.76f), new(0, 0.918f, 0.85f), new(0, 0.914f, 0.885f)];
        jaw.Rigid(u, Shape.Sweep(Hide, line, [0.06f, 0.052f, 0.04f, 0.028f],
            [0.028f, 0.024f, 0.02f, 0.014f], 8, Vector3.UnitY), JawPose);
        Vector3[] mawFloor =
            [new(0, 0.960f, 0.63f), new(0, 0.948f, 0.75f), new(0, 0.934f, 0.84f), new(0, 0.926f, 0.882f)];
        jaw.Rigid(u, Shape.Sweep(Maw, mawFloor, [0.050f, 0.042f, 0.032f, 0.020f],
            [0.024f, 0.020f, 0.016f, 0.012f], 8, Vector3.UnitY), JawPose);
        jaw.Rigid(u, Box(Maw, 0.080f, 0.062f, 0.11f, 0.006f), At(0f, 0.962f, 0.68f) * JawPose);
        jaw.Rigid(u, Ball(Flesh, 0.028f, 0.009f, 0.065f, 8, 4), At(0, 0.948f, 0.775f) * JawPose);
        jaw.Pair(u, Spike(Horn, 0.013f, 0.052f, 5).Moved(Rot(-14)), At(0.031f, 0.942f, 0.858f) * JawPose);
        jaw.Pair(u, Spike(Horn, 0.010f, 0.034f, 5).Moved(Rot(-14)), At(0.035f, 0.946f, 0.800f) * JawPose);
    }
}
