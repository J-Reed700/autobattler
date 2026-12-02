using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A fat mortar tube held at the shoulder, canted up along <see cref="Aim"/> in the stance: the rear fist closes on a
/// grip post under the baseplate, the front fist on a <see cref="ForegripPost"/> under the barrel, and the barrel rises
/// in trim bands to a muzzle bell ringed with a glowing lip. With <see cref="Spikes"/> two long stabilizer spikes drop
/// from a plate strapped low on the back and are planted in the ground behind the unit, one to each side, each on a
/// flat foot plate. <see cref="Jacket"/> sleeves the barrel's middle in an armoured shell. A siege mortar, a rocket
/// tube, a shoulder-held cannon.
/// </summary>
public sealed record MortarTube : IPart
{
    /// <summary>The fist on the rear grip, under the baseplate.</summary>
    public string Hand { get; init; } = "hand.L";

    /// <summary>The fist on the front grip, under the barrel.</summary>
    public string Fore { get; init; } = "hand.R";

    /// <summary>The way the barrel points, in the unit's stance.</summary>
    public Vector3 Aim { get; init; } = new(-0.7f, 0.65f, 0.15f);

    /// <summary>The way the rear grip rises from its fist to the barrel, in the unit's stance.</summary>
    public Vector3 Rise { get; init; } = new(-0.7f, 0.7f, -0.1f);

    public float Length { get; init; } = 0.9f;

    /// <summary>The bone the stabilizer plate is strapped to.</summary>
    private const string Back = "spine.003";

    /// <summary>How far the baseplate sits behind the grip, along the barrel.</summary>
    private const float Rear = 0.3f;

    public float Radius { get; init; } = 0.07f;

    /// <summary>The stabilizer plate's centre on the back, in the back bone's bind space.</summary>
    public Vector3 Anchor { get; init; } = new(0f, 1.16f, -0.2f);

    /// <summary>How far the stabilizer spikes splay either side of the unit and back from the baseplate.</summary>
    public Vector2 Splay { get; init; } = new(0.5f, 0.25f);

    /// <summary>The stabilizer spikes, when set.</summary>
    public MaterialSlot? Spikes { get; init; }

    /// <summary>An armoured sleeve over the barrel's middle, when set.</summary>
    public MaterialSlot? Jacket { get; init; }

    public MaterialSlot Barrel { get; init; } = MaterialSlot.Gunmetal;

    /// <summary>The bands and the baseplate.</summary>
    public MaterialSlot Trim { get; init; } = MaterialSlot.Trim;

    /// <summary>The glowing lip of the muzzle.</summary>
    public MaterialSlot Glow { get; init; } = MaterialSlot.Energy;

    public void Attach(UnitBuild u)
    {
        Matrix4x4 fist = Hands.Grip(u, Hand, Rise);
        u.Rigid(Hand, Tube(Barrel, [new(0, -0.1f, 0), new(0, 0.12f, 0)], 0.016f, 8), fist);
        u.Rigid(Hand, Box(Trim, 0.05f, 0.03f, 0.05f, 0.008f), At(0, -0.11f, 0) * fist);
        Vector3 along = LimbFrame.InFrame(u, Hand, fist, Aim);
        Matrix4x4 frame = Matrix4x4.CreateFromQuaternion(Between(Vector3.UnitY, along))
            * At(new Vector3(0, 0.12f + Radius, 0) - (Rear * along)) * fist;
        u.Rigid(Hand, Cyl(Trim, Radius * 1.5f, 0.05f, 10), At(0, -0.03f, 0) * frame);
        u.Rigid(Hand, Tube(Barrel, [new(0, 0, 0), new(0, Length * 0.82f, 0), new(0, Length, 0)], [Radius, Radius,
            Radius * 1.3f], 12), frame);
        foreach (float y in new[] { 0.14f, Length * 0.62f }) u.Rigid(Hand, Cyl(Trim, Radius * 1.12f, 0.035f, 12), At(0,
            y, 0) * frame);
        u.Rigid(Hand, Cyl(Glow, Radius * 1.34f, 0.022f, 12), At(0, Length + 0.005f, 0) * frame);
        if (Jacket is { } sleeve) u.Rigid(Hand, Cyl(sleeve, Radius * 1.3f, Length * 0.3f, 10), At(0, Length * 0.4f,
            0) * frame);
        if (Spikes is { } spike) Planted(u, spike);
        ForegripPost.Attach(u, new(Fore, Hand, At(0, Length * 0.3f, 0) * frame, Aim), Barrel, Trim);
    }

    /// <summary>
    /// Two spikes from a plate strapped low on the back down to the ground, behind the unit and to either side.
    /// </summary>
    private void Planted(UnitBuild u, MaterialSlot spike)
    {
        Matrix4x4 frame = LimbFrame.Square(u, Back, Anchor, Vector3.UnitZ, Vector3.UnitY);
        u.Rigid(Back, Cyl(Trim, Radius * 1.5f, 0.05f, 10), frame);
        Vector3 base0 = StanceSpace.Posed(u, Back, Vector3.Transform(Vector3.Zero, frame));
        foreach (float side in new[] { -1f, 1f })
        {
            Vector3 foot = StanceSpace.Unposed(u, Back, new Vector3(base0.X + (side * Splay.X), 0f, base0.Z - Splay.Y));
            Vector3 root = Vector3.Transform(new Vector3(side * Radius, -0.02f, 0), frame);
            u.Rigid(Back, Tube(spike, [root, Vector3.Lerp(root, foot, 0.5f), foot], [0.05f, 0.046f, 0.04f], 6), Id);
            u.Rigid(Back, Cyl(Barrel, 0.075f, 0.03f, 8), LimbFrame.Square(u, Back, Vector3.Zero, Vector3.UnitZ,
                Vector3.UnitY) * At(foot));
        }
    }
}
