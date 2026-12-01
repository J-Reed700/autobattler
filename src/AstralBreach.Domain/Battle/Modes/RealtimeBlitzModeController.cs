using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Modes;

/// <summary>
/// Mode 2 (Instant Deploy / Real-Time Blitz): Continuous ticks, smooth Energy regeneration,
/// instant card play at current tick, automatic hand refill, and a wave pulse every pulse length.
/// </summary>
public sealed class RealtimeBlitzModeController : IBattleModeController
{
    public const double EnergyPerSecond = 0.65;
    public const int HandRefillIntervalTicks = 60; // Ticks between auto-draws of one card while the hand is below its draw size.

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
        battle.EnterRealtimeMode(startingEnergy: BattleAggregate.OpeningCommandEnergy);
    }

    public CardPlayOutcome PlayCard(BattleAggregate battle, CardInstanceId cardId, HexCoord? targetHex)
    {
        ArgumentNullException.ThrowIfNull(battle);
        if (battle.Outcome != BattleOutcome.InProgress)
        {
            return CardPlayOutcome.Fail(BattleCommandError.BattleEnded);
        }

        return _cardPlay.PlayCard(battle, cardId, targetHex);
    }

    // Blitz has no Command Phase, so the commander never steps and placed units never move.
    public bool CanMoveCommanderTo(BattleAggregate battle, HexCoord destination) => false;

    public bool TryMoveCommander(BattleAggregate battle, HexCoord destination) => false;

    public bool CanRepositionUnitTo(BattleAggregate battle, UnitId unitId, HexCoord destination) => false;

    public bool TryRepositionUnit(BattleAggregate battle, UnitId unitId, HexCoord destination) => false;

    // Blitz fights one endless clash, so no clash pulse ever starts.
    public bool CanStartClashPulse(BattleAggregate battle) => false;

    public bool StartClashPulse(BattleAggregate battle) => false;

    public void AdvanceTicks(BattleAggregate battle, int tickCount)
    {
        ArgumentNullException.ThrowIfNull(battle);
        for (int i = 0; i < tickCount; i++)
        {
            if (battle.Outcome != BattleOutcome.InProgress)
            {
                break;
            }

            battle.AddEnergy(EnergyPerSecond / BattleAggregate.TicksPerSecond);
            if (battle.CurrentTick > 0 && battle.CurrentTick % HandRefillIntervalTicks == 0 &&
                battle.Deck.Hand.Count < BattleAggregate.BaseHandDrawCount + battle.BonusDrawPerPhase)
            {
                battle.Deck.Draw(1, battle.Rng);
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
