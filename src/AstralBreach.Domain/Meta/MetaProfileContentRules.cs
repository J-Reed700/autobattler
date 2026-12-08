using System.Collections.Immutable;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Meta;

/// <summary>
/// The restore rules that read a cosmetic's definition, so run once <see cref="MetaProfileContentReferences"/> has
/// resolved every cosmetic id and each can be looked up: what a run may claim to have unlocked (owned, by one run only,
/// and earned by that run's own results, as <see cref="MetaProfile.RecordRun"/> awards it), and that each worn cosmetic
/// is made for the slot it is worn in.
/// </summary>
internal static class MetaProfileContentRules
{
    /// <exception cref="UnreachableStateException">A run claims a cosmetic that recording it could not have unlocked, or a commander wears one in the wrong slot.</exception>
    public static void Check(
        ImmutableArray<RunHistoryEntry> recordedRuns,
        ImmutableArray<CosmeticDefId> unlockedCosmeticIds,
        IReadOnlyDictionary<CommanderDefId, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>> equippedCosmeticsByCommander,
        IContentDefinitions content)
    {
        CheckMasteryUnlocks(recordedRuns, unlockedCosmeticIds, content);
        CheckWornSlots(equippedCosmeticsByCommander, content);
    }

    private static void CheckMasteryUnlocks(
        ImmutableArray<RunHistoryEntry> recordedRuns,
        ImmutableArray<CosmeticDefId> unlockedCosmeticIds,
        IContentDefinitions content)
    {
        HashSet<CosmeticDefId> claimed = [];
        foreach (RunHistoryEntry entry in recordedRuns)
        {
            foreach (CosmeticDefId id in entry.MasteryUnlocks.CosmeticIds)
            {
                UnreachableStateException.ThrowUnless(
                    unlockedCosmeticIds.Contains(id),
                    $"Saved run '{entry.Identity.RunId}' unlocked cosmetic '{id.Value}', which the profile does not own.");
                UnreachableStateException.ThrowUnless(
                    content.Cosmetics[id].Acquisition.Unlock.IsEarnedByRun(entry.Outcome.Victory, entry.Identity.BreachDepth, entry.Score.Grade),
                    $"Saved run '{entry.Identity.RunId}' unlocked cosmetic '{id.Value}', which that run did not earn.");
                UnreachableStateException.ThrowUnless(
                    claimed.Add(id),
                    $"Saved profile has cosmetic '{id.Value}' unlocked by more than one run; recording a run unlocks only what is not owned.");
            }
        }
    }

    private static void CheckWornSlots(
        IReadOnlyDictionary<CommanderDefId, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>> equippedCosmeticsByCommander,
        IContentDefinitions content)
    {
        foreach ((CommanderDefId commanderId, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId> slots) in equippedCosmeticsByCommander)
        {
            foreach ((CosmeticSlot slot, CosmeticDefId cosmeticId) in slots)
            {
                HeroCosmeticDefinition cosmetic = content.Cosmetics[cosmeticId];
                UnreachableStateException.ThrowUnless(
                    cosmetic.FitsSlot(slot),
                    $"Saved profile has {commanderId} wearing {cosmeticId} in its {slot} slot, but it is made for the {cosmetic.Slot} slot.");
            }
        }
    }
}
