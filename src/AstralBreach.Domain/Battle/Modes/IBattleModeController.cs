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
    bool TryMoveCommander(BattleAggregate battle, HexCoord destination);
    bool TryRepositionUnit(BattleAggregate battle, UnitId unitId, HexCoord destination);
    bool StartClashPulse(BattleAggregate battle);
    void AdvanceTicks(BattleAggregate battle, int tickCount);
}
