using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A plain domed pauldron capping each shoulder, riding the upper arm by default or placed symmetrically in screen
/// space when <see cref="Screen"/> is set; <see cref="Size"/> above 1 makes a heavier pair.
/// </summary>
public sealed record DomePauldrons : IPart
{
    public Seat Seat { get; init; } = Seat.On("upper_arm.L");

    public MaterialSlot Plate { get; init; } = MaterialSlot.Armor;

    /// <summary>
    /// Optional separate material for the right-side partner pauldron; defaults to <see cref="Plate"/>.
    /// </summary>
    public MaterialSlot? RightPlate { get; init; }

    public float Size { get; init; } = 1f;

    /// <summary>
    /// Places both pauldrons symmetrically over the shoulder joints in <see cref="ViewerFrame"/> so raised or twisted
    /// arms never tilt or stagger them.
    /// </summary>
    public bool Screen { get; init; }

    /// <summary>Mirrored bind-space offset from the shoulder joint (+X shifts both pauldrons outward, -Y lowers both).</summary>
    public Vector3 Offset { get; init; }

    public void Attach(UnitBuild u)
    {
        if (Screen) { AttachScreen(u); return; }
        var plan = new Vector2(1f, 0.92f);
        Matrix4x4 cap = Matrix4x4.CreateScale(Size) * Rot(0, 0, -32) * At(new Vector3(0.205f, 1.475f, -0.05f) + Offset);
        if (RightPlate is not { } right)
        {
            Seat.Pair(u, Dome(Plate, 0.105f, 0.075f, seg: 16, ellipse: plan), cap);
            return;
        }
        Seat.Rigid(u, Dome(Plate, 0.105f, 0.075f, seg: 16, ellipse: plan), cap);
        string partner = Seat.Bone.Replace(".L", ".R", StringComparison.Ordinal);
        Seat.Beside(partner).Rigid(u, Dome(right, 0.105f, 0.075f, seg: 16, ellipse: plan), cap * Mirror);
    }

    private void AttachScreen(UnitBuild u)
    {
        var plan = new Vector2(1f, 0.92f);
        Vector3 l = Limbs.Head(u, "upper_arm.L"), r = Limbs.Head(u, "upper_arm.R");
        Vector3 mid = (l + r) * 0.5f, across = ScreenPlane.Across(u);
        float span = MathF.Max(0.18f, MathF.Abs(Vector3.Dot(l - r, across)) * 0.5f) + 0.02f + Offset.X;
        float baseY = MathF.Max(l.Y, r.Y) + 0.01f + Offset.Y;
        foreach (float side in new[] { 1f, -1f })
        {
            MaterialSlot slot = side > 0f ? Plate : (RightPlate ?? Plate);
            Vector3 target = new Vector3(mid.X, baseY, mid.Z) + (across * (span * side)) + (ScreenPlane.Toward(u) * Offset.Z);
            target.Y += ScreenPlane.Lift(u, target - mid);
            Matrix4x4 frame = ViewerFrame.On(u, "spine.003", StanceSpace.Unposed(u, "spine.003", target), 0f);
            Matrix4x4 cap = Matrix4x4.CreateScale(Size) * Rot(0, 0, -28f * side);
            u.Rigid("spine.003", Dome(slot, 0.102f, 0.075f, seg: 16, ellipse: plan), cap * frame);
        }
    }
}
