using AstralBreach.Domain.Battle;

namespace AstralBreach.Application.Snapshots;

/// <summary>
/// What the player can spend: Energy (its whole part, which is what an X-cost card spends, the amount banked for the
/// next Command Phase and whether unspent Energy carries over), Embers and Conduit.
/// </summary>
public sealed record PlayerResourcesSnapshot(
    double Energy,
    int WholeEnergy,
    int MaxEnergy,
    int BankedEnergy,
    bool PreserveUnspentEnergy,
    int Embers,
    int Conduit)
{
    /// <summary>The Energy as the player reads it, in tenths: it never shows a whole Energy they can't spend.</summary>
    public double ShownEnergy => EnergyAffordability.ShownInTenths(Energy);
}
