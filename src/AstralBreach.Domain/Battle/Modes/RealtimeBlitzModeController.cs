using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Modes;

/// <summary>
/// Mode 2 (Instant Deploy / Real-Time Blitz): Continuous ticks, smooth Energy regeneration,
/// instant card play at current tick, and automatic hand refill.
/// </summary>
public sealed class RealtimeBlitzModeController : IBattleModeController
{
    public const double EnergyPerSecond = 0.65;
    public const int HandRefillIntervalTicks = 60; // Auto-draw 1 card every 3.0s if below max hand refill threshold

    private readonly ICardPlayService _cardPlay;
    private readonly ICombatTickService _tickService;

    public RealtimeBlitzModeController(ICardPlayService cardPlay, ICombatTickService tickService)
    {
        _cardPlay = cardPlay ?? throw new ArgumentNullException(nameof(cardPlay));
        _tickService = tickService ?? throw new ArgumentNullException(nameof(tickService));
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
            return CardPlayOutcome.Fail("Battle has already ended.");
        }

        return _cardPlay.PlayCard(battle, cardId, targetHex);
    }

    public bool TryMoveCommander(BattleAggregate battle, HexCoord destination) => false;

    public bool TryRepositionUnit(BattleAggregate battle, UnitId unitId, HexCoord destination) => false;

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
                battle.CurrentTick % BattleAggregate.DefaultPulseDurationTicks == 0)
            {
                battle.AdvanceRealtimeWavePulse();
            }
        }
    }
}
