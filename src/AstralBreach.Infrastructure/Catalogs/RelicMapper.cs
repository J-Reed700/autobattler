using AstralBreach.Application.Ports;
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

    private static RelicDefinition ToDefinition(RelicDto relic, EntryFields fields, IReadOnlyDictionary<AugmentDefId, TriggerDefinition> augments)
    {
        var definition = new RelicDefinition(
            Id: new RelicDefId(relic.Id),
            Name: fields.StatedText(nameof(relic.Name), relic.Name),
            Description: fields.StatedText(nameof(relic.Description), relic.Description),
            FactionTag: fields.NonBlankText(nameof(relic.FactionTag), relic.FactionTag),
            Trigger: fields.Resolve(nameof(relic.TriggerId), relic.TriggerId, id => new AugmentDefId(id), augments),
            Rarity: fields.Stated(nameof(relic.Rarity), relic.Rarity),
            Modifiers: fields.OptionalObject(nameof(relic.Modifiers), relic.Modifiers, Modifiers, RelicPassiveModifiers.None));

        // Only the file tells a relic that names no trigger from one whose trigger was reported and left out, so
        // this rule lies here rather than with the validator's checks of the loaded relic.
        if (relic.TriggerId is null && relic.Modifiers is null)
        {
            fields.Report(ContentProblemKind.RelicWithoutEffect, string.Empty);
        }

        return definition;
    }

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
            StartingStars: modifiers.StartingStars,
            StartingConduit: modifiers.StartingConduit,
            ConduitOnPolarityShift: modifiers.ConduitOnPolarityShift),
        Run: new RelicRunModifiers(ShopDiscountPercent: modifiers.ShopDiscountPercent, UpgradeDraftedUnits: modifiers.UpgradeDraftedUnits));

    private sealed class RelicDto : ContentEntry
    {
        public string? Name { get; init; }
        public string? Description { get; init; }
        public string? TriggerId { get; init; }
        public RelicRarity? Rarity { get; init; }
        public string? FactionTag { get; init; }
        public RelicPassiveModifiersDto? Modifiers { get; init; }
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
        public int StartingStars { get; init; }
        public int StartingConduit { get; init; }
        public int ConduitOnPolarityShift { get; init; }
    }
}
