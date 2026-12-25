namespace AstralBreach.Application.Snapshots;

/// <summary>
/// What resting at the forge would do to the commander's hull: the share of max HP a rest repairs (in percent), the raw
/// HP it repairs, the HP it would leave, and the actual HP gained after capping at max HP.
/// </summary>
public sealed record ForgeRestSnapshot(int MaxHpPercent, int Heal, int HpAfter, int ActualGain);
