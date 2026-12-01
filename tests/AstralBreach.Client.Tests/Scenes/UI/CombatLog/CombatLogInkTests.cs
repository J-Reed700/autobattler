using AstralBreach.Client.Scenes.UI.CombatLog;

namespace AstralBreach.Client.Tests.Scenes.UI.CombatLog;

public sealed class CombatLogInkTests
{
    [Fact]
    public void EachInkIsItsPaletteColorInTheUppercaseHexTheLogHasAlwaysWritten()
    {
        Assert.Equal<string>(
            ["#636E80", "#8B97AA", "#9EAABB", "#ECEFF4", "#D2A65A", "#E6BE78", "#C85360", "#7CB5D1", "#6FACCF", "#5BAF86"],
            [
                CombatLogInk.Dim, CombatLogInk.Muted, CombatLogInk.Secondary, CombatLogInk.Actor, CombatLogInk.Brass,
                CombatLogInk.BrassBright, CombatLogInk.Damage, CombatLogInk.Shield, CombatLogInk.Ally, CombatLogInk.KillEnemy
            ]);
    }
}
