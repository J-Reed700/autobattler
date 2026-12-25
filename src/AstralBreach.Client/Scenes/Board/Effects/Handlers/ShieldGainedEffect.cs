using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board.Effects.Cues;
using AstralBreach.Domain.Events;
using static AstralBreach.Client.Scenes.Board.Geometry.BoardGeometry;

namespace AstralBreach.Client.Scenes.Board.Effects.Handlers;

/// <summary>A shield forming around a unit, with the amount it gained.</summary>
internal sealed class ShieldGainedEffect : BoardEventEffect<ShieldGainedEvent>
{
    public override void Show(ShieldGainedEvent ev, EffectBatch batch, ICollection<IBoardCue> cues)
    {
        if (!batch.Units.TryGetStandee(ev.TargetId, out BoardUnit unit))
        {
            return;
        }

        cues.Add(new RingCue(Above(unit.Position, 0.08f), AstralPalette.ShieldCyan, 0.45f, 1.15f, 0.32f));
        cues.Add(new ImpactBurstCue(Above(unit.Position, 0.82f), AstralPalette.ShieldCyan, ImpactBurstStyle.ShieldRipple, 1.45f, 0.32f));
        cues.Add(new FloatingTextCue(batch.Units.HeadOf(ev.TargetId), BoardOverlayText.ShieldGained(ev.Amount), AstralPalette.ShieldCyan, 13, FloatingTextCue.CalloutDuration));
    }
}
