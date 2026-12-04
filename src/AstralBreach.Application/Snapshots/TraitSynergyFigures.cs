namespace AstralBreach.Application.Snapshots;

/// <summary>The figures, besides its bonuses, that the words of a trait synergy are written from.</summary>
/// <param name="Tier1Threshold">The unique allied units that bring a trait to its first tier.</param>
/// <param name="Tier2Threshold">The unique allied units that bring a trait to its second tier.</param>
/// <param name="BlightBurnIntervalSeconds">The seconds between one burn of the Blight trait and the next.</param>
/// <param name="BlightStacksShedPerBurn">The stacks of Blight each burn sheds.</param>
/// <param name="SwarmSummonName">The name of the unit the side's Swarm synergy leaves where one of its units falls.</param>
public sealed record TraitSynergyFigures(
    int Tier1Threshold,
    int Tier2Threshold,
    int BlightBurnIntervalSeconds,
    int BlightStacksShedPerBurn,
    string SwarmSummonName);
