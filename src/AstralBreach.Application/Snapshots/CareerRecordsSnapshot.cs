namespace AstralBreach.Application.Snapshots;

/// <summary>Lifetime personal-best milestone plaques computed from the Domain's career records.</summary>
public sealed record CareerRecordsSnapshot(
    MilestoneRecordSnapshot? HighestScore,
    MilestoneRecordSnapshot? DeepestVictory,
    MilestoneRecordSnapshot? MostElites,
    MilestoneRecordSnapshot? CleanestVictory,
    MilestoneRecordSnapshot? LeanestVictory,
    MilestoneRecordSnapshot? BiggestRelicHoard,
    MilestoneRecordSnapshot? HighestSalvage);
