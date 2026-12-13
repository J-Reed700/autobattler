using System.Collections.Immutable;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.Board.Overlay.Preview;

/// <summary>Formats concise tactical pill captions for deployment preview sightlines and synergy breakthroughs.</summary>
internal static class DeploymentPreviewBadges
{
    /// <summary>The label on an enemy redirect arc explaining why the enemy switches onto the previewed hex.</summary>
    public static string RedirectCaption(TargetReason reason) => reason switch
    {
        TargetReason.Taunted => "TAUNTED",
        TargetReason.Guarded => "GUARDED",
        TargetReason.CommanderDefense => "PEEL",
        TargetReason.Role or TargetReason.Threat or TargetReason.CommanderHunt => "TAKES AGGRO",
        _ => throw new ArgumentOutOfRangeException(nameof(reason), reason, "Unhandled target reason.")
    };

    /// <summary>
    /// Formats a golden synergy pill when deploying crosses a trait tier breakpoint, or null when no tier is crossed.
    /// </summary>
    public static string? SynergyBreakthroughCaption(ImmutableArray<SynergyDeltaSnapshot> deltas)
    {
        var breakthroughs = deltas.Where(static d => d.CrossesTier).ToList();
        if (breakthroughs.Count == 0)
        {
            return null;
        }

        return string.Join("  ·  ", breakthroughs.Select(static d => $"{BadgeText.For(d.Trait)} TIER {d.NewTier}!"));
    }
}
