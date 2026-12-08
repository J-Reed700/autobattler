using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.TestSupport;

/// <summary>Forge camps as a test states them, offering at least the fewest a camp can fill its offer with.</summary>
public static class ForgeCamps
{
    /// <summary>
    /// A camp offering <paramref name="tributes"/> first and, to reach the fewest a camp offers, tributes that destroy
    /// nothing, which are payable whatever the run holds.
    /// </summary>
    public static ForgeCampState Offering(params ForgeAscensionTributeKind[] tributes)
    {
        ArgumentNullException.ThrowIfNull(tributes);
        List<ForgeAscensionTributeKind> offered = [.. tributes];
        foreach (ForgeAscensionTributeKind kind in Enum.GetValues<ForgeAscensionTributeKind>().Where(ForgeAscensionTributeKinds.DestroysNothing))
        {
            if (offered.Count < ForgeCampState.MinimumTributeOfferCount && !offered.Contains(kind))
            {
                offered.Add(kind);
            }
        }

        return new ForgeCampState(offered);
    }
}
