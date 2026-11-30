using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Modes;

/// <summary>
/// Mode 1 (Flagship): Command Phase (paused, 3 Energy, 5 cards, optional 1-hex Commander step)
/// alternating with 7.0s (140-tick) live auto-combat Clash Pulses.
/// </summary>
public sealed class TacticalPulseModeController : IBattleModeController
{
    private readonly ICardPlayService _cardPlay;
    private readonly ICombatTickService _tickService;
    private readonly int _pulseDurationTicks;

    public TacticalPulseModeController(
        ICardPlayService cardPlay,
        ICombatTickService tickService,
        int pulseDurationTicks = BattleAggregate.DefaultPulseDurationTicks)
    {
        _cardPlay = cardPlay ?? throw new ArgumentNullException(nameof(cardPlay));
        _tickService = tickService ?? throw new ArgumentNullException(nameof(tickService));
        _pulseDurationTicks = pulseDurationTicks;
    }

    public BattleModeKind ModeKind => BattleModeKind.TacticalClash;

    public void Initialize(BattleAggregate battle)
    {
        ArgumentNullException.ThrowIfNull(battle);
        battle.BeginCommandPhase();
    }

    public CardPlayOutcome PlayCard(BattleAggregate battle, CardInstanceId cardId, HexCoord? targetHex)
    {
        ArgumentNullException.ThrowIfNull(battle);
        if (battle.Phase != BattlePhase.Command)
        {
            return CardPlayOutcome.Fail("Cards can only be played during Command Phase in Tactical Clash mode.");
        }

        return _cardPlay.PlayCard(battle, cardId, targetHex);
    }

    public bool TryMoveCommander(BattleAggregate battle, HexCoord destination)
    {
        ArgumentNullException.ThrowIfNull(battle);
        return battle.TryMoveCommanderOneHex(destination);
    }

    public bool TryRepositionUnit(BattleAggregate battle, UnitId unitId, HexCoord destination)
    {
        ArgumentNullException.ThrowIfNull(battle);
        return battle.TryRepositionUnit(unitId, destination);
    }

    public bool StartClashPulse(BattleAggregate battle)
    {
        ArgumentNullException.ThrowIfNull(battle);
        if (battle.Outcome != BattleOutcome.InProgress || battle.Phase != BattlePhase.Command)
        {
            return false;
        }

        battle.BeginClashPulse(_pulseDurationTicks);
        return true;
    }

    public void AdvanceTicks(BattleAggregate battle, int tickCount)
    {
        ArgumentNullException.ThrowIfNull(battle);
        for (int i = 0; i < tickCount; i++)
        {
            if (battle.Outcome != BattleOutcome.InProgress || battle.Phase != BattlePhase.ClashPulse)
            {
                break;
            }

            _tickService.StepTick(battle);

            if (battle.Outcome == BattleOutcome.InProgress && battle.PulseTicksRemaining <= 0)
            {
                battle.EndClashPulse();
                break;
            }
        }
    }
}
