using Godot;

namespace AstralBreach.Client.Scenes.Board;

/// <summary>The beveled obsidian hex prism every board slab is drawn with.</summary>
internal static class BeveledHexPrism
{
    /// <summary>The prism's triangle arrays, with normals and UVs, for one surface of an ArrayMesh.</summary>
    public static Godot.Collections.Array Arrays(float outerRadius, float topRadius, float height)
    {
        float topY = height * 0.5f;
        float botY = -height * 0.5f;
        Vector3[] topRing = Ring(topRadius, topY);
        Vector3[] shoulderRing = Ring(outerRadius, topY - 0.06f);
        Vector3[] bottomRing = Ring(outerRadius, botY);

        var topCenter = new Vector3(0.0f, topY, 0.0f);
        var botCenter = new Vector3(0.0f, botY, 0.0f);

        var st = new SurfaceTool();
        st.Begin(Mesh.PrimitiveType.Triangles);

        for (int i = 0; i < 6; i++)
        {
            int next = (i + 1) % 6;

            // Top face (+Y normal, Godot CW front-face winding)
            EmitTri(st, outerRadius, topCenter, topRing[i], topRing[next]);

            // Chamfered bevel skirt (outward + upward normal)
            EmitTri(st, outerRadius, topRing[next], topRing[i], shoulderRing[i]);
            EmitTri(st, outerRadius, topRing[next], shoulderRing[i], shoulderRing[next]);

            // Vertical outer wall (outward normal)
            EmitTri(st, outerRadius, shoulderRing[next], shoulderRing[i], bottomRing[i]);
            EmitTri(st, outerRadius, shoulderRing[next], bottomRing[i], bottomRing[next]);

            // Bottom cap (-Y normal)
            EmitTri(st, outerRadius, botCenter, bottomRing[next], bottomRing[i]);
        }

        st.GenerateNormals();
        return st.CommitToArrays();
    }

    /// <summary>The six corners of a hexagon of <paramref name="radius"/> at height <paramref name="y"/>.</summary>
    private static Vector3[] Ring(float radius, float y)
    {
        var ring = new Vector3[6];
        for (int i = 0; i < 6; i++)
        {
            float angle = Mathf.DegToRad((60.0f * i) - 30.0f);
            ring[i] = new Vector3(radius * Mathf.Cos(angle), y, radius * Mathf.Sin(angle));
        }

        return ring;
    }

    private static void EmitTri(SurfaceTool st, float outerRadius, Vector3 a, Vector3 b, Vector3 c)
    {
        EmitVertex(st, a, outerRadius);
        EmitVertex(st, b, outerRadius);
        EmitVertex(st, c, outerRadius);
    }

    private static void EmitVertex(SurfaceTool st, Vector3 pos, float outerRadius)
    {
        // Aligned with hex_tile.gdshader sdHexagon(UV - 0.5, 0.485)
        float u = 0.5f + (0.485f * (pos.X / outerRadius));
        float v = 0.5f + (0.485f * (pos.Z / outerRadius));
        st.SetUV(new Vector2(u, v));
        st.AddVertex(pos);
    }
}
