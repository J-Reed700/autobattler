using System.Globalization;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;

namespace AstralBreach.Application.Tests.RunCharacterization;

/// <summary>
/// The parts of a run's state the save doesn't hold: whether a battle is under way, the cosmetic a victory awards,
/// and, once the run ends and its save is deleted, the final state as the end screen reads it.
/// </summary>
internal static class SnapshotState
{
    private const string EndPrefix = "~end.";

    public static void AddOutsideSave(IDictionary<string, string> state, RunSession session)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(session);
        state["~battle"] = session.ActiveBattle is null ? "none" : "active";
        state["~victoryCosmetic"] = session.GetSnapshot().PhaseState.VictoryCosmeticReward?.Value ?? "none";
    }

    public static void AddEnded(IDictionary<string, string> state, RunSnapshot end)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(end);
        state[EndPrefix + "phase"] = end.Phase.ToString();
        state[EndPrefix + "act"] = Number(end.Progress.ActNumber);
        state[EndPrefix + "hp"] = Number(end.Commander.CurrentHp) + "/" + Number(end.Commander.MaxHp);
        state[EndPrefix + "salvage"] = Number(end.Inventory.Salvage);
        state[EndPrefix + "won"] = Number(end.Progress.BattlesWon) + " elites " + Number(end.Progress.ElitesDefeated);
        state[EndPrefix + "lastEvent"] = end.Progress.LastOutcome is { } outcome ? $"{outcome.Kind} {Number(outcome.Salvage)} {outcome.ResultText}".TrimEnd() : "none";
        state[EndPrefix + "deck"] = string.Join(' ', end.Inventory.Deck.Select(Card));
        state[EndPrefix + "relics"] = string.Join(' ', end.Inventory.Relics.Select(static r => r.Id.Value));
        state[EndPrefix + "stash"] = string.Join(' ', end.Inventory.ItemStash.Select(static i => i.Value));
        state[EndPrefix + "commanderItems"] = string.Join(' ', end.Commander.EquippedItemIds.Select(static i => i.Value));
    }

    private static string Card(RunCardSnapshot card) => string.Create(
        CultureInfo.InvariantCulture,
        $"{card.RunCardId}:{card.Definition.Id}:{card.Loadout.UpgradeLevel}:{card.Loadout.Enchantment?.Id.Value ?? "-"}:{string.Join('+', card.Loadout.Gear.EquippedItemIds)}");

    private static string Number(int value) => value.ToString(CultureInfo.InvariantCulture);
}
