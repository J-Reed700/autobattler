namespace AstralBreach.Domain.Run;

/// <summary>The fixed milestone floors of an act's star-chart, where it has them: the mid-act vault and the pre-boss forge.</summary>
public readonly record struct ActMapMilestones(int? MidActVaultFloor, int? PreBossForgeFloor);
