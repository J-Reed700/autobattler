namespace AstralBreach.Domain.Content.Effects.Parts;

/// <summary>
/// A part and where it sits. Listed by its holder, Name is the field holding it, such as <c>Amount</c> or
/// <c>Actions[1]</c>; from <see cref="EffectPart.FlattenAt"/>, it is the whole path to the part.
/// </summary>
public readonly record struct NamedPart(string Name, EffectPart Part)
{
    /// <summary>Each part of a list, named by the list's field and the part's index, such as <c>Actions[0]</c>.</summary>
    public static IEnumerable<NamedPart> Each(string field, IEnumerable<EffectPart> parts) =>
        parts.Select((part, i) => new NamedPart($"{field}[{i}]", part));
}
