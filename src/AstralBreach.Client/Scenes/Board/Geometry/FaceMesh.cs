using System.Collections.Immutable;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Geometry;

/// <summary>The <see cref="ArrayMesh"/> of a shape's faces, with normals generated from them.</summary>
internal static class FaceMesh
{
    /// <summary>Builds a mesh of <paramref name="faces"/>.</summary>
    public static ArrayMesh Create(ImmutableArray<Triangle> faces)
    {
        var surface = new SurfaceTool();
        surface.Begin(Mesh.PrimitiveType.Triangles);
        foreach (Triangle face in faces)
        {
            surface.AddVertex(face.A);
            surface.AddVertex(face.B);
            surface.AddVertex(face.C);
        }

        surface.GenerateNormals();
        var mesh = new ArrayMesh();
        mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, surface.CommitToArrays());
        return mesh;
    }
}
