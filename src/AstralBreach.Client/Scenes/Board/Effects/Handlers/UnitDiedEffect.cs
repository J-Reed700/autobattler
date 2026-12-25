using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board.Effects.Cues;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using Godot;
using static AstralBreach.Client.Scenes.Board.Geometry.BoardGeometry;

namespace AstralBreach.Client.Scenes.Board.Effects.Handlers;

/// <summary>A death where the unit fell; losing a large unit or a hero hits harder.</summary>
internal sealed class UnitDiedEffect : BoardEventEffect<UnitDiedEvent>
{
    public override void Show(UnitDiedEvent ev, EffectBatch batch, ICollection<IBoardCue> cues)
    {
        Vector3 floor = batch.Units.Space.FloorOf(ev.LastPosition);
        CommanderVfxAccent? accent = batch.CommanderAccentFor(ev.UnitId);
        Color factionColor = ev.Faction switch
        {
            Faction.Player => AstralPalette.HpRed,
            Faction.Enemy => AstralPalette.FluxViolet,
            _ => throw new ArgumentOutOfRangeException(nameof(ev), ev.Faction, "Unsupported faction.")
        };
        Color ringColor = accent?.Primary ?? factionColor;
        Color sparkColor = accent?.Secondary ?? ringColor;
        Color flashColor = accent is { } a ? AstralPalette.HpRed.Lerp(a.Primary, 0.45f) : ringColor;

        cues.Add(new RingCue(Above(floor, 0.08f), ringColor, 0.35f, 1.45f, 0.45f));
        cues.Add(new SparkBurstCue(Above(floor, 0.70f), sparkColor, 12, 1.2f));
        cues.Add(new FlashCue(Above(floor, 0.7f), flashColor, 3.8f, 0.28f));
        cues.Add(new CameraShakeCue(0.42f));

        bool isHighValue = batch.Units.WasHighValue(ev.UnitId);
        cues.Add(new CameraPunchCue(isHighValue ? 0.52f : 0.26f));
        cues.Add(new HitstopCue(isHighValue ? 0.075f : 0.032f));
    }
}
