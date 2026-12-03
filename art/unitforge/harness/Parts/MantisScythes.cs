using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A pair of raptorial mantis scythe forelimbs mounted symmetrically from the upper thorax in <see
/// cref="ViewerFrame"/>: armoured upper limbs, cocked mantis forearms, and curved serrated bone-chitin blades with
/// glowing bioluminescent cutting edges. Supports progressive tier escalation via <see cref="DoubleSerrated"/> (broader
/// blades, forearm plates, dorsal barbs) and <see cref="GreatScythe"/> (twin venom channels, wicked back-barbs, and
/// spiked raptorial shoulder armour).
/// </summary>
public sealed record MantisScythes : IPart
{
    public string Bone { get; init; } = "chest";

    /// <summary>Bind-space shoulder midpoint on <see cref="Bone"/>.</summary>
    public Vector3 Pivot { get; init; } = new(0f, 0.56f, 0.62f);

    /// <summary>Overall scale of the scythe forelimbs.</summary>
    public float Scale { get; init; } = 1f;

    /// <summary>Width multiplier on the curved scythe blade profile.</summary>
    public float BladeWidth { get; init; } = 1f;

    /// <summary>Adds a second row of dorsal serrations and heavier forearm armour (elite upgrade).</summary>
    public bool DoubleSerrated { get; init; }

    /// <summary>Upgrades to apex great-scythes with twin venom channels, back-barbs, and spiked shoulders.</summary>
    public bool GreatScythe { get; init; }

    public MaterialSlot Limb { get; init; } = MaterialSlot.Gunmetal;

    public MaterialSlot Armor { get; init; } = MaterialSlot.Armor;

    public MaterialSlot ForearmPlate { get; init; } = MaterialSlot.Plate;

    public MaterialSlot Blade { get; init; } = MaterialSlot.Bone;

    public MaterialSlot EdgeGlow { get; init; } = MaterialSlot.Energy;

    public void Attach(UnitBuild u)
    {
        Matrix4x4 frame = ViewerFrame.On(u, Bone, Pivot);
        foreach (float side in new[] { -1f, 1f }) AttachOne(u, frame, side);
    }

    private void AttachOne(UnitBuild u, Matrix4x4 frame, float side)
    {
        float s = Scale;
        Vector3 sh = new(side * 0.14f, -0.02f, 0.02f);
        Vector3 elbow = new(side * 0.34f * s, -0.22f * s, 0.16f * s);
        Vector3 wrist = new(side * 0.44f * s, 0.20f * s, 0.22f * s);
        u.Rigid(Bone, Ball(Limb, 0.068f * s, 8), At(sh) * frame);
        u.Rigid(Bone, Tube(Limb, [sh, Vector3.Lerp(sh, elbow, 0.5f), elbow], [0.052f * s, 0.044f * s, 0.042f * s],
            8), frame);
        u.Rigid(Bone, Ball(Armor, 0.058f * s, 8), At(elbow) * frame);
        u.Rigid(Bone, Tube(Limb, [elbow, Vector3.Lerp(elbow, wrist, 0.55f), wrist],
            [0.046f * s, 0.054f * s, 0.044f * s], 8), frame);
        MaterialSlot cuff = DoubleSerrated ? ForearmPlate : Armor;
        float cuffW = DoubleSerrated ? 0.082f : 0.060f;
        u.Rigid(Bone, Box(cuff, cuffW * s, 0.25f * s, 0.072f * s, 0.012f)
            .Moved(Rot(0f, 0f, -side * 14f)), At(Vector3.Lerp(elbow, wrist, 0.55f)) * frame);
        if (GreatScythe) AttachShoulderArmour(u, frame, side, sh, elbow, s);
        ScytheBlade(u, frame, side, wrist, s);
    }

