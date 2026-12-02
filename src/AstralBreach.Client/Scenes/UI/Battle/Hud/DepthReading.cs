using AstralBreach.Domain.Content;

namespace AstralBreach.Client.Scenes.UI.Battle.Hud;

/// <summary>The breach depth readout: the depth, in the enemy's color from depth 3 on, and its rules as the tooltip.</summary>
internal sealed record DepthReading(string Text, BattleTone Tone, string Tooltip)
{
    private const int HarshDepth = 3;

    /// <summary>The readout for <paramref name="breachDepth"/>; null for a run at depth 0, which shows none.</summary>
    public static DepthReading? For(int breachDepth)
    {
        if (breachDepth <= 0)
        {
            return null;
        }

        BreachDepthModifiers mods = BreachDepthModifiers.ForDepth(breachDepth);
        return new DepthReading(
            breachDepth.ToString(),
            breachDepth >= HarshDepth ? BattleTone.EnemyAccent : BattleTone.AccentBrass,
            $"{mods.Title}: {string.Join(" ", mods.ActiveRuleSummaries)}");
    }
}
