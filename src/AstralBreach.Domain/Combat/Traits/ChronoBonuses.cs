using static AstralBreach.Domain.Combat.Traits.TraitBonusText;
using static AstralBreach.Domain.Content.WholeFigureText;

namespace AstralBreach.Domain.Combat.Traits;

/// <summary>Chrono: allied haste is multiplied, and the second tier puts enemies in stasis as each pulse starts.</summary>
internal sealed class ChronoBonuses(TieredBonus<double> haste, TieredBonus<int> pulseEnemyStasis)
{
    public TieredBonus<double> Haste { get; } = haste;

    public TieredBonus<int> PulseEnemyStasis { get; } = pulseEnemyStasis;

    public TieredBonus<string> Text { get; } = new(
        Inactive: Preview(
            $"+{PercentOver(haste.Tier1)}% Haste",
            $"+{PercentOver(haste.Tier2)}% Haste & {Amount(pulseEnemyStasis.Tier2)} Stasis"),
        Tier1: $"+{PercentOver(haste.Tier1)}% Team Haste",
        Tier2: $"+{PercentOver(haste.Tier2)}% Team Haste & {Amount(pulseEnemyStasis.Tier2)} Enemy Stasis/Pulse");
}
