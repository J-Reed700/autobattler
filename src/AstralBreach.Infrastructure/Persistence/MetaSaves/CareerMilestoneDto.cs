using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Infrastructure.Persistence.MetaSaves;

/// <summary>Save-file shape of <see cref="CareerMilestone"/>.</summary>
internal sealed class CareerMilestoneDto
{
    public required int Value { get; init; }
    public required RunId RunId { get; init; }
    public required CommanderDefId CommanderId { get; init; }
    public required int BreachDepth { get; init; }
    public required int Score { get; init; }

    public static CareerMilestoneDto? FromDomain(CareerMilestone? milestone) =>
        milestone is null
            ? null
            : new CareerMilestoneDto
            {
                Value = milestone.Value,
                RunId = milestone.RunId,
                CommanderId = milestone.CommanderId,
                BreachDepth = milestone.BreachDepth,
                Score = milestone.Score
            };

    public CareerMilestone ToDomain() => new(Value, RunId, CommanderId, BreachDepth, Score);
}
