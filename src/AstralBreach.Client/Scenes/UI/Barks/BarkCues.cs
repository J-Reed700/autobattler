using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Barks;

/// <summary>Turns a line a commander or a boss says into the bark that shows it.</summary>
internal static class BarkCues
{
    /// <summary>How long a boss waits to taunt as a battle opens, so the commander's own bark lands first.</summary>
    public const float BossTauntAtOpeningSeconds = 0.45f;

    /// <summary>How long a boss that deploys mid-battle waits to taunt, so its arrival lands first.</summary>
    public const float BossTauntOnArrivalSeconds = 0.25f;

    /// <summary>The bark of the commander <paramref name="commanderId"/> saying <paramref name="line"/>, in its faction's accent.</summary>
    public static BarkCue ForCommander(UnitDefId commanderId, string speaker, string factionTag, string line) =>
        ForCommander(commanderId, speaker, factionTag, line, CommanderCosmeticLook.Empty);

    /// <summary>The bark of the commander <paramref name="commanderId"/> wearing <paramref name="cosmetics"/>.</summary>
    public static BarkCue ForCommander(
        UnitDefId commanderId,
        string speaker,
        string factionTag,
        string line,
        CommanderCosmeticLook cosmetics) =>
        new(commanderId, speaker, CommanderBarkText.Quoted(line), AstralPalette.ForFaction(factionTag), cosmetics);

    /// <summary>The taunt of the boss <paramref name="bossId"/> saying <paramref name="line"/>, in the enemy's accent.</summary>
    public static BarkCue ForBoss(UnitDefId bossId, string displayName, string line) =>
        new(bossId, CommanderBarkText.BossSpeaker(displayName), CommanderBarkText.Quoted(line), AstralPalette.EnemyAccent, CommanderCosmeticLook.Empty);
}
