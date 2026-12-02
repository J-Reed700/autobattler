using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A closed great-helm with a fan crest. A flat-crowned barrel of plate covers the whole head. A dark eye slit runs
/// across the front, split by a gilded strip down the face, with an eye burning in it either side of the strip. The
/// slit and the eyes are drawn as pixels, on one level row: a slit modelled in the turned helm steps a row lower on the
/// near side, taking the near eye with it, and rounds two pixels tall on one tier and one on the next. Gilded bands run
/// round the brow and the rim. A half-round fan of gold ribs stands across the crown from ear to ear, so it faces the
/// viewer whole once the head is squared to the camera. Hide the head bone under it. The Aegis batch owns the plain
/// great-helm; this is the Forge's crested one.
/// </summary>
public sealed record FanCrestHelm : IPart
{
    /// <summary>The barrel's profile as (radius, height), rim to crown, in the head's bind space.</summary>
    private static Vector2[] Barrel =>
    [
        V(0f, 1.528f), V(0.092f, 1.528f), V(0.104f, 1.56f), V(0.11f, 1.62f), V(0.112f, 1.7f), V(0.108f, 1.78f), V(0.098f, 1.83f),
        V(0.075f, 1.862f), V(0.04f, 1.876f), V(0f, 1.88f),
    ];

    /// <summary>
    /// The brow band's profile, bottom to top: standing proud of the barrel at its foot and leaning back to it at its
    /// top, so it leaves no ledge. A ledge along its top edge outlines as dark nubs at the far side of the helm and as
    /// a pair of dots over the face strip, which read as a second face.
    /// </summary>
    private static Vector2[] BrowBand => [V(0.1145f, 1.722f), V(0.1105f, 1.748f)];

    /// <summary>The helm is deeper front to back than it is wide.</summary>
    private static readonly Vector2 Plan = new(1f, 1.12f);

    public Seat Seat { get; init; } = Seat.On("head");

    /// <summary>How far the fan's ribs reach from the middle of the crown: half the fan's width.</summary>
    public float Crest { get; init; } = 0.2f;

    public MaterialSlot Metal { get; init; } = MaterialSlot.Armor;

    /// <summary>The brow and rim bands, the face strip and the fan.</summary>
    public MaterialSlot Gilt { get; init; } = MaterialSlot.Gold;

    /// <summary>The eyes' glow and core colours.</summary>
    public (string Glow, string Core) Glare { get; init; } = ("#dfe4ee", "#ffffff");

    /// <summary>A glowing inlay filling the fan inside its gilded ribs, when set: the champion's flame plume.</summary>
    public MaterialSlot? Inlay { get; init; }

    public void Attach(UnitBuild u)
    {
        Seat.Rigid(u, Shape.Lathe(Metal, Barrel, 22, smoothProfile: true, radii: Plan), Id);
        Seat.Rigid(u, Shell(Gilt, BrowBand, 0.008f, 360f, Plan, 90f, 22), Id);
        Seat.Rigid(u, Shell(Gilt, [V(0.094f, 1.524f), V(0.104f, 1.556f)], 0.008f, 360f, Plan, 90f, 22), Id);
        Seat.Rigid(u, Box(Gilt, 0.026f, 0.19f, 0.014f, 0.004f), At(0, 1.64f, 0.122f));
        Seat.Rigid(u, Fan(Gilt, Crest, 0.018f), Id);
        if (Inlay is { } glow) Seat.Rigid(u, Fan(glow, Crest * 0.8f, 0.024f), Id);
        Seat.Face(u, Centre);
        Seat.Face(u, Visor);
    }

    /// <summary>
    /// A whole-face mark with no ink on the face strip. The render frames on a unit's first whole-face mark, so the
    /// strip lands on the same pixels of every tier.
    /// </summary>
    private static FaceMark Centre => new(new Vector3(0, 1.702f, 0.129f), Vector3.UnitZ, Stamp.Mirrored(Stamp.Palette(), 0, ","));

    /// <summary>
    /// The eye slit and the eyes in it, as one row of pixels from the face strip, which it leaves bare, out to the
    /// helm's edges: a white eye of two pixels either side of the strip, the helm turned square to the viewer. The row
    /// lands only on the helm's plate and reaches as deep as the plate's far edge, so the slit stops at the silhouette
    /// however big the tier's helm is. At board size each eye is one core pixel.
    /// </summary>
    private FaceMark Visor
    {
        get
        {
            var ink = Stamp.Palette(('k', "#08060c"), ('g', Glare.Glow), ('G', Glare.Core));
            return new(new Vector3(0, 1.702f, 0.129f), Vector3.UnitZ, Stamp.Of(ink, "kkgGkk.kkGgkk"), Small: Stamp.Of(ink, "kkGk.kGkk"), Skin: Metal, Reach: 0.14f);
        }
    }

    /// <summary>
    /// The fan: five ribs on a half round over the crown from ear to ear, notched deep between them so each rib reads
    /// at token size; seven shallow ribs read as a tuft of hair.
    /// </summary>
    private static Shape Fan(MaterialSlot slot, float reach, float depth)
    {
        const float baseY = 1.85f;
        var outline = new List<Vector2> { V(0.07f, baseY) };
        for (int i = 0; i < 5; i++)
        {
            float tip = (18f + (i * 36f)) * MathF.PI / 180f, notch = tip + (18f * MathF.PI / 180f);
            outline.Add(V(reach * MathF.Cos(tip), baseY + (reach * MathF.Sin(tip))));
            if (i < 4) outline.Add(V(reach * 0.62f * MathF.Cos(notch), baseY + (reach * 0.62f * MathF.Sin(notch))));
        }
        outline.Add(V(-0.07f, baseY));
        outline.Reverse();
        return Slab(slot, depth, 0.004f, [.. outline]);
    }
}
