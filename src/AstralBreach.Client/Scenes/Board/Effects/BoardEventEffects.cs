using System.Collections.Frozen;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.Board.Effects.Cues;
using AstralBreach.Client.Scenes.Board.Effects.Handlers;
using AstralBreach.Domain.Events;

namespace AstralBreach.Client.Scenes.Board.Effects;

/// <summary>
/// Shows a batch of battle events on the board, each by the effect for its exact type. Events the board has no effect
/// for show nothing.
/// </summary>
internal sealed class BoardEventEffects
{
    private readonly FrozenDictionary<Type, IBoardEventEffect> _effects;
    private readonly BoardCueStage _stage;

    public BoardEventEffects(BoardCueStage stage)
    {
        _stage = stage;
        _effects = All().ToFrozenDictionary(effect => effect.EventType);
    }

    /// <summary>The effect of every event type the board shows.</summary>
    public static IEnumerable<IBoardEventEffect> All() =>
    [
        new UnitDeployedEffect(),
        new AttackExecutedEffect(),
        new DamageDealtEffect(),
        new ShieldGainedEffect(),
        new HealAppliedEffect(),
        new AbilityCastEffect(),
        new StatusAppliedEffect(),
        new UnitBlinkedEffect(),
        new UnitPromotedEffect(),
        new UnitDiedEffect(),
        new PolarityShiftedEffect(),
        new BossPhaseShiftedEffect()
    ];

    /// <summary>
    /// Plays the cues of each event in turn. An event's cues play before the next event is read, so it finds standees
    /// where the events before it left them.
    /// </summary>
    public void Play(
        IReadOnlyList<IDomainEvent> events,
        IBoardUnits units,
        BattleSnapshot? snapshot,
        CommanderVfxAccent? commanderAccent)
    {
        var batch = new EffectBatch(units, snapshot, commanderAccent);
        foreach (IDomainEvent ev in events)
        {
            if (_effects.TryGetValue(ev.GetType(), out IBoardEventEffect? effect))
            {
                var cues = new List<IBoardCue>();
                effect.Show(ev, batch, cues);
                _stage.Play(cues);
            }
        }
    }
}
