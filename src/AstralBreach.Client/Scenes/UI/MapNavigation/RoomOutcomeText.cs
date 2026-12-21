using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.MapNavigation;

/// <summary>The words the act map's toast tells a room's outcome in; a shrine's are its content's own.</summary>
internal static class RoomOutcomeText
{
    /// <exception cref="ArgumentOutOfRangeException">The outcome is of a kind the map has no words for.</exception>
    public static string Of(RoomOutcomeSnapshot outcome)
    {
        ArgumentNullException.ThrowIfNull(outcome);
        return outcome.Kind switch
        {
            RoomOutcomeKind.VaultGear => "Claimed gear from the Vault.",
            RoomOutcomeKind.VaultRelic => "Claimed a Relic from the Vault.",
            RoomOutcomeKind.VaultSalvageCache => $"+{outcome.Salvage} Salvage & upgraded a random card.",
            RoomOutcomeKind.ArmoryGear => "Claimed gear at the Armory.",
            RoomOutcomeKind.ArmoryDraft => "Drafted a card at the Armory.",
            RoomOutcomeKind.ArmoryReplicate => "Duplicated a card at the Armory.",
            RoomOutcomeKind.ShrineChoice => outcome.ResultText,
            _ => throw new ArgumentOutOfRangeException(nameof(outcome), outcome.Kind, "No words for this room outcome.")
        };
    }
}
