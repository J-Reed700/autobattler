using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>A commander's highest achieved score and grade (grade is null before any completed run).</summary>
public sealed record CommanderScoreBestSnapshot(int Score, RunGrade? Grade);
