using AstralBreach.Application.Ports;
using AstralBreach.Client.Diagnostics.Goldens.Widgets;

namespace AstralBreach.Client.Diagnostics.Goldens.CombatLog;

/// <summary>
/// The seeded battles the log golden logs, each with its commander's starter deck: two lost with no card played, so
/// the enemy reaches the commander, and the board golden's battle won by playing every payable card.
/// </summary>
internal static class CombatLogBattles
{
    private const string Stalkers = "enc_elite_rift_stalkers";

    /// <summary>Vaelis, whose unit is named Commander Vaelis, overrun by the rift stalkers: crits, hits and a fatal blow.</summary>
    public static WidgetBattle VaelisOverrun(IContentCatalog catalog) =>
        WidgetBattle.WithStarterDeck(catalog, "vaelis", Stalkers, 0x5A11D011UL);

    /// <summary>The act 1 boss beaten in four pulses: deployments, promotions, casts, breaches and kills.</summary>
    public static WidgetBattle BossBeaten(IContentCatalog catalog) =>
        WidgetBattle.WithStarterDeck(catalog, "vaelis", "enc_act1_boss_scrapyard_sovereign", 0xB0A2D601UL);

    /// <summary>Kaelen, whose unit's name doesn't say Commander, overrun by the same stalkers.</summary>
    public static WidgetBattle KaelenOverrun(IContentCatalog catalog) =>
        WidgetBattle.WithStarterDeck(catalog, "kaelen", Stalkers, 0x5A11D012UL);
}
