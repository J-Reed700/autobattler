using AstralBreach.Application.Snapshots;

namespace AstralBreach.Client.Presentation;

/// <summary>
/// A deck card listed on one line with its Energy cost before its title, e.g. "[2⚡] Railgunner +1". The forge's
/// enchant list and the market's purge picker both list deck cards with it.
/// </summary>
public static class CostedCardNameText
{
    /// <summary>The cost and title of <paramref name="card"/>, as the run snapshot carries them.</summary>
    public static string For(RunCardSnapshot card)
    {
        ArgumentNullException.ThrowIfNull(card);
        return $"[{CardCostText.For(card.Cost)}⚡] {CardNameText.WithUpgrade(card.Definition.Name, card.Loadout.UpgradeLevel)}";
    }
}
