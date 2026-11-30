using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board.Effects.Cues;
using static AstralBreach.Client.Scenes.Board.Geometry.BoardGeometry;

namespace AstralBreach.Client.Scenes.Board.Effects;

/// <summary>A boss encounter arriving: the camera punches in, the action freezes, and one boss on the board erupts.</summary>
internal static class BossArrivalEffect
{
    public static void Show(IBoardUnits units, ICollection<IBoardCue> cues)
    {
        cues.Add(new CameraPunchCue(0.68f));
        cues.Add(new HitstopCue(0.060f));

        // Only one boss erupts: of the bosses on the board, the one with the lowest id.
        foreach (BoardUnit boss in units.Standees.Where(unit => unit.IsBoss).OrderBy(unit => unit.Id.Value).Take(1))
        {
            cues.Add(new RingCue(Above(boss.Position, 0.10f), AstralPalette.BossAccent, 0.55f, 2.25f, 0.62f));
            cues.Add(new FlashCue(Above(boss.Position, 1.05f), AstralPalette.EnemyAccent, 4.4f, 0.36f));
            cues.Add(new SparkBurstCue(Above(boss.Position, 0.85f), AstralPalette.BossAccent, 12, 1.3f));
            cues.Add(new ShockwaveCue(boss.Position, boss.Id, 0.14f));
        }
    }
}
