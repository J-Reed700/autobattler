using System.Globalization;

namespace AstralBreach.Client.Presentation;

/// <summary>The words the combat log shows beside its event lines: its header, its empty states, and the tags and dividers that open a line.</summary>
public static class CombatLogText
{
    public const string Title = "COMBAT LOG";
    public const string SearchPlaceholder = "Search unit, ability, heal...";

    public const string AllLabel = "ALL";
    public const string AllTooltip = "Show all combat telemetry events";
    public const string CastLabel = "CAST";
    public const string CastTooltip = "Show ability casts, promotions, and boss phases";
    public const string HealLabel = "HEAL";
    public const string HealTooltip = "Show heals and shields granted";
    public const string DamageLabel = "DMG";
    public const string DamageTooltip = "Show damage, crits, freezes, and kills";
    public const string CommanderLabel = "CMD";
    public const string CommanderTooltip = "Show Commander events, fatal hits, waves, and pulses";

    public const string NothingYet = "No combat events recorded yet.";
    public const string NothingForTheCommander = "No Commander-focus telemetry recorded yet.";
    public const string NoCasts = "No ability casts recorded yet.";
    public const string NoHeals = "No heals or shields recorded yet.";
    public const string NoDamage = "No damage or kills recorded yet.";

    /// <summary>The tag that opens a hit that costs a commander HP.</summary>
    public const string WarnTag = "WARN";

    /// <summary>The tag that opens a critical hit.</summary>
    public const string CritTag = "CRIT";

    /// <summary>The tag that opens a heal.</summary>
    public const string HealTag = "HEAL";

    /// <summary>The tag that opens a shield gained.</summary>
    public const string ShieldTag = "SHD";

    /// <summary>The tag that opens an ability cast.</summary>
    public const string CastTag = "CAST";

    /// <summary>The tag that opens a promotion.</summary>
    public const string PromoteTag = "PROMOTE";

    /// <summary>The tag that opens the fatal blow on a commander.</summary>
    public const string FatalTag = "FATAL";

    /// <summary>The tag that opens a kill.</summary>
    public const string KillTag = "KILL";

    /// <summary>The tag that opens a frozen unit.</summary>
    public const string StasisTag = "STASIS";

    /// <summary>The tag that opens an enemy's arrival.</summary>
    public const string BreachTag = "BREACH";

    /// <summary>The tag that opens a deployment of the player's.</summary>
    public const string DeployTag = "DEPLOY";

    /// <summary>The tag that opens damage taken by a commander.</summary>
    public const string CommanderTag = "CMD";

    /// <summary>The tag that opens a boss's phase <paramref name="number"/>.</summary>
    public static string PhaseTag(int number) => string.Create(CultureInfo.InvariantCulture, $"PHASE {number}");

    /// <summary>The divider that opens pulse <paramref name="number"/>.</summary>
    public static string PulseDivider(int number) => string.Create(CultureInfo.InvariantCulture, $"── PULSE {number} ──");

    /// <summary>What a hit with no source is credited to.</summary>
    public const string HazardName = "Hazard";

    /// <summary>What the log shows when the search for <paramref name="query"/> hides every line.</summary>
    public static string NothingMatching(string query) => $"No log entries matching \"{query}\".";

    /// <summary>The divider that opens a battle's log, with the wave it starts on.</summary>
    public static string BattleEngaged(int currentWave, int totalWaves) =>
        string.Create(CultureInfo.InvariantCulture, $"── BATTLE ENGAGED · WAVE {currentWave}/{totalWaves} ──");
}
