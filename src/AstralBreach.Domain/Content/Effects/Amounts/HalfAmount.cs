using AstralBreach.Domain.Content.Effects.Parts;

namespace AstralBreach.Domain.Content.Effects.Amounts;

/// <summary>
/// Half of Of, rounded toward zero, but never below AtLeast.
/// </summary>
public sealed record HalfAmount(Amount Of, int AtLeast) : Amount
{
    public override IEnumerable<NamedPart> Parts => [new(nameof(Of), Of)];
}
