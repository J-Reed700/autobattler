using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Traits;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Units;

/// <summary>The other side's living units that a side's synergy reaches, in arrival order.</summary>
internal sealed class FoeReaches(BattleRoster roster)
{
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="reach"/> is not a <see cref="FoeReach"/> member.</exception>
    public IReadOnlyList<Unit> Of(Faction side, FoeReach reach)
    {
        IReadOnlyList<Unit> foes = roster.GetAlive(side.Opposing());
        return reach switch
        {
            FoeReach.EveryFoe => foes,
            FoeReach.FrontlineFoes => [.. foes.Where(foe => !foe.IsCommander && roster.IsOnFrontline(foe))],
            FoeReach.FirstFoe => First(foes),
            _ => throw new ArgumentOutOfRangeException(nameof(reach), reach, $"{reach} is not a reach."),
        };
    }

    private static IReadOnlyList<Unit> First(IReadOnlyList<Unit> foes) =>
        (foes.FirstOrDefault(foe => !foe.IsCommander) ?? foes.FirstOrDefault(foe => foe.IsCommander)) is Unit first ? [first] : [];
}
