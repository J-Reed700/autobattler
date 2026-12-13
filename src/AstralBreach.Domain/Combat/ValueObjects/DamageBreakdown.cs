namespace AstralBreach.Domain.Combat.ValueObjects;

/// <summary>Exact causal decomposition of a single damage application: armor blocked, Overload bonus, and overkill.</summary>
/// <param name="ArmorMitigated">Kinetic damage reduced by the target's Armor.</param>
/// <param name="OverloadBonus">Additional damage caused by the target's Overload status (+20%).</param>
/// <param name="Overkill">Final damage exceeding the target's remaining Shield and HP.</param>
public readonly record struct DamageBreakdown(int ArmorMitigated, int OverloadBonus, int Overkill);
