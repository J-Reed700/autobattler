using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Forge;

/// <summary>
/// Identifies one selectable sacrifice row on the Forge's Ascend tab (a card, a Cybernetic Gear item, or a Relic)
/// and converts directly into the Domain's <see cref="ForgeAscensionPayment"/>.
/// </summary>
internal readonly record struct ForgeAscendSacrificeKey(
    RunCardId? CardId,
    GearSacrificeTarget? Gear,
    RelicDefId? RelicId)
{
    public static ForgeAscendSacrificeKey ForCard(RunCardId cardId) => new(cardId, null, null);

    public static ForgeAscendSacrificeKey ForGear(GearSacrificeTarget gear) => new(null, gear, null);

    public static ForgeAscendSacrificeKey ForRelic(RelicDefId relicId) => new(null, null, relicId);

    public ForgeAscensionPayment ToPayment(ForgeAscensionTributeKind tribute) => new(tribute, CardId, Gear, RelicId);
}
