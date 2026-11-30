namespace AstralBreach.Application.Validation;

/// <summary>
/// One content defect. <paramref name="Location"/> is a path into the catalog model,
/// e.g. <c>Cards[card_x].OrderEffects[0].EffectKey</c>; <paramref name="Value"/> is the offending key, ID or amount
/// (for a list too short, its count and the minimum), empty when something required is absent.
/// </summary>
public sealed record ContentProblem(ContentProblemKind Kind, string Location, string Value)
{
    public override string ToString() => Value.Length == 0
        ? $"{Kind} at {Location}"
        : $"{Kind} at {Location}: '{Value}'";
}
