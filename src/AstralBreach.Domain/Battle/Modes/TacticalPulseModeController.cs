using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Modes;

/// <summary>
/// Mode 1 (Flagship): a paused Command Phase, where the player refills Energy, draws, plays cards and may step the
/// Commander one hex, alternating with live auto-combat Clash Pulses of the pulse length the battle is set up with.
/// </summary>
public sealed class TacticalPulseModeController : IBattleModeController
{
    private readonly ICardPlayService _cardPlay;
    private readonly ICombatTickService _tickService;
    private readonly int _pulseDurationTicks;

    public TacticalPulseModeController(ICardPlayService cardPlay, ICombatTickService tickService, int pulseDurationTicks)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pulseDurationTicks);
        _cardPlay = cardPlay ?? throw new ArgumentNullException(nameof(cardPlay));
        _tickService = tickService ?? throw new ArgumentNullException(nameof(tickService));
        _pulseDurationTicks = pulseDurationTicks;
    }

    public BattleModeKind ModeKind => BattleModeKind.TacticalClash;

    /// <summary>Judges what the battle's opening set off, then opens the first Command Phase if the battle is still on.</summary>
    public void Initialize(BattleAggregate battle)
    {
        ArgumentNullException.ThrowIfNull(battle);
        battle.EvaluateOutcome();
        battle.BeginCommandPhase();
    }

    public bool CanPlayCards(BattleAggregate battle)
    {
        ArgumentNullException.ThrowIfNull(battle);
        return battle.Phase == BattlePhase.Command;
    }

    public CardPlayOutcome PlayCard(BattleAggregate battle, CardInstanceId cardId, HexCoord? targetHex)
    {
        ArgumentNullException.ThrowIfNull(battle);
        if (!CanPlayCards(battle))
        {
            return CardPlayOutcome.Fail(BattleCommandError.CardsOnlyInCommandPhase);
        }

        return _cardPlay.PlayCard(battle, cardId, targetHex);
    }

    // The aggregate's moves guard themselves with the matching query, so each query here answers exactly what
    // its command does.
    public bool CanMoveCommanderTo(BattleAggregate battle, HexCoord destination)
    {
        ArgumentNullException.ThrowIfNull(battle);
        return battle.CanMoveCommanderTo(destination);
    }

    public bool TryMoveCommander(BattleAggregate battle, HexCoord destination)
    {
        ArgumentNullException.ThrowIfNull(battle);
        return battle.TryMoveCommanderOneHex(destination);
    }

    public bool CanRepositionUnitTo(BattleAggregate battle, UnitId unitId, HexCoord destination)
    {
        ArgumentNullException.ThrowIfNull(battle);
        return battle.IsValidRepositionDestination(unitId, destination);
    }

    public bool TryRepositionUnit(BattleAggregate battle, UnitId unitId, HexCoord destination)
    {
        ArgumentNullException.ThrowIfNull(battle);
        return battle.TryRepositionUnit(unitId, destination);
    }

    /// <summary>A clash pulse starts from a Command Phase of a battle still in progress.</summary>
    public bool CanStartClashPulse(BattleAggregate battle)
    {
        ArgumentNullException.ThrowIfNull(battle);
        return battle.Outcome == BattleOutcome.InProgress && battle.Phase == BattlePhase.Command;
    }

    public bool StartClashPulse(BattleAggregate battle)
    {
        if (!CanStartClashPulse(battle))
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
