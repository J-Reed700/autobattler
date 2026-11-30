using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.GoldenMaster;

/// <summary>Units still on the board for each side when a battle ended.</summary>
internal sealed record Survivors(int Player, int Enemy)
{
    public static Survivors Count(BattleSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        return new Survivors(
            snapshot.Battlefield.Units.Count(u => u.Faction == Faction.Player),
            snapshot.Battlefield.Units.Count(u => u.Faction == Faction.Enemy));
    }
}
