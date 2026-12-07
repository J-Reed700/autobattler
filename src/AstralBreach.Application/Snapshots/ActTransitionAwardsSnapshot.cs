using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>What clearing an act granted the commander, including any bonus relic from an Awakened Boss.</summary>
public sealed record ActTransitionAwardsSnapshot(int SalvageAwarded, int HpRestored, int MaxHpBonus, RelicDefId? BonusRelicId);
