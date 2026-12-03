using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A sculpted fungal-chitin bell helm for a mushroom-knight: a steep, deep carapace bell flaring over a shadowed
/// face hollow with mauve gill lining underneath, six raised structural chitin ribs sweeping to a reinforced apex,
/// and a scowling front brow beak. Options add armored temple flanges and cheek guards for an elite rank, and a
/// ring of tall lime-tipped stinkhorn spires for a champion crown.
/// </summary>
public sealed record FungalBellHelm : IPart
{
    private static readonly Vector2 Plan = new(1.04f, 1.12f);

    /// <summary>Bell carapace lathe profile as (radius, height), flared brim to apex.</summary>
    private static Vector2[] BellProfile =>
    [
        V(0.255f, 1.665f), V(0.238f, 1.70f), V(0.215f, 1.755f), V(0.185f, 1.815f),
        V(0.142f, 1.872f), V(0.088f, 1.915f), V(0.036f, 1.938f), V(0f, 1.944f),
    ];

    public Seat Seat { get; init; } = Seat.On("head");

    public MaterialSlot Cap { get; init; } = MaterialSlot.Plate;

    public MaterialSlot Ribs { get; init; } = MaterialSlot.Armor;

    public MaterialSlot Gills { get; init; } = MaterialSlot.Trim;

    public MaterialSlot Shadow { get; init; } = MaterialSlot.Abyss;

    public MaterialSlot CrownTip { get; init; } = MaterialSlot.Energy;

    /// <summary>Scales overall bell width.</summary>
    public float Width { get; init; } = 1f;

    /// <summary>Adds armored temple horns, upper carapace collar, and cheek guards (elite upgrade).</summary>
    public bool Reinforced { get; init; }

    /// <summary>Adds a ring of five lime-tipped stinkhorn spires rising from the bell apex (champion crown).</summary>
    public bool Stinkhorns { get; init; }

    /// <summary>Bind-space centre of the dark face hollow beneath the bell brim, where eyes pin.</summary>
    public static Vector3 Hollow => new(0, 1.565f, 0.025f);

    public void Attach(UnitBuild u)
    {
        Seat.Rigid(u, Ball(Shadow, 0.115f, 0.11f, 0.115f, 14, 8), At(Hollow));
        Seat.Rigid(u, Tube(Ribs, [new(0, 1.48f, -0.02f), new(0, 1.56f, -0.01f)], 0.082f, 10), Id);
        Vector2[] bell = [.. BellProfile.Select(p => V(p.X * Width, p.Y))];
        Seat.Rigid(u, Shape.Lathe(Cap, bell, 22, smoothProfile: true, radii: Plan), Id);
        Seat.Rigid(u, Shell(Gills, [V(0.14f * Width, 1.678f), V(0.242f * Width, 1.66f)], 0.018f, 360f, Plan, 90f, 20),
            Id);
        StructuralRibs(u, bell);
        BrowBeak(u);
        if (Reinforced) ElitePlates(u, bell);
        if (Stinkhorns) Spires(u, 1.91f);
    }

    /// <summary>Six raised chitin ribs sweeping from the flared brim to the reinforced apex boss.</summary>
    private void StructuralRibs(UnitBuild u, Vector2[] bell)
    {
        float[] angles = [28f, 90f, 152f, 208f, 270f, 332f];
        foreach (float deg in angles)
        {
            float rad = deg * MathF.PI / 180f;
            Vector3[] path =
            [
                .. bell.Take(bell.Length - 1).Select(p => new Vector3(
                    (p.X - 0.004f) * Plan.X * MathF.Cos(rad), p.Y, (p.X - 0.004f) * Plan.Y * MathF.Sin(rad))),
            ];
            Seat.Rigid(u, Tube(Ribs, path, [0.020f, 0.018f, 0.017f, 0.016f, 0.015f, 0.014f, 0.012f], 6), Id);
        }
        Seat.Rigid(u, Cyl(Ribs, 0.068f * Width, 0.042f, 12), At(0, 1.932f, 0));
    }

    /// <summary>Scowling chitin brow ridge and nasal beak dipping over the centre of the dark face hollow.</summary>
    private void BrowBeak(UnitBuild u)
    {
        float front = 0.245f * Width * Plan.Y;
        Vector3[] brow =
        [
            new(-0.145f * Width, 1.69f, front * 0.72f),
            new(-0.075f * Width, 1.672f, front * 0.94f),
            new(0f, 1.648f, front * 1.04f),
            new(0.075f * Width, 1.672f, front * 0.94f),
            new(0.145f * Width, 1.69f, front * 0.72f),
        ];
        Seat.Rigid(u, Tube(Ribs, brow, [0.016f, 0.02f, 0.024f, 0.02f, 0.016f], 6), Id);
    }

    /// <summary>Elite armor: a chitinous apex cap, cheek mandible guards, and flared temple horns.</summary>
    private void ElitePlates(UnitBuild u, Vector2[] bell)
    {
        Vector2[] upper = [.. bell.Skip(5).Select(p => V(p.X + 0.016f, p.Y + 0.008f))];
        Seat.Rigid(u, Shape.Lathe(Ribs, upper, 20, smoothProfile: true, radii: Plan), Id);
        Seat.Pair(u, Slab(Ribs, 0.024f, 0.006f, V(-0.028f, 0.01f), V(0.032f, -0.015f), V(0.024f, -0.11f), V(-0.02f,
            -0.09f))
            .Moved(Rot(0f, 16f)), At(0.098f, 1.63f, 0.078f));
        Seat.Pair(u, Tube(Cap, [new(0.22f * Width, 1.69f, 0.02f), new(0.295f * Width, 1.735f, 0.05f),
            new(0.335f * Width, 1.80f, 0.06f)], [0.032f, 0.024f, 0.014f], 7), Id);
    }

    /// <summary>Five tapering stinkhorn spires rising from the top boss in <see cref="ViewerFrame"/>.</summary>
    private void Spires(UnitBuild u, float baseY)
    {
        Matrix4x4 frame = ViewerFrame.On(u, Seat.Bone, new Vector3(0, baseY, -0.01f));
        (float X, float H, float Lean)[] horns =
        [
            (-0.15f, 0.21f, -0.04f), (-0.075f, 0.26f, -0.02f), (0f, 0.31f, 0f),
            (0.075f, 0.26f, 0.02f), (0.15f, 0.21f, 0.04f),
        ];
        foreach (var (x, h, lean) in horns)
        {
            Vector3[] path = [new(x, -0.02f, 0), new(x + (lean * 0.5f), h * 0.55f, 0.01f), new(x + lean, h, 0.01f)];
            u.Rigid(Seat.Bone, Tube(Cap, path, [0.032f, 0.025f, 0.019f], 7), frame);
            u.Rigid(Seat.Bone, Ball(CrownTip, 0.031f, 0.036f, 0.031f, 8, 6), At(path[^1]) * frame);
        }
    }
}
