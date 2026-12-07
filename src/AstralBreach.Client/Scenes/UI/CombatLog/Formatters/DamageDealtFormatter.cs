using AstralBreach.Domain.Events;

namespace AstralBreach.Client.Scenes.UI.CombatLog.Formatters;

/// <summary>
/// A hit: a warning when it costs a commander HP, which the recent commander events remember; otherwise a plain line,
/// unless it is a small basic hit on one of the player's units. A hit with no source is a hazard's.
/// </summary>
internal sealed class DamageDealtFormatter : CombatLogFormatter<DamageDealtEvent>
{
    private const int NotableHpDamage = 8;

    public override LoggedEvent Format(DamageDealtEvent ev, ICombatLogNames names)
    {
        bool targetIsPlayer = names.IsPlayerUnit(ev.TargetId);
        string targetName = names.NameOf(ev.TargetId);
        string sourceName = ev.SourceId.HasValue ? names.NameOf(ev.SourceId.Value) : "Hazard";
        string hit = $"[color={CombatLogInk.Actor}]{CombatLogMarkup.Escape(sourceName)}[/color] [color={CombatLogInk.Dim}]→[/color] [color={CombatLogInk.Actor}]{CombatLogMarkup.Escape(targetName)}[/color]: {DamageBreakdown.Markup(ev.Damage)}";
        if (names.IsCommander(ev.TargetId) && ev.Damage.HpDamage > 0)
        {
            string summary = $"{CombatLogMarkup.Stamp(ev.Tick)} {sourceName} hit {targetName} for {DamageBreakdown.Plain(ev.Damage)} ({ev.Damage.DamageType})";
            var warning = new CombatLogEntry($"{CombatLogMarkup.TimeTag(ev.Tick)} [b][color={CombatLogInk.Damage}]WARN[/color][/b] {hit}", IsCommanderFocus: true, CombatLogCategory.Damage);
            return new LoggedEvent(warning, summary, KillingBlow: null, Sighting: null);
        }

        // Keep non-commander basic log concise so log stays readable without noise.
        if (ev.Damage.HpDamage >= NotableHpDamage || ev.Damage.IsAbilityDamage || !targetIsPlayer)
        {
            return LoggedEvent.Line($"{CombatLogMarkup.TimeTag(ev.Tick)} {hit}", isCommanderFocus: false, CombatLogCategory.Damage);
        }

        return LoggedEvent.Nothing;
    }
}
