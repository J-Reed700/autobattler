using AstralBreach.Application.Snapshots;

namespace AstralBreach.Client.Presentation;

/// <summary>Turns the commander's hull and the run's Salvage into the readout every run screen's header shows.</summary>
public static class HullSalvageMapper
{
    /// <summary>The readout of <paramref name="run"/>'s commander and Salvage.</summary>
    public static HullSalvageModel For(RunSnapshot run)
    {
        ArgumentNullException.ThrowIfNull(run);
        return For(run.Commander.CurrentHp, run.Commander.MaxHp, run.Inventory.Salvage);
    }

    /// <summary>The readout of a hull at <paramref name="currentHp"/> of <paramref name="maxHp"/>, and <paramref name="salvage"/>.</summary>
    public static HullSalvageModel For(int currentHp, int maxHp, int salvage) => new(
        HullReadoutText.For(currentHp, maxHp),
        HullColor.For(currentHp, maxHp),
        maxHp > 0 ? Math.Clamp(currentHp / (float)maxHp, 0.0f, 1.0f) : 0.0f,
        SalvageAmountText.For(salvage));
}
