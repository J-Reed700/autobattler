using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.Board.Standees.Look;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.Board.Standees.Look;

public sealed class CardStatusesTests
{
    [Fact]
    public void AnUnaffectedUnitShowsNoStatuses() =>
        Assert.Equal(new CardStatuses(0.0f, 0.0f, 0.0f, 0.0f, 0.0f), CardStatuses.Of(StandeeUnits.Of(Faction.Player).Condition));

    [Fact]
    public void AFrozenUnitShowsFullyFrozen() =>
        Assert.Equal(1.0f, CardStatuses.Of(StandeeUnits.Of(Faction.Player).Frozen().Condition).Frozen);

    [Fact]
    public void EachStatusShowsHowFarItsStacksHaveBuiltUp()
    {
        UnitSnapshot unit = StandeeUnits.Of(Faction.Player)
            .WithStatus(StatusType.Blight, 1)
            .WithStatus(StatusType.PlasmaBurn, 2)
            .WithStatus(StatusType.RiftBleed, 3)
            .WithStatus(StatusType.Overload, 1);

        Assert.Equal(new CardStatuses(0.0f, 0.2f, 0.4f, 0.6f, 0.25f), CardStatuses.Of(unit.Condition));
    }

    [Fact]
    public void AStatusShowsInFullFromItsFullStacksOn()
    {
        UnitSnapshot full = StandeeUnits.Of(Faction.Player)
            .WithStatus(StatusType.Blight, 5)
            .WithStatus(StatusType.PlasmaBurn, 6)
            .WithStatus(StatusType.RiftBleed, 9)
            .WithStatus(StatusType.Overload, 4);

        Assert.Equal(new CardStatuses(0.0f, 1.0f, 1.0f, 1.0f, 1.0f), CardStatuses.Of(full.Condition));
    }
}
