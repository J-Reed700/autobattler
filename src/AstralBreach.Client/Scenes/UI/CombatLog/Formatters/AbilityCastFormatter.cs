using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Events;

namespace AstralBreach.Client.Scenes.UI.CombatLog.Formatters;

/// <summary>An ability cast, tagged in the ally color when the player's unit casts it.</summary>
internal sealed class AbilityCastFormatter : CombatLogFormatter<AbilityCastEvent>
{
    public override LoggedEvent Format(AbilityCastEvent ev, ICombatLogNames names)
    {
        string caster = names.NameOf(ev.CasterId);
        string abilityName = names.AbilityName(ev.AbilityId);
        string tagColor = names.IsPlayerUnit(ev.CasterId) ? CombatLogInk.Ally : CombatLogInk.Secondary;
        return LoggedEvent.Line(
            $"{CombatLogMarkup.TimeTag(ev.Tick)} [b][color={tagColor}]{CombatLogText.CastTag}[/color][/b] [color={CombatLogInk.Actor}]{CombatLogMarkup.Escape(caster)}[/color] [color={CombatLogInk.Dim}]·[/color] [color={CombatLogInk.Secondary}]{CombatLogMarkup.Escape(abilityName)}[/color]",
            isCommanderFocus: false,
            CombatLogCategory.Cast);
    }
}
