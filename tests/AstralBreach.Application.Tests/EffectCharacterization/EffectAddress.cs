using System.Globalization;

namespace AstralBreach.Application.Tests.EffectCharacterization;

/// <summary>
/// Names one effect in content by its owner and its index in the owner's effect list. The text form is the
/// golden key, so it must not depend on how the effect is stored or executed.
/// </summary>
internal sealed record EffectAddress(EffectOwner Owner, string OwnerId, int Index)
{
    public override string ToString() =>
        string.Create(CultureInfo.InvariantCulture, $"{Owner.ToString().ToLowerInvariant()}:{OwnerId}#{Index}");
}
