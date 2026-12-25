using AstralBreach.Domain.Battle;

namespace AstralBreach.Domain.Tests.Battle;

/// <summary>How energy given during a clash is banked for the next Command Phase.</summary>
public sealed class EnergyBankTests
{
    /// <summary>The bank holds whole energy, so a part given during a clash is rounded up, never lost.</summary>
    [Fact]
    public void PlayerEnergyGivenDuringAClashIsBankedRoundedUp()
    {
        BattleAggregate battle = InAClash();

        battle.AddPlayerEnergy(0.5);

        Assert.Equal(1, battle.BankedEnergyForNextPhase);
    }

    [Fact]
    public void NegativePlayerEnergyGivenDuringAClashThrows()
    {
        BattleAggregate battle = InAClash();
        battle.BankPlayerEnergy(2);

        Assert.Throws<ArgumentOutOfRangeException>(() => battle.AddPlayerEnergy(-1.0));
        Assert.Equal(2, battle.BankedEnergyForNextPhase);
    }

    [Fact]
    public void PlayerEnergyGivenDuringAClashBanksNoMoreThanTheEnergyCap()
    {
        BattleAggregate battle = InAClash();

        battle.AddPlayerEnergy(battle.MaxEnergy + 5.0);

        Assert.Equal(battle.MaxEnergy, battle.BankedEnergyForNextPhase);
    }

    [Fact]
    public void EnergyBankedDuringAClashIsHeldToTheEnergyCap()
    {
        BattleAggregate battle = InAClash();

        battle.BankPlayerEnergy(battle.MaxEnergy + 5);

        Assert.Equal(battle.MaxEnergy, battle.BankedEnergyForNextPhase);
    }

    [Fact]
    public void ANegativeBankAmountThrows()
    {
        BattleAggregate battle = InAClash();
        battle.BankPlayerEnergy(2);

        Assert.Throws<ArgumentOutOfRangeException>(() => battle.BankPlayerEnergy(-1));
        Assert.Equal(2, battle.BankedEnergyForNextPhase);
    }

    private static BattleAggregate InAClash()
    {
        BattleAggregate battle = new BattleBuilder().Build();
        battle.BeginCommandPhase();
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        return battle;
    }
}
