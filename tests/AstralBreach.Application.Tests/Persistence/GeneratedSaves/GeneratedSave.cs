using System.Text.Json.Nodes;

namespace AstralBreach.Application.Tests.Persistence.GeneratedSaves;

/// <summary>A save file this build wrote for a reachable game state, held in memory.</summary>
/// <param name="Name">Names the state, e.g. <c>run_04_battleReward</c>, so a failing test row says which.</param>
/// <param name="Kind">Which repository reads it.</param>
/// <param name="Json">The file as this build wrote it.</param>
internal sealed record GeneratedSave(string Name, SaveFileKind Kind, string Json)
{
    public JsonObject Root() => JsonNode.Parse(Json)!.AsObject();

    /// <summary>
    /// The first variant of each damage shape: the same damage on every element of a list exercises the same code, while
    /// what the damage meets still differs from save to save.
    /// </summary>
    public IEnumerable<JsonTreeVariant> VariantsOnePerShape() => JsonTreeVariants.All(Root()).DistinctBy(static variant => variant.Shape);
}
