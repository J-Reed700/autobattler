using AstralBreach.Domain.Content;

namespace AstralBreach.Domain.Run;

/// <summary>A card filling one of the Void Market's card slots, and whether it fills the exotic slot.</summary>
internal sealed record ShopCardSlot(CardDefinition Card, bool IsExotic);
