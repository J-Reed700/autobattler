namespace AstralBreach.Application.Snapshots;

/// <summary>Commander's final hull HP and domain-computed integrity percentage.</summary>
public sealed record RunHullSnapshot(int RemainingHp, int MaxHp, int IntegrityPercent);
