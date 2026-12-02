using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.Board;
using AstralBreach.Client.Scenes.UI.Battle.Juice;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Events;

namespace AstralBreach.Client.Scenes.UI.Battle.Flow;

/// <summary>
/// Plays a batch of events the battle drained: the board animates them, the combat log records them, and the screen
/// plays their juice.
/// </summary>
internal sealed class EventPlayback
{
    private readonly BattleScreenState _state;
    private readonly HexBoard3DView _board;
    private readonly CombatLogPanel _combatLog;
    private readonly JuicePlayer _juice;
    private readonly EventJuices _juices = new();

    /// <param name="state">The bound battle, its catalog and sounds, and the clash pulse's kill streak, which each batch carries on.</param>
    /// <param name="board">Animates the events.</param>
    /// <param name="combatLog">Records the events.</param>
    /// <param name="juice">Plays the events' juice.</param>
    public EventPlayback(BattleScreenState state, HexBoard3DView board, CombatLogPanel combatLog, JuicePlayer juice)
    {
        _state = state;
        _board = board;
        _combatLog = combatLog;
        _juice = juice;
    }

    /// <summary>
    /// Plays <paramref name="events"/>, which left the battle as <paramref name="battle"/> shows it, with
    /// <paramref name="commander"/> barking at what they did.
    /// </summary>
    public void Play(IReadOnlyList<IDomainEvent> events, BattleSnapshot battle, CommanderDefinition commander)
    {
        _board.ProcessVisualEvents(events);
        _combatLog.RecordEvents(battle, events);
        JuicePlan plan = _juices.Plan(events, battle, _state.Binding.Catalog, _state.Streak);
        _state.CarryStreak(plan.Streak);
        _juice.Play(plan, commander, _state.Sfx);
    }
}
