using System.Collections.Immutable;
using System.Numerics;

namespace PixelForge.Sdf;

/// <summary>An ordered list of parts combined left to right; the whole scene the raymarcher sees.</summary>
public sealed class SdfModel
{
    private readonly PartEntry[] _entries;

    public SdfModel(ImmutableArray<SdfPart> parts)
    {
        if (parts.IsDefaultOrEmpty)
        {
            throw new ArgumentException("A model needs at least one part.", nameof(parts));
        }

        Parts = parts;
        _entries = BuildEntries(parts, out Vector3 boundsMin, out Vector3 boundsMax);
        BoundsMin = boundsMin;
        BoundsMax = boundsMax;
    }

    public ImmutableArray<SdfPart> Parts { get; }

    public Vector3 BoundsMin { get; }

    public Vector3 BoundsMax { get; }

    public bool IntersectBounds(Vector3 origin, Vector3 direction, float padding, out float tEnter, out float tExit)
    {
        Vector3 min = BoundsMin - new Vector3(padding);
        Vector3 max = BoundsMax + new Vector3(padding);
        tEnter = float.NegativeInfinity;
        tExit = float.PositiveInfinity;
        return ClipSlab(origin.X, direction.X, min.X, max.X, ref tEnter, ref tExit)
            && ClipSlab(origin.Y, direction.Y, min.Y, max.Y, ref tEnter, ref tExit)
            && ClipSlab(origin.Z, direction.Z, min.Z, max.Z, ref tEnter, ref tExit)
            && tExit >= MathF.Max(tEnter, 0f);
    }

    public SdfSample Sample(Vector3 p)
    {
        float best = float.MaxValue;
        MaterialSlot material = MaterialSlot.None;
        int groupId = 0;
        int toneBias = 0;
        PartEntry[] entries = _entries;
        for (int i = 0; i < entries.Length; i++)
        {
            best = ApplyPart(in entries[i], p, best, ref material, ref groupId, ref toneBias);
        }

        return new SdfSample(best, material, groupId, toneBias);
    }

    private static float ApplyPart(
        in PartEntry entry,
        Vector3 p,
        float best,
        ref MaterialSlot material,
        ref int groupId,
        ref int toneBias)
    {
        Vector3 delta = p - entry.Position;
        float distSq = delta.LengthSquared();
        return entry.Operation switch
        {
            PartOperation.Union when best < float.MaxValue && OutsideLimit(distSq, best + entry.Reach) => best,
            PartOperation.Union => SampleUnion(in entry, Vector3.Transform(delta, entry.InverseRotation), best, ref material, ref groupId, ref toneBias),
            PartOperation.Subtract when best == float.MaxValue || OutsideLimit(distSq, -best + entry.Reach) => best,
            PartOperation.Subtract => SmoothSubtract(best, entry.Shape.Distance(Vector3.Transform(delta, entry.InverseRotation)), entry.Blend),
            PartOperation.Intersect when best < float.MaxValue => SmoothIntersect(best, entry.Shape.Distance(Vector3.Transform(delta, entry.InverseRotation)), entry.Blend),
            PartOperation.Intersect => best,
            _ => throw new ArgumentOutOfRangeException(nameof(entry), entry.Operation, "Unsupported part operation."),
        };
    }

    private static float SampleUnion(
        in PartEntry entry,
        Vector3 local,
        float best,
        ref MaterialSlot material,
        ref int groupId,
        ref int toneBias)
    {
        if (entry.Shape is GroupShape group)
        {
            SdfSample sub = group.SampleLocal(local);
            if (sub.Distance < best)
            {
                material = sub.Material != MaterialSlot.None ? sub.Material : entry.Material;
                groupId = sub.GroupId != 0 ? sub.GroupId : entry.GroupId;
                toneBias = sub.ToneBias;
            }

            return SmoothUnion(best, sub.Distance, entry.Blend);
        }

        float d = entry.Shape.Distance(local);
        if (d < best)
        {
            (material, toneBias) = entry.Pattern is null ? (entry.Material, 0) : entry.Pattern.Evaluate(local, entry.Material);
            groupId = entry.GroupId;
        }

        return SmoothUnion(best, d, entry.Blend);
    }

