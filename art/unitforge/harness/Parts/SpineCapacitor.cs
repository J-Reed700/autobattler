using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A spine-mounted capacitor drum with power cables curving out to both forearms: a vertical cylinder on the back
/// capped with brass rings, optionally armoured with white flanking plates for an elite unit.
/// </summary>
public sealed record SpineCapacitor : IPart
{
    public string Bone { get; init; } = "spine.003";

    public Vector3 Mount { get; init; } = new(0f, 1.32f, -0.17f);

    public MaterialSlot Body { get; init; } = MaterialSlot.Armor;

    public MaterialSlot Trim { get; init; } = MaterialSlot.Trim;

    public MaterialSlot Cable { get; init; } = MaterialSlot.Gunmetal;

    /// <summary>Armour plates flanking the capacitor cylinder when set.</summary>
    public MaterialSlot? Armour { get; init; }

    public void Attach(UnitBuild u)
    {
        Matrix4x4 frame = LimbFrame.Square(u, Bone, Mount, Vector3.UnitZ, Vector3.UnitY);
        u.Rigid(Bone, Faceted.Solid(Body, 10, Faceted.Viewer,
            V(0f, -0.21f), V(0.085f, -0.21f), V(0.085f, 0.21f), V(0f, 0.21f)), frame);
        foreach (float y in new[] { -0.17f, 0.17f })
        {
            u.Rigid(Bone, Faceted.Band(Trim, 10, Faceted.Viewer, 0.082f, 0.096f, y - 0.022f, y + 0.022f), frame);
        }
        if (Armour is { } plate)
        {
            foreach (float side in new[] { -1f, 1f })
            {
                u.Rigid(Bone, Box(plate, 0.042f, 0.36f, 0.14f, 0.01f), At(side * 0.095f, 0f, 0f) * frame);
            }
        }
        AttachCables(u, frame);
    }

    private void AttachCables(UnitBuild u, Matrix4x4 frame)
    {
        foreach (string side in new[] { ".L", ".R" })
        {
            float s = side == ".L" ? 1f : -1f;
            Vector3 root = StanceSpace.Posed(u, Bone, Vector3.Transform(new Vector3(s * 0.075f, 0.14f, 0.02f), frame));
            Vector3 elbow = StanceSpace.Posed(u, "forearm" + side,
                Vector3.Transform(Gauntlets.Elbow + new Vector3(0.08f, 0f, 0f), s < 0f ? Mirror : Matrix4x4.Identity));
            Vector3 mid = Vector3.Lerp(root, elbow, 0.5f) + new Vector3(s * 0.12f, -0.14f, -0.04f);
            u.Rigid(Bone, Tube(Cable, StanceSpace.Unposed(u, Bone, [root, mid, elbow]), 0.017f, 6), Id);
        }
    }
}
