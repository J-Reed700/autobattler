using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board.Effects.Cues;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using Godot;
using static AstralBreach.Client.Scenes.Board.Geometry.BoardGeometry;

namespace AstralBreach.Client.Scenes.Board.Effects.Handlers;

/// <summary>The battle's polarity turning: the lights shift and a wave of its color sweeps out from the board's center.</summary>
internal sealed class PolarityShiftedEffect : BoardEventEffect<PolarityShiftedEvent>
{
    public override void Show(PolarityShiftedEvent ev, EffectBatch batch, ICollection<IBoardCue> cues)
    {
        cues.Add(new PolarityCue(ev.NewPolarity));
        Color color = ev.NewPolarity switch
        {
            BattlePolarity.Solar => AstralPalette.SolarAmber,
            BattlePolarity.Umbral => AstralPalette.UmbralViolet,
            _ => throw new ArgumentOutOfRangeException(nameof(ev), ev.NewPolarity, "Unsupported battle polarity.")
        };
        Vector3 boardCenter = new(0.0f, HexTopY + 0.12f, 0.0f);
        cues.Add(new RingCue(boardCenter, color, 0.85f, 3.20f, 0.62f));
        cues.Add(new FlashCue(Above(boardCenter, 1.15f), color, 3.8f, 0.36f));
        cues.Add(new CameraPunchCue(0.30f));
    }
}
