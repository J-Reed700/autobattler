using AstralBreach.Domain.Content.Effects.Parts;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content.Effects.Amounts;

/// <summary>
/// Base plus BonusPerStack for each stack of Status on the target.
/// </summary>
public sealed record PlusPerTargetStatusAmount(Amount Base, StatusType Status, int BonusPerStack) : Amount
{
    public override IEnumerable<NamedPart> Parts => [new(nameof(Base), Base)];
}
