using AstralBreach.Client.Scenes.UI.Parts;

namespace AstralBreach.Client.Scenes.UI.Vault;

/// <summary>The gear module the vault offers, as its column shows it.</summary>
/// <param name="Heading">The column's heading, whose rarity also colors the column.</param>
/// <param name="Description">The module's description, with its glossary terms.</param>
internal sealed record VaultGearModel(GearCardHeadingModel Heading, string Description);
