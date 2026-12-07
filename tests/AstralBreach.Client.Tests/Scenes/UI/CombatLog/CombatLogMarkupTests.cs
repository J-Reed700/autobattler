using System.Globalization;
using AstralBreach.Client.Scenes.UI.CombatLog;

namespace AstralBreach.Client.Tests.Scenes.UI.CombatLog;

public sealed class CombatLogMarkupTests
{
    [Fact]
    public void StampsATickWithItsBattleTimeToATenthOfASecondInTheDimInk()
    {
        // The stamp is written in the player's culture; pin one so the expected decimal point holds.
        CultureInfo playerCulture = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        try
        {
            Assert.Equal("[0.0s]", CombatLogMarkup.Stamp(0));
            Assert.Equal("[1.5s]", CombatLogMarkup.Stamp(30));
            Assert.Equal("[20.4s]", CombatLogMarkup.Stamp(408));
            Assert.Equal("[color=#636E80][1.5s][/color]", CombatLogMarkup.TimeTag(30));
        }
        finally
        {
            CultureInfo.CurrentCulture = playerCulture;
        }
    }

    [Fact]
    public void EscapesEveryOpeningBracketSoNoNameCanOpenATag()
    {
        Assert.Equal("[lb]b]Rogue[lb]/b]", CombatLogMarkup.Escape("[b]Rogue[/b]"));
        Assert.Equal("Rift Hound", CombatLogMarkup.Escape("Rift Hound"));
    }

    [Fact]
    public void OpensABattleOnItsWaveInBrass() =>
        Assert.Equal("[color=#D2A65A]── BATTLE ENGAGED · WAVE 2/5 ──[/color]", CombatLogMarkup.BattleEngaged(2, 5));

    [Fact]
    public void SaysWhenTheCommanderHasNoLines() =>
        Assert.Equal("[color=#636E80]No Commander-focus telemetry recorded yet.[/color]", CombatLogMarkup.NothingForTheCommander);

    [Fact]
    public void StripsBbCodeTagsAndRestoresEscapedBracketsForSearch()
    {
        string line = "[color=#636E80][9.1s][/color] [b][color=#5BAF86]HEAL[/color][/b] [color=#ECEFF4][lb]Field] Medic[/color]";

        Assert.Equal("[9.1s] HEAL [Field] Medic", CombatLogMarkup.StripBbCode(line));
    }
}
