using Godot;

namespace AstralBreach.Client.Scenes.Board.Effects.Cues;

/// <summary>Sparks thrown up and out from <c>Origin</c>, falling back as they fade.</summary>
internal sealed record SparkBurstCue(Vector3 Origin, Color Color, int Count, float SpeedScale) : IBoardCue
{
    public void Play(BoardCueStage stage) => stage.PrimitiveVfx.Sparks(this);
}
