using System.Globalization;
using AstralBreach.Application.Rules;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Presentation;

/// <summary>Player-facing labels for expedition scores, grades, line categories, tactical feats, and ranks.</summary>
public static class RunScoreText
{
    public static string GradeBadge(RunGrade grade) => grade switch
    {
        RunGrade.SPlus => "S+",
        RunGrade.S => "S",
        RunGrade.A => "A",
        RunGrade.B => "B",
        RunGrade.C => "C",
        RunGrade.D => "D",
        _ => throw new ArgumentOutOfRangeException(nameof(grade), grade, "Not a run grade.")
    };

    public static string GradeTitle(RunGrade grade) => grade switch
    {
        RunGrade.SPlus => "APEX SOVEREIGN",
        RunGrade.S => "ASTRAL PARAGON",
        RunGrade.A => "VANGUARD ELITE",
        RunGrade.B => "BREACH VETERAN",
        RunGrade.C => "SECTOR OPERATIVE",
        RunGrade.D => "EXPEDITION RECRUIT",
        _ => throw new ArgumentOutOfRangeException(nameof(grade), grade, "Not a run grade.")
    };

    public static string LineLabel(RunScoreLineKind kind) => kind switch
    {
        RunScoreLineKind.FloorsCleared => "Floors Cleared",
        RunScoreLineKind.BattlesWon => "Battles Won",
        RunScoreLineKind.ElitesDefeated => "Elites Slain",
        RunScoreLineKind.BossesDefeated => "Bosses Vanquished",
        RunScoreLineKind.VictoryClear => "Breach Conquered",
        RunScoreLineKind.HullIntegrity => "Hull Integrity",
        RunScoreLineKind.RelicHoard => "Relic Hoard",
        RunScoreLineKind.CardUpgrades => "Card Upgrades",
        RunScoreLineKind.CardEnchantments => "Card Enchantments",
        RunScoreLineKind.EquippedGear => "Equipped Gear",
        RunScoreLineKind.SalvageReserve => "Salvage Reserve",
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Not a run score line kind.")
    };

    public static string LineDetail(RunScoreLineSnapshot line)
    {
        ArgumentNullException.ThrowIfNull(line);
        return line.Kind switch
        {
            RunScoreLineKind.VictoryClear => "CLEARED",
            RunScoreLineKind.HullIntegrity => string.Create(CultureInfo.InvariantCulture, $"{line.Count}%"),
            RunScoreLineKind.SalvageReserve => SalvageAmountText.For(line.Count),
            RunScoreLineKind.FloorsCleared
                or RunScoreLineKind.BattlesWon
                or RunScoreLineKind.ElitesDefeated
                or RunScoreLineKind.BossesDefeated
                or RunScoreLineKind.RelicHoard
                or RunScoreLineKind.CardUpgrades
                or RunScoreLineKind.CardEnchantments
                or RunScoreLineKind.EquippedGear => string.Create(CultureInfo.InvariantCulture, $"×{line.Count}"),
            _ => throw new ArgumentOutOfRangeException(nameof(line), line.Kind, "Not a run score line kind.")
        };
    }

    public static string FeatName(RunScoreFeatKind kind) => kind switch
    {
        RunScoreFeatKind.ApexDepthClear => "APEX SOVEREIGNTY",
        RunScoreFeatKind.UnbrokenHull => "UNBROKEN HULL",
        RunScoreFeatKind.EliteHunter => "ELITE HUNTER",
        RunScoreFeatKind.LeanDoctrine => "LEAN DOCTRINE",
        RunScoreFeatKind.RelicSovereign => "RELIC HOARDER",
        RunScoreFeatKind.MasterForged => "MASTER FORGED",
        RunScoreFeatKind.BlitzCommander => "BLITZ COMMAND",
        RunScoreFeatKind.VaultTycoon => "VAULT MAGNATE",
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Not a run score feat kind.")
    };

    public static string FeatDescription(RunScoreFeatKind kind)
    {
        ScoreFigures score = RuleFigures.Current.Score;
        return kind switch
        {
            RunScoreFeatKind.ApexDepthClear => string.Create(
                CultureInfo.InvariantCulture,
                $"Win a run at Breach Depth {BreachDepthModifiers.MaxBreachDepth} (+{score.Feats.ApexDepthClearBonus} base pts)."),
            RunScoreFeatKind.UnbrokenHull => string.Create(
                CultureInfo.InvariantCulture,
                $"Win a run with 100% Commander Hull (+{score.Feats.UnbrokenHullBonus} base pts)."),
            RunScoreFeatKind.EliteHunter => string.Create(
                CultureInfo.InvariantCulture,
                $"Defeat {score.Feats.EliteHunterThreshold}+ Elites in one run (+{score.Feats.EliteHunterBonus} base pts)."),
            RunScoreFeatKind.LeanDoctrine => string.Create(
                CultureInfo.InvariantCulture,
                $"Win with a deck of at most {score.Feats.LeanDoctrineMaxDeckSize} cards (+{score.Feats.LeanDoctrineBonus} base pts)."),
            RunScoreFeatKind.RelicSovereign => string.Create(
                CultureInfo.InvariantCulture,
                $"Carry {score.BonusFeats.RelicSovereignThreshold}+ Relics (+{score.BonusFeats.RelicSovereignBonus} base pts)."),
            RunScoreFeatKind.MasterForged => string.Create(
                CultureInfo.InvariantCulture,
                $"Finish with {score.BonusFeats.MasterForgedThreshold}+ total upgraded/enchanted cards (+{score.BonusFeats.MasterForgedBonus} base pts)."),
            RunScoreFeatKind.BlitzCommander => string.Create(
                CultureInfo.InvariantCulture,
                $"Win a campaign in Real-Time Blitz (+{score.BonusFeats.BlitzCommanderBonus} base pts)."),
            RunScoreFeatKind.VaultTycoon => string.Create(
                CultureInfo.InvariantCulture,
                $"Finish with at least {score.BonusFeats.VaultTycoonThreshold} Salvage (+{score.BonusFeats.VaultTycoonBonus} base pts)."),
            _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Not a run score feat kind.")
        };
    }

    public static string OutcomeBadge(bool victory) => victory ? "VICTORY" : "DEFEAT";

    public static string OutcomeShort(bool victory) => victory ? "WIN" : "LOSS";

    public static string FormatScore(int score) => score.ToString("#,##0", CultureInfo.InvariantCulture);

    public static string FormatMultiplier(int percent) =>
        string.Create(CultureInfo.InvariantCulture, $"×{percent / 100.0:0.00}");

    public static string DepthMultiplierBadge(int percent) =>
        string.Create(CultureInfo.InvariantCulture, $"{FormatMultiplier(percent)} DEPTH");

    public static string RankBadge(int rank) =>
        string.Create(CultureInfo.InvariantCulture, $"#{rank}");

    public static string DossierRankTag(int? rank) =>
        rank is int placed ? $"RANK {RankBadge(placed)}" : "RECENT";

    public static string RankStanding(int rank) =>
        rank == 1 ? "NEW #1 RECORD" : string.Create(CultureInfo.InvariantCulture, $"RANK #{rank}");
}
