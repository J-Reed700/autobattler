using AstralBreach.Application.Snapshots;

namespace AstralBreach.Client.Scenes.Board.Standees.Cosmetics;

/// <summary>The one owner of how strongly worn cosmetics resonate for the commander's active cosmetic set.</summary>
internal static class CosmeticSetResonance
{
    private const float Partial = 0.65f;
    private const float Complete = 1.0f;

    /// <summary>None without a resonant set, partial for one, full for a complete one.</summary>
    public static float Of(ActiveCosmeticSetSnapshot? activeSet) => activeSet switch
    {
        { IsComplete: true } => Complete,
        not null => Partial,
        null => 0.0f,
    };
}
