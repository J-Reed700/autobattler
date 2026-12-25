using AstralBreach.Domain.Content;
using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Domain.Tests.Run;
using AstralBreach.TestSupport;

namespace AstralBreach.Domain.Tests.Meta;

/// <summary>
/// The parts a saved profile is restored from, as a record so a test can break one with <c>with</c>.
/// <see cref="Recorded"/> is a profile that recording runs and dressing a commander produce, restored against
/// <see cref="Content"/>.
/// </summary>
internal sealed record MetaProfileParts(
    CareerProgress Career,
    IReadOnlyList<RunHistoryEntry> RecordedRuns,
    IReadOnlyList<CosmeticDefId> UnlockedCosmeticIds,
    IReadOnlyDictionary<CommanderDefId, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>> EquippedCosmeticsByCommander)
{
    public static readonly CommanderDefId Commander = new("cmd_vanguard");

    /// <summary>A second commander, for a profile whose records must agree across commanders.</summary>
    public static readonly CommanderDefId Rival = new("cmd_rival");
    public static readonly RelicDefId StarterRelic = new("relic_starter");
    public static readonly RelicDefId BonusRelic = new("relic_bonus");
    public static readonly CardDefId StrikeCard = new("card_strike");
    public static readonly CosmeticDefId Crown = new("cos_crown");
    public static readonly CosmeticDefId Aura = new("cos_aura");

    /// <summary>A battle trophy, which no run's mastery can unlock.</summary>
    public static readonly CosmeticDefId Trophy = new("cos_trophy");

    /// <summary>Mastery for a victory deeper than any <see cref="Victory"/>.</summary>
    public static readonly CosmeticDefId Deep = new("cos_deep");

    public static TestContent Content => new TestContent(
        new CommanderDefinition(Commander, 0, new UnitDefId("unit_cmd_vanguard"), "Kael", FactionTag.Aegis, new CommanderBlurb("Breach Captain", "Test commander."), new StartingKit(StarterRelic, [StrikeCard])))
    {
        Relics = new[] { StarterRelic, BonusRelic }.ToDictionary(
            static id => id,
            static id => new RelicDefinition(id, id.Value, "Test relic.", FactionTag.Aegis)),
        Cards = new Dictionary<CardDefId, CardDefinition>
        {
            [StrikeCard] = new(StrikeCard, "Strike", "Test card.", FactionTag.Aegis, new CardCost(1), new CardPlay(CardType.Order, CardTargetRule.None))
        },
        Cosmetics = new[]
        {
            TestCosmetics.InSlot(Crown.Value, CosmeticSlot.Crown).UnlockedBy(new RunGradeUnlock(RunGrade.D)),
            TestCosmetics.InSlot(Aura.Value, CosmeticSlot.Aura).UnlockedBy(new BreachDepthVictoryUnlock(BreachDepthModifiers.MinBreachDepth)),
            TestCosmetics.InSlot(Trophy.Value, CosmeticSlot.Frame).UnlockedBy(new BattleTrophyUnlock(TrophyTier.EliteAndBoss)),
            TestCosmetics.InSlot(Deep.Value, CosmeticSlot.Mantle).UnlockedBy(new BreachDepthVictoryUnlock(BreachDepthModifiers.MaxBreachDepth))
        }.ToDictionary(static cosmetic => cosmetic.Id)
    }.WithCommander(new CommanderDefinition(Rival, 1, new UnitDefId("unit_cmd_rival"), "Rhea", FactionTag.Aegis, new CommanderBlurb("Breach Rival", "Test commander."), new StartingKit(StarterRelic, [StrikeCard])));

    /// <summary>A victory at breach depth 2, which unlocked and dressed the commander in a crown.</summary>
    public static RunHistoryEntry Victory => Entry(seed: 1, victory: true, actReached: RunActs.Total, breachDepth: 2);

    /// <summary>A defeat in Act 2.</summary>
    public static RunHistoryEntry Defeat => Entry(seed: 2, victory: false, actReached: 2);

    /// <summary>The defeat, then the victory, recorded newest first.</summary>
    public static MetaProfileParts Recorded => FromRuns([Victory, Defeat]) with
    {
        Career = FromRuns([Victory, Defeat]).Career with { Streaks = new WinStreaks(Current: 1, Best: 1) },
        UnlockedCosmeticIds = [Crown],
        EquippedCosmeticsByCommander = Wearing(Commander, CosmeticSlot.Crown, Crown)
    };

    /// <summary>Builds consistent commander, mode, streak, and milestone career records for <paramref name="runs"/> (newest first).</summary>
    public static MetaProfileParts FromRuns(IReadOnlyList<RunHistoryEntry> runs)
    {
        Dictionary<CommanderDefId, CommanderRecord> commanders = [];
        Dictionary<BattleModeKind, ModeRecord> modes = [];
        CareerRecords milestones = CareerRecords.Empty;

        foreach (RunHistoryEntry run in runs)
        {
            commanders[run.Identity.CommanderId] = commanders.TryGetValue(run.Identity.CommanderId, out CommanderRecord? existingCmd)
                ? existingCmd.WithRun(run)
                : CommanderRecord.FromFirstRun(run);
            modes[run.Identity.Mode] = modes.TryGetValue(run.Identity.Mode, out ModeRecord? existingMode)
                ? existingMode.WithRun(run)
                : ModeRecord.FromFirstRun(run);
            milestones = milestones.WithRun(run);
        }

        int wins = runs.Count(static r => r.Outcome.Victory);
        return new MetaProfileParts(
            new CareerProgress(
                commanders,
                modes,
                new WinStreaks(Current: wins > 0 ? 1 : 0, Best: wins),
                milestones),
            runs,
            [],
            new Dictionary<CommanderDefId, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>>());
    }

    public static IReadOnlyDictionary<CommanderDefId, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>> Wearing(
        CommanderDefId commander, CosmeticSlot slot, CosmeticDefId cosmetic) =>
        new Dictionary<CommanderDefId, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>>
        {
            [commander] = new Dictionary<CosmeticSlot, CosmeticDefId> { [slot] = cosmetic }
        };

    public static Guid Stamp { get; } = new("5eed0000-0000-4000-8000-0000000000e1");

    public static RunHistoryEntry Entry(
        ulong seed,
        bool victory,
        int actReached,
        int breachDepth = 0,
        BattleModeKind mode = BattleModeKind.TacticalClash) => RunHistoryEntry.Create(
        new RunIdentity(RunIds.For(seed, Commander, Stamp), seed, Commander, mode, breachDepth),
        new RunOutcome(victory, actReached, BattlesWon: 4, ElitesDefeated: 1, FloorsCleared: 8),
        new RunPerformance(victory ? 60 : 0, MaxHp: 80, FinalSalvage: 100, DeckSize: 4, UpgradedCards: 1, EnchantedCards: 0, EquippedGearCount: 1),
        new RunBuildSummary([StarterRelic], [StrikeCard, StrikeCard, StrikeCard, StrikeCard]),
        new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero));

    public MetaProfile Restore() => MetaProfile.Restore(
        Career, RecordedRuns, UnlockedCosmeticIds, EquippedCosmeticsByCommander, Content);
}
