using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Combat;

/// <summary>Hexes along a line from an origin toward a target hex, excluding the origin and bounded by reach.</summary>
internal static class HexLineGeometry
{
    public static List<HexCoord> Trace(HexCoord origin, HexCoord end, int? selectorReach)
    {
        if (origin == end)
        {
            return [];
        }

        int reach = selectorReach ?? origin.DistanceTo(end);
        IReadOnlyList<HexCoord> raw = origin.GetLineTo(end);
        var result = new List<HexCoord>(raw.Count);
        for (int i = 0; i < raw.Count; i++)
        {
            HexCoord hex = raw[i];
            if (hex != origin && origin.DistanceTo(hex) <= reach)
            {
                result.Add(hex);
            }
        }

        return result;
    }
}
