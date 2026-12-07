using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using AstralBreach.Client.Scenes.UI.Vault;
using AstralBreach.Client.Tests.Scenes.UI.Armory;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;
using static AstralBreach.Client.Tests.Scenes.UI.Armory.ArmorySamples;

namespace AstralBreach.Client.Tests.Scenes.UI.Vault;

public sealed class ReliquaryVaultMapperTests
{
    private readonly ArmorySamples _samples = new(ShippedContent.Catalog);

    private RelicDefinition Reaper => _samples.Catalog.GetRelic(new RelicDefId("void_reaper"));

    [Fact]
    public void AnOpenVaultOffersItsGearItsRelicAndItsSalvageCache()
    {
        IReadOnlyList<RunCardSnapshot> deck = [_samples.Catalog.DeckCard(4, _samples.Banner), _samples.Catalog.DeckCard(9, _samples.Unit)];
        var vault = new VaultCacheSnapshot(_samples.Fang.Id, Reaper.Id, SalvageOffer: 80);

        ReliquaryVaultModel model = ReliquaryVaultMapper.Map(AtVault(vault, deck), _samples.Catalog);

        Assert.Equal(new VaultGearModel(GearCardHeadingMapper.For(_samples.Fang), _samples.Fang.Description), model.Gear);
        Assert.Equal(
            new VaultRelicModel(RelicRarity.Rare, "RARE", Reaper.Name, Reaper.Description, CardArtResolver.ResolveRelicKey(Reaper.Name, Reaper.Description)),
            model.Relic);
        Assert.Equal(
            new VaultCacheModel(SalvageCacheText.Eyebrow(deck), SalvageCacheText.Headline(80, deck), SalvageCacheText.Description(80, deck)),
            model.Cache);
    }

    [Fact]
    public void AVaultWithoutGearOrARelicStillOffersItsCache()
    {
        ReliquaryVaultModel model = ReliquaryVaultMapper.Map(AtVault(new VaultCacheSnapshot(null, null, SalvageOffer: 60), []), _samples.Catalog);

        Assert.Null(model.Gear);
        Assert.Null(model.Relic);
        Assert.Equal(
            new VaultCacheModel(SalvageCacheText.Eyebrow([]), SalvageCacheText.Headline(60, []), SalvageCacheText.Description(60, [])),
            model.Cache);
    }

    [Fact]
    public void AVaultOfferingARelicTheCatalogLacksFailsLoudly()
    {
        var vault = new VaultCacheSnapshot(OfferedItemId: null, new RelicDefId("relic_never_made"), SalvageOffer: 80);

        Assert.Throws<KeyNotFoundException>(() => ReliquaryVaultMapper.Map(AtVault(vault, []), _samples.Catalog));
    }

    [Fact]
    public void ARunWithoutAnOpenVaultFailsLoudly()
    {
        RunSnapshot run = AtVault(vault: null, []) with { Phase = RunPhase.MapNavigation };

        InvalidOperationException thrown = Assert.Throws<InvalidOperationException>(() => ReliquaryVaultMapper.Map(run, _samples.Catalog));

        Assert.Contains("MapNavigation", thrown.Message, StringComparison.Ordinal);
    }

    private RunSnapshot AtVault(VaultCacheSnapshot? vault, IReadOnlyList<RunCardSnapshot> deck)
    {
        RunSnapshot run = _samples.Run(Inventory(deck), armory: null);
        return run with
        {
            Phase = RunPhase.TreasureVault,
            PhaseState = run.PhaseState with { Stops = run.PhaseState.Stops with { ActiveVault = vault } }
        };
    }
}
