namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>What the commander wears in one slot.</summary>
/// <param name="Slot">The slot's name in capitals.</param>
/// <param name="Worn">The worn cosmetic's name, or "NONE".</param>
/// <param name="IsWorn">Whether the slot is dressed, which lights the cell in brass.</param>
internal sealed record WornCellModel(string Slot, string Worn, bool IsWorn);
