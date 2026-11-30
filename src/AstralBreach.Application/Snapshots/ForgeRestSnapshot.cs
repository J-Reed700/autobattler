namespace AstralBreach.Application.Snapshots;

/// <summary>
/// What resting at the forge would do to the commander's hull: the share of max HP a rest repairs (in percent), the HP
/// it would repair now, and the HP it would leave.
/// </summary>
public sealed record ForgeRestSnapshot(int MaxHpPercent, int Heal, int HpAfter);
