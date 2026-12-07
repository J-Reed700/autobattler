using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run.Picking;

/// <summary>
/// The percent chances of a heroic and of a rare card in an act, before the rare pity moves them; the rest is common.
/// Elite odds add a bonus to both.
/// </summary>
internal sealed record CardRarityOdds(int HeroicChance, int RareChance)
{
    private const int PercentRange = 100;
    private const int EliteHeroicBonus = 8;
    private const int EliteRareBonus = 12;
    private const int MinHeroicChance = 1;
    private const int MaxHeroicChance = 65;
    private const int MinRareChance = 10;
    private const int MaxHeroicOrRareChance = 95;

    public static CardRarityOdds For(int actNumber, bool eliteOdds)
    {
        CardRarityOdds odds = actNumber switch
        {
            1 => new CardRarityOdds(HeroicChance: 3, RareChance: 25),
            2 => new CardRarityOdds(HeroicChance: 10, RareChance: 38),
            3 => new CardRarityOdds(HeroicChance: 20, RareChance: 46),
            4 => new CardRarityOdds(HeroicChance: 30, RareChance: 50),
            5 => new CardRarityOdds(HeroicChance: 38, RareChance: 50),
            _ => throw new ArgumentOutOfRangeException(nameof(actNumber), actNumber, $"Act {actNumber} has no card rarity odds.")
        };
        return eliteOdds
            ? new CardRarityOdds(odds.HeroicChance + EliteHeroicBonus, odds.RareChance + EliteRareBonus)
            : odds;
    }

    /// <summary>
    /// The pity moves the heroic chance by its full value and lifts the rare chance by half of it once it is positive;
    /// common cards always keep a share.
    /// </summary>
    public CardRarity Roll(int rarePityOffset, DeterministicRng rng)
    {
        int effectiveHeroic = Math.Clamp(HeroicChance + rarePityOffset, MinHeroicChance, MaxHeroicChance);
        int pityRareLift = rarePityOffset > 0 ? rarePityOffset / 2 : 0;
        int effectiveRare = Math.Clamp(RareChance + pityRareLift, MinRareChance, MaxHeroicOrRareChance - effectiveHeroic);
        int roll = rng.NextInt(PercentRange);

        if (roll < effectiveHeroic)
        {
            return CardRarity.Heroic;
        }

        return roll < effectiveHeroic + effectiveRare
            ? CardRarity.Rare
            : CardRarity.Common;
    }
}
