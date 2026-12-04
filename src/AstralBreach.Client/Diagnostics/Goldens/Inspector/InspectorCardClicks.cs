namespace AstralBreach.Client.Diagnostics.Goldens.Inspector;

/// <summary>
/// The badges the scenario clicks on a card's dossier: one of each kind a card shows, the hero's tag, a slot's tag, the
/// augment slot's tag, the stars' tag, the fractured tag, a trait and a codex keyword.
/// </summary>
internal static class InspectorCardClicks
{
    /// <summary>The badges clicked once the card labelled <paramref name="label"/> shows.</summary>
    public static IReadOnlyList<string> For(string label) => label switch
    {
        "card_arm_starforged_glaive, opening" => ["WEAPON"],
        "card_stoke_the_forge, opening" => ["+★1 STARS", "PROMOTE"],
        "card_seraphina_solar_vanguard, opening" => ["HERO · ONCE", "AEGIS"],
        "card_hardlight_link, opening" => ["AUGMENT"],
        "synthesized: the banner fractured" => ["FRACTURED"],
        _ => [],
    };
}
