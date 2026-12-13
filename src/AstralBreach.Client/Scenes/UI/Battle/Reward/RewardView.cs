using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Battle.Telemetry;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Battle.Reward;

/// <summary>
/// Shows the reward a won battle left in the BREACH SPOILS modal, and takes the player's picks: the major spoils, the
/// dropped cosmetic's equip toggle, a card from the draft, and the way back to the star chart. The run answers each
/// pick, and the modal is shown afresh after one it takes; a refused pick leaves the modal as it was. A drafted card
/// that leaves no major spoil to claim finishes the reward, and the modal is shown afresh if the run refuses that.
/// </summary>
internal sealed class RewardView
{
    private readonly ArtLibrary _art;
    private readonly BattleScreenState _state;
    private readonly RewardModal _modal;
    private readonly BattleSignals _signals;

    /// <param name="art">The art the reward draws.</param>
    /// <param name="state">The bound run, its catalog, sounds and run controls, and the player's cosmetics.</param>
    /// <param name="modal">The modal the reward shows in.</param>
    /// <param name="signals">Tells the game the player is done with the reward, or put a cosmetic on or off.</param>
    public RewardView(ArtLibrary art, BattleScreenState state, RewardModal modal, BattleSignals signals)
    {
        _art = art;
        _state = state;
        _modal = modal;
        _signals = signals;
    }

    /// <summary>Shows the run's pending reward; with none pending, the run goes straight back to its map.</summary>
    public void Show()
    {
        RunSnapshot run = _state.Binding.Run.GetSnapshot();
        if (run.PhaseState.PendingReward is not { } reward)
        {
            _signals.ReturnToMapRequested();
            return;
        }

        _modal.Clear();
        VBoxContainer content = _modal.Content;
        RewardRows.AddHeader(content, RewardText.Summary(reward, run));
        if (_state.LastBattleTelemetry is { } telemetry)
        {
            RewardDebriefSection.AddTo(content, telemetry);
        }

        if (SpoilsHeading.For(reward.MajorSpoils) is { } heading)
        {
            RewardRows.AddHeading(content, heading.Text, BattleScreenPalette.Of(heading.Tone));
        }

        AddSpoils(content, reward.MajorSpoils);
        if (reward.Cosmetic is { } cosmetic)
        {
            AddCosmetic(content, _state.Binding.Catalog.GetCosmetic(cosmetic), run.Commander.Definition);
        }

        AddDraft(content, reward);
        RewardRows.AddProceed(content, reward.CardClaimed, Finish);
        _modal.Open();
    }

    /// <summary>Finishes the reward and goes back to the star chart, as the modal's last button does.</summary>
    public void Finish()
    {
        if (_state.Binding.Presenter.FinishReward())
        {
            _state.Sfx?.PlayUiClick();
            Leave();
        }
    }

    private void AddSpoils(VBoxContainer content, MajorSpoilsSnapshot spoils)
    {
        // Optional Elite Relic Reward
        if (spoils.Relic is { } relic)
        {
            RelicDefinition definition = _state.Binding.Catalog.GetRelic(relic.Id);
            SpoilCardModel card = SpoilCardModel.ForRelic(relic, definition, spoils.Offer);
            content.AddChild(SpoilCard.Build(_art, card, AstralPalette.AccentBrass, ClaimRelic));
        }

        // Optional Cybernetic Gear Loot Reward
        if (spoils.Item is { } item)
        {
            ItemDefinition definition = _state.Binding.Catalog.GetItem(item.Id);
            SpoilCardModel card = SpoilCardModel.ForItem(item, definition, spoils.Offer);
            content.AddChild(SpoilCard.Build(_art, card, AstralUiKit.ForItemRarity(definition.Rarity), ClaimItem));
        }
    }

    // The cosmetic joined the player's collection when the battle completed; the showcase only puts it on or off.
    private void AddCosmetic(VBoxContainer content, HeroCosmeticDefinition cosmetic, CommanderDefinition commander)
    {
        bool isEquipped = _state.Cosmetics.IsWorn(commander.Id, cosmetic);
        var model = new CosmeticDropShowcaseModel(
            cosmetic,
            commander,
            _state.Cosmetics,
            _state.Binding.Catalog,
            CosmeticText.BonusDropHeader);
        content.AddChild(UiCosmeticShowcase.Build(
            _art,
            model,
            () => ToggleCosmetic(commander.Id, cosmetic, isEquipped)));
    }

    private void AddDraft(VBoxContainer content, BattleRewardSnapshot reward)
    {
        // Card Reward Row (1 of 3)
        RewardRows.AddHeading(content, RewardText.DraftTitle(reward.CardClaimed), AstralPalette.TextDim);
        HBoxContainer row = RewardRows.AddDraftRow(content);
        foreach (OfferedCardSnapshot offer in reward.CardChoices)
        {
            var card = DraftCardModel.For(offer, _state.Binding.Catalog.GetCard(offer.CardDefId));
            DraftCard.AddTo(_art, row, card, reward.CardClaimed, () => PickCard(card.Id, reward.MajorSpoils.Settled));
        }
    }

    private void ClaimRelic()
    {
        if (_state.Binding.Presenter.ClaimRelic())
        {
            _state.Sfx?.PlayPromote();
            Show();
        }
    }

    private void ClaimItem()
    {
        if (_state.Binding.Presenter.ClaimItem())
        {
            _state.Sfx?.PlayPromote();
            Show();
        }
    }

    private void ToggleCosmetic(CommanderDefId commander, HeroCosmeticDefinition cosmetic, bool isEquipped)
    {
        _state.Sfx?.PlayPromote();
        _signals.EquipCosmeticRequested(commander, cosmetic.Slot, isEquipped ? null : cosmetic.Id);
        Show();
    }

    // A card pick that leaves no major spoil to claim finishes the reward; the card is in the deck either way, so a
    // refused finish shows the modal afresh.
    private void PickCard(CardDefId card, bool majorSpoilsSettled)
    {
        if (!_state.Binding.Presenter.ClaimCard(card))
        {
            return;
        }

        _state.Sfx?.PlayPurchase();
        if (majorSpoilsSettled && _state.Binding.Presenter.FinishReward())
        {
            Leave();
        }
        else
        {
            Show();
        }
    }

    // The run has finished the reward: the modal closes and the game goes back to the star chart.
    private void Leave()
    {
        _modal.Close();
        _signals.ReturnToMapRequested();
    }
}
