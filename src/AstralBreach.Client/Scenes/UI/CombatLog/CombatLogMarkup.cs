using System.Text;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.CombatLog;

/// <summary>The BBCode the log writes besides its event lines, and the pieces every line shares.</summary>
internal static class CombatLogMarkup
{
    /// <summary>What the log shows while it holds no line at all.</summary>
    public static string NothingYet { get; } = Dimmed(CombatLogText.NothingYet);

    /// <summary>What the log shows while its commander filter hides every line it holds.</summary>
    public static string NothingForTheCommander { get; } = Dimmed(CombatLogText.NothingForTheCommander);

    /// <summary>
    /// Who a heal or shield was for: the target alone, or the source and the target when another unit gave it.
    /// </summary>
    public static string Subject(ICombatLogNames names, UnitId? sourceId, UnitId targetId)
    {
        return sourceId is { } source && source != targetId
            ? Between(names.NameOf(source), names.NameOf(targetId))
            : Actor(names.NameOf(targetId));
    }

    /// <summary>A unit's name as the log inks it.</summary>
    public static string Actor(string name) => $"[color={CombatLogInk.Actor}]{Escape(name)}[/color]";

    /// <summary>One unit acting on another: <c>source → target</c>.</summary>
    public static string Between(string sourceName, string targetName) =>
        $"{Actor(sourceName)} [color={CombatLogInk.Dim}]→[/color] {Actor(targetName)}";

    /// <summary>A dimmed run of <paramref name="text"/>.</summary>
    public static string Dimmed(string text) => $"[color={CombatLogInk.Dim}]{text}[/color]";

    /// <summary>The battle time of <paramref name="tick"/> in seconds, as a bracketed stamp: <c>[12.3s]</c>.</summary>
    public static string Stamp(int tick) => $"[{BattleTime.SecondsAt(tick):0.0}s]";

    /// <summary>The muted stamp that opens an event's line.</summary>
    public static string TimeTag(int tick) => $"[color={CombatLogInk.Dim}]{Stamp(tick)}[/color]";

    /// <summary><paramref name="text"/> with its opening brackets escaped, so a name can't start a BBCode tag.</summary>
    public static string Escape(string text) => text.Replace("[", "[lb]", StringComparison.Ordinal);

    /// <summary>The divider that opens a battle's log, with the wave it starts on.</summary>
    public static string BattleEngaged(int currentWave, int totalWaves) =>
        $"[color={CombatLogInk.Brass}]{CombatLogText.BattleEngaged(currentWave, totalWaves)}[/color]";

    /// <summary>What the log shows when <paramref name="filter"/> and <paramref name="searchQuery"/> hide every line.</summary>
    public static string NothingMatching(CombatLogFilter filter, string searchQuery)
    {
        string trimmed = searchQuery.Trim();
        if (trimmed.Length > 0)
        {
            return Dimmed(CombatLogText.NothingMatching(Escape(trimmed)));
        }

        return filter switch
        {
            CombatLogFilter.Commander => NothingForTheCommander,
            CombatLogFilter.All => NothingYet,
            CombatLogFilter.Cast => Dimmed(CombatLogText.NoCasts),
            CombatLogFilter.Heal => Dimmed(CombatLogText.NoHeals),
            CombatLogFilter.Damage => Dimmed(CombatLogText.NoDamage),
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
