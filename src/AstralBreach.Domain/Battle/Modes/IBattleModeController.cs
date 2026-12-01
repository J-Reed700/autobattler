using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Modes;

/// <summary>
/// Strategy interface governing battle pacing (Mode 1: Tactical Clash vs Mode 2: Real-Time Blitz).
/// Both modes operate over the exact same BattleAggregate and CombatTickService (OCP/LSP).
/// </summary>
public interface IBattleModeController
{
    BattleModeKind ModeKind { get; }
    void Initialize(BattleAggregate battle);
    CardPlayOutcome PlayCard(BattleAggregate battle, CardInstanceId cardId, HexCoord? targetHex);

    /// <summary>Whether <see cref="TryMoveCommander"/> would step the commander onto <paramref name="destination"/> now.</summary>
    bool CanMoveCommanderTo(BattleAggregate battle, HexCoord destination);

    /// <summary>Steps the commander onto <paramref name="destination"/> exactly when <see cref="CanMoveCommanderTo"/> allows it.</summary>
    bool TryMoveCommander(BattleAggregate battle, HexCoord destination);

    /// <summary>Whether <see cref="TryRepositionUnit"/> would move or swap the unit onto <paramref name="destination"/> now.</summary>
    bool CanRepositionUnitTo(BattleAggregate battle, UnitId unitId, HexCoord destination);

    /// <summary>Moves or swaps the unit onto <paramref name="destination"/> exactly when <see cref="CanRepositionUnitTo"/> allows it.</summary>
    bool TryRepositionUnit(BattleAggregate battle, UnitId unitId, HexCoord destination);

    /// <summary>Whether <see cref="StartClashPulse"/> would start a clash pulse now.</summary>
    bool CanStartClashPulse(BattleAggregate battle);

    /// <summary>Starts a clash pulse exactly when <see cref="CanStartClashPulse"/> allows it.</summary>
    bool StartClashPulse(BattleAggregate battle);
    void AdvanceTicks(BattleAggregate battle, int tickCount);
}
