using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A field telemetry backpack with glowing readout bars and a sturdy whip antenna rising behind the shoulder to a
/// glowing beacon tip. Supports an optional armored casing layer for elite variants and a <see cref="PoleBanner"/>
/// flown from the antenna for champion rank.
/// </summary>
public sealed record TelemetryPack : IPart
{
    public Vector3 Mount { get; init; } = new(0f, 1.36f, -0.21f);

    public float AntennaLength { get; init; } = 0.78f;

    public MaterialSlot Pack { get; init; } = MaterialSlot.Armor;

    public MaterialSlot Works { get; init; } = MaterialSlot.Gunmetal;

    public MaterialSlot Glow { get; init; } = MaterialSlot.Energy;

    /// <summary>An armored outer shell over the pack for elite variants.</summary>
    public MaterialSlot? Armored { get; init; }

    /// <summary>Optional banner flown from the upper whip antenna.</summary>
    public PoleBanner? Banner { get; init; }

    public void Attach(UnitBuild u)
    {
        u.Rigid("spine.003", Box(Pack, 0.26f, 0.3f, 0.13f, 0.018f), At(Mount));
        u.Rigid("spine.003", Box(Works, 0.27f, 0.048f, 0.14f, 0.01f), At(Mount + new Vector3(0, -0.065f, 0)));
        u.Rigid("spine.003", Box(Glow, 0.045f, 0.14f, 0.03f, 0.006f), At(Mount + new Vector3(0.12f, 0.035f, 0.01f)));
        if (Armored is { } armor)
        {
            u.Rigid("spine.003", Box(armor, 0.29f, 0.2f, 0.15f, 0.016f), At(Mount + new Vector3(0, 0.045f, -0.01f)));
        }
        Vector3 root = Mount + new Vector3(0.11f, 0.12f, -0.02f);
        Vector3 lean = Vector3.Normalize(new Vector3(0.08f, 1f, -0.08f));
        Matrix4x4 frame = LimbFrame.Square(u, "spine.003", root, Vector3.UnitZ, lean);
        u.Rigid("spine.003", Cyl(Works, 0.028f, 0.08f, 8), frame);
        u.Rigid("spine.003", Tube(Works, [new(0, 0, 0), new(0, AntennaLength * 0.55f, 0),
            new(0, AntennaLength, 0)], [0.022f, 0.018f, 0.014f], 8), frame);
        u.Rigid("spine.003", Cyl(Works, 0.024f, 0.036f, 8), At(0, AntennaLength - 0.015f, 0) * frame);
        u.Rigid("spine.003", Cyl(Glow, 0.022f, 0.052f, 10), At(0, AntennaLength + 0.024f, 0) * frame);
        if (Banner is { } banner)
        {
            Vector3 hang = Vector3.Transform(new Vector3(0, AntennaLength - 0.1f, 0), frame);
            (banner with { Bone = "spine.003", Hang = hang, Lean = lean }).Attach(u);
        }
    }
}
