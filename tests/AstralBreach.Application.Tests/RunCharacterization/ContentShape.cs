namespace AstralBreach.Application.Tests.RunCharacterization;

/// <summary>
/// The content a characterized run is played with. The thin shapes make the run's pools run short or run out, so the
/// fallbacks the run takes then are recorded too; <see cref="SparseContent"/> builds them.
/// </summary>
internal enum ContentShape
{
    /// <summary>The game's content as it ships.</summary>
    Full,

    /// <summary>One card or relic of each kind the offers sort by, a cut-price starter relic and only mythic items.</summary>
    Scarce,

    /// <summary>
    /// Starter cards, the starter deck cut to the minimum deck size and the starter relic only: no other card, relic,
    /// item or cosmetic.
    /// </summary>
    Bare,
}
