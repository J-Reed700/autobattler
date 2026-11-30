using static AstralBreach.Domain.Combat.Traits.TraitBonusText;
using static AstralBreach.Domain.Content.WholeFigureText;

namespace AstralBreach.Domain.Combat.Traits;

/// <summary>Kinetic: a unit that shifts gains shield and attack, and the second tier multiplies collision damage.</summary>
internal sealed class KineticBonuses(TieredBonus<int> shiftShield, TieredBonus<int> shiftAttack, TieredBonus<double> collisionDamage)
{
    public TieredBonus<int> ShiftShield { get; } = shiftShield;

    public TieredBonus<int> ShiftAttack { get; } = shiftAttack;

    public TieredBonus<double> CollisionDamage { get; } = collisionDamage;

    public TieredBonus<string> Text { get; } = new(
        Inactive: Preview(
            $"+{Amount(shiftShield.Tier1)} Shield/+{Amount(shiftAttack.Tier1)} ATK on Shift",
            $"+{Amount(shiftShield.Tier2)}/+{Amount(shiftAttack.Tier2)} & +{PercentOver(collisionDamage.Tier2)}% Collision DMG"),
        Tier1: $"+{Amount(shiftShield.Tier1)} Shield & +{Amount(shiftAttack.Tier1)} ATK on Shift",
        Tier2: $"+{Amount(shiftShield.Tier2)} Shield & +{Amount(shiftAttack.Tier2)} ATK on Shift, " +
               $"+{PercentOver(collisionDamage.Tier2)}% Collision DMG");
}
