using AstralBreach.Domain.Meta;

namespace AstralBreach.Infrastructure.Persistence.MetaSaves;

/// <summary>Save-file shape of <see cref="CareerRecords"/>.</summary>
internal sealed class CareerRecordsDto
{
    public required CareerMilestoneDto? HighestScore { get; init; }
    public required CareerMilestoneDto? DeepestVictory { get; init; }
    public required CareerMilestoneDto? MostElites { get; init; }
    public required CareerMilestoneDto? CleanestVictory { get; init; }
    public required CareerMilestoneDto? LeanestVictory { get; init; }
    public required CareerMilestoneDto? BiggestRelicHoard { get; init; }
    public required CareerMilestoneDto? HighestSalvage { get; init; }

    public static CareerRecordsDto FromDomain(CareerRecords records)
    {
        ArgumentNullException.ThrowIfNull(records);
        return new CareerRecordsDto
        {
            HighestScore = CareerMilestoneDto.FromDomain(records.HighestScore),
            DeepestVictory = CareerMilestoneDto.FromDomain(records.DeepestVictory),
            MostElites = CareerMilestoneDto.FromDomain(records.MostElites),
            CleanestVictory = CareerMilestoneDto.FromDomain(records.CleanestVictory),
            LeanestVictory = CareerMilestoneDto.FromDomain(records.LeanestVictory),
            BiggestRelicHoard = CareerMilestoneDto.FromDomain(records.BiggestRelicHoard),
            HighestSalvage = CareerMilestoneDto.FromDomain(records.HighestSalvage)
        };
    }

    public CareerRecords ToDomain() => new(
        HighestScore?.ToDomain(),
        DeepestVictory?.ToDomain(),
        MostElites?.ToDomain(),
        CleanestVictory?.ToDomain(),
        LeanestVictory?.ToDomain(),
        BiggestRelicHoard?.ToDomain(),
        HighestSalvage?.ToDomain());
}
