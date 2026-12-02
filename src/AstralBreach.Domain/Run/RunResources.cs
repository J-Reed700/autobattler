namespace AstralBreach.Domain.Run;

/// <summary>The commander's hull and the run's Salvage: what battles, rooms and shrines pay out and take away.</summary>
public sealed record RunResources(int CurrentHp, int MaxHp, int Salvage)
{
    /// <summary>Max HP never drops below this, however a run lowers it.</summary>
    public const int MinimumMaxHp = 20;

    public bool CanAfford(int price) => Salvage >= price;

    public RunResources Paying(int price) => this with { Salvage = Salvage - price };

    public RunResources Earning(int salvage) => this with { Salvage = Salvage + salvage };
}
