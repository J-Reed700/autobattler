using System.Collections.Immutable;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Meta;

/// <summary>The prestige-mastery cosmetics a run unlocked for the player when it was recorded.</summary>
/// <param name="CosmeticIds">The cosmetics, in the order recording unlocked them.</param>
public sealed record RunMasteryUnlocks(ImmutableArray<CosmeticDefId> CosmeticIds)
{
    /// <summary>A run that has not been recorded yet, or unlocked nothing.</summary>
    public static RunMasteryUnlocks None { get; } = new([]);

    public bool Equals(RunMasteryUnlocks? other) => other is not null && CosmeticIds.SequenceEqual(other.CosmeticIds);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        foreach (CosmeticDefId id in CosmeticIds)
        {
            hash.Add(id);
        }

        return hash.ToHashCode();
    }
}
