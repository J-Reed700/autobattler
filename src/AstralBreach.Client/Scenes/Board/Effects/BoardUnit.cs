using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Effects;

/// <summary>A unit standing on the board: where its standee stands now, and the snapshot it last showed.</summary>
internal readonly record struct BoardUnit(UnitId Id, Vector3 Position, UnitSnapshot Snapshot)
{
    public bool IsBoss => Snapshot.Profile.UnitClass == UnitClass.Boss;

    public bool IsHero => Snapshot.Profile.IsLegendaryHero;
}
