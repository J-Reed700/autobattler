using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;
using AstralBreach.Domain.Tests.Combat;

namespace AstralBreach.Domain.Tests.Battle;

/// <summary>A battle refuses to be built without any of the parts it runs on, naming the missing part.</summary>
public sealed class BattlePartsTests
{
    [Theory]
    [InlineData("grid")]
    [InlineData("deck")]
    [InlineData("eventBus")]
    [InlineData("rng")]
    [InlineData("effectExecutor")]
    [InlineData("statusHandlers")]
    [InlineData("unitCatalog")]
    [InlineData("augmentCatalog")]
    [InlineData("encounter")]
    [InlineData("commanderDef")]
    public void ABattleNeedsEveryPart(string part)
    {
        ArgumentNullException refusal = Assert.Throws<ArgumentNullException>(() => BuildWithout(part));

        Assert.Equal(part, refusal.ParamName);
    }

    private static BattleAggregate BuildWithout(string missing)
    {
        var rng = new DeterministicRng(7UL);
        UnitDefinition commander = new UnitDefinitionBuilder().OfClass(UnitClass.Commander).Build();
        return new BattleAggregate(
            missing == "grid" ? null! : new BattlefieldGrid(),
            missing == "deck" ? null! : new DeckAggregate([], rng),
            missing == "eventBus" ? null! : new SynchronousDomainEventBus(),
            missing == "rng" ? null! : rng,
            missing == "effectExecutor" ? null! : new EffectExecutor(),
            missing == "statusHandlers" ? null! : [],
            missing == "unitCatalog" ? null! : new Dictionary<UnitDefId, UnitDefinition>(),
            missing == "augmentCatalog" ? null! : new Dictionary<AugmentDefId, TriggerDefinition>(),
            missing == "encounter" ? null! : new EncounterDefinition(new EncounterDefId("enc_net"), "Net", false, []),
            missing == "commanderDef" ? null! : commander,
            commanderStartingHp: UnitDefinitionBuilder.DefaultMaxHp);
    }
}
