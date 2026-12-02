using AstralBreach.Application.Snapshots;

namespace AstralBreach.Client.Diagnostics.Goldens.Widgets;

/// <summary>
/// Writes the card events a hand or a card raises into a golden, where they fire. A card is written as the fields
/// that tell one snapshot from another: its instance and content IDs, its cost and whether it can be paid, and its
/// upgrade, so an event that passes a stale snapshot or another card changes the golden.
/// </summary>
internal sealed class CardEvents
{
    private readonly GoldenRecording _recording;

    public CardEvents(GoldenRecording recording)
    {
        ArgumentNullException.ThrowIfNull(recording);
        _recording = recording;
    }

    public static string Describe(CardSnapshot? card) => card is null
        ? "null"
        : $"{card.InstanceId} {card.DefId.Value} cost {card.Cost.Energy.EffectiveCost}{(card.Cost.Energy.IsXCost ? "X" : string.Empty)}"
            + $"{(card.Cost.IsAffordable ? " payable" : " unpayable")} upgrade {card.Loadout.UpgradeLevel}";

    public Action<CardSnapshot?> Of(string eventName) => card => _recording.Event($"{eventName}({Describe(card)})");

    public Action<CardSnapshot, bool> WithFlag(string eventName) =>
        (card, flag) => _recording.Event($"{eventName}({Describe(card)}, {(flag ? "true" : "false")})");
}
