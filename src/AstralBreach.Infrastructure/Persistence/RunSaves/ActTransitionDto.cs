using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Infrastructure.Persistence.RunSaves;

/// <summary>
/// Save-file shape of an <see cref="ActTransitionState"/>, the boss rewards between two acts.
/// </summary>
internal sealed class ActTransitionDto
{
    public required int CompletedActNumber { get; init; }
    public required int NextActNumber { get; init; }
    public required int SalvageAwarded { get; init; }
    public required int HpRestored { get; init; }
    public required int MaxHpBonus { get; init; }
    public required AwakenedBossBountyDto? AwakenedBounty { get; init; }
    public required IReadOnlyList<RelicDefId> RelicChoices { get; init; }
    public required RelicDefId? ClaimedRelicId { get; init; }
    public required CosmeticDefId? CosmeticReward { get; init; }

    public static ActTransitionDto FromDomain(ActTransitionState transition)
    {
        ArgumentNullException.ThrowIfNull(transition);
        return new ActTransitionDto
        {
            CompletedActNumber = transition.CompletedActNumber,
            NextActNumber = transition.NextActNumber,
            SalvageAwarded = transition.Awards.SalvageAwarded,
            HpRestored = transition.Awards.HpRestored,
            MaxHpBonus = transition.Awards.MaxHpBonus,
            AwakenedBounty = transition.Awards.AwakenedBounty is { } bounty ? AwakenedBossBountyDto.FromDomain(bounty) : null,
            RelicChoices = transition.RelicChoices,
            ClaimedRelicId = transition.ClaimedRelicId,
            CosmeticReward = transition.CosmeticReward
        };
    }

    public ActTransitionState ToDomain() => new(
        CompletedActNumber,
        NextActNumber,
        new ActTransitionAwards(SalvageAwarded, HpRestored, MaxHpBonus, AwakenedBounty?.ToDomain()),
        RelicChoices,
        ClaimedRelicId,
        CosmeticReward);
}
