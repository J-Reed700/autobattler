using AstralBreach.Domain.Content.Effects.Parts;

namespace AstralBreach.Domain.Content.Effects.Amounts;

/// <summary>
/// Base plus BonusPerConduit for each point of conduit when the step started.
/// </summary>
public sealed record PlusPerConduitAmount(Amount Base, int BonusPerConduit) : Amount
{
    public override IEnumerable<NamedPart> Parts => [new(nameof(Base), Base)];
}
