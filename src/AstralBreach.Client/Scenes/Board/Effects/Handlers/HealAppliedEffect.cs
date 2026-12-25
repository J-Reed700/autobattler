using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board.Effects.Cues;
using AstralBreach.Domain.Events;

namespace AstralBreach.Client.Scenes.Board.Effects.Handlers;

/// <summary>The health a unit was healed for, over its head.</summary>
internal sealed class HealAppliedEffect : BoardEventEffect<HealAppliedEvent>
{
    public override void Show(HealAppliedEvent ev, EffectBatch batch, ICollection<IBoardCue> cues)
    {
        if (!batch.Units.TryGetStandee(ev.TargetId, out _))
        {
            return;
        }

        cues.Add(new FloatingTextCue(batch.Units.HeadOf(ev.TargetId), BoardOverlayText.Healed(ev.Amount), AstralPalette.HpGreen, 13, FloatingTextCue.CalloutDuration));
    }
}
