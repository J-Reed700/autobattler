namespace AstralBreach.BalanceRunner.Statistics;

/// <summary>What a unit averaged each time it deployed.</summary>
internal sealed record UnitDeployAverages(
    double AvgDamage,
    double DamagePerEnergy,
    double AvgShieldHeal,
    double AvgStatusStacks,
    double AvgKills,
    double SurvivalPercent);
