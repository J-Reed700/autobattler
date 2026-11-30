using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Effects.Cues;

/// <summary>Every standee near <c>Epicenter</c> but <c>Excluded</c> recoils from it.</summary>
internal sealed record ShockwaveCue(Vector3 Epicenter, UnitId Excluded, float Strength) : IBoardCue
{
    public void Play(BoardCueStage stage) => stage.Standees.Shockwave(this);
}
