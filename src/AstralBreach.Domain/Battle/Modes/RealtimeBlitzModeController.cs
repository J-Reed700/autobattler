using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Modes;

/// <summary>
/// Mode 2 (Instant Deploy / Real-Time Blitz): Continuous ticks, smooth Energy regeneration,
/// instant card play at current tick, automatic hand refill, and a wave pulse every pulse length.
/// </summary>
public sealed class RealtimeBlitzModeController : IBattleModeController
{
    public const double EnergyPerSecond = 0.65;

    /// <summary>The ticks between the card a short hand is dealt.</summary>
    public static readonly int HandRefillIntervalTicks = BattleTempo.Ticks(3.0);

    private readonly ICardPlayService _cardPlay;
    private readonly ICombatTickService _tickService;
    private readonly int _pulseDurationTicks;

    public RealtimeBlitzModeController(ICardPlayService cardPlay, ICombatTickService tickService, int pulseDurationTicks)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pulseDurationTicks);
        _cardPlay = cardPlay ?? throw new ArgumentNullException(nameof(cardPlay));
        _tickService = tickService ?? throw new ArgumentNullException(nameof(tickService));
        _pulseDurationTicks = pulseDurationTicks;
    }

    public BattleModeKind ModeKind => BattleModeKind.RealtimeBlitz;

    public void Initialize(BattleAggregate battle)
    {
        ArgumentNullException.ThrowIfNull(battle);
        battle.EnterRealtimeMode(BattleAggregate.OpeningCommandEnergy);
    }

    public bool CanPlayCards(BattleAggregate battle)
    {
        ArgumentNullException.ThrowIfNull(battle);
        return battle.Outcome == BattleOutcome.InProgress;
    }

    public CardPlayOutcome PlayCard(BattleAggregate battle, CardInstanceId cardId, HexCoord? targetHex)
    {
        ArgumentNullException.ThrowIfNull(battle);
        if (!CanPlayCards(battle))
        {
            return CardPlayOutcome.Fail(BattleCommandError.BattleEnded);
        }

        return _cardPlay.PlayCard(battle, cardId, targetHex);
    }

    // Blitz has no Command Phase, so the commander never steps and placed units never move.
    public bool CanMoveCommanderTo(BattleAggregate battle, HexCoord destination)
    {
        ArgumentNullException.ThrowIfNull(battle);
        return false;
    }

    public bool TryMoveCommander(BattleAggregate battle, HexCoord destination)
    {
        ArgumentNullException.ThrowIfNull(battle);
        return false;
    }

    public bool CanRepositionUnitTo(BattleAggregate battle, UnitId unitId, HexCoord destination)
    {
        ArgumentNullException.ThrowIfNull(battle);
        return false;
    }

    public bool TryRepositionUnit(BattleAggregate battle, UnitId unitId, HexCoord destination)
    {
        ArgumentNullException.ThrowIfNull(battle);
        return false;
    }

    // Blitz fights one endless clash, so no clash pulse ever starts.
    public bool CanStartClashPulse(BattleAggregate battle)
    {
        ArgumentNullException.ThrowIfNull(battle);
        return false;
    }

    public bool StartClashPulse(BattleAggregate battle)
    {
        ArgumentNullException.ThrowIfNull(battle);
        return false;
    }

    public void AdvanceTicks(BattleAggregate battle, int tickCount)
    {
        ArgumentNullException.ThrowIfNull(battle);
        for (int i = 0; i < tickCount; i++)
        {
            if (battle.Outcome != BattleOutcome.InProgress)
            {
                break;
            }

            battle.AddEnergy(EnergyPerSecond / BattleTempo.TicksPerSecond);
            if (battle.CurrentTick > 0 && battle.CurrentTick % HandRefillIntervalTicks == 0)
            {
                battle.RefillRealtimeHand();
            }

            _tickService.StepTick(battle);

            if (battle.Outcome == BattleOutcome.InProgress &&
                battle.CurrentTick > 0 &&
                battle.CurrentTick % _pulseDurationTicks == 0)
            {
                battle.AdvanceRealtimeWavePulse();
            }
        }
    }
}
