using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Effects;

/// <summary>A unit whose standee the latest snapshot removed: whether it was high value, where it stood, and its footprint.</summary>
internal readonly record struct RemovedUnit(bool IsHighValue, Vector3 Position, UnitFootprint Footprint);
