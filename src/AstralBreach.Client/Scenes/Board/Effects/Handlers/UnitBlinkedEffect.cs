using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board.Effects.Cues;
using AstralBreach.Domain.Events;
using Godot;
using static AstralBreach.Client.Scenes.Board.Geometry.BoardGeometry;

namespace AstralBreach.Client.Scenes.Board.Effects.Handlers;

/// <summary>A blink: a beam from the hex the unit left to where it lands, a ring there, and the standee jumping over.</summary>
internal sealed class UnitBlinkedEffect : BoardEventEffect<UnitBlinkedEvent>
{
    public override void Show(UnitBlinkedEvent ev, EffectBatch batch, ICollection<IBoardCue> cues)
    {
        Vector3 from = batch.Units.Space.HexToWorld3D(ev.From) + new Vector3(0.0f, HexTopY + 0.65f, 0.0f);
        Vector3 toFloor = batch.Units.Space.FloorOf(ev.To);
        cues.Add(new BeamCue(from, Above(toFloor, 0.65f), AstralPalette.PlayerAccent, 0.26f, 0.24f));
        cues.Add(new RingCue(Above(toFloor, 0.06f), AstralPalette.PlayerAccent, 0.35f, 1.25f, 0.36f));
        if (batch.Units.TryGetStandee(ev.UnitId, out _))
        {
            cues.Add(new BlinkCue(ev.UnitId, toFloor));
        }
    }
}
