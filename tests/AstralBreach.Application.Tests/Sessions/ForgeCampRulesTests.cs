using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Persistence;

namespace AstralBreach.Application.Tests.Sessions;

/// <summary>
/// The deck's snapshot carries the run's answer to the forge's enchant rule, so the forge screen asks none of its own:
/// which cards an enchantment can bind to.
/// </summary>
public sealed class ForgeCampRulesTests : IClassFixture<RealContentFixture>
{
    private const ulong Seed = 20261201UL;

    private readonly RealContentFixture _content;

    public ForgeCampRulesTests(RealContentFixture content) => _content = content;

    [Fact]
    public void EachDeckCardSaysWhetherTheForgeBindsAnEnchantmentToIt()
    {
        IReadOnlyList<RunCardSnapshot> deck = AtForge().GetSnapshot().Inventory.Deck;
        EnchantmentDefId enchantment = _content.Catalog.Enchantments.Keys.First();

        Assert.Contains(deck, static card => card.Forge.CanTakeEnchantment);
        Assert.Contains(deck, static card => !card.Forge.CanTakeEnchantment);
        Assert.All(deck, card => Assert.Equal(
            card.Forge.CanTakeEnchantment ? RunOperationError.None : RunOperationError.CardCannotBeEnchanted,
            AtForge().UseForgeEnchant(card.RunCardId, enchantment).Error));
    }

    // The seeded run resumed at a forge camp, saved afresh each time so that every enchant is the forge's first.
    private RunSession AtForge()
    {
        var repository = new InMemoryRunRepository();
        _content.StartRun(repository, Seed);
        TestHelpers.SaveRunEnteringRoom(
            repository, MapNodeType.ForgeCamp, static (m, _) => m with { Position = m.Position with { Phase = RunPhase.ForgeCamp } });
        return _content.Resume(repository);
    }
}
