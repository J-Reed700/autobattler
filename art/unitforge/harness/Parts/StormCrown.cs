using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A storm crown of five lightning-rod spikes radiating symmetrically from the hood band in the viewer's plane: each
/// spike tapers from a gunmetal socket through a brass insulator collar to a glowing energy tip.
/// </summary>
public sealed record StormCrown : IPart
{
    private static float[] Angles => [-68f, -34f, 0f, 34f, 68f];

    private static float[] Lengths => [0.16f, 0.21f, 0.24f, 0.21f, 0.16f];

    public Seat Seat { get; init; } = Seat.On("head");

    public MaterialSlot SpikeSlot { get; init; } = MaterialSlot.Gunmetal;

    public MaterialSlot Insulator { get; init; } = MaterialSlot.Trim;

    public MaterialSlot Tip { get; init; } = MaterialSlot.Energy;

    /// <summary>Overall scale of the five spikes.</summary>
    public float Scale { get; init; } = 1f;

    public void Attach(UnitBuild u)
    {
        Matrix4x4 frame = ViewerFrame.On(u, Seat.Bone, new Vector3(0f, 1.77f, 0f), behind: 0.01f);
        for (int k = 0; k < Angles.Length; k++)
        {
            float a = Angles[k] * MathF.PI / 180f, len = Lengths[k] * Scale;
            Vector3 root = new(0.1f * MathF.Sin(a), 0.048f * MathF.Cos(a), 0f);
            Vector3 dir = new(MathF.Sin(a), MathF.Cos(a), 0f);
            Vector3 tip = root + (dir * len);
            Seat.Rigid(u, Tube(SpikeSlot, [root, tip], [0.026f, 0.015f], 8), frame);
            Matrix4x4 ring = Matrix4x4.CreateFromQuaternion(Between(Vector3.UnitY, dir))
                * At(root + (dir * (len * 0.46f))) * frame;
            Seat.Rigid(u, Cyl(Insulator, 0.034f, 0.042f, 10, 0.006f), ring);
            Seat.Rigid(u, Ball(Tip, 0.026f, 8), At(tip) * frame);
        }
    }
}
