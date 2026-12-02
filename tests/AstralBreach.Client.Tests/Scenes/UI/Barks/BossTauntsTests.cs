using AstralBreach.Client.Scenes.UI.Barks;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs;

namespace AstralBreach.Client.Tests.Scenes.UI.Barks;

public sealed class BossTauntsTests
{
    private readonly JsonContentCatalog _catalog = TestContent.LoadCatalog();

    [Fact]
    public void EveryBossInTheGameHasTauntsOfItsOwn() => Assert.All(
        _catalog.Units.Values.Where(unit => unit.Profile.UnitClass == UnitClass.Boss),
        boss => Assert.Contains(boss.Id.Value, BossTaunts.BossIds, StringComparer.OrdinalIgnoreCase));

    [Fact]
    public void EveryBossWithTauntsOfItsOwnIsABossInTheGame() => Assert.All(
        BossTaunts.BossIds,
        id => Assert.Equal(UnitClass.Boss, _catalog.GetUnit(new UnitDefId(id)).Profile.UnitClass));

    [Fact]
    public void EveryBossHasTauntsAndNoneIsBlank() => Assert.All(
        BossTaunts.BossIds.Select(id => BossTaunts.For(new UnitDefId(id))).Append(BossTaunts.Fallback),
        taunts =>
        {
            Assert.NotEmpty(taunts);
            Assert.DoesNotContain(taunts, string.IsNullOrWhiteSpace);
        });

    [Fact]
    public void ABossWithoutTauntsOfItsOwnUsesTheFallback() =>
        Assert.Equal(BossTaunts.Fallback, BossTaunts.For(new UnitDefId("boss_unknown")));

    [Fact]
    public void ABossesTauntsAreFoundWhateverTheCaseOfItsId() => Assert.Equal(
        BossTaunts.For(new UnitDefId("boss_apex_leviathan")),
        BossTaunts.For(new UnitDefId("BOSS_APEX_LEVIATHAN")));
}
