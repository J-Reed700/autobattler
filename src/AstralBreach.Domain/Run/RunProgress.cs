namespace AstralBreach.Domain.Run;

/// <summary>
/// The run's counters. <see cref="StepCounter"/> counts the random steps taken, so each step draws from a seed of its
/// own and a restored run draws exactly what the saved one would have.
/// </summary>
internal sealed record RunProgress(int BattlesWon, int ElitesDefeated, int StepCounter)
{
    public static RunProgress Fresh { get; } = new(BattlesWon: 0, ElitesDefeated: 0, StepCounter: 0);

    /// <summary>An elite is a battle won too.</summary>
    public RunProgress AfterWin(bool elite) => this with
    {
        BattlesWon = BattlesWon + 1,
        ElitesDefeated = elite ? ElitesDefeated + 1 : ElitesDefeated
    };

    public RunProgress Stepped() => this with { StepCounter = StepCounter + 1 };
}
