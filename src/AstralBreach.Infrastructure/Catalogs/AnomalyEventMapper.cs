using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Infrastructure.Catalogs;

/// <summary>Maps events.json to the catalog's anomaly events.</summary>
internal static class AnomalyEventMapper
{
    private const string Section = nameof(IContentDefinitions.AnomalyEvents);

    // In place of a choice stated as null, so the choices after it keep their indexes; the problem holds it back.
    private static readonly AnomalyChoiceDefinition UnloadedChoice = new(EntryFields.UnloadedName, EntryFields.UnloadedName);

    public static Dictionary<AnomalyEventDefId, AnomalyEventDefinition> Map(ContentLoad load) =>
        load.Entries<AnomalyEventDto>(Section)
            .Select(entry => ToDefinition(entry.Entry, entry.Fields))
            .ToDictionary(anomalyEvent => anomalyEvent.Id);

    private static AnomalyEventDefinition ToDefinition(AnomalyEventDto anomalyEvent, EntryFields fields) => new(
        Id: new AnomalyEventDefId(anomalyEvent.Id),
        Title: fields.StatedText(nameof(anomalyEvent.Title), anomalyEvent.Title),
        Description: fields.StatedText(nameof(anomalyEvent.Description), anomalyEvent.Description),
        Choices: fields.StatedObjects(nameof(anomalyEvent.Choices), anomalyEvent.Choices, Choice, UnloadedChoice));

    private static AnomalyChoiceDefinition Choice(AnomalyChoiceDto choice, EntryFields fields) => new(
        Label: fields.StatedText(nameof(choice.Label), choice.Label),
        ResultText: fields.StatedText(nameof(choice.ResultText), choice.ResultText),
        SalvageDelta: choice.SalvageDelta,
        HpDelta: choice.HpDelta,
        MaxHpDelta: choice.MaxHpDelta,
        GrantRandomRelic: choice.GrantRandomRelic,
        GrantRandomCard: choice.GrantRandomCard,
        UpgradeRandomCard: choice.UpgradeRandomCard,
        RemoveRandomCard: choice.RemoveRandomCard,
        GrantRandomItem: choice.GrantRandomItem);

    private sealed class AnomalyEventDto : ContentEntry
    {
        public string? Title { get; init; }
        public string? Description { get; init; }
        public List<AnomalyChoiceDto?>? Choices { get; init; }
    }

    private sealed class AnomalyChoiceDto : KeyCheckedObject
    {
        public string? Label { get; init; }
        public string? ResultText { get; init; }
        public int SalvageDelta { get; init; }
        public int HpDelta { get; init; }
        public int MaxHpDelta { get; init; }
        public bool GrantRandomRelic { get; init; }
        public bool GrantRandomCard { get; init; }
        public bool UpgradeRandomCard { get; init; }
        public bool RemoveRandomCard { get; init; }
        public bool GrantRandomItem { get; init; }
    }
}
