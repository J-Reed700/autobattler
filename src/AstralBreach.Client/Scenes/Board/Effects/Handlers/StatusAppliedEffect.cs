using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board.Effects.Cues;
using AstralBreach.Domain.Events;
using static AstralBreach.Client.Scenes.Board.Geometry.BoardGeometry;

namespace AstralBreach.Client.Scenes.Board.Effects.Handlers;

/// <summary>Sparks in the status's color where it lands, and a frost ring and callout when it freezes the unit.</summary>
internal sealed class StatusAppliedEffect : BoardEventEffect<StatusAppliedEvent>
{
    public override void Show(StatusAppliedEvent ev, EffectBatch batch, ICollection<IBoardCue> cues)
    {
        if (batch.Units.TryLocate(ev.TargetId, out UnitLocation target))
        {
            cues.Add(new SparkBurstCue(Above(target.Position, 0.68f), BoardPalette.ForStatusBurst(ev.Status), 4, 0.75f));
        }

        if (ev.TriggeredFreeze && batch.Units.TryGetStandee(ev.TargetId, out BoardUnit frozen))
        {
            cues.Add(new RingCue(Above(frozen.Position, 0.10f), AstralPalette.ShieldCyan, 0.40f, 1.25f, 0.46f));
            cues.Add(new FloatingTextCue(batch.Units.HeadOf(ev.TargetId), BoardOverlayText.Frozen, AstralPalette.ShieldCyan, 16, FloatingTextCue.CalloutDuration));
        }
    }
}
