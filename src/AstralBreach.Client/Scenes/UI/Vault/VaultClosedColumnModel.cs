namespace AstralBreach.Client.Scenes.UI.Vault;

/// <summary>A column of the vault that holds no spoil, as it shows that.</summary>
/// <param name="Eyebrow">The label over the column, naming the spoil it would hold.</param>
/// <param name="Badge">The badge beside the label.</param>
/// <param name="Title">The column's title.</param>
/// <param name="Description">Why the column holds no spoil.</param>
/// <param name="Button">The text of the column's disabled button.</param>
internal sealed record VaultClosedColumnModel(
    string Eyebrow,
    string Badge,
    string Title,
    string Description,
    string Button);
