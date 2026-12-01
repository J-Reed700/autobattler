namespace AstralBreach.Client.Scenes.UI.Battle.Juice;

/// <summary>
/// The enemies that have died this clash pulse, whoever killed them, and the highest streak tier already called out
/// for it. Each tier is called once a pulse: three kills, then four.
/// </summary>
/// <param name="Kills">The enemies that have died this pulse.</param>
/// <param name="CalledTier">The highest tier called out this pulse: 0 until one is.</param>
internal readonly record struct KillStreak(int Kills, int CalledTier)
{
    private const int StreakKills = 3;
    private const int QuadKills = 4;

    /// <summary>No kills yet, as a new clash pulse starts.</summary>
    public static KillStreak None => default;

    /// <summary>The callout for the highest tier the kills reach that wasn't called yet this pulse; null when there is none.</summary>
    public StreakCallout? Due => TierReached() > CalledTier ? CalloutFor(TierReached()) : null;

    /// <summary>The streak with one more enemy dead.</summary>
    public KillStreak WithKill() => this with { Kills = Kills + 1 };

    /// <summary>The streak once its <see cref="Due"/> callout has been called; the same streak when none is due.</summary>
    public KillStreak Called() => this with { CalledTier = Math.Max(CalledTier, TierReached()) };

    // The highest tier the kills reach: four kills, three, or neither.
    private int TierReached()
    {
        if (Kills >= QuadKills)
        {
            return QuadKills;
        }

        return Kills >= StreakKills ? StreakKills : 0;
    }

    private static StreakCallout CalloutFor(int tier) => tier == QuadKills
        ? new StreakCallout("QUAD BREAK!", BattleTone.AccentBrassBright, CameraPunch: 0.55f)
        : new StreakCallout("3× KILL STREAK!", BattleTone.KineticCrimson, CameraPunch: 0.40f);
}
