using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Forge;

/// <summary>A Forge Enchantment on the enchant tab.</summary>
/// <param name="Id">The enchantment, which its SELECT button picks.</param>
/// <param name="Title">The enchantment's marked name, e.g. "✦ Bastion".</param>
/// <param name="Name">The enchantment's name, which the confirm bar names it by.</param>
/// <param name="Description">The enchantment's description, with its glossary terms.</param>
internal sealed record ForgeEnchantmentModel(EnchantmentDefId Id, string Title, string Name, string Description);
