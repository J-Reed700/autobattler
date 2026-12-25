using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Infrastructure.Catalogs;

/// <summary>Maps relics.json to the catalog's relics, each holding the trigger it names from the augments.</summary>
internal static class RelicMapper
{
    private const string Section = nameof(IContentDefinitions.Relics);

    public static Dictionary<RelicDefId, RelicDefinition> Map(ContentLoad load, IReadOnlyDictionary<AugmentDefId, TriggerDefinition> augments) =>
        load.Entries<RelicDto>(Section)
            .Select(entry => ToDefinition(entry.Entry, entry.Fields, augments))
            .ToDictionary(relic => relic.Id);

    private static RelicDefinition ToDefinition(RelicDto relic, EntryFields fields, IReadOnlyDictionary<AugmentDefId, TriggerDefinition> augments) =>
        new(
            Id: new RelicDefId(relic.Id),
            Name: fields.NonBlankText(nameof(relic.Name), relic.Name),
            Description: fields.NonBlankText(nameof(relic.Description), relic.Description),
            FactionTag: fields.Stated(nameof(relic.FactionTag), relic.FactionTag),
            Trigger: fields.Resolve(nameof(relic.TriggerId), relic.TriggerId, id => new AugmentDefId(id), augments),
            Rarity: fields.Stated(nameof(relic.Rarity), relic.Rarity),
            Modifiers: fields.OptionalObject(nameof(relic.Modifiers), relic.Modifiers, Modifiers, RelicPassiveModifiers.None))
        {
            ArtKind = fields.Stated(nameof(relic.ArtKind), relic.ArtKind)
        };

    private static RelicPassiveModifiers Modifiers(RelicPassiveModifiersDto modifiers) => new(
        Command: new RelicCommandModifiers(
            BonusEnergyPerPhase: modifiers.BonusEnergyPerPhase,
            BonusDrawPerPhase: modifiers.BonusDrawPerPhase,
            BonusMaxEnergy: modifiers.BonusMaxEnergy,
            PreserveUnspentEnergy: modifiers.PreserveUnspentEnergy,
            FirstKillEnergyBankPerPulse: modifiers.FirstKillEnergyBankPerPulse,
            RefundFirstAugmentPerBattle: modifiers.RefundFirstAugmentPerBattle),
        Battle: new RelicBattleModifiers(
            StartingCommanderShield: modifiers.StartingCommanderShield,
            StartingEmbers: modifiers.StartingEmbers,
            StartingConduit: modifiers.StartingConduit,
            ConduitOnPolarityShift: modifiers.ConduitOnPolarityShift),
        Run: new RelicRunModifiers(ShopDiscountPercent: modifiers.ShopDiscountPercent, UpgradeDraftedUnits: modifiers.UpgradeDraftedUnits));

    private sealed class RelicDto : ContentEntry
    {
        public string? Name { get; init; }
        public string? Description { get; init; }
        public string? TriggerId { get; init; }
        public RelicRarity? Rarity { get; init; }
        public FactionTag? FactionTag { get; init; }
        public RelicPassiveModifiersDto? Modifiers { get; init; }
        public CardArtKind? ArtKind { get; init; }
    }

    private sealed class RelicPassiveModifiersDto : KeyCheckedObject
    {
        public int BonusEnergyPerPhase { get; init; }
        public int BonusDrawPerPhase { get; init; }
        public int BonusMaxEnergy { get; init; }
        public bool PreserveUnspentEnergy { get; init; }
        public int StartingCommanderShield { get; init; }
        public int FirstKillEnergyBankPerPulse { get; init; }
        public bool RefundFirstAugmentPerBattle { get; init; }
        public double ShopDiscountPercent { get; init; }
        public bool UpgradeDraftedUnits { get; init; }
        public int StartingEmbers { get; init; }
        public int StartingConduit { get; init; }
        public int ConduitOnPolarityShift { get; init; }
    }
}
