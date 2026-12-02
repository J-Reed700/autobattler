using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A gunmetal rebreather mask worn inside a hood's dark hollow: a bevelled respirator over the lower face with twin
/// cylindrical filter canisters angled low on the cheeks, leaving the brow open for glowing eyes above.
/// </summary>
public sealed record RebreatherMask : IPart
{
    public Seat Seat { get; init; } = Seat.On("head");

    public MaterialSlot Metal { get; init; } = MaterialSlot.Gunmetal;

    public MaterialSlot Accent { get; init; } = MaterialSlot.Armor;

    public void Attach(UnitBuild u)
    {
        Seat.Rigid(u, Box(Metal, 0.098f, 0.078f, 0.068f, 0.016f), At(0f, 1.615f, 0.078f));
        Seat.Rigid(u, Box(Accent, 0.036f, 0.044f, 0.018f, 0.005f), At(0f, 1.615f, 0.11f));
        foreach (float side in new[] { -1f, 1f })
        {
            Matrix4x4 can = Rot(14f, side * 24f, side * -18f) * At(side * 0.048f, 1.592f, 0.086f);
            Seat.Rigid(u, Cyl(Metal, 0.024f, 0.042f, 10, 0.006f).Moved(Rot(90f)), can);
        }
    }
}
