using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Battle.Synergies;

/// <summary>
/// A side's synergies are counted again the moment one of its units falls, whichever side it fought for: a squad of
/// two that loses one drops under the first tier, and its bonus stops at once, before any pulse opens.
/// </summary>
public sealed class SynergyLossTests
{
    private const int RawShield = 20;

    [Theory]
    [InlineData(Faction.Player, 25)] // 20 x 1.25
    [InlineData(Faction.Enemy, 24)] // 20 x 1.20
    public void ASquadThatFallsUnderATierLosesItsBonusAtOnce(Faction side, int scaled)
    {
        FieldedSquads squads = new SquadBattle().WithSquad(side, UnitTrait.Aegis, 2).Build();
        Unit survivor = squads.Squad(side)[1];
        Assert.Equal(scaled, squads.Battle.GrantedShield(null, survivor.Id, RawShield));

        squads.Kill(squads.Squad(side)[0]);

        Assert.Equal(RawShield, squads.Battle.GrantedShield(null, survivor.Id, RawShield));
        Assert.Equal(0, squads.Battle.SynergiesOf(side).TierOf(UnitTrait.Aegis));
    }
}
