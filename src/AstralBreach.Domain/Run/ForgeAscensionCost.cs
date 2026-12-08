using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>What one Forge Ascension takes from the run's resources: Salvage, current hull HP and permanent Max HP.</summary>
public sealed record ForgeAscensionCost(int Salvage, int HullHp, int MaxHp)
{
    /// <summary>Whether <paramref name="resources"/> cover the whole cost.</summary>
    public bool CanAfford(RunResources resources) => Shortfall(resources) == RunOperationError.None;

    /// <summary>
    /// Why <paramref name="resources"/> can't cover the cost, Salvage first: <see cref="RunOperationError.None"/> when they
    /// can. The hull is covered only if the commander is left with hull HP and at least the lowest Max HP.
    /// </summary>
    public RunOperationError Shortfall(RunResources resources)
    {
        ArgumentNullException.ThrowIfNull(resources);
        if (!resources.CanAfford(Salvage))
        {
            return RunOperationError.InsufficientSalvage;
        }

        return CanPayHealth(resources) ? RunOperationError.None : RunOperationError.InsufficientHullHp;
    }

    /// <summary>
    /// The resources left once the cost is paid. A cost the resources don't cover leaves figures no run reaches, which is
    /// only worth showing as what the player can't have.
    /// </summary>
    public RunResources Paid(RunResources resources)
    {
        ArgumentNullException.ThrowIfNull(resources);
        int maxHp = resources.MaxHp - MaxHp;
        return new RunResources(Math.Min(maxHp, resources.CurrentHp - HullHp), maxHp, resources.Salvage - Salvage);
    }

    private bool CanPayHealth(RunResources resources) =>
        (HullHp == 0 && MaxHp == 0)
        || (resources.CurrentHp > HullHp && resources.MaxHp - MaxHp >= RunResources.MinimumMaxHp);
}