    private void AttachShoulderArmour(UnitBuild u, Matrix4x4 frame, float side, Vector3 sh, Vector3 elbow, float s)
    {
        u.Rigid(Bone, Ball(ForearmPlate, 0.095f * s, 0.085f * s, 0.095f * s, 10, 6), At(sh) * frame);
        u.Rigid(Bone, Spike(Blade, 0.032f * s, 0.18f * s, 5).Moved(Rot(0f, 0f, -side * 58f)),
            At(sh + new Vector3(side * 0.05f, 0.04f, 0f)) * frame);
        u.Rigid(Bone, Spike(Blade, 0.026f * s, 0.14f * s, 5).Moved(Rot(0f, 0f, -side * 125f)),
            At(elbow + new Vector3(side * 0.03f, -0.02f, 0f)) * frame);
    }

    private void ScytheBlade(UnitBuild u, Matrix4x4 frame, float side, Vector3 wrist, float s)
    {
        Matrix4x4 at = Matrix4x4.CreateScale(side * s, s, s) * At(wrist) * frame;
        float bw = BladeWidth;
        Vector2[] profile =
        [
            V(-0.02f, -0.04f), V(0.05f * bw, 0.02f), V(0.14f * bw, 0.26f), V(0.175f * bw, 0.56f),
            V(0.085f * bw, 0.85f), V(-0.14f, 1.04f), V(-0.08f, 0.82f), V(0.01f, 0.58f),
            V(0.02f, 0.32f), V(-0.04f, 0.08f),
        ];
        float thick = GreatScythe ? 0.034f : DoubleSerrated ? 0.028f : 0.024f;
        u.Rigid(Bone, Slab(Blade, thick, 0.008f, profile), at);
        Vector3[] glowEdge =
        [
            new(-0.028f, 0.12f, 0f), new(0.008f, 0.34f, 0f), new(-0.005f, 0.58f, 0f),
            new(-0.088f, 0.82f, 0f), new(-0.145f, 1.02f, 0f),
        ];
        u.Rigid(Bone, Tube(EdgeGlow, glowEdge, [0.015f, 0.018f, 0.017f, 0.015f, 0.009f], 6), at);
        AttachInnerTeeth(u, at);
        if (DoubleSerrated) AttachOuterBarbs(u, at, bw);
        if (GreatScythe) AttachGreatChannel(u, at, bw);
    }

    private void AttachInnerTeeth(UnitBuild u, Matrix4x4 at)
    {
        for (int k = 0; k < 4; k++)
        {
            float y = 0.22f + (k * 0.17f);
            float x = k < 2 ? -0.002f : k == 2 ? -0.026f : -0.082f;
            u.Rigid(Bone, Slab(Blade, 0.016f, 0.004f, V(0f, -0.018f), V(-0.062f, 0.012f), V(0f, 0.022f)),
                At(x, y, 0f) * at);
        }
    }

    private void AttachOuterBarbs(UnitBuild u, Matrix4x4 at, float bw)
    {
        float len = GreatScythe ? 0.115f : 0.075f;
        for (int k = 0; k < 4; k++)
        {
            float y = 0.20f + (k * 0.18f);
            float x = (k == 0 ? 0.125f : k == 1 ? 0.165f : k == 2 ? 0.135f : 0.045f) * bw;
            u.Rigid(Bone, Slab(Armor, 0.018f, 0.004f, V(-0.01f, -0.026f), V(len, 0.022f), V(-0.01f, 0.026f)),
                At(x, y, 0f) * at);
        }
    }

    private void AttachGreatChannel(UnitBuild u, Matrix4x4 at, float bw)
    {
        Vector3[] channel =
        [
            new(0.055f * bw, 0.16f, 0f),
            new(0.088f * bw, 0.38f, 0f),
            new(0.082f * bw, 0.62f, 0f),
            new(0.015f * bw, 0.86f, 0f),
        ];
        u.Rigid(Bone, Tube(EdgeGlow, channel, [0.022f, 0.024f, 0.023f, 0.016f], 6), at);
    }
}
