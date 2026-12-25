using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Effects;

/// <summary>Where a unit is on the board: its floor position, anchor hex, and footprint.</summary>
internal readonly record struct UnitLocation(Vector3 Position, HexCoord Hex, UnitFootprint Footprint);
