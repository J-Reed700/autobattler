using System.Collections.Immutable;
using AstralBreach.Client.Scenes.Board.Geometry;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Scene;

/// <summary>The floating fractured obsidian monolith pillars around the arena perimeter, one at each of its angles.</summary>
internal sealed class PerimeterMonoliths
{
    // Angles chosen around perimeter avoiding bottom-center camera sightline
    private static readonly ImmutableArray<float> AnglesDeg = [-155f, -125f, -95f, -65f, -25f, 12f, 168f, 205f];

    private readonly ImmutableArray<Monolith> _monoliths;

    private PerimeterMonoliths(ImmutableArray<Monolith> monoliths)
    {
        _monoliths = monoliths;
    }

    public static PerimeterMonoliths AddTo(SubViewport viewport, BoardSpace space)
    {
        var monolithRoot = new Node3D { Name = "Monoliths" };
        viewport.AddChild(monolithRoot);

        var bodyMat = new StandardMaterial3D
        {
            AlbedoColor = BoardPalette.MonolithBody,
            Metallic = 0.68f,
            Roughness = 0.34f
        };

        (float scaleX, float scaleZ) = ScalesFor(space);
        ImmutableArray<Monolith>.Builder monoliths = ImmutableArray.CreateBuilder<Monolith>(AnglesDeg.Length);
        for (int i = 0; i < AnglesDeg.Length; i++)
        {
            Monolith monolith = Monolith.Raise(i, AnglesDeg[i], bodyMat, scaleX, scaleZ);
            monolithRoot.AddChild(monolith.Node);
            monoliths.Add(monolith);
        }

        return new PerimeterMonoliths(monoliths.MoveToImmutable());
    }

    /// <summary>Expands or restores the perimeter ellipse to match <paramref name="space"/>'s board dimensions.</summary>
    public void Reframe(BoardSpace space)
    {
        (float scaleX, float scaleZ) = ScalesFor(space);
        foreach (Monolith monolith in _monoliths)
        {
            monolith.Reframe(scaleX, scaleZ);
        }
    }

    public void Bob(float animTime)
    {
        foreach (Monolith monolith in _monoliths)
        {
            monolith.Bob(animTime);
        }
    }

    public void ShowRunes(Color left, Color right)
    {
        foreach (Monolith monolith in _monoliths)
        {
            monolith.ShowRunes(left, right);
        }
    }

    private static (float ScaleX, float ScaleZ) ScalesFor(BoardSpace space) =>
        (MathF.Max(1.0f, (float)space.Board.Columns / BattlefieldLayouts.StandardColumns),
         MathF.Max(1.0f, (float)space.Board.Rows / BattlefieldLayouts.StandardRows));
}
