using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A frontier military helmet: a smooth rounded shell over the whole head with a brow band, an optional armored crown
/// ridge, a dark visor recess or circular monoeye bezel across the eyes, and optional twin respirator filter cans
/// angled low on the cheeks flanking a central respirator snout. Covers the standard head, so hide the head bone.
/// Marks the visor's centre for symmetric framing; pair with <see cref="Faces.LegionGoggles"/> or
/// <see cref="Faces.LegionMonoeye"/> on the same seat.
/// </summary>
public sealed record RespiratorHelm : IPart
{
    private static readonly Vector3 Centre = new(0, 1.705f, 0.004f), Size = new(0.224f, 0.288f, 0.236f);

    /// <summary>The visor's front-centre on the helm face, in the head's bind space.</summary>
    public static readonly Vector3 VisorPoint = new(0, 1.712f, Centre.Z + (Size.Z / 2f) + 0.004f);

    /// <summary>The monoeye lens front-centre, protruding slightly further than the standard visor.</summary>
    public static readonly Vector3 MonoeyePoint = new(0, 1.712f, Centre.Z + (Size.Z / 2f) + 0.018f);

    public Seat Seat { get; init; } = Seat.On("head");

    public MaterialSlot Metal { get; init; } = MaterialSlot.Armor;

    /// <summary>The brow ridge and optional armored crest.</summary>
    public MaterialSlot Trim { get; init; } = MaterialSlot.Armor;

    /// <summary>The dark visor recess, snout vent, monoeye bezel and cheek filter cans.</summary>
    public MaterialSlot Works { get; init; } = MaterialSlot.Gunmetal;

    /// <summary>A dark recess behind the visor.</summary>
    public MaterialSlot Opening { get; init; } = MaterialSlot.Abyss;

    /// <summary>Adds twin angled respirator filter cans low on the cheeks.</summary>
    public bool Filters { get; init; } = true;

    /// <summary>Adds a raised armored ridge along the crown, for elite variants.</summary>
    public bool Ridge { get; init; }

    /// <summary>Swaps the wide goggle recess for a protruding circular monoeye lens housing.</summary>
    public bool Monoeye { get; init; }

    public void Attach(UnitBuild u)
    {
        float front = Centre.Z + (Size.Z / 2f);
        Seat.Rigid(u, Box(Metal, Size.X, Size.Y, Size.Z, 0.082f), At(Centre));
        Seat.Rigid(u, Box(Trim, Size.X + 0.012f, 0.024f, Size.Z * 0.52f, 0.01f),
            At(0, 1.748f, front - (Size.Z * 0.24f) + 0.006f));
        if (Monoeye)
        {
            Seat.Rigid(u, Cyl(Works, 0.056f, 0.032f, 14).Moved(Rot(90)), At(0, VisorPoint.Y, front - 0.002f));
            Seat.Rigid(u, Cyl(Opening, 0.04f, 0.014f, 14).Moved(Rot(90)), At(0, VisorPoint.Y, front + 0.009f));
        }
        else
        {
            Seat.Rigid(u, Box(Opening, 0.178f, 0.036f, 0.024f, 0.006f), At(0, VisorPoint.Y, front - 0.004f));
        }
        if (Ridge)
        {
            Seat.Rigid(u, Box(Trim, 0.044f, 0.046f, Size.Z * 0.84f, 0.012f),
                At(0, Centre.Y + (Size.Y / 2f) + 0.004f, Centre.Z - 0.008f));
        }
        if (Filters) AttachFilters(u, front);
        Seat.Face(u, CentreMark);
    }

    private void AttachFilters(UnitBuild u, float front)
    {
        Seat.Rigid(u, Box(Metal, 0.072f, 0.068f, 0.046f, 0.016f), At(0, 1.625f, front - 0.002f));
        Matrix4x4 can = Rot(78f, 0, -28f) * At(0.082f, 1.615f, front - 0.016f);
        Seat.Pair(u, Cyl(Works, 0.028f, 0.052f, 10), can);
        Seat.Pair(u, Cyl(Opening, 0.022f, 0.01f, 10), At(0, 0.026f, 0) * can);
    }

    private FaceMark CentreMark =>
        new(Monoeye ? MonoeyePoint : VisorPoint, Vector3.UnitZ, Stamp.Mirrored(Stamp.Palette(), 0, ","));
}
