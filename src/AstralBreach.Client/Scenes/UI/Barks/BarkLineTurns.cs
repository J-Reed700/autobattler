using System.Collections.Immutable;
using AstralBreach.Domain.Primitives;
using BarkTrigger = AstralBreach.Client.Scenes.UI.CommanderBarkOverlay.BarkTrigger;

namespace AstralBreach.Client.Scenes.UI.Barks;

/// <summary>
/// Which line each speaker said last, for each moment it barks at, so its lines take turns: the first from a random
/// start, then each in order, wrapping round. A speaker with one line says it every time.
/// </summary>
internal sealed class BarkLineTurns
{
    private readonly Dictionary<string, int> _drawn = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>The turns of the commander <paramref name="commanderId"/>'s lines for <paramref name="trigger"/>.</summary>
    public static string CommanderKey(UnitDefId commanderId, BarkTrigger trigger) => $"{commanderId.Value}:{trigger}";

    /// <summary>The turns of the boss <paramref name="bossId"/>'s taunts.</summary>
    public static string BossKey(UnitDefId bossId) => $"boss:{bossId.Value}";

    /// <summary>The turns of the boss <paramref name="bossId"/>'s phase-shift taunts at <paramref name="phaseNumber"/>.</summary>
    public static string BossPhaseKey(UnitDefId bossId, int phaseNumber) => $"boss:{bossId.Value}:phase:{phaseNumber}";

    /// <summary>
    /// Draws the next of <paramref name="lines"/> for the turns <paramref name="key"/>: the one after the line drawn
    /// last, or one <paramref name="random"/> picks when none has been drawn yet.
    /// </summary>
    public void Draw(string key, ImmutableArray<string> lines, Random random)
    {
        ArgumentNullException.ThrowIfNull(random);
        if (lines.IsDefaultOrEmpty)
        {
            throw new ArgumentException($"The turns {key} have no lines to draw from.", nameof(lines));
        }

        _drawn[key] = lines.Length == 1
            ? 0
            : _drawn.TryGetValue(key, out int last)
                ? (last + 1) % lines.Length
                : random.Next(lines.Length);
    }

    /// <summary>The line of <paramref name="lines"/> drawn last for the turns <paramref name="key"/>.</summary>
    public string Drawn(string key, ImmutableArray<string> lines) => _drawn.TryGetValue(key, out int index)
        ? lines[index]
        : throw new InvalidOperationException($"No line has been drawn for the turns {key}.");
}
