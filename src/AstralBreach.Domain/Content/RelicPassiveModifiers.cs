namespace AstralBreach.Domain.Content;

/// <summary>What a relic changes while it is held, besides any trigger it carries; the default of each part changes nothing.</summary>
/// <param name="Command">What the relic changes about the Energy and the draws of each command phase.</param>
/// <param name="Battle">What the relic gives the player's side as a battle opens and as it goes on.</param>
/// <param name="Run">What the relic changes about the run outside battle.</param>
public readonly record struct RelicPassiveModifiers(
    RelicCommandModifiers Command = default,
    RelicBattleModifiers Battle = default,
    RelicRunModifiers Run = default)
{
    /// <summary>The modifiers of a relic that changes nothing besides its trigger.</summary>
    public static RelicPassiveModifiers None => default;
}
