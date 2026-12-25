namespace AstralBreach.Domain.Content;

/// <summary>What a relic gives the player's side as a battle opens and as it goes on; the default gives nothing.</summary>
/// <param name="StartingCommanderShield">The Shield the commander starts each battle with.</param>
/// <param name="StartingEmbers">The Embers the player starts each battle with.</param>
/// <param name="StartingConduit">The Conduit the player starts each battle with.</param>
/// <param name="ConduitOnPolarityShift">The Conduit the player gains each time the polarity shifts.</param>
public readonly record struct RelicBattleModifiers(
    int StartingCommanderShield = 0,
    int StartingEmbers = 0,
    int StartingConduit = 0,
    int ConduitOnPolarityShift = 0);
