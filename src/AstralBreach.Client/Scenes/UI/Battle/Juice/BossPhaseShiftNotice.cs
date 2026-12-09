using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Battle.Juice;

/// <summary>A boss phase shift noted during a batch: its unit, name, new 1-based phase number, phase title, and portrait stage.</summary>
internal sealed record BossPhaseShiftNotice(UnitDefId DefId, string Name, int PhaseNumber, string PhaseName, PromotionStage PortraitStage);
