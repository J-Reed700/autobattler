using Godot;

namespace AstralBreach.Client.Scenes.Board.Standees.Body;

/// <summary>
/// The <see cref="ArrayMesh"/> of a standee card's hexagon, so the silhouette is cut by real triangle edges that MSAA
/// antialiases. The standee shader discards nothing, so it relies on the mesh alone to cut the silhouette.
/// </summary>
internal static class StandeeHexMesh
{
    /// <summary>Builds the mesh of a card <paramref name="size"/> wide and high.</summary>
    public static ArrayMesh Create(float size)
    {
        StandeeHexGeometry geometry = StandeeHexGeometry.Of(size);
        int count = geometry.Vertices.Length;
        var normals = new Vector3[count];
        var tangents = new float[count * 4];
        for (int i = 0; i < count; i++)
        {
            normals[i] = Vector3.Back;
            int t = i * 4;
            tangents[t] = 1.0f;
            tangents[t + 3] = 1.0f;
        }

        var arrays = new Godot.Collections.Array();
        arrays.Resize((int)Mesh.ArrayType.Max);
        arrays[(int)Mesh.ArrayType.Vertex] = geometry.Vertices.ToArray();
        arrays[(int)Mesh.ArrayType.Normal] = normals;
        arrays[(int)Mesh.ArrayType.Tangent] = tangents;
        arrays[(int)Mesh.ArrayType.TexUV] = geometry.Uvs.ToArray();
        arrays[(int)Mesh.ArrayType.Index] = geometry.Indices.ToArray();

        var mesh = new ArrayMesh();
        mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays);
        return mesh;
    }
}
