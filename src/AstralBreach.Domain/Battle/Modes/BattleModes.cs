using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Domain.Battle.Modes;

public enum BattleModeKind
{
    TacticalClash = 0,
    RealtimeBlitz = 1
}

/// <summary>
/// Strategy interface governing battle pacing (Mode 1: Tactical Clash vs Mode 2: Real-Time Blitz).
/// Both modes operate over the exact same BattleAggregate and CombatTickService (OCP/LSP).
/// </summary>
public interface IBattleModeController
{
    BattleModeKind ModeKind { get; }
    void Initialize(BattleAggregate battle);
    CardPlayOutcome PlayCard(BattleAggregate battle, CardInstanceId cardId, HexCoord? targetHex);
    bool TryMoveCommander(BattleAggregate battle, HexCoord destination);
    bool TryRepositionUnit(BattleAggregate battle, UnitId unitId, HexCoord destination);
    bool StartClashPulse(BattleAggregate battle);
    void AdvanceTicks(BattleAggregate battle, int tickCount);
}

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
