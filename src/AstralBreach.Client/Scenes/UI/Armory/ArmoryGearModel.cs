using AstralBreach.Client.Scenes.UI.Parts;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Armory;

/// <summary>A gear module the armory offers to the stash, as its card shows it.</summary>
/// <param name="Id">The module's id, which its CLAIM MODULE button claims.</param>
/// <param name="Heading">The card's heading, whose rarity also colors the card.</param>
/// <param name="Description">The module's description, with its glossary terms.</param>
internal sealed record ArmoryGearModel(ItemDefId Id, GearCardHeadingModel Heading, string Description);
