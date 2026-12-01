using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using AstralBreach.Client.Scenes.UI.Vault;
using AstralBreach.Client.Tests.Scenes.UI.Armory;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.Vault;

public sealed class ReliquaryVaultMapperTests
{
    private readonly ArmorySamples _samples = new(TestContent.LoadCatalog());

    private RelicDefinition Reaper => _samples.Catalog.GetRelic(new RelicDefId("void_reaper"));

    [Fact]
    public void AnOpenVaultOffersItsGearItsRelicAndItsSalvageCache()
    {
        IReadOnlyList<RunCardSnapshot> deck = [_samples.Catalog.DeckCard(4, _samples.Banner), _samples.Catalog.DeckCard(9, _samples.Unit)];
        var vault = new VaultCacheSnapshot(_samples.Fang.Id, Reaper.Id, SalvageOffer: 80);

        ReliquaryVaultModel model = ReliquaryVaultMapper.Map(vault, deck, _samples.Catalog);

        Assert.Equal(new VaultGearModel(GearCardHeadingMapper.For(_samples.Fang), _samples.Fang.Description), model.Gear);
        Assert.Equal(
            new VaultRelicModel(RelicRarity.Rare, "RARE", Reaper.Name, Reaper.Description, CardArtResolver.ResolveRelicKey(Reaper.Name, Reaper.Description)),
            model.Relic);
        Assert.Equal(SalvageCacheText.Eyebrow(deck), model.CacheEyebrow);
        Assert.Equal(new VaultCacheModel(SalvageCacheText.Headline(80, deck), SalvageCacheText.Description(80, deck)), model.Cache);
    }

    [Fact]
    public void AVaultWithoutGearOrARelicStillOffersItsCache()
    {
        ReliquaryVaultModel model = ReliquaryVaultMapper.Map(new VaultCacheSnapshot(null, null, SalvageOffer: 60), [], _samples.Catalog);

        Assert.Null(model.Gear);
        Assert.Null(model.Relic);
        Assert.Equal(new VaultCacheModel(SalvageCacheText.Headline(60, []), SalvageCacheText.Description(60, [])), model.Cache);
    }

    [Fact]
    public void WithoutAVaultNothingIsOfferedButTheCacheIsStillNamedForTheDeck()
    {
        IReadOnlyList<RunCardSnapshot> deck = [_samples.Catalog.DeckCard(4, _samples.Banner)];

        ReliquaryVaultModel model = ReliquaryVaultMapper.Map(vault: null, deck, _samples.Catalog);

        Assert.Null(model.Gear);
        Assert.Null(model.Relic);
        Assert.Null(model.Cache);
        Assert.Equal(SalvageCacheText.Eyebrow(deck), model.CacheEyebrow);
    }
}
