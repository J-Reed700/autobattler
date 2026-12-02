using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A hellhound's head: a broad skull over a long snout, a burning throat, fangs and tusks, swept horns and pointed ears, and a
/// jaw on its own bone. Pin <see cref="Faces.Hound"/> to the same seat. Drawn on the beast rig.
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
        Seat.Rigid(u, Ball(Hide, 0.1f, 0.085f, 0.1f, 12, 7), At(0, 1.02f, 0.63f));
        Seat.Rigid(u, Box(Hide, 0.2f, 0.04f, 0.06f, 0.014f).Moved(Rot(-12)), At(0, 1.055f, 0.71f));
        Seat.Pair(u, Ball(Hide, 0.06f, 0.055f, 0.07f, 10, 6), At(0.075f, 0.97f, 0.69f));
        Vector3[] snout = [new(0, 1.01f, 0.7f), new(0, 0.99f, 0.8f), new(0, 0.975f, 0.88f), new(0, 0.97f, 0.915f)];
        Seat.Rigid(u, Shape.Sweep(Hide, snout, [0.07f, 0.06f, 0.05f, 0.036f], [0.05f, 0.043f, 0.036f, 0.026f], 10, Vector3.UnitY), Id);
        Seat.Rigid(u, Ball(Maw, 0.026f, 0.019f, 0.018f, 8, 5), At(0, 0.99f, 0.915f));
        Seat.Rigid(u, Box(Maw, 0.085f, 0.014f, 0.2f, 0.004f), At(0, 0.95f, 0.8f));
        Seat.Rigid(u, Ball(Throat, 0.024f, 0.02f, 0.02f, 8, 4), At(0, 0.945f, 0.7f));
        Seat.Pair(u, Box(Horn, 0.01f, 0.014f, 0.13f, 0.002f), At(0.04f, 0.952f, 0.81f));
        Seat.Pair(u, Spike(Horn, 0.014f, 0.07f, 4).Moved(Rot(180)), At(0.042f, 0.962f, 0.875f));
        Seat.Pair(u, Spike(Horn, 0.008f, 0.032f, 4).Moved(Rot(180)), At(0.046f, 0.958f, 0.83f));
        Vector3[] horn = [new(0.05f, 1.075f, 0.665f), new(0.072f, 1.105f, 0.6f), new(0.09f, 1.13f, 0.53f), new(0.1f, 1.15f, 0.46f), new(0.098f, 1.19f, 0.405f)];
        Vector3 root = horn[0];
        Seat.Pair(u, Tube(Horn, horn.Select(p => root + ((p - root) * Horns)).ToArray(), [0.03f, 0.026f * Horns, 0.019f * Horns, 0.011f * Horns, 0.003f], 7), Id);
        Matrix4x4 ear = Rot(-12, 24, -34);
        Seat.Pair(u, Slab(Hide, 0.014f, 0.005f, V(-0.036f, 0), V(0.036f, 0), V(0.006f, 0.15f)).Moved(ear), At(0.085f, 1.06f, 0.6f));
        Seat.Pair(u, Slab(Flesh, 0.004f, 0.001f, V(-0.018f, 0.012f), V(0.018f, 0.012f), V(0.005f, 0.1f)).Moved(At(0, 0, 0.009f) * ear), At(0.085f, 1.06f, 0.6f));
    }

    private void Jaw(UnitBuild u)
    {
        Seat jaw = Seat.Beside(JawBone);
        Vector3[] line = [new(0, 0.94f, 0.66f), new(0, 0.93f, 0.76f), new(0, 0.918f, 0.85f), new(0, 0.914f, 0.885f)];
        jaw.Rigid(u, Shape.Sweep(Hide, line, [0.06f, 0.052f, 0.04f, 0.028f], [0.028f, 0.024f, 0.02f, 0.014f], 8, Vector3.UnitY), JawPose);
        jaw.Rigid(u, Box(Maw, 0.07f, 0.01f, 0.19f, 0.003f), At(0, 0.951f, 0.79f) * JawPose);
        jaw.Rigid(u, Ball(Flesh, 0.03f, 0.01f, 0.07f, 8, 4), At(0, 0.956f, 0.77f) * JawPose);
        jaw.Pair(u, Spike(Horn, 0.012f, 0.05f, 4), At(0.034f, 0.945f, 0.862f) * JawPose);
        jaw.Pair(u, Box(Horn, 0.009f, 0.012f, 0.1f, 0.002f), At(0.036f, 0.952f, 0.8f) * JawPose);
    }
}
