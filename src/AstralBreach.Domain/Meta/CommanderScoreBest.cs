using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Meta;

/// <summary>Highest expedition score and highest rank band achieved across a commander's runs.</summary>
public sealed record CommanderScoreBest(int Score, RunGrade Grade);
