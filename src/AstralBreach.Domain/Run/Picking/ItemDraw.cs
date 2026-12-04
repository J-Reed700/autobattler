namespace AstralBreach.Domain.Run.Picking;

/// <summary>How one item draw is weighted.</summary>
/// <param name="Lean">How far the draw leans towards rare gear in every act.</param>
/// <param name="ActNumber">The act the draw happens in; later acts favor rarer items.</param>
internal sealed record ItemDraw(DropLean Lean, int ActNumber)
{
    /// <summary>The only act with ordinary draws: after it, the shop's stock and every battle drop lean rare too.</summary>
    private const int OrdinaryDrawAct = 1;

    /// <summary>Whether rare and mythic items are favored: in every act after the first, and in it when the draw always leans.</summary>
    public bool PreferHighRarity => Lean != DropLean.Ordinary || ActNumber > OrdinaryDrawAct;

    /// <summary>Whether mythic items get an extra weight on top of a high-rarity draw.</summary>
    public bool BoostsMythic => Lean == DropLean.Mythic;
}
