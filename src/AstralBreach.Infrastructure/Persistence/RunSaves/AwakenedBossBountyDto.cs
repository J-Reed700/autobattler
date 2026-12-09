using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Infrastructure.Persistence.RunSaves;

/// <summary>Save-file shape of an <see cref="AwakenedBossBounty"/>.</summary>
internal sealed class AwakenedBossBountyDto
{
    public required RelicDefId? RelicId { get; init; }

    public static AwakenedBossBountyDto FromDomain(AwakenedBossBounty bounty)
    {
        ArgumentNullException.ThrowIfNull(bounty);
        return new AwakenedBossBountyDto { RelicId = bounty.RelicId };
    }

    public AwakenedBossBounty ToDomain() => new(RelicId);
}
