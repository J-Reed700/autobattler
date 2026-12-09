namespace AstralBreach.Domain.Run;

/// <summary>How an act's star-chart is made: rolled by the random-walk generator, or built to one of the fixed layouts.</summary>
public enum ActMapShape
{
    /// <summary>A rolled 12-floor star-chart, held to the pacing and density budgets.</summary>
    RolledStarChart,

    /// <summary>The fixed 3-floor Mythic Breach gauntlet.</summary>
    MythicGauntlet,

    /// <summary>The fixed 6-floor Void Dimension ascent.</summary>
    VoidAscent
}
