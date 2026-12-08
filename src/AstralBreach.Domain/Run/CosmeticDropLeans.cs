using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run.Picking;

namespace AstralBreach.Domain.Run;

/// <summary>Single owner of when a hero trophy draw leans towards mythic trophies.</summary>
internal static class CosmeticDropLeans
{
    /// <summary>
    /// An apex elite always leans mythic, an ordinary elite wherever <see cref="RarerDrops"/> says drops lean rarer, and
    /// a boss in an act a run can be won in.
    /// </summary>
    public static CosmeticDropLean For(CosmeticDropSource source, int actNumber) => source switch
    {
        CosmeticDropSource.ApexElite => CosmeticDropLean.Mythic,
        CosmeticDropSource.Elite => RarerDrops.LeanIn(actNumber) ? CosmeticDropLean.Mythic : CosmeticDropLean.Ordinary,
        CosmeticDropSource.ActBoss => RunActs.CanWinIn(actNumber) ? CosmeticDropLean.Mythic : CosmeticDropLean.Ordinary,
        _ => throw new ArgumentOutOfRangeException(nameof(source), source, "Unknown cosmetic drop source.")
    };
}
