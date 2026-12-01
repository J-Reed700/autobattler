using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Barks;

/// <summary>Turns a line a commander or a boss says into the bark that shows it.</summary>
internal static class BarkCues
{
    /// <summary>The bark of the commander <paramref name="commanderId"/> saying <paramref name="line"/>, in its faction's accent.</summary>
    public static BarkCue ForCommander(UnitDefId commanderId, string speaker, string factionTag, string line) =>
        new(commanderId, speaker, CommanderBarkText.Quoted(line), AstralPalette.ForFaction(factionTag));

    /// <summary>The taunt of the boss <paramref name="bossId"/> saying <paramref name="line"/>, in the enemy's accent.</summary>
    public static BarkCue ForBoss(UnitDefId bossId, string? displayName, string line) =>
        new(bossId, CommanderBarkText.BossSpeaker(displayName, bossId.Value), CommanderBarkText.Quoted(line), AstralPalette.EnemyAccent);
}
