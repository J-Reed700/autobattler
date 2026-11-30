namespace AstralBreach.Application.Tests.Persistence.SaveSweep;

/// <summary>How a swept run chooses its actions.</summary>
internal enum SweepPolicy
{
    /// <summary>
    /// The golden master's policy, which plays well enough to win runs, travelling to apex elites when the run
    /// seeks them.
    /// </summary>
    Golden,

    /// <summary>
    /// Random legal choices, among them ones the golden policy never makes: unequipping, switching mode, rerolling,
    /// buying several offers and leaving rooms early.
    /// </summary>
    Random,

    /// <summary>The golden policy, except that the run plays no cards in battle, so it is lost in its first fight.</summary>
    LoseFirstFight,
}
