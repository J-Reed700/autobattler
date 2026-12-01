using AstralBreach.Client.Presentation;

namespace AstralBreach.Client.Scenes.UI.CombatLog;

/// <summary>The BBCode the log writes besides its event lines, and the pieces every line shares.</summary>
internal static class CombatLogMarkup
{
    /// <summary>What the log shows while its commander filter hides every line it holds.</summary>
    public static string NothingForTheCommander { get; } = $"[color={CombatLogInk.Dim}]No Commander-focus telemetry recorded yet.[/color]";

    /// <summary>The battle time of <paramref name="tick"/> in seconds, as a bracketed stamp: <c>[12.3s]</c>.</summary>
    public static string Stamp(int tick) => $"[{BattleTime.SecondsAt(tick):0.0}s]";

    /// <summary>The muted stamp that opens an event's line.</summary>
    public static string TimeTag(int tick) => $"[color={CombatLogInk.Dim}]{Stamp(tick)}[/color]";

    /// <summary><paramref name="text"/> with its opening brackets escaped, so a name can't start a BBCode tag.</summary>
    public static string Escape(string text) => text.Replace("[", "[lb]", StringComparison.Ordinal);

    /// <summary>The divider that opens a battle's log, with the wave it starts on.</summary>
    public static string BattleEngaged(int currentWave, int totalWaves) =>
        $"[color={CombatLogInk.Brass}]── BATTLE ENGAGED · WAVE {currentWave}/{totalWaves} ──[/color]";

    /// <summary>A note from the game rather than the battle, set apart in muted text.</summary>
    public static string SystemNote(string message) => $"[color={CombatLogInk.Muted}]· {Escape(message)}[/color]";
}
