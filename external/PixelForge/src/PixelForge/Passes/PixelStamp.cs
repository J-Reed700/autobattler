using System.Collections.Immutable;
using System.Numerics;
using PixelForge.Sdf;

namespace PixelForge.Passes;

/// <summary>
/// A small native-pixel overlay anchored to a 3D world point (such as a face, visor slit, or shield emblem),
/// depth-tested against the raymarched G-buffer so overlapping limbs occlude it naturally.
/// </summary>
public sealed record PixelStamp(
    Vector3 WorldAnchor,
    int Width,
    int Height,
    ImmutableArray<StampCell> Cells,
    MaterialSlot Material = MaterialSlot.Energy,
    float DepthBias = 0.08f,
    bool Symmetric = false)
{
    public static PixelStamp FromAscii(
        Vector3 worldAnchor,
        IReadOnlyList<string> rows,
        MaterialSlot material = MaterialSlot.Energy,
        float depthBias = 0.08f,
        bool symmetric = false)
    {
        ArgumentNullException.ThrowIfNull(rows);
        if (rows.Count == 0 || string.IsNullOrEmpty(rows[0]))
        {
            throw new ArgumentException("Stamp rows must be non-empty.", nameof(rows));
        }

        int width = rows[0].Length;
        int height = rows.Count;
        var builder = ImmutableArray.CreateBuilder<StampCell>(width * height);
        for (int y = 0; y < height; y++)
        {
            string row = rows[y];
            if (row.Length != width)
            {
                throw new ArgumentException("All stamp rows must share the same width.", nameof(rows));
            }

            for (int x = 0; x < width; x++)
            {
                builder.Add(ParseCell(row[x]));
            }
        }

        return new PixelStamp(worldAnchor, width, height, builder.MoveToImmutable(), material, depthBias, symmetric);
    }

    /// <summary>
    /// Builds a guaranteed bilaterally symmetric stamp by mirroring <paramref name="leftHalfRows"/> around an
    /// optional single-character <paramref name="centerColumn"/>.
    /// </summary>
    public static PixelStamp FromMirroredHalf(
        Vector3 worldAnchor,
        IReadOnlyList<string> leftHalfRows,
        string? centerColumn = null,
        MaterialSlot material = MaterialSlot.Energy,
        float depthBias = 0.22f)
    {
        ArgumentNullException.ThrowIfNull(leftHalfRows);
        if (leftHalfRows.Count == 0 || string.IsNullOrEmpty(leftHalfRows[0]))
        {
            throw new ArgumentException("Half-stamp rows must be non-empty.", nameof(leftHalfRows));
        }

        if (centerColumn is not null && centerColumn.Length != leftHalfRows.Count)
        {
            throw new ArgumentException("Center column length must match row count.", nameof(centerColumn));
        }

        var fullRows = new string[leftHalfRows.Count];
        for (int y = 0; y < leftHalfRows.Count; y++)
        {
            string left = leftHalfRows[y];
            char[] right = left.ToCharArray();
            Array.Reverse(right);
            string mid = centerColumn is null ? string.Empty : centerColumn[y].ToString();
            fullRows[y] = string.Concat(left, mid, new string(right));
        }

        return FromAscii(worldAnchor, fullRows, material, depthBias, symmetric: true);
    }

    /// <summary>
    /// Generates a mathematically symmetric face/eye stamp from an <see cref="EyeSpec"/> with exact inter-eye spacing.
    /// </summary>
    public static PixelStamp FromEyes(Vector3 worldAnchor, EyeSpec spec)
    {
        ArgumentNullException.ThrowIfNull(spec);
        ArgumentOutOfRangeException.ThrowIfLessThan(spec.EyeWidth, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(spec.EyeWidth, 3);
        ArgumentOutOfRangeException.ThrowIfLessThan(spec.EyeHeight, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(spec.EyeHeight, 2);
        ArgumentOutOfRangeException.ThrowIfLessThan(spec.InterEyeGap, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(spec.InterEyeGap, 5);
        int eyeW = spec.EyeWidth;
        int eyeH = spec.EyeHeight;
        int gap = spec.InterEyeGap;
        int totalW = (2 * eyeW) + gap;
        var rows = new List<StampCell[]>();
        if (spec.ShowBrow)
        {
            rows.Add(BuildBrowRow(totalW, eyeW, spec.AngledBrow));
        }

        for (int y = 0; y < eyeH; y++)
        {
            rows.Add(BuildEyeRow(totalW, eyeW, gap, y == 0, spec));
        }

        if (spec.MouthWidth > 0)
        {
            rows.Add(BuildMouthRow(totalW, Math.Min(spec.MouthWidth, gap)));
        }

        var flat = ImmutableArray.CreateBuilder<StampCell>(totalW * rows.Count);
        foreach (StampCell[] row in rows)
        {
            flat.AddRange(row);
        }

        return new PixelStamp(worldAnchor, totalW, rows.Count, flat.MoveToImmutable(), spec.Material, spec.DepthBias, true);
    }

    private static StampCell[] BuildBrowRow(int totalW, int eyeW, bool angled)
    {
        var row = new StampCell[totalW];
        Array.Fill(row, StampCell.Transparent);
        for (int i = 0; i < eyeW; i++)
        {
            StampCell cell = angled && i == 0 ? StampCell.Ink : StampCell.Shadow;
            row[i] = cell;
            row[totalW - 1 - i] = cell;
        }

        return row;
    }

    private static StampCell[] BuildEyeRow(int totalW, int eyeW, int gap, bool topRow, EyeSpec spec)
    {
        var row = new StampCell[totalW];
        Array.Fill(row, spec.VisorBridge && !topRow ? StampCell.Shadow : StampCell.Transparent);
        if (spec.VisorBridge && topRow)
        {
            for (int x = eyeW; x < eyeW + gap; x++)
            {
                row[x] = x == totalW / 2 ? spec.GlintCell : spec.EyeCell;
            }
        }

        for (int i = 0; i < eyeW; i++)
        {
            bool glint = !topRow && i == eyeW - 1;
            StampCell cell = glint ? spec.GlintCell : spec.EyeCell;
            row[i] = cell;
            row[totalW - 1 - i] = cell;
        }

        return row;
    }

    private static StampCell[] BuildMouthRow(int totalW, int mouthW)
    {
        var row = new StampCell[totalW];
        Array.Fill(row, StampCell.Transparent);
        int start = (totalW - mouthW) / 2;
        for (int x = 0; x < mouthW; x++)
        {
            row[start + x] = StampCell.Shadow;
        }

        return row;
    }

    private static StampCell ParseCell(char ch) => ch switch
    {
        '#' => StampCell.Ink,
        'H' => StampCell.Highlight,
        'A' => StampCell.Accent,
        'E' => StampCell.Emissive,
        'S' => StampCell.Shadow,
        'M' => StampCell.Midtone,
        _ => StampCell.Transparent,
    };
}
