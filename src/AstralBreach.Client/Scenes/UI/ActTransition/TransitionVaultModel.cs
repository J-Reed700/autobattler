namespace AstralBreach.Client.Scenes.UI.ActTransition;

/// <summary>The sanctum vault of boss relics, as the act transition shows it.</summary>
/// <param name="Status">The vault's status line, e.g. "SANCTUM ARMORY  ·  SELECT ONE BOSS RELIC".</param>
/// <param name="StatusTone">The status line's color, green once a relic is claimed.</param>
/// <param name="Depleted">Whether the vault offers no relic at all, which an empty tray says.</param>
/// <param name="Dossiers">The dossiers of the relics it offers, at most three, in the vault's order.</param>
internal sealed record TransitionVaultModel(
    string Status,
    TransitionTone StatusTone,
    bool Depleted,
    IReadOnlyList<RelicDossierModel> Dossiers);
