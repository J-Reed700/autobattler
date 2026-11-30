using AstralBreach.Domain.Content.Effects.Parts;

namespace AstralBreach.Domain.Content.Effects.Amounts;

/// <summary>
/// Base plus BonusPerForge for each forge the acting side's living units have recorded. A side with a living
/// Forge unit but no forges yet counts one.
/// </summary>
public sealed record PlusPerForgeAmount(Amount Base, int BonusPerForge) : Amount
{
    public override IEnumerable<NamedPart> Parts => [new(nameof(Base), Base)];
}
