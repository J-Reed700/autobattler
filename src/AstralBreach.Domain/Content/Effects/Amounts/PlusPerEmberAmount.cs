using AstralBreach.Domain.Content.Effects.Parts;

namespace AstralBreach.Domain.Content.Effects.Amounts;

/// <summary>
/// Base plus BonusPerEmber for each Ember the player held when the step started.
/// </summary>
public sealed record PlusPerEmberAmount(Amount Base, int BonusPerEmber) : Amount
{
    public override IEnumerable<NamedPart> Parts => [new(nameof(Base), Base)];
}
