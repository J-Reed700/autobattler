using System.Collections.Immutable;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Standees.Body;

/// <summary>
/// The corners, texture coordinates and triangles of a standee card: a pointy-top hexagon fanned from its centre, in
/// the card's own plane. The standee shader draws its bevel, rim and status bands against the same hexagon, from the
/// radius <see cref="CircumradiusRatio"/> hands it.
/// </summary>
/// <param name="Vertices">The centre, then the six corners clockwise from the top.</param>
/// <param name="Uvs">Each vertex's place on the card's texture, the card spanning 0 to 1.</param>
/// <param name="Indices">Three vertex indices to a triangle: the centre and two neighbouring corners.</param>
internal sealed record StandeeHexGeometry(ImmutableArray<Vector3> Vertices, ImmutableArray<Vector2> Uvs, ImmutableArray<int> Indices)
{
    /// <summary>The hexagon's circumradius as a share of the card's width, which is also its radius on the card's texture.</summary>
    public const float CircumradiusRatio = 0.475f;

    private const int Corners = 6;

    /// <summary>The geometry of a card <paramref name="size"/> wide and high.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="size"/> is not a positive, finite length.</exception>
    public static StandeeHexGeometry Of(float size)
    {
        if (!float.IsFinite(size) || size <= 0.0f)
        {
            throw new ArgumentOutOfRangeException(nameof(size), size, "A standee card's size is a positive, finite length.");
        }

        float radius = CircumradiusRatio * size;
        ImmutableArray<Vector3>.Builder vertices = ImmutableArray.CreateBuilder<Vector3>(Corners + 1);
        ImmutableArray<Vector2>.Builder uvs = ImmutableArray.CreateBuilder<Vector2>(Corners + 1);
        ImmutableArray<int>.Builder indices = ImmutableArray.CreateBuilder<int>(Corners * 3);

        vertices.Add(Vector3.Zero);
        uvs.Add(new Vector2(0.5f, 0.5f));

        for (int k = 0; k < Corners; k++)
        {
            float angle = (Mathf.Pi * 0.5f) - (k * (Mathf.Tau / Corners));
            float x = radius * Mathf.Cos(angle);
            float y = radius * Mathf.Sin(angle);
            vertices.Add(new Vector3(x, y, 0.0f));
            uvs.Add(new Vector2(0.5f + (x / size), 0.5f - (y / size)));

            indices.Add(0);
            indices.Add(k + 1);
            indices.Add(((k + 1) % Corners) + 1);
        }

        return new StandeeHexGeometry(vertices.MoveToImmutable(), uvs.MoveToImmutable(), indices.MoveToImmutable());
    }
}
