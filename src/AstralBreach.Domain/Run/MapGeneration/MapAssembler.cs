namespace AstralBreach.Domain.Run.MapGeneration;

/// <summary>Builds the finished map from a draft, each node's links in lane order.</summary>
internal static class MapAssembler
{
    public static ActMap Assemble(int actNumber, MapDraft draft) => new(
        actNumber,
        ActMapLayout.TotalFloors,
        ActMapLayout.LanesPerFloor,
        [.. draft.Nodes.Select(ToMapNode)],
        draft.Boss.Id);

    private static MapNode ToMapNode(MapDraftNode node) => new(
        node.Id,
        node.Floor,
        node.Lane,
        node.AssignedType,
        node.EncounterId,
        node.EventId,
        node.Children.OrderBy(static child => child.Lane).Select(static child => child.Id).ToArray(),
        node.Modifier,
        node.JitterX,
        node.JitterY);
}
