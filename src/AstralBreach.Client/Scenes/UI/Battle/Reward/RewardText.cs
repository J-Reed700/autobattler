using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;

namespace AstralBreach.Client.Scenes.UI.Battle.Reward;

/// <summary>The reward modal's lines of text that depend on the reward.</summary>
internal static class RewardText
{
    /// <summary>The line under the modal's header: the salvage <paramref name="reward"/> brought, and where <paramref name="run"/> stands.</summary>
    public static string Summary(BattleRewardSnapshot reward, RunSnapshot run) =>
        $"Salvage {SalvageAmountText.Delta(reward.SalvageReward)} (Total {SalvageAmountText.For(run.Inventory.Salvage)})  ·  Commander HP {HullReadoutText.For(run.Commander.CurrentHp, run.Commander.MaxHp)}  ·  Fractured Champions repaired.";

    /// <summary>The title over the card draft, which says when the player has <paramref name="cardClaimed"/>.</summary>
    public static string DraftTitle(bool cardClaimed) =>
        cardClaimed ? "REQUISITION COMPLETE — CARD ADDED TO DECK" : "REQUISITION — CHOOSE 1 CARD TO ADD TO DECK";
}
