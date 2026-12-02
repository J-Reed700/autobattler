using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

/// <summary>A commander a run can be led by: the hull it fights as, how it is shown, and what a run with it starts with.</summary>
/// <param name="Id">The commander's ID.</param>
/// <param name="UnitDefId">The unit the commander fights as.</param>
/// <param name="Name">The name the commander is shown by.</param>
/// <param name="Title">The title shown under the commander's name.</param>
/// <param name="FactionTag">The faction the commander leads.</param>
/// <param name="Description">Who the commander is, in words.</param>
/// <param name="StartingKit">The relic and the deck a run with the commander starts with.</param>
public sealed record CommanderDefinition(
    CommanderDefId Id,
    UnitDefId UnitDefId,
    string Name,
    string Title,
    string FactionTag,
    string Description,
    StartingKit StartingKit);
