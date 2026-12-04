using Godot;

namespace AstralBreach.Client.Scenes.Board.Standees.Body;

/// <summary>
/// Pointy-top 6-sided hexagonal <see cref="ArrayMesh"/> for unit standees so the outer silhouette is clipped by real
/// triangle edges and hardware-antialiased by MSAA instead of a shader discard mask.
/// </summary>
internal static class StandeeHexMesh
{
    private const float CircumradiusRatio = 0.475f;

    /// <summary>Builds a pointy-top hex mesh sized to <paramref name="size"/>.</summary>
    public static ArrayMesh Create(float size)
    {
        float radius = CircumradiusRatio * size;
        var vertices = new Vector3[7];
        var normals = new Vector3[7];
        var tangents = new float[7 * 4];
        var uvs = new Vector2[7];
        var indices = new int[6 * 3];

        vertices[0] = Vector3.Zero;
        uvs[0] = new Vector2(0.5f, 0.5f);
        SetFrame(normals, tangents, 0);

        for (int k = 0; k < 6; k++)
        {
            float angle = (Mathf.Pi * 0.5f) - (k * (Mathf.Tau / 6.0f));
            float x = radius * Mathf.Cos(angle);
            float y = radius * Mathf.Sin(angle);

            int vertexIndex = k + 1;
            vertices[vertexIndex] = new Vector3(x, y, 0.0f);
            uvs[vertexIndex] = new Vector2(0.5f + (x / size), 0.5f - (y / size));
            SetFrame(normals, tangents, vertexIndex);

            int tri = k * 3;
            indices[tri] = 0;
            indices[tri + 1] = vertexIndex;
            indices[tri + 2] = ((k + 1) % 6) + 1;
        }

        var arrays = new Godot.Collections.Array();
        arrays.Resize((int)Mesh.ArrayType.Max);
        arrays[(int)Mesh.ArrayType.Vertex] = vertices;
        arrays[(int)Mesh.ArrayType.Normal] = normals;
        arrays[(int)Mesh.ArrayType.Tangent] = tangents;
        arrays[(int)Mesh.ArrayType.TexUV] = uvs;
        arrays[(int)Mesh.ArrayType.Index] = indices;

        var mesh = new ArrayMesh();
        mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays);
        return mesh;
    }

    private static void SetFrame(Vector3[] normals, float[] tangents, int vertexIndex)
    {
        normals[vertexIndex] = Vector3.Back;
        int t = vertexIndex * 4;
        tangents[t] = 1.0f;
        tangents[t + 1] = 0.0f;
        tangents[t + 2] = 0.0f;
        tangents[t + 3] = 1.0f;
    }
}
