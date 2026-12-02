namespace AstralBreach.Domain.Run.Picking;

/// <summary>How one item draw is weighted.</summary>
/// <param name="AlwaysPreferHighRarity">
/// Whether rare and mythic items are favored in act 1 as well, as elite, Bounty Signal, vault and armory drops are.
/// </param>
/// <param name="ActNumber">The act the draw happens in; later acts favor rarer items.</param>
/// <param name="BoostMythic">Whether mythic items get an extra weight on top of a high-rarity draw.</param>
internal sealed record ItemDraw(bool AlwaysPreferHighRarity, int ActNumber, bool BoostMythic)
{
    /// <summary>The only act with ordinary draws: after it, the shop's stock and every battle drop lean rare too.</summary>
    private const int OrdinaryDrawAct = 1;

    /// <summary>Whether rare and mythic items are favored: in every act after the first, and in it when the draw always does.</summary>
    public bool PreferHighRarity => AlwaysPreferHighRarity || ActNumber > OrdinaryDrawAct;
}
