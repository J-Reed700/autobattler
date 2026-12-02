using AstralBreach.Domain.Content.Effects.Parts;

namespace AstralBreach.Domain.Content.Effects.Amounts;

/// <summary>
/// Base plus BonusPerStar for each Star the player held when the step started.
/// </summary>
public sealed record PlusPerStarAmount(Amount Base, int BonusPerStar) : Amount
{
    public override IEnumerable<NamedPart> Parts => [new(nameof(Base), Base)];
}
