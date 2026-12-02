using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Combat;

/// <summary>The tier unlocks every battle's catalog must hold, as equipment that grants nothing.</summary>
internal static class PromotionUnlocks
{
    /// <summary>One tier 2 unlock for each movement archetype, and the tier 3 unlock.</summary>
    public static IEnumerable<TriggerDefinition> Inert() =>
        Enum.GetValues<MovementArchetype>()
            .Select(archetype => Inert($"net_tier2_{archetype}", new ArchetypeUnlock(archetype)))
            .Append(Inert("net_tier3_apex", new ApexUnlock()));

    private static TriggerDefinition Inert(string id, TierUnlock unlock) =>
        new(new AugmentDefId(id), id, string.Empty, null, new TriggerAttachment(Unlock: unlock));
}
