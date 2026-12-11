using System.Collections.Frozen;

namespace AstralBreach.Client.Diagnostics.Goldens.Inspector;

/// <summary>
/// The badges the scenario clicks on a card's dossier: one of each kind a card shows, the hero's tag, a slot's tag, the
/// augment slot's tag, the Ember tag, the fractured tag, a trait and a codex keyword.
/// </summary>
internal static class InspectorCardClicks
{
    private static readonly FrozenDictionary<string, IReadOnlyList<string>> ClicksByLabel =
        new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
        {
            ["card_arm_starforged_glaive, opening"] = ["WEAPON"],
            ["card_forge_stoke_bellows, opening"] = ["+✹2 EMBERS"],
            ["card_forge_masterwork_temper, opening"] = ["PROMOTE"],
            ["card_seraphina_solar_vanguard, opening"] = ["HERO · ONCE", "AEGIS"],
            ["card_hardlight_link, opening"] = ["AUGMENT"],
            ["synthesized: the banner fractured"] = ["FRACTURED"],
        }.ToFrozenDictionary(StringComparer.Ordinal);

    /// <summary>Every card checkpoint label expected to trigger badge clicks during the scenario.</summary>
    public static IEnumerable<string> ExpectedLabels => ClicksByLabel.Keys;

    /// <summary>The badges clicked once the card labelled <paramref name="label"/> shows.</summary>
    public static IReadOnlyList<string> For(string label) =>
        ClicksByLabel.TryGetValue(label, out IReadOnlyList<string>? badges) ? badges : [];
}
