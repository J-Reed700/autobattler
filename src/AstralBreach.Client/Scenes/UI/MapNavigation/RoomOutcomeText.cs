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
            RoomOutcomeKind.VaultGear => "Recovered Cybernetic Gear from the Reliquary Vault.",
            RoomOutcomeKind.VaultRelic => "Secured an ancient Relic from the Reliquary Vault.",
            RoomOutcomeKind.VaultSalvageCache => $"Extracted +{outcome.Salvage} Salvage & calibrated a random deck schematic.",
            RoomOutcomeKind.ArmoryGear => "Requisitioned Cybernetic Gear module from Armory Relay.",
            RoomOutcomeKind.ArmoryDraft => "Drafted high-tier tactical schematic at Armory Relay.",
            RoomOutcomeKind.ArmoryReplicate => "Replicated a combat schematic at the Armory Relay.",
            RoomOutcomeKind.ShrineChoice => outcome.ResultText,
            _ => throw new ArgumentOutOfRangeException(nameof(outcome), outcome.Kind, "No words for this room outcome.")
        };
    }
}
