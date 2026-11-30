using AstralBreach.Application.Tests.GoldenMaster;
using AstralBreach.Domain.Battle;
using static System.FormattableString;

namespace AstralBreach.Application.Tests.EffectCharacterization;

/// <summary>
/// The golden lines that run each effect owner whole, through its own production call, in every play layout:
/// all its effects in their stored order and flushed where production flushes, then the battle driven on so
/// that what the run left behind shows. A line holds the events each run raised and then the drive raised,
/// and one hash over the full text of every run.
/// </summary>
internal sealed class OwnerPlayLines
{
    private readonly OwnerPlays _plays;
    private readonly ICombatTickService _ticks;
    private readonly TraceFile _traces;

    public OwnerPlayLines(OwnerPlays plays, ICombatTickService ticks, TraceFile traces)
    {
        _plays = plays ?? throw new ArgumentNullException(nameof(plays));
        _ticks = ticks ?? throw new ArgumentNullException(nameof(ticks));
        _traces = traces ?? throw new ArgumentNullException(nameof(traces));
    }

    public static IReadOnlyList<ArenaLayout> Layouts =>
    [
        ArenaLayout.Crowded, ArenaLayout.Eclipse, ArenaLayout.Leaderless, ArenaLayout.Barren, ArenaLayout.Dusk,
        ArenaLayout.Contest, ArenaLayout.Vigil, ArenaLayout.Synergy, ArenaLayout.Brink
    ];

    public string Line(EffectAddress owner)
    {
        ArgumentNullException.ThrowIfNull(owner);
        string key = Invariant($"play:{owner.Owner.ToString().ToLowerInvariant()}:{owner.OwnerId}");
        var counts = new List<string>();
        var hash = new Fnv1aHash();
        foreach (ArenaLayout layout in Layouts)
        {
            foreach (OwnerPlay play in _plays.For(owner, layout))
            {
                ArenaRoster arena = play.Build();
                EffectTrace played = EffectRecorder.Record(arena.Battle, notes => play.Play(arena, notes));
                EffectTrace driven = EffectRecorder.Record(arena.Battle, () => BattleDrive.Run(arena.Battle, _ticks));
                counts.Add(Invariant($"{played.EventCount}+{driven.EventCount}"));
                hash.Add(play.Label);
                hash.Add(played.Text);
                hash.Add(driven.Text);
                _traces.Write(key, play.Label, played.Text + "-- driven\n" + driven.Text);
            }
        }

        return Invariant($"{key} | {string.Join(",", counts)} | {hash.Value:x16}");
    }
}
