using System.Collections.Immutable;

namespace AstralBreach.Domain.Primitives;

/// <summary>
/// Single owner of footprint geometry, immovability, and minimum hex distance between footprints.
/// </summary>
public static class UnitFootprints
{
    private static readonly ImmutableArray<HexCoord> SingleOffsets =
    [
        new(0, 0)
    ];

    private static readonly ImmutableArray<HexCoord> ColossalDiamondOffsets =
    [
        new(0, 0),
        new(1, 0),
        new(0, -1),
        new(1, -1)
    ];

    private static readonly ImmutableArray<HexCoord> LeviathanRingOffsets =
    [
        new(0, 0),
        new(1, 0),
        new(1, -1),
        new(0, -1),
        new(-1, 0),
        new(-1, 1),
        new(0, 1)
    ];

    /// <summary>Axial offsets occupied by <paramref name="footprint"/> relative to its anchor hex.</summary>
    public static ImmutableArray<HexCoord> Offsets(UnitFootprint footprint) => footprint switch
    {
        UnitFootprint.Single => SingleOffsets,
        UnitFootprint.ColossalDiamond => ColossalDiamondOffsets,
        UnitFootprint.LeviathanRing => LeviathanRingOffsets,
        _ => throw new ArgumentOutOfRangeException(nameof(footprint), footprint, "Unknown unit footprint.")
    };

    /// <summary>Every board hex occupied by <paramref name="footprint"/> when placed at <paramref name="anchor"/>.</summary>
    public static ImmutableArray<HexCoord> OccupiedHexes(UnitFootprint footprint, HexCoord anchor)
    {
        ImmutableArray<HexCoord> offsets = Offsets(footprint);
        if (offsets.Length == 1)
        {
            return [anchor];
        }

        ImmutableArray<HexCoord>.Builder builder = ImmutableArray.CreateBuilder<HexCoord>(offsets.Length);
        for (int i = 0; i < offsets.Length; i++)
        {
            builder.Add(anchor.Add(offsets[i]));
        }

        return builder.MoveToImmutable();
    }

    /// <summary>
    /// Whether units of <paramref name="footprint"/> are immovable: immune to knockback, pull, swap, blink, and
    /// standard movement, movable only by scripted relocation.
    /// </summary>
    public static bool IsImmovable(UnitFootprint footprint) => footprint switch
    {
        UnitFootprint.Single => false,
        UnitFootprint.ColossalDiamond => true,
        UnitFootprint.LeviathanRing => true,
        _ => throw new ArgumentOutOfRangeException(nameof(footprint), footprint, "Unknown unit footprint.")
    };

    /// <summary>Number of hexes occupied by <paramref name="footprint"/>.</summary>
    public static int HexCount(UnitFootprint footprint) => Offsets(footprint).Length;

    /// <summary>Whether <paramref name="footprint"/> occupies more than one board hex.</summary>
    public static bool IsMultiHex(UnitFootprint footprint) => HexCount(footprint) > 1;

    /// <summary>Whether <paramref name="hex"/> is one of the hexes occupied by <paramref name="footprint"/> at <paramref name="anchor"/>.</summary>
    public static bool ContainsHex(UnitFootprint footprint, HexCoord anchor, HexCoord hex)
    {
        ImmutableArray<HexCoord> offsets = Offsets(footprint);
        for (int i = 0; i < offsets.Length; i++)
        {
            if (anchor.Add(offsets[i]) == hex)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Minimum hex distance from <paramref name="hex"/> to any hex in <paramref name="footprint"/> at <paramref name="anchor"/>.</summary>
    public static int DistanceToHex(UnitFootprint footprint, HexCoord anchor, HexCoord hex)
    {
        ImmutableArray<HexCoord> offsets = Offsets(footprint);
        if (offsets.Length == 1)
        {
            return anchor.DistanceTo(hex);
        }

        int best = int.MaxValue;
        for (int i = 0; i < offsets.Length; i++)
        {
            int dist = anchor.Add(offsets[i]).DistanceTo(hex);
            if (dist < best)
            {
                best = dist;
            }
        }

        return best;
    }

    /// <summary>Minimum hex distance over all pairs of hexes occupied by the two footprints.</summary>
    public static int DistanceBetween(UnitFootprint first, HexCoord firstAnchor, UnitFootprint second, HexCoord secondAnchor)
    {
        ImmutableArray<HexCoord> firstOffsets = Offsets(first);
        ImmutableArray<HexCoord> secondOffsets = Offsets(second);
        if (firstOffsets.Length == 1 && secondOffsets.Length == 1)
        {
            return firstAnchor.DistanceTo(secondAnchor);
        }

        int best = int.MaxValue;
        for (int i = 0; i < firstOffsets.Length; i++)
        {
            HexCoord a = firstAnchor.Add(firstOffsets[i]);
            for (int j = 0; j < secondOffsets.Length; j++)
            {
                int dist = a.DistanceTo(secondAnchor.Add(secondOffsets[j]));
                if (dist < best)
                {
                    best = dist;
                }
            }
        }

        return best;
    }
}
