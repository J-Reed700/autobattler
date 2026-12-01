namespace AstralBreach.Client.Scenes.UI.ActTransition;

/// <summary>Where a boss relic's dossier stands in the sanctum vault, which holds one claim.</summary>
internal enum RelicDossierState
{
    /// <summary>No relic is claimed yet, so this one can be.</summary>
    Offered,

    /// <summary>This relic is the one claimed.</summary>
    Claimed,

    /// <summary>Another relic was claimed, so this one can no longer be.</summary>
    Unavailable,
}
