namespace AstralBreach.Domain.Run.Picking;

/// <summary>How one item draw is weighted.</summary>
/// <param name="Lean">How far the draw leans towards rare gear in every act.</param>
/// <param name="ActNumber">The act the draw happens in; from the act <see cref="RarerDrops"/> names, and weightier with each act after, draws favor rarer items.</param>
internal sealed record ItemDraw(DropLean Lean, int ActNumber)
{
    /// <summary>Whether rare and mythic items are favored: wherever <see cref="RarerDrops"/> says drops lean rarer, and in any act when the draw always leans.</summary>
    public bool PreferHighRarity => Lean != DropLean.Ordinary || RarerDrops.LeanIn(ActNumber);

    /// <summary>Whether mythic items get an extra weight on top of a high-rarity draw.</summary>
    public bool BoostsMythic => Lean == DropLean.Mythic;
}
