using System.Globalization;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board.Effects.Cues;
using AstralBreach.Domain.Events;
using Godot;
using static AstralBreach.Client.Scenes.Board.Geometry.BoardGeometry;

namespace AstralBreach.Client.Scenes.Board.Effects.Handlers;

/// <summary>A boss crossing into a new phase erupts with a shockwave, burst, floating callout, and camera punch.</summary>
internal sealed class BossPhaseShiftedEffect : BoardEventEffect<BossPhaseShiftedEvent>
{
    public override void Show(BossPhaseShiftedEvent ev, EffectBatch batch, ICollection<IBoardCue> cues)
    {
        cues.Add(new CameraPunchCue(0.55f));
        cues.Add(new HitstopCue(0.050f));
        if (!batch.Units.TryLocate(ev.BossId, out UnitLocation loc))
        {
            return;
        }

        Vector3 floor = loc.Position;
        cues.Add(new RingCue(Above(floor, 0.10f), AstralPalette.BossAccent, 0.55f, 2.25f, 0.62f));
        cues.Add(new FlashCue(Above(floor, 1.05f), AstralPalette.EnemyAccent, 4.4f, 0.36f));
        cues.Add(new SparkBurstCue(Above(floor, 0.85f), AstralPalette.BossAccent, 12, 1.3f));
        cues.Add(new ShockwaveCue(floor, ev.BossId, 0.14f));
        cues.Add(new FloatingTextCue(
            Above(floor, 1.60f),
            string.Create(CultureInfo.InvariantCulture, $"PHASE {ev.PhaseNumber}!"),
            AstralPalette.BossAccent,
            18,
            1.15f));
    }
}
