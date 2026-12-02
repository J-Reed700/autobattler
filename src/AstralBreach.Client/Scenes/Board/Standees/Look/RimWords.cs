using System.Collections.Immutable;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Standees.Look;

/// <summary>
/// A rim color for the units whose id holds one of <paramref name="Words"/>, in any case, or, when
/// <paramref name="Class"/> is given, whose class it is.
/// </summary>
internal sealed record RimWords(Color Color, ImmutableArray<string> Words, UnitClass? Class = null)
{
    public bool Match(UnitProfileSnapshot profile) =>
        profile.UnitClass == Class || Words.Any(word => profile.DefId.Value.Contains(word, StringComparison.OrdinalIgnoreCase));
}
