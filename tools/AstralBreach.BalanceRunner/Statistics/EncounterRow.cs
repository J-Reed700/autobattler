using AstralBreach.BalanceRunner.Simulation;

namespace AstralBreach.BalanceRunner.Statistics;

/// <summary>One row of the encounter matrix: a fight, what its trials averaged, and the verdict on its win rate.</summary>
internal sealed record EncounterRow(EncounterCell Cell, TrialAverages Averages, string Status);
