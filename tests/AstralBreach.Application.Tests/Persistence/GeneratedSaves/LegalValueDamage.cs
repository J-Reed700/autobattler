using System.Collections.Frozen;
using AstralBreach.Application.Ports;

namespace AstralBreach.Application.Tests.Persistence.GeneratedSaves;

/// <summary>
/// The value damage <see cref="JsonTreeVariants"/> makes that a save rightly doesn't report as Corrupt, keyed by the
/// variant's shape: the replacement is a value the build can write there, or the damage is reported as another status
/// by design. Every other replacement on a leaf must report Corrupt. Reviewed by hand; each entry says why.
/// </summary>
internal static class LegalValueDamage
{
    private const string UnknownVersion =
        "A schema version this build doesn't read is reported Incompatible, whatever its type: the file may be another build's.";

    private const string ContentText =
        "The text comes from content (an event choice's result, a commander's name), and no content rule requires it to be non-blank.";

    private const string FlagTheRunSets = "The room sets the flag once the player takes the offer.";

    private const string SpoilClaimed =
        "The player claims a spoil that dropped; a claim of one that didn't drop is still Corrupt (RunRewardRules).";

    public static readonly FrozenDictionary<string, (SaveLoadStatus Status, string Reason)> ByShape =
        new Dictionary<string, (SaveLoadStatus Status, string Reason)>(StringComparer.Ordinal)
        {
            ["negative:/schemaVersion"] = (SaveLoadStatus.Incompatible, UnknownVersion),
            ["emptyString:/schemaVersion"] = (SaveLoadStatus.Incompatible, UnknownVersion),
            ["blankString:/schemaVersion"] = (SaveLoadStatus.Incompatible, UnknownVersion),
            ["beyondInt32:/schemaVersion"] = (SaveLoadStatus.Incompatible, UnknownVersion),
            ["fraction:/schemaVersion"] = (SaveLoadStatus.Incompatible, UnknownVersion),
            ["true:/schemaVersion"] = (SaveLoadStatus.Incompatible, UnknownVersion),
            ["emptyObject:/schemaVersion"] = (SaveLoadStatus.Incompatible, UnknownVersion),
            ["emptyArray:/schemaVersion"] = (SaveLoadStatus.Incompatible, UnknownVersion),
            ["emptyString:/run/lastEventSummary"] = (SaveLoadStatus.Loaded, ContentText),
            ["blankString:/run/lastEventSummary"] = (SaveLoadStatus.Loaded, ContentText),
            ["emptyString:/profile/recentRuns/[]/commanderName"] = (SaveLoadStatus.Loaded, ContentText),
            ["blankString:/profile/recentRuns/[]/commanderName"] = (SaveLoadStatus.Loaded, ContentText),
            ["negative:/run/rarePityOffset"] = (SaveLoadStatus.Loaded,
                "The offset starts at -5 and rises by 2 with each card offer that shows no rare, so -1 is one the run reaches."),
            ["true:/run/activeShop/cardRemovalUsed"] = (SaveLoadStatus.Loaded, FlagTheRunSets),
            ["true:/run/activeShop/cards/[]/isPurchased"] = (SaveLoadStatus.Loaded, FlagTheRunSets),
            ["true:/run/activeShop/relics/[]/isPurchased"] = (SaveLoadStatus.Loaded, FlagTheRunSets),
            ["true:/run/activeShop/items/[]/isPurchased"] = (SaveLoadStatus.Loaded, FlagTheRunSets),
            ["true:/run/pendingReward/cardClaimed"] = (SaveLoadStatus.Loaded, SpoilClaimed),
            ["true:/run/pendingReward/relicClaimed"] = (SaveLoadStatus.Loaded, SpoilClaimed),
            ["true:/run/pendingReward/itemClaimed"] = (SaveLoadStatus.Loaded, SpoilClaimed),
            ["true:/run/pendingReward/cosmeticClaimed"] = (SaveLoadStatus.Loaded, SpoilClaimed)
        }.ToFrozenDictionary(StringComparer.Ordinal);
}
