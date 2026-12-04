namespace AstralBreach.Domain.Content.Traits;

/// <summary>Kinetic: a unit that shifts gains shield and attack, and the second tier multiplies collision damage.</summary>
public sealed class KineticBonuses(TieredBonus<int> shiftShield, TieredBonus<int> shiftAttack, TieredBonus<double> collisionDamage)
{
    public TieredBonus<int> ShiftShield { get; } = shiftShield;

    public TieredBonus<int> ShiftAttack { get; } = shiftAttack;

    public TieredBonus<double> CollisionDamage { get; } = collisionDamage;
}
