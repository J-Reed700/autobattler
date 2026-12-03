using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Modes;

/// <summary>
/// How a battle is paced: Tactical Clash plays in pulses with Command Phases between them, Real-Time Blitz plays one
/// long clash. Both modes run over the same <see cref="BattleAggregate"/> and combat tick service.
/// </summary>
public interface IBattleModeController
{
    BattleModeKind ModeKind { get; }
    void Initialize(BattleAggregate battle);
    /// <summary>Whether this mode lets the player play cards now, as the phase and outcome stand.</summary>
    bool CanPlayCards(BattleAggregate battle);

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
