using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board.Effects.Cues;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using Godot;
using static AstralBreach.Client.Scenes.Board.Geometry.BoardGeometry;

namespace AstralBreach.Client.Scenes.Board.Effects.Handlers;

/// <summary>A deployed unit's standee drops in; a boss lands with a shockwave, a hero in gold, and an equipped commander in its cosmetic accent.</summary>
internal sealed class UnitDeployedEffect : BoardEventEffect<UnitDeployedEvent>
{
    public override void Show(UnitDeployedEvent ev, EffectBatch batch, ICollection<IBoardCue> cues)
    {
        if (!batch.Units.TryGetStandee(ev.UnitId, out BoardUnit unit))
        {
            return;
        }

        cues.Add(new SpawnDropCue(ev.UnitId));
        Vector3 floor = batch.Units.Space.FloorOf(ev.Position);
        if (unit.IsBoss)
        {
            ShowBossLanding(ev.UnitId, floor, cues);
        }
        else if (batch.CommanderAccentFor(ev.UnitId) is { } accent)
        {
            ShowCommanderLanding(floor, accent, cues);
        }
        else if (unit.IsHero)
        {
            ShowHeroLanding(floor, cues);
        }
        else
        {
            Color color = ev.Faction switch
            {
                Faction.Player => AstralPalette.PlayerAccent,
                Faction.Enemy => AstralPalette.EnemyAccent,
                _ => throw new ArgumentOutOfRangeException(nameof(ev), ev.Faction, "Unsupported faction.")
            };
            cues.Add(new RingCue(Above(floor, 0.07f), color, 0.30f, 1.15f, 0.34f));
        }
    }

    private static void ShowCommanderLanding(Vector3 floor, CommanderVfxAccent accent, ICollection<IBoardCue> cues)
    {
        cues.Add(new RingCue(Above(floor, 0.08f), accent.Primary, 0.45f, 1.85f, 0.52f));
        cues.Add(new SparkBurstCue(Above(floor, 0.75f), accent.Secondary, 12, 1.25f));
        cues.Add(new FlashCue(Above(floor, 0.90f), accent.Primary, 4.0f, 0.30f));
    }

    private static void ShowBossLanding(UnitId boss, Vector3 floor, ICollection<IBoardCue> cues)
    {
        cues.Add(new RingCue(Above(floor, 0.10f), AstralPalette.BossAccent, 0.55f, 2.25f, 0.62f));
        cues.Add(new SparkBurstCue(Above(floor, 0.85f), AstralPalette.BossAccent, 14, 1.35f));
        cues.Add(new FlashCue(Above(floor, 1.05f), AstralPalette.EnemyAccent, 4.4f, 0.36f));
        cues.Add(new CameraPunchCue(0.68f));
        cues.Add(new HitstopCue(0.065f));
        cues.Add(new ShockwaveCue(floor, boss, 0.14f));
    }

    private static void ShowHeroLanding(Vector3 floor, ICollection<IBoardCue> cues)
    {
        cues.Add(new RingCue(Above(floor, 0.08f), AstralPalette.Gold, 0.45f, 1.85f, 0.52f));
        cues.Add(new SparkBurstCue(Above(floor, 0.75f), AstralPalette.Gold, 12, 1.25f));
        cues.Add(new FlashCue(Above(floor, 0.90f), AstralPalette.Gold, 4.0f, 0.30f));
        cues.Add(new CameraPunchCue(0.40f));
        cues.Add(new HitstopCue(0.065f));
    }
}
