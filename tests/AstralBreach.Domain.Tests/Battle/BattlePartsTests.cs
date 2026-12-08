using AstralBreach.Domain.Battle.Setup;
using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;
using AstralBreach.Domain.Tests.Combat;

namespace AstralBreach.Domain.Tests.Battle;

/// <summary>
/// A battle is built from parts that refuse to be made without what they hold, naming what is missing, from a sector
/// that refuses a place no run reaches, and from a commander that refuses a Max HP no unit has.
/// </summary>
public sealed class BattlePartsTests
{
    [Theory]
    [InlineData("Grid")]
    [InlineData("Deck")]
    [InlineData("EventBus")]
    [InlineData("Rng")]
    [InlineData("EffectExecutor")]
    [InlineData("StatusHandlers")]
    public void TheServicesNeedEveryService(string part)
    {
        ArgumentNullException refusal = Assert.Throws<ArgumentNullException>(() => ServicesWithout(part));

        Assert.Equal(part, refusal.ParamName);
    }

    [Theory]
    [InlineData("Encounter")]
    [InlineData("Sector")]
    [InlineData("Commander")]
    [InlineData("Relics")]
    [InlineData("UnitCatalog")]
    [InlineData("AugmentCatalog")]
    public void TheSetupNeedsEveryPart(string part)
    {
        ArgumentNullException refusal = Assert.Throws<ArgumentNullException>(() => SetupWithout(part));

        Assert.Equal(part, refusal.ParamName);
    }

    [Fact]
    public void TheCommanderNeedsAUnit()
    {
        ArgumentNullException refusal = Assert.Throws<ArgumentNullException>(() => new BattleCommander(null!, 100, null, []));

        Assert.Equal("Definition", refusal.ParamName);
    }

    [Fact]
    public void TheCommanderNeedsItsItems()
    {
        ArgumentNullException refusal = Assert.Throws<ArgumentNullException>(() => new BattleCommander(Commander(), 100, null, null!));

        Assert.Equal("Items", refusal.ParamName);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void TheCommanderRefusesARunMaxHpBelowOne(int runMaxHp)
    {
        ArgumentOutOfRangeException refusal = Assert.Throws<ArgumentOutOfRangeException>(() => new BattleCommander(Commander(), 100, runMaxHp, []));

        Assert.Equal("RunMaxHp", refusal.ParamName);
        Assert.Equal(runMaxHp, refusal.ActualValue);
    }

    [Fact]
    public void ASectorRefusesADepthNoRunIsPlayedAt()
    {
        int depth = BreachDepthModifiers.MaxBreachDepth + 1;

        ArgumentOutOfRangeException refusal = Assert.Throws<ArgumentOutOfRangeException>(() => new BattleSector(1, 0, depth, SectorModifier.None));

        Assert.Contains(BreachDepthModifiers.PlayedRange, refusal.Message, StringComparison.Ordinal);
        Assert.Equal(depth, refusal.ActualValue);
    }

    [Fact]
    public void ASectorRefusesAFloorBelowZero()
    {
        ArgumentOutOfRangeException refusal = Assert.Throws<ArgumentOutOfRangeException>(() => new BattleSector(1, -1, 0, SectorModifier.None));

        Assert.Equal("FloorIndex", refusal.ParamName);
        Assert.Equal(-1, refusal.ActualValue);
    }

    private static BattleServices ServicesWithout(string missing)
    {
        var rng = new DeterministicRng(7UL);
        return new BattleServices(
            missing == "Grid" ? null! : new BattlefieldGrid(BattlefieldLayout.Standard7x6),
            missing == "Deck" ? null! : new DeckAggregate([], rng),
            missing == "EventBus" ? null! : new SynchronousDomainEventBus(),
            missing == "Rng" ? null! : rng,
            missing == "EffectExecutor" ? null! : new EffectExecutor(),
            missing == "StatusHandlers" ? null! : []);
    }

    private static BattleSetup SetupWithout(string missing) => new(
        missing == "Encounter" ? null! : new EncounterDefinition(new EncounterDefId("enc_net"), "Net", [], BattlefieldLayout.Standard7x6),
        missing == "Sector" ? null! : new BattleSector(1, 0, 0, SectorModifier.None),
        missing == "Commander" ? null! : new BattleCommander(Commander(), 100, null, []),
        missing == "Relics" ? null! : [],
        missing == "UnitCatalog" ? null! : new Dictionary<UnitDefId, UnitDefinition>(),
        missing == "AugmentCatalog" ? null! : new Dictionary<AugmentDefId, TriggerDefinition>());

    private static UnitDefinition Commander() => new UnitDefinitionBuilder().OfClass(UnitClass.Commander).Build();
}
