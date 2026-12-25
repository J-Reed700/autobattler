using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Presentation;

/// <summary>Short three-letter labels for combat statuses shown on board chips and dossier badges.</summary>
public static class StatusLabelText
{
    public static string Abbreviation(StatusType status) => status switch
    {
        StatusType.PlasmaBurn => "BRN",
        StatusType.RiftBleed => "BLD",
        StatusType.Stasis => "STA",
        StatusType.Overload => "OVL",
        StatusType.Blight => "BLG",
        _ => throw new ArgumentOutOfRangeException(nameof(status), status, "Not a status.")
    };
}
