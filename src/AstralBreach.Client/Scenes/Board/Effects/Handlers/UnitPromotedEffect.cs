using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board.Effects.Cues;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using Godot;
using static AstralBreach.Client.Scenes.Board.Geometry.BoardGeometry;

namespace AstralBreach.Client.Scenes.Board.Effects.Handlers;

/// <summary>A promotion in gold, with its new tier called out; reaching Apex or beyond hits harder.</summary>
internal sealed class UnitPromotedEffect : BoardEventEffect<UnitPromotedEvent>
{
    public override void Show(UnitPromotedEvent ev, EffectBatch batch, ICollection<IBoardCue> cues)
    {
        Vector3 floor = batch.Units.Space.FloorOf(ev.Position);
        cues.Add(new RingCue(Above(floor, 0.08f), AstralPalette.Gold, 0.50f, 1.80f, 0.56f));
        cues.Add(new SparkBurstCue(Above(floor, 0.80f), AstralPalette.Gold, 12, 1.25f));
        cues.Add(new FlashCue(Above(floor, 0.9f), AstralPalette.Gold, 4.2f, 0.35f));
        cues.Add(new FloatingTextCue(Above(floor, 1.55f), BoardOverlayText.Promoted(ev.NewTier), AstralPalette.Gold, 18, 1.15f));
        if (batch.Units.TryGetStandee(ev.UnitId, out _))
        {
            cues.Add(new PromoteBurstCue(ev.UnitId));
        }

        bool reachedTopTier = PromotionTiers.StageOf(ev.NewTier).HasReachedApex();
        cues.Add(new CameraPunchCue(reachedTopTier ? 0.52f : 0.32f));
        cues.Add(new HitstopCue(reachedTopTier ? 0.062f : 0.040f));
    }
}
