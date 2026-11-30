using Godot;

namespace AstralBreach.Client.Scenes.Board.Effects.Cues;

/// <summary>A melee slash arc over the target, crossed by a second, golden arc on a critical hit.</summary>
internal sealed record SlashArcCue(Vector3 AttackerPosition, Vector3 TargetPosition, Color Color, bool IsCritical) : IBoardCue
{
    public void Play(BoardCueStage stage) => stage.ShaderVfx.SlashArc(this);
}
