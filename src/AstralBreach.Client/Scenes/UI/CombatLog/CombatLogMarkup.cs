using System.Text;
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

    /// <summary>What the log shows when <paramref name="filter"/> and <paramref name="searchQuery"/> hide every line.</summary>
    public static string NothingMatching(CombatLogFilter filter, string searchQuery)
    {
        string trimmed = searchQuery.Trim();
        if (trimmed.Length > 0)
        {
            return $"[color={CombatLogInk.Dim}]No log entries matching \"{Escape(trimmed)}\".[/color]";
        }

        return filter switch
        {
            CombatLogFilter.Commander => NothingForTheCommander,
            CombatLogFilter.All => NothingForTheCommander,
            CombatLogFilter.Cast => $"[color={CombatLogInk.Dim}]No ability casts recorded yet.[/color]",
            CombatLogFilter.Heal => $"[color={CombatLogInk.Dim}]No heals or shields recorded yet.[/color]",
            CombatLogFilter.Damage => $"[color={CombatLogInk.Dim}]No damage or kills recorded yet.[/color]",
            _ => throw new ArgumentOutOfRangeException(nameof(filter), filter, "Unknown combat log filter."),
        };
    }

    /// <summary>Strips BBCode tags from <paramref name="bbLine"/> so search matches only visible words.</summary>
    public static string StripBbCode(string bbLine)
    {
        ArgumentNullException.ThrowIfNull(bbLine);
        var plain = new StringBuilder(bbLine.Length);
        int i = 0;
        while (i < bbLine.Length)
        {
            if (bbLine.AsSpan(i).StartsWith("[lb]", StringComparison.Ordinal))
            {
                plain.Append('[');
                i += 4;
            }
            else if (bbLine[i] == '[' && i + 1 < bbLine.Length && (char.IsAsciiLetter(bbLine[i + 1]) || bbLine[i + 1] == '/'))
            {
                int close = bbLine.IndexOf(']', i + 1);
                if (close < 0)
                {
                    plain.Append(bbLine[i]);
                    i++;
                }
                else
                {
                    i = close + 1;
                }
            }
            else
            {
                plain.Append(bbLine[i]);
                i++;
            }
        }

        return plain.ToString();
    }
}