    public float Distance(Vector3 p)
    {
        float best = float.MaxValue;
        PartEntry[] entries = _entries;
        for (int i = 0; i < entries.Length; i++)
        {
            ref readonly PartEntry entry = ref entries[i];
            Vector3 delta = p - entry.Position;
            float distSq = delta.LengthSquared();
            if (entry.Operation == PartOperation.Union)
            {
                if (best < float.MaxValue && OutsideLimit(distSq, best + entry.Reach))
                {
                    continue;
                }

                float d = entry.Shape.Distance(Vector3.Transform(delta, entry.InverseRotation));
                best = SmoothUnion(best, d, entry.Blend);
            }
            else if (entry.Operation == PartOperation.Subtract)
            {
                if (best == float.MaxValue || OutsideLimit(distSq, -best + entry.Reach))
                {
                    continue;
                }

                float d = entry.Shape.Distance(Vector3.Transform(delta, entry.InverseRotation));
                best = SmoothSubtract(best, d, entry.Blend);
            }
            else if (best < float.MaxValue)
            {
                float d = entry.Shape.Distance(Vector3.Transform(delta, entry.InverseRotation));
                best = SmoothIntersect(best, d, entry.Blend);
            }
        }

        return best;
    }

    private static bool OutsideLimit(float distSq, float limit) => limit > 0f && distSq >= limit * limit;

    private static bool ClipSlab(float origin, float dir, float min, float max, ref float tEnter, ref float tExit)
    {
        if (MathF.Abs(dir) < 1e-8f)
        {
            return origin >= min && origin <= max;
        }

        float inv = 1f / dir;
        float t0 = (min - origin) * inv;
        float t1 = (max - origin) * inv;
        if (t0 > t1)
        {
            (t0, t1) = (t1, t0);
        }

        tEnter = MathF.Max(tEnter, t0);
        tExit = MathF.Min(tExit, t1);
        return tEnter <= tExit;
    }

    private static PartEntry[] BuildEntries(ImmutableArray<SdfPart> parts, out Vector3 boundsMin, out Vector3 boundsMax)
    {
        var entries = new PartEntry[parts.Length];
        var min = new Vector3(float.PositiveInfinity);
        var max = new Vector3(float.NegativeInfinity);
        bool hasUnion = false;
        for (int i = 0; i < parts.Length; i++)
        {
            SdfPart p = parts[i];
            float reach = p.Reach;
            var meta = new PartMetadata(p.Material, p.Operation, p.GroupId, p.Pattern);
            entries[i] = new PartEntry(p.Shape, p.Position, p.InverseRotation, reach, p.Blend, meta);
            if (p.Operation == PartOperation.Union)
            {
                hasUnion = true;
                var extent = new Vector3(reach);
                min = Vector3.Min(min, p.Position - extent);
                max = Vector3.Max(max, p.Position + extent);
            }
        }

        boundsMin = hasUnion ? min : Vector3.Zero;
        boundsMax = hasUnion ? max : Vector3.Zero;
        return entries;
    }

    private static float SmoothUnion(float a, float b, float k)
    {
        if (k <= 0f || a == float.MaxValue)
        {
            return MathF.Min(a, b);
        }

        float h = MathF.Max(k - MathF.Abs(a - b), 0f) / k;
        return MathF.Min(a, b) - (h * h * k * 0.25f);
    }

    private static float SmoothSubtract(float a, float b, float k)
    {
        if (k <= 0f)
        {
            return MathF.Max(a, -b);
        }

        float h = Math.Clamp(0.5f - (0.5f * (a + b) / k), 0f, 1f);
        return float.Lerp(a, -b, h) + (k * h * (1f - h));
    }

    private static float SmoothIntersect(float a, float b, float k)
    {
        if (k <= 0f)
        {
            return MathF.Max(a, b);
        }

        float h = MathF.Max(k - MathF.Abs(a - b), 0f) / k;
        return MathF.Max(a, b) + (h * h * k * 0.25f);
    }

    private readonly record struct PartMetadata(
        MaterialSlot Material,
        PartOperation Operation,
        int GroupId,
        SurfacePattern? Pattern);

    private readonly record struct PartEntry(
        ISdfShape Shape,
        Vector3 Position,
        Quaternion InverseRotation,
        float Reach,
        float Blend,
        PartMetadata Meta)
    {
        public MaterialSlot Material => Meta.Material;

        public PartOperation Operation => Meta.Operation;

        public int GroupId => Meta.GroupId;

        public SurfacePattern? Pattern => Meta.Pattern;
    }
}
