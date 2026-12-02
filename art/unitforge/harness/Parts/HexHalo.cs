using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// An open arc of hex shards fanned above and behind the head like a halo: each shard a hexagonal plate pointing out from
/// the arc's centre with a glowing hex inlaid in its face, optionally strung on a band behind them so the shards read as one
/// crown. Stretched, the shards become tall crystal blades rising from the arc, the middle one tallest. Without an inlay and
/// with a glowing border, a few big shards stood upright over the shoulders become hovering shield plates. The arc stands upright
/// in the unit's stance whatever the bone's tilt or thickness, facing along <see cref="Face"/>, so its hexes stay regular.
/// </summary>
public sealed record HexHalo : IPart
{
    public string Bone { get; init; } = "head";

    /// <summary>The arc's centre in the bind pose: by default just behind the crown of a helmed head.</summary>
    public Vector3 Centre { get; init; } = new(0f, 1.84f, -0.1f);

    /// <summary>Where the arc faces in the unit's stance. Keep it level.</summary>
    public Vector3 Face { get; init; } = Vector3.UnitZ;

    public int Count { get; init; } = 5;

    public float Radius { get; init; } = 0.4f;

    /// <summary>The angle the arc covers, centred on straight up, in degrees.</summary>
    public float Span { get; init; } = 130f;

    /// <summary>Each shard's corner radius.</summary>
    public float Shard { get; init; } = 0.1f;

    /// <summary>Draws each shard out along its ray from the arc's centre, its inner tip staying put: above 1 for blades.</summary>
    public float Stretch { get; init; } = 1f;

    /// <summary>How much less the end shards are stretched than the middle one, as a share of the stretch.</summary>
    public float Falloff { get; init; }

    /// <summary>How far, in degrees, each shard's outer end leans back from the arc's face: the shards curve round the unit like a shallow bowl, each catching the light a little differently and showing its thickness.</summary>
    public float Lean { get; init; }

    /// <summary>Keeps every shard standing on a point instead of pointing along its ray, so all of them draw the same hex: a hex turned an odd angle breaks into a ragged blob at token size.</summary>
    public bool Upright { get; init; }

    public MaterialSlot Plate { get; init; } = MaterialSlot.Plate;

    /// <summary>The inlay's size as a share of the shard.</summary>
    public float Inset { get; init; } = 0.55f;

    /// <summary>A border round each shard, when set: a slightly larger hex behind it.</summary>
    public MaterialSlot? Edge { get; init; } = MaterialSlot.Trim;

    /// <summary>The border's width.</summary>
    public float EdgeWidth { get; init; } = 0.022f;

    /// <summary>The glowing hex set in each shard's face, when set.</summary>
    public MaterialSlot? Inlay { get; init; } = MaterialSlot.Energy;

    /// <summary>A band behind the shards' inner halves running the length of the arc, when set.</summary>
    public MaterialSlot? Band { get; init; }

    public void Attach(UnitBuild u)
    {
        Matrix4x4 frame = LimbFrame.Square(u, Bone, Centre, Face, Vector3.UnitY);
        for (int k = 0; k < Count; k++)
        {
            float t = Count > 1 ? (k / (float)(Count - 1)) - 0.5f : 0f, turn = Span * t;
            float stretch = 1f + ((Stretch - 1f) * (1f - (Falloff * 2f * MathF.Abs(t)))), reach = Radius + (Shard * (stretch - 1f));
            Matrix4x4 shard = Matrix4x4.CreateScale(1f, stretch, 1f) * Rot(-Lean, 0, Upright ? 0f : turn) * At(-reach * MathF.Sin(turn * MathF.PI / 180f), reach * MathF.Cos(turn * MathF.PI / 180f), 0) * frame;
            u.Rigid(Bone, Slab(Plate, 0.026f, 0.006f, Polygons.Regular(6, Shard)), shard);
            if (Edge is { } edge) u.Rigid(Bone, Slab(edge, 0.02f, 0.005f, Polygons.Regular(6, Shard + EdgeWidth)), At(0, 0, -0.008f) * shard);
            if (Inlay is { } inlay) u.Rigid(Bone, Slab(inlay, 0.012f, 0.003f, Polygons.Regular(6, Shard * Inset)), At(0, 0, 0.012f) * shard);
        }
        if (Band is { } band) Strung(u, frame, band);
    }

    /// <summary>The band: an arc through the shards' inner halves, set just behind them.</summary>
    private void Strung(UnitBuild u, Matrix4x4 frame, MaterialSlot band)
    {
        float reach = Radius - (Shard * 0.4f);
        Vector3[] arc = Enumerable.Range(0, 17).Select(k => Span * ((k / 16f) - 0.5f) * MathF.PI / 180f)
            .Select(a => new Vector3(-reach * MathF.Sin(a), reach * MathF.Cos(a), -0.026f)).ToArray();
        u.Rigid(Bone, Tube(band, arc, Shard * 0.3f, 8, 0.5f, Vector3.UnitZ), frame);
    }
}
