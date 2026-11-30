namespace AstralBreach.Application.Snapshots;

/// <summary>
/// Everything a client shows about a battle at one moment, grouped by concern: where the battle is in its
/// pulse cycle, the player's resources, the commander, the deck, the units on the board, what the enemy
/// will do next, and the encounter being fought.
/// </summary>
public sealed record BattleSnapshot(
    BattleFlowSnapshot Flow,
    PlayerResourcesSnapshot Resources,
    CommanderStatusSnapshot Commander,
    DeckSnapshot Deck,
    BattlefieldSnapshot Battlefield,
    EnemyForecastSnapshot Forecast,
    EncounterSnapshot Encounter);
