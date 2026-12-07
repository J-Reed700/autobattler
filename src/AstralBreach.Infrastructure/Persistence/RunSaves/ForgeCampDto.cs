using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Infrastructure.Persistence.RunSaves;

/// <summary>Save-file shape of a <see cref="ForgeCampState"/>.</summary>
internal sealed class ForgeCampDto
{
    public required IReadOnlyList<ForgeAscensionTributeKind> AscensionTributes { get; init; }

    public static ForgeCampDto FromDomain(ForgeCampState forge)
    {
        ArgumentNullException.ThrowIfNull(forge);
        return new ForgeCampDto { AscensionTributes = forge.AscensionTributes.ToList() };
    }

    public ForgeCampState ToDomain() => new(AscensionTributes.ToList());
}
