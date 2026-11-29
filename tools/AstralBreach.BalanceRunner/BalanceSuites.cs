using System.Diagnostics;
using System.Globalization;
using AstralBreach.Application.Ports;
using AstralBreach.Domain.Battle.Modes;
using AstralBreach.Domain.Combat.ValueObjects;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Items;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.BalanceRunner;

internal enum BalanceSuiteKind
{
    Encounters = 0,
    Units = 1,
    Cards = 2,
    Drafts = 3,
    All = 4
}

internal sealed record BalanceRunOptions(
    BalanceSuiteKind Suite,
    int Trials,
    IReadOnlyList<BattleModeKind> Modes,
    int? ActFilter,
    int Depth);

/// <summary>
/// Implements the 4 deterministic simulation & outlier detection suites:
/// Encounters (Matrix &amp; Commander Parity), Units (Combat Telemetry &amp; OP Detector),
/// Cards (Paired A/B Marginal Power Audit), and Drafts (Monte Carlo 8-Fight Campaign).
/// </summary>
internal static class BalanceSuites
{
    private static readonly CommanderDefId[] Commanders =
    [
        new("vaelis"),
        new("kaelen"),
        new("vexia"),
        new("solarius"),
        new("selene"),
        new("varek")
    ];

    private static readonly Dictionary<string, CommanderProgressionAdditions> ProgressionAdditionsByCommander =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["vaelis"] = new(
                Act2Cards: [new("card_arc_sentinel"), new("card_mana_relay")],
                Act2RareRelic: new("astral_capacitor"),
                Act3Cards: [new("card_seraphina_solar_vanguard"), new("card_orbital_lance")]),
            ["kaelen"] = new(
                Act2Cards: [new("card_ossuary_behemoth"), new("card_plague_miasma")],
                Act2RareRelic: new("blood_furnace"),
                Act3Cards: [new("card_morthos_ossuary_sovereign"), new("card_bone_tide")]),
            ["vexia"] = new(
                Act2Cards: [new("card_time_fracture"), new("card_reapers_toll")],
                Act2RareRelic: new("hourglass_scythe"),
                Act3Cards: [new("card_vex9_rift_phantom"), new("card_chronos4_temporal_archon")]),
            ["solarius"] = new(
                Act2Cards: [new("card_celestial_hoard"), new("card_forge_star_cannon")],
                Act2RareRelic: new("celestial_crucible"),
                Act3Cards: [new("card_forge_solar_titan"), new("card_starfall_barrage")]),
            ["selene"] = new(
                Act2Cards: [new("card_eclipse_pyromancer"), new("card_corona_detonation")],
                Act2RareRelic: new("eclipse_diadem"),
                Act3Cards: [new("card_eclipse_astral_oracle"), new("card_twilight_ascension")]),
            ["varek"] = new(
                Act2Cards: [new("card_arm_inertial_plating"), new("card_orbital_impact")],
                Act2RareRelic: new("seismic_gyroscope"),
                Act3Cards: [new("card_kinetic_apex_valkyrie"), new("card_momentum_overdrive")])
        };

    private static readonly RelicDefId Act2BossRelicId = new("astral_reactor");
    private static readonly RelicDefId Act3BossRelicId = new("astral_crown");
    private static readonly RelicDefId ForgeHammerRelicId = new("forge_hammer");
    private static readonly ItemDefId[] Act2ItemCandidates = [new("aegis_core_plate"), new("item_aegis_core")];
    private static readonly ItemDefId[] Act3SecondItemCandidates = [new("flux_overcharger"), new("item_flux_amplifier")];

    private static readonly (string PreferredId, int Act, EncounterTier Tier)[] CuratedGauntletSpecs =
    [
        ("enc_01_skirmish", 1, EncounterTier.Skirmish),
        ("enc_elite_iron_phalanx", 1, EncounterTier.Elite),
        ("enc_03_obsidian_warden", 1, EncounterTier.Boss),
        ("enc_act2_slag_foundry", 2, EncounterTier.Skirmish),
        ("enc_act2_elite_crucible_guard", 2, EncounterTier.Elite),
        ("enc_act2_boss_forge_colossus", 2, EncounterTier.Boss)
    ];

    private static readonly (int Act, EncounterTier Tier, int FloorIndex)[] DraftCampaignSchedule =
    [
        (1, EncounterTier.Skirmish, 2),
        (1, EncounterTier.Elite, 6),
        (1, EncounterTier.Boss, 11),
        (2, EncounterTier.Skirmish, 3),
        (2, EncounterTier.Elite, 7),
        (2, EncounterTier.Boss, 11),
        (3, EncounterTier.Elite, 7),
        (3, EncounterTier.Boss, 11)
    ];

    public static void Execute(IContentCatalog catalog, BalanceRunOptions options)
    {
        if (options.Suite is BalanceSuiteKind.Encounters or BalanceSuiteKind.All)
        {
            RunEncountersSuite(catalog, options);
        }

        if (options.Suite is BalanceSuiteKind.Units or BalanceSuiteKind.All)
        {
            RunUnitsSuite(catalog, options);
        }

        if (options.Suite is BalanceSuiteKind.Cards or BalanceSuiteKind.All)
        {
            RunCardsSuite(catalog, options);
        }

        if (options.Suite is BalanceSuiteKind.Drafts or BalanceSuiteKind.All)
        {
            RunDraftsSuite(catalog, options);
        }
    }

    // -------------------------------------------------------------------------
    // Suite A — Encounter Matrix & Commander Parity
    // -------------------------------------------------------------------------
    private static void RunEncountersSuite(IContentCatalog catalog, BalanceRunOptions options)
    {
        List<EncounterDefinition> encounters = catalog.Encounters.Values
            .Where(e => !options.ActFilter.HasValue || e.ActNumber == options.ActFilter.Value)
            .OrderBy(e => e.ActNumber)
            .ThenBy(e => e.Tier)
            .ThenBy(e => e.Id.Value, StringComparer.Ordinal)
            .ToList();

        var stopwatch = Stopwatch.StartNew();
        var results = new List<EncounterAggregateRow>();

        foreach (CommanderDefId commanderId in Commanders)
        {
            if (!catalog.Commanders.ContainsKey(commanderId))
            {
                continue;
            }

            CommanderDefinition commander = catalog.GetCommander(commanderId);
            var profilesByAct = new Dictionary<int, ProgressionProfile>();

            foreach (BattleModeKind mode in options.Modes)
            {
                foreach (EncounterDefinition encounter in encounters)
                {
                    if (!profilesByAct.TryGetValue(encounter.ActNumber, out ProgressionProfile? profile))
                    {
                        profile = BuildProgressionProfileForAct(catalog, commander, encounter.ActNumber);
                        profilesByAct[encounter.ActNumber] = profile;
                    }

                    EncounterAggregateRow row = RunEncounterTrials(
                        catalog,
                        commander,
                        profile,
                        encounter,
                        mode,
                        options.Depth,
                        options.Trials);
                    results.Add(row);
                }
            }
        }

        stopwatch.Stop();

        string actLabel = options.ActFilter.HasValue
            ? options.ActFilter.Value.ToString(CultureInfo.InvariantCulture)
            : "all";

        Console.WriteLine(
            $"# Astral Breach Balance Report ({options.Trials} trials/cell, act {actLabel}, depth {options.Depth}, {stopwatch.Elapsed.TotalSeconds:F2}s)");
        Console.WriteLine();
        Console.WriteLine("| Commander | Mode | Act | Encounter | Tier | Win% | Avg HP Left | Avg Pulses | Status |");
        Console.WriteLine("| --- | --- | ---: | --- | --- | ---: | ---: | ---: | --- |");

        foreach (EncounterAggregateRow row in results)
        {
            string winPctText = string.Create(CultureInfo.InvariantCulture, $"{row.WinRatePercent:F1}%");
            string avgHpText = string.Create(CultureInfo.InvariantCulture, $"{row.AvgHpLeft:F1}");
            string avgPulsesText = string.Create(CultureInfo.InvariantCulture, $"{row.AvgPulses:F1}");

            Console.WriteLine(
                $"| {row.CommanderId} | {row.ModeLabel} | {row.ActNumber} | {row.EncounterId} | {row.Tier} | {winPctText} | {avgHpText} | {avgPulsesText} | {row.Status} |");
        }

        PrintCommanderActSummaryTable(results);
        PrintCommanderParityDiagnostic(results);
    }

    private static EncounterAggregateRow RunEncounterTrials(
        IContentCatalog catalog,
        CommanderDefinition commander,
        ProgressionProfile profile,
        EncounterDefinition encounter,
        BattleModeKind mode,
        int depth,
        int trials)
    {
        int wins = 0;
        long totalHpLeft = 0;
        double totalHpLeftPct = 0.0;
        long totalPulses = 0;
        long totalUnattributedDot = 0;
        object sync = new();

        Parallel.For(
            1,
            trials + 1,
            () => (Wins: 0, HpLeft: 0L, HpLeftPct: 0.0, Pulses: 0L, Dot: 0L),
            (seed, _, local) =>
            {
                BattleTrialOutcome trial = SmartBattleBot.RunBattle(
                    catalog,
                    new BattleRunRequest(
                        Encounter: encounter,
                        CommanderUnitId: commander.UnitDefId,
                        CommanderStartingHp: profile.CommanderMaxHp,
                        CommanderMaxHpOverride: profile.CommanderMaxHp,
                        RunDeckCards: profile.RunDeckCards,
                        RelicIds: profile.RelicIds,
                        CommanderEquippedItemIds: profile.CommanderEquippedItemIds,
                        Mode: mode,
                        BreachDepth: depth,
                        Seed: (ulong)seed));

                return (
                    local.Wins + (trial.Won ? 1 : 0),
                    local.HpLeft + trial.HpLeft,
                    local.HpLeftPct + trial.HpLeftPercent,
                    local.Pulses + trial.Pulses,
                    local.Dot + trial.Telemetry.UnattributedStatusDamage);
            },
            local =>
            {
                lock (sync)
                {
                    wins += local.Wins;
                    totalHpLeft += local.HpLeft;
                    totalHpLeftPct += local.HpLeftPct;
                    totalPulses += local.Pulses;
                    totalUnattributedDot += local.Dot;
                }
            });

        double winRate = trials > 0 ? (wins * 100.0) / trials : 0.0;
        double avgHpLeft = trials > 0 ? (double)totalHpLeft / trials : 0.0;
        double avgHpLeftPct = trials > 0 ? totalHpLeftPct / trials : 0.0;
        double avgPulses = trials > 0 ? (double)totalPulses / trials : 0.0;
        double avgUnattributedDot = trials > 0 ? (double)totalUnattributedDot / trials : 0.0;

        string status = winRate > 95.0
            ? "TOO EASY (>95%)"
            : winRate < 20.0
                ? "TOO HARD (<20%)"
                : "BALANCED";

        string modeLabel = GetModeLabel(mode);

        return new EncounterAggregateRow(
            CommanderId: commander.Id.Value,
            ModeLabel: modeLabel,
            ActNumber: encounter.ActNumber,
            EncounterId: encounter.Id.Value,
            Tier: encounter.Tier,
            WinRatePercent: winRate,
            AvgHpLeft: avgHpLeft,
            AvgHpLeftPercent: avgHpLeftPct,
            AvgPulses: avgPulses,
            AvgUnattributedDot: avgUnattributedDot,
            Status: status);
    }

    private static void PrintCommanderActSummaryTable(IReadOnlyList<EncounterAggregateRow> results)
    {
        List<int> acts = results.Select(r => r.ActNumber).Distinct().Order().ToList();
        if (acts.Count == 0)
        {
            return;
        }

        Console.WriteLine();
        Console.WriteLine("## Commander × Act Summary (Avg Win%)");
        Console.WriteLine();

        string actHeaders = string.Join(" | ", acts.Select(a => $"Act {a}"));
        string actAlignments = string.Join(" | ", acts.Select(_ => "---:"));
        Console.WriteLine($"| Commander | Mode | {actHeaders} | Overall |");
        Console.WriteLine($"| --- | --- | {actAlignments} | ---: |");

        foreach (var group in results.GroupBy(r => (r.CommanderId, r.ModeLabel)))
        {
            List<string> cells = new(acts.Count);
            foreach (int act in acts)
            {
                List<EncounterAggregateRow> actRows = group.Where(r => r.ActNumber == act).ToList();
                string cell = actRows.Count > 0
                    ? string.Create(CultureInfo.InvariantCulture, $"{actRows.Average(r => r.WinRatePercent):F1}%")
                    : "N/A";
                cells.Add(cell);
            }

            string overall = string.Create(CultureInfo.InvariantCulture, $"{group.Average(r => r.WinRatePercent):F1}%");
            Console.WriteLine($"| {group.Key.CommanderId} | {group.Key.ModeLabel} | {string.Join(" | ", cells)} | {overall} |");
        }
    }

    private static void PrintCommanderParityDiagnostic(IReadOnlyList<EncounterAggregateRow> results)
    {
        if (results.Count == 0)
        {
            return;
        }

        Console.WriteLine();
        Console.WriteLine("## Commander Parity Diagnostic");
        Console.WriteLine();
        Console.WriteLine("| Commander | Mode | Win% | Avg HP Left% | Avg Pulses | Unattributed Status DoT/Battle | Parity Status |");
        Console.WriteLine("| --- | --- | ---: | ---: | ---: | ---: | --- |");

        foreach (var modeGroup in results.GroupBy(r => r.ModeLabel))
        {
            var summaries = modeGroup
                .GroupBy(r => r.CommanderId)
                .Select(g => new
                {
                    CommanderId = g.Key,
                    WinPct = g.Average(r => r.WinRatePercent),
                    HpLeftPct = g.Average(r => r.AvgHpLeftPercent),
                    AvgPulses = g.Average(r => r.AvgPulses),
                    AvgDot = g.Average(r => r.AvgUnattributedDot)
                })
                .ToList();

            double medianWin = ComputeMedian(summaries.Select(s => s.WinPct));
            double medianHpPct = ComputeMedian(summaries.Select(s => s.HpLeftPct));

            foreach (var s in summaries)
            {
                string parityStatus = EvaluateParityFlag(
                    s.WinPct - medianWin,
                    s.HpLeftPct - medianHpPct);

                Console.WriteLine(string.Create(
                    CultureInfo.InvariantCulture,
                    $"| {s.CommanderId} | {modeGroup.Key} | {s.WinPct:F1}% | {s.HpLeftPct:F1}% | {s.AvgPulses:F2} | {s.AvgDot:F1} | {parityStatus} |"));
            }
        }
    }

    // -------------------------------------------------------------------------
    // Suite B — Unit Combat Telemetry & OP Outlier Detector
    // -------------------------------------------------------------------------
    private static void RunUnitsSuite(IContentCatalog catalog, BalanceRunOptions options)
    {
        var stopwatch = Stopwatch.StartNew();
        List<EncounterDefinition> gauntlet = ResolveCuratedGauntlet(catalog);

        List<CardDefinition> unitCards = catalog.Cards.Values
            .Where(c => c.CardType is CardType.Unit or CardType.Banner &&
                        c.DeployUnitDefId.HasValue &&
                        catalog.Units.ContainsKey(c.DeployUnitDefId.Value))
            .OrderBy(c => c.FactionTag, StringComparer.Ordinal)
            .ThenBy(c => c.Id.Value, StringComparer.Ordinal)
            .ToList();

        var factionCardPools = BuildFactionDraftPools(catalog, includeStarters: false);

        foreach (BattleModeKind mode in options.Modes)
        {
            var aggregatedByUnit = new Dictionary<UnitDefId, UnitBattleTelemetry>();
            var metadataByUnit = new Dictionary<UnitDefId, (string FactionTag, UnitClass UnitClass, int EnergyCost)>();
            object sync = new();

            foreach (CardDefinition card in unitCards)
            {
                UnitDefId unitDefId = card.DeployUnitDefId!.Value;
                UnitDefinition unitDef = catalog.GetUnit(unitDefId);
                metadataByUnit.TryAdd(unitDefId, (card.FactionTag, unitDef.UnitClass, card.EnergyCost));

                IReadOnlyList<CommanderDefId> targetCommanders = ResolveCommandersForFaction(catalog, card.FactionTag);
                foreach (CommanderDefId commanderId in targetCommanders)
                {
                    CommanderDefinition commander = catalog.GetCommander(commanderId);
                    List<CardDefId> draftPool = factionCardPools.TryGetValue(commander.FactionTag, out List<CardDefId>? pool)
                        ? pool
                        : [];

                    foreach (EncounterDefinition encounter in gauntlet)
                    {
                        ProgressionProfile baseProfile = BuildProgressionProfileForAct(catalog, commander, encounter.ActNumber);

                        Parallel.For(
                            1,
                            options.Trials + 1,
                            () => new Dictionary<UnitDefId, UnitBattleTelemetry>(),
                            (seed, _, localMap) =>
                            {
                                ulong runSeed = unchecked(
                                    (ulong)seed * 6364136223846793005UL +
                                    (ulong)StringComparer.Ordinal.GetHashCode(card.Id.Value) * 1442695040888963407UL +
                                    (ulong)encounter.ActNumber * 37UL);

                                var rng = new DeterministicRng(runSeed);
                                List<RunCardEntry> deck = BuildMultiDraftDeck(baseProfile.RunDeckCards, card.Id, draftPool, rng);

                                BattleTrialOutcome outcome = SmartBattleBot.RunBattle(
                                    catalog,
                                    new BattleRunRequest(
                                        Encounter: encounter,
                                        CommanderUnitId: commander.UnitDefId,
                                        CommanderStartingHp: baseProfile.CommanderMaxHp,
                                        CommanderMaxHpOverride: baseProfile.CommanderMaxHp,
                                        RunDeckCards: deck,
                                        RelicIds: baseProfile.RelicIds,
                                        CommanderEquippedItemIds: baseProfile.CommanderEquippedItemIds,
                                        Mode: mode,
                                        BreachDepth: options.Depth,
                                        Seed: (ulong)seed));

                                foreach (KeyValuePair<UnitDefId, UnitBattleTelemetry> kv in outcome.Telemetry.UnitTelemetry)
                                {
                                    if (!localMap.TryGetValue(kv.Key, out UnitBattleTelemetry? acc))
                                    {
                                        acc = new UnitBattleTelemetry(kv.Key);
                                        localMap[kv.Key] = acc;
                                    }

                                    acc.AddFrom(kv.Value);
                                }

                                return localMap;
                            },
                            localMap =>
                            {
                                lock (sync)
                                {
                                    foreach (KeyValuePair<UnitDefId, UnitBattleTelemetry> kv in localMap)
                                    {
                                        if (!aggregatedByUnit.TryGetValue(kv.Key, out UnitBattleTelemetry? total))
                                        {
                                            total = new UnitBattleTelemetry(kv.Key);
                                            aggregatedByUnit[kv.Key] = total;
                                        }

                                        total.AddFrom(kv.Value);
                                    }
                                }
                            });
                    }
                }
            }

            List<UnitTelemetryRow> rows = [];
            foreach (KeyValuePair<UnitDefId, (string FactionTag, UnitClass UnitClass, int EnergyCost)> meta in metadataByUnit)
            {
                UnitBattleTelemetry? t = aggregatedByUnit.GetValueOrDefault(meta.Key);
                int deploys = t?.Deployments ?? 0;
                double avgDmg = deploys > 0 ? t!.TotalDamageDealt / (double)deploys : 0.0;
                double dmgPerEnergy = avgDmg / Math.Max(1, meta.Value.EnergyCost);
                double avgShieldHeal = deploys > 0 ? (t!.TotalShieldGranted + t.TotalHealApplied) / (double)deploys : 0.0;
                int totalStatusStacks = t is null
                    ? 0
                    : t.TotalBlightApplied + t.TotalStasisApplied + t.TotalRiftBleedApplied + t.TotalBurnApplied;
                double avgStatusStacks = deploys > 0 ? totalStatusStacks / (double)deploys : 0.0;
                double avgKills = deploys > 0 ? t!.TotalKills / (double)deploys : 0.0;
                double survivalPct = deploys > 0 ? Math.Max(0.0, (deploys - t!.Deaths) * 100.0 / deploys) : 0.0;
                double effScore = (avgDmg + (0.65 * avgShieldHeal) + (4.0 * avgStatusStacks)) / Math.Max(1, meta.Value.EnergyCost);

                rows.Add(new UnitTelemetryRow(
                    UnitDefId: meta.Key.Value,
                    Faction: meta.Value.FactionTag,
                    Class: meta.Value.UnitClass,
                    Cost: meta.Value.EnergyCost,
                    Deploys: deploys,
                    AvgDmgPerDeploy: avgDmg,
                    DmgPerEnergy: dmgPerEnergy,
                    AvgShieldHealPerDeploy: avgShieldHeal,
                    AvgStatusPerDeploy: avgStatusStacks,
                    AvgKillsPerDeploy: avgKills,
                    SurvivalPercent: survivalPct,
                    EfficiencyScore: effScore));
            }

            Dictionary<UnitClass, double> mediansByClass = rows
                .Where(r => r.Deploys > 0)
                .GroupBy(r => r.Class)
                .ToDictionary(g => g.Key, g => ComputeMedian(g.Select(r => r.EfficiencyScore)));

            List<UnitTelemetryRow> sortedRows = rows
                .OrderByDescending(r => r.EfficiencyScore)
                .ThenBy(r => r.UnitDefId, StringComparer.Ordinal)
                .ToList();

            Console.WriteLine();
            Console.WriteLine(
                $"# Unit Combat Telemetry & OP Outlier Detector ({GetModeLabel(mode)}, {options.Trials} trials/cell, {stopwatch.Elapsed.TotalSeconds:F2}s)");
            Console.WriteLine();
            Console.WriteLine("Peer Median EfficiencyScore by UnitClass: " + string.Join(
                ", ",
                mediansByClass.OrderBy(kv => kv.Key)
                    .Select(kv => string.Create(CultureInfo.InvariantCulture, $"{kv.Key}={kv.Value:F2}"))));
            Console.WriteLine();
            Console.WriteLine("| UnitDefId | Faction | Class | Cost | Deploys | AvgDmg/Dep | Dmg/E | AvgShd+Heal/Dep | AvgStatus/Dep | AvgKills/Dep | Survival% | EffScore | Status |");
            Console.WriteLine("| --- | --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | --- |");

            foreach (UnitTelemetryRow row in sortedRows)
            {
                string flag = "NO DATA";
                if (row.Deploys > 0 && mediansByClass.TryGetValue(row.Class, out double median) && median > 0.0)
                {
                    flag = row.EfficiencyScore > median * 1.35
                        ? "**OP**"
                        : row.EfficiencyScore < median * 0.65
                            ? "**WEAK**"
                            : "OK";
                }

                Console.WriteLine(string.Create(
                    CultureInfo.InvariantCulture,
                    $"| {row.UnitDefId} | {row.Faction} | {row.Class} | {row.Cost} | {row.Deploys} | {row.AvgDmgPerDeploy:F1} | {row.DmgPerEnergy:F1} | {row.AvgShieldHealPerDeploy:F1} | {row.AvgStatusPerDeploy:F2} | {row.AvgKillsPerDeploy:F2} | {row.SurvivalPercent:F1}% | {row.EfficiencyScore:F2} | {flag} |"));
            }
        }
    }

    // -------------------------------------------------------------------------
    // Suite C — Card A/B Marginal Power Audit
    // -------------------------------------------------------------------------
    private static void RunCardsSuite(IContentCatalog catalog, BalanceRunOptions options)
    {
        var stopwatch = Stopwatch.StartNew();
        List<EncounterDefinition> gauntlet = ResolveCuratedGauntlet(catalog);

        List<CardDefinition> auditCards = catalog.Cards.Values
            .Where(c => c.Rarity != CardRarity.Starter)
            .OrderBy(c => c.FactionTag, StringComparer.Ordinal)
            .ThenBy(c => c.Id.Value, StringComparer.Ordinal)
            .ToList();

        foreach (BattleModeKind mode in options.Modes)
        {
            var baselines = new Dictionary<string, GauntletMetrics>(StringComparer.OrdinalIgnoreCase);
            foreach (CommanderDefId commanderId in Commanders)
            {
                if (!catalog.Commanders.ContainsKey(commanderId))
                {
                    continue;
                }

                CommanderDefinition commander = catalog.GetCommander(commanderId);
                baselines[commander.Id.Value] = RunGauntletForCardAudit(
                    catalog,
                    commander,
                    gauntlet,
                    injectedCardId: null,
                    mode,
                    options.Depth,
                    options.Trials);
            }

            List<CardAuditRow> auditRows = new(auditCards.Count);
            foreach (CardDefinition card in auditCards)
            {
                CommanderDefId targetCommanderId = ResolveAuditCommanderForCard(card.FactionTag);
                if (!catalog.Commanders.ContainsKey(targetCommanderId))
                {
                    continue;
                }

                CommanderDefinition commander = catalog.GetCommander(targetCommanderId);
                GauntletMetrics baseline = baselines[commander.Id.Value];
                GauntletMetrics variant = RunGauntletForCardAudit(
                    catalog,
                    commander,
                    gauntlet,
                    injectedCardId: card.Id,
                    mode,
                    options.Depth,
                    options.Trials);

                double winDelta = variant.WinRatePercent - baseline.WinRatePercent;
                double hpPctDelta = variant.AvgHpLeftPercent - baseline.AvgHpLeftPercent;
                double pulsesDelta = variant.AvgPulses - baseline.AvgPulses;
                double impactScore = (winDelta * 2.0) + (hpPctDelta * 0.8) - (pulsesDelta * 12.0);
                double playRate = variant.InjectedCardPlayRatePercent;

                string flag = playRate < 15.0 || impactScore <= -10.0
                    ? "**DEAD**"
                    : impactScore >= 14.0 || winDelta >= 8.0
                        ? "**OP**"
                        : "OK";

                string costLabel = card.IsXCost
                    ? "X"
                    : card.EnergyCost.ToString(CultureInfo.InvariantCulture);

                auditRows.Add(new CardAuditRow(
                    CardId: card.Id.Value,
                    Faction: card.FactionTag,
                    Type: card.CardType,
                    Rarity: card.Rarity,
                    CostLabel: costLabel,
                    PlayRatePercent: playRate,
                    WinDelta: winDelta,
                    HpPctDelta: hpPctDelta,
                    PulsesDelta: pulsesDelta,
                    ImpactScore: impactScore,
                    Flag: flag));
            }

            Console.WriteLine();
            Console.WriteLine(
                $"# Card A/B Marginal Power Audit ({GetModeLabel(mode)}, {options.Trials} paired seeds/encounter, {stopwatch.Elapsed.TotalSeconds:F2}s)");

            PrintCardAuditSection(
                "Top 15 Strongest Cards",
                auditRows.OrderByDescending(r => r.ImpactScore).ThenBy(r => r.CardId, StringComparer.Ordinal).Take(15).ToList());

            PrintCardAuditSection(
                "Bottom 10 Weakest / Dead Cards",
                auditRows.OrderBy(r => r.ImpactScore).ThenBy(r => r.CardId, StringComparer.Ordinal).Take(10).ToList());

            foreach (var factionGroup in auditRows.GroupBy(r => r.Faction).OrderBy(g => g.Key, StringComparer.Ordinal))
            {
                PrintCardAuditSection(
                    $"Faction Breakdown — {factionGroup.Key}",
                    factionGroup.OrderByDescending(r => r.ImpactScore).ThenBy(r => r.CardId, StringComparer.Ordinal).ToList());
            }
        }
    }

    private static GauntletMetrics RunGauntletForCardAudit(
        IContentCatalog catalog,
        CommanderDefinition commander,
        List<EncounterDefinition> gauntlet,
        CardDefId? injectedCardId,
        BattleModeKind mode,
        int depth,
        int trials)
    {
        int totalBattles = gauntlet.Count * trials;
        int wins = 0;
        double totalHpLeftPct = 0.0;
        long totalPulses = 0;
        int battlesWithInjectedPlay = 0;
        object sync = new();

        ProgressionProfile act1Profile = BuildProgressionProfileForAct(catalog, commander, 1);
        ProgressionProfile act2Profile = BuildProgressionProfileForAct(catalog, commander, 2);

        if (injectedCardId.HasValue)
        {
            act1Profile = WithInjectedCopies(act1Profile, injectedCardId.Value, 2);
            act2Profile = WithInjectedCopies(act2Profile, injectedCardId.Value, 2);
        }

        foreach (EncounterDefinition encounter in gauntlet)
        {
            ProgressionProfile profile = encounter.ActNumber <= 1 ? act1Profile : act2Profile;

            Parallel.For(
                1,
                trials + 1,
                () => (Wins: 0, HpPct: 0.0, Pulses: 0L, PlayedInjected: 0),
                (seed, _, local) =>
                {
                    BattleTrialOutcome outcome = SmartBattleBot.RunBattle(
                        catalog,
                        new BattleRunRequest(
                            Encounter: encounter,
                            CommanderUnitId: commander.UnitDefId,
                            CommanderStartingHp: profile.CommanderMaxHp,
                            CommanderMaxHpOverride: profile.CommanderMaxHp,
                            RunDeckCards: profile.RunDeckCards,
                            RelicIds: profile.RelicIds,
                            CommanderEquippedItemIds: profile.CommanderEquippedItemIds,
                            Mode: mode,
                            BreachDepth: depth,
                            Seed: (ulong)seed));

                    int played = injectedCardId.HasValue && outcome.Telemetry.GetCardPlays(injectedCardId.Value) > 0
                        ? 1
                        : 0;

                    return (
                        local.Wins + (outcome.Won ? 1 : 0),
                        local.HpPct + outcome.HpLeftPercent,
                        local.Pulses + outcome.Pulses,
                        local.PlayedInjected + played);
                },
                local =>
                {
                    lock (sync)
                    {
                        wins += local.Wins;
                        totalHpLeftPct += local.HpPct;
                        totalPulses += local.Pulses;
                        battlesWithInjectedPlay += local.PlayedInjected;
                    }
                });
        }

        return new GauntletMetrics(
            WinRatePercent: totalBattles > 0 ? (wins * 100.0) / totalBattles : 0.0,
            AvgHpLeftPercent: totalBattles > 0 ? totalHpLeftPct / totalBattles : 0.0,
            AvgPulses: totalBattles > 0 ? (double)totalPulses / totalBattles : 0.0,
            InjectedCardPlayRatePercent: totalBattles > 0 ? (battlesWithInjectedPlay * 100.0) / totalBattles : 0.0);
    }

    private static void PrintCardAuditSection(string title, IReadOnlyList<CardAuditRow> rows)
    {
        Console.WriteLine();
        Console.WriteLine($"## {title}");
        Console.WriteLine();
        Console.WriteLine("| CardId | Faction | Type | Rarity | Cost | PlayRate% | Win% Δ | HP% Δ | Pulses Δ | ImpactScore | Flag |");
        Console.WriteLine("| --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | --- |");

        foreach (CardAuditRow r in rows)
        {
            Console.WriteLine(string.Create(
                CultureInfo.InvariantCulture,
                $"| {r.CardId} | {r.Faction} | {r.Type} | {r.Rarity} | {r.CostLabel} | {r.PlayRatePercent:F1}% | {r.WinDelta:+0.0;-0.0;0.0}% | {r.HpPctDelta:+0.0;-0.0;0.0}% | {r.PulsesDelta:+0.00;-0.00;0.00} | {r.ImpactScore:+0.0;-0.0;0.0} | {r.Flag} |"));
        }
    }

    // -------------------------------------------------------------------------
    // Suite D — Monte Carlo Drafted-Deck Run Simulation
    // -------------------------------------------------------------------------
    private static void RunDraftsSuite(IContentCatalog catalog, BalanceRunOptions options)
    {
        var stopwatch = Stopwatch.StartNew();

        Dictionary<(int Act, EncounterTier Tier), List<EncounterDefinition>> encountersBySlot = catalog.Encounters.Values
            .GroupBy(e => (e.ActNumber, e.Tier))
            .ToDictionary(
                g => g.Key,
                g => g.OrderBy(e => e.Id.Value, StringComparer.Ordinal).ToList());

        List<RelicDefId> bossRelicPool = catalog.Relics.Values
            .Where(r => r.Rarity == RelicRarity.Boss)
            .OrderBy(r => r.Id.Value, StringComparer.Ordinal)
            .Select(r => r.Id)
            .ToList();

        List<RelicDefId> rareRelicPool = catalog.Relics.Values
            .Where(r => r.Rarity == RelicRarity.Rare)
            .OrderBy(r => r.Id.Value, StringComparer.Ordinal)
            .Select(r => r.Id)
            .ToList();

        foreach (BattleModeKind mode in options.Modes)
        {
            List<DraftSummaryRow> commanderRows = [];

            for (int cIdx = 0; cIdx < Commanders.Length; cIdx++)
            {
                CommanderDefId commanderId = Commanders[cIdx];
                if (!catalog.Commanders.ContainsKey(commanderId))
                {
                    continue;
                }

                CommanderDefinition commander = catalog.GetCommander(commanderId);
                UnitDefinition commanderUnit = catalog.GetUnit(commander.UnitDefId);

                List<CardDefId> draftPool = catalog.Cards.Values
                    .Where(c => c.Rarity != CardRarity.Starter &&
                                (string.Equals(c.FactionTag, commander.FactionTag, StringComparison.OrdinalIgnoreCase) ||
                                 string.Equals(c.FactionTag, "neutral", StringComparison.OrdinalIgnoreCase)))
                    .OrderBy(c => c.Id.Value, StringComparer.Ordinal)
                    .Select(c => c.Id)
                    .ToList();

                int act1Clears = 0;
                int act2Clears = 0;
                int fullClears = 0;
                long totalFightsCleared = 0;
                double totalHpRemainingPct = 0.0;
                long totalUnattributedDot = 0;
                long totalFightsSimulated = 0;
                object sync = new();

                int commanderIndexCaptured = cIdx;
                Parallel.For(
                    1,
                    options.Trials + 1,
                    () => (Act1: 0, Act2: 0, Full: 0, Cleared: 0L, HpPct: 0.0, Dot: 0L, Fights: 0L),
                    (seed, _, local) =>
                    {
                        DraftTrialOutcome run = SimulateSingleDraftRun(
                            catalog,
                            commander,
                            commanderUnit,
                            commanderIndexCaptured,
                            encountersBySlot,
                            draftPool,
                            bossRelicPool,
                            rareRelicPool,
                            mode,
                            options.Depth,
                            (ulong)seed);

                        return (
                            local.Act1 + (run.FightsCleared >= 3 ? 1 : 0),
                            local.Act2 + (run.FightsCleared >= 6 ? 1 : 0),
                            local.Full + (run.FightsCleared >= DraftCampaignSchedule.Length ? 1 : 0),
                            local.Cleared + run.FightsCleared,
                            local.HpPct + run.FinalHpPercent,
                            local.Dot + run.TotalUnattributedDot,
                            local.Fights + run.FightsSimulated);
                    },
                    local =>
                    {
                        lock (sync)
                        {
                            act1Clears += local.Act1;
                            act2Clears += local.Act2;
                            fullClears += local.Full;
                            totalFightsCleared += local.Cleared;
                            totalHpRemainingPct += local.HpPct;
                            totalUnattributedDot += local.Dot;
                            totalFightsSimulated += local.Fights;
                        }
                    });

                double n = Math.Max(1, options.Trials);
                commanderRows.Add(new DraftSummaryRow(
                    CommanderId: commander.Id.Value,
                    Act1ClearPercent: act1Clears * 100.0 / n,
                    Act2ClearPercent: act2Clears * 100.0 / n,
                    FullClearPercent: fullClears * 100.0 / n,
                    AvgFightsCleared: totalFightsCleared / n,
                    AvgHpRemainingPercent: totalHpRemainingPct / n,
                    AvgUnattributedDotPerFight: totalFightsSimulated > 0 ? totalUnattributedDot / (double)totalFightsSimulated : 0.0));
            }

            double medianFullClear = ComputeMedian(commanderRows.Select(r => r.FullClearPercent));
            double medianHpPct = ComputeMedian(commanderRows.Select(r => r.AvgHpRemainingPercent));

            Console.WriteLine();
            Console.WriteLine(
                $"# Monte Carlo Drafted-Deck Run Simulation ({GetModeLabel(mode)}, {options.Trials} runs/commander, 8-fight campaign, {stopwatch.Elapsed.TotalSeconds:F2}s)");
            Console.WriteLine();
            Console.WriteLine("| Commander | Act 1 Clear% | Act 2 Clear% | Full 3-Act Clear% | Avg Fights / 8 | Avg HP% Remaining | Avg Unattributed DoT/Fight | Parity Status |");
            Console.WriteLine("| --- | ---: | ---: | ---: | ---: | ---: | ---: | --- |");

            foreach (DraftSummaryRow r in commanderRows)
            {
                string parityStatus = EvaluateParityFlag(
                    r.FullClearPercent - medianFullClear,
                    r.AvgHpRemainingPercent - medianHpPct);

                Console.WriteLine(string.Create(
                    CultureInfo.InvariantCulture,
                    $"| {r.CommanderId} | {r.Act1ClearPercent:F1}% | {r.Act2ClearPercent:F1}% | {r.FullClearPercent:F1}% | {r.AvgFightsCleared:F2} | {r.AvgHpRemainingPercent:F1}% | {r.AvgUnattributedDotPerFight:F1} | {parityStatus} |"));
            }
        }
    }

    private static DraftTrialOutcome SimulateSingleDraftRun(
        IContentCatalog catalog,
        CommanderDefinition commander,
        UnitDefinition commanderUnit,
        int commanderIdx,
        Dictionary<(int Act, EncounterTier Tier), List<EncounterDefinition>> encountersBySlot,
        List<CardDefId> draftPool,
        List<RelicDefId> bossRelicPool,
        List<RelicDefId> rareRelicPool,
        BattleModeKind mode,
        int depth,
        ulong seed)
    {
        ulong runRngSeed = unchecked((seed * 0x9E3779B97F4A7C15UL) + ((ulong)(commanderIdx + 1) * 1013UL));
        var rng = new DeterministicRng(runRngSeed);

        List<RunCardEntry> runDeck = commander.StarterDeckCardIds
            .Where(catalog.Cards.ContainsKey)
            .Select((cardId, idx) => new RunCardEntry(idx + 1, cardId, UpgradeLevel: 0))
            .ToList();
        int nextRunCardId = runDeck.Count + 1;

        List<RelicDefId> relics = [];
        if (!string.IsNullOrWhiteSpace(commander.StartingRelicId.Value) &&
            catalog.Relics.ContainsKey(commander.StartingRelicId))
        {
            relics.Add(commander.StartingRelicId);
        }

        int maxHp = commanderUnit.BaseStats.MaxHp;
        int currentHp = maxHp;
        int fightsCleared = 0;
        int fightsSimulated = 0;
        long totalDot = 0;

        for (int fightIdx = 0; fightIdx < DraftCampaignSchedule.Length; fightIdx++)
        {
            (int act, EncounterTier tier, int floorIndex) = DraftCampaignSchedule[fightIdx];
            if (!encountersBySlot.TryGetValue((act, tier), out List<EncounterDefinition>? candidates) ||
                candidates.Count == 0)
            {
                continue;
            }

            EncounterDefinition encounter = candidates[rng.NextInt(candidates.Count)];
            ulong battleSeed = unchecked((seed * 1000003UL) + ((ulong)(fightIdx + 1) * 97UL) + ((ulong)commanderIdx * 13UL));

            BattleTrialOutcome outcome = SmartBattleBot.RunBattle(
                catalog,
                new BattleRunRequest(
                    Encounter: encounter,
                    CommanderUnitId: commander.UnitDefId,
                    CommanderStartingHp: currentHp,
                    CommanderMaxHpOverride: maxHp,
                    RunDeckCards: runDeck,
                    RelicIds: relics,
                    CommanderEquippedItemIds: [],
                    Mode: mode,
                    BreachDepth: depth,
                    Seed: battleSeed,
                    FloorIndexOverride: floorIndex));

            fightsSimulated++;
            totalDot += outcome.Telemetry.UnattributedStatusDamage;

            if (!outcome.Won)
            {
                currentHp = 0;
                break;
            }

            fightsCleared++;
            currentHp = Math.Clamp(outcome.HpLeft, 1, maxHp);

            if (draftPool.Count > 0)
            {
                CardDefId drafted = draftPool[rng.NextInt(draftPool.Count)];
                int draftedUpgrade = relics.Contains(ForgeHammerRelicId) &&
                                     catalog.GetCard(drafted).CardType is CardType.Unit or CardType.Banner
                    ? 1
                    : 0;
                runDeck.Add(new RunCardEntry(nextRunCardId++, drafted, UpgradeLevel: draftedUpgrade));
            }

            bool isActTransitionBoss = fightIdx is 2 or 5;
            if (isActTransitionBoss)
            {
                RelicDefId? newRelic = PickRandomUnownedRelic(bossRelicPool, relics, rng)
                                       ?? PickRandomUnownedRelic(rareRelicPool, relics, rng);
                if (newRelic.HasValue)
                {
                    relics.Add(newRelic.Value);
                }

                UpgradeRandomCard(runDeck, rng);
                currentHp = maxHp;
            }
            else if (fightIdx < DraftCampaignSchedule.Length - 1)
            {
                int healAmount = (int)Math.Round(maxHp * 0.35);
                currentHp = Math.Min(maxHp, currentHp + healAmount);
            }
        }

        double finalHpPct = fightsCleared >= DraftCampaignSchedule.Length && maxHp > 0
            ? (currentHp * 100.0) / maxHp
            : 0.0;

        return new DraftTrialOutcome(fightsCleared, fightsSimulated, finalHpPct, totalDot);
    }

    // -------------------------------------------------------------------------
    // Shared Progression & Helpers
    // -------------------------------------------------------------------------
    internal static ProgressionProfile BuildProgressionProfileForAct(
        IContentCatalog catalog,
        CommanderDefinition commander,
        int actNumber)
    {
        UnitDefinition commanderUnit = catalog.GetUnit(commander.UnitDefId);
        ProgressionAdditionsByCommander.TryGetValue(commander.Id.Value, out CommanderProgressionAdditions? additions);

        List<CardDefId> cardIds = commander.StarterDeckCardIds
            .Where(catalog.Cards.ContainsKey)
            .ToList();

        if (actNumber >= 2 && additions is not null)
        {
            cardIds.AddRange(additions.Act2Cards.Where(catalog.Cards.ContainsKey));
        }

        if (actNumber >= 3 && additions is not null)
        {
            cardIds.AddRange(additions.Act3Cards.Where(catalog.Cards.ContainsKey));
        }

        int upgradeCount = actNumber >= 3 ? 6 : actNumber == 2 ? 3 : 0;
        List<RunCardEntry> runDeckCards = new(cardIds.Count);
        for (int i = 0; i < cardIds.Count; i++)
        {
            int upgradeLevel = i < upgradeCount ? 1 : 0;
            runDeckCards.Add(new RunCardEntry(i + 1, cardIds[i], UpgradeLevel: upgradeLevel));
        }

        List<RelicDefId> relics = [];
        if (!string.IsNullOrWhiteSpace(commander.StartingRelicId.Value) &&
            catalog.Relics.ContainsKey(commander.StartingRelicId))
        {
            relics.Add(commander.StartingRelicId);
        }

        if (actNumber >= 2)
        {
            if (additions is not null && catalog.Relics.ContainsKey(additions.Act2RareRelic))
            {
                relics.Add(additions.Act2RareRelic);
            }

            if (catalog.Relics.ContainsKey(Act2BossRelicId))
            {
                relics.Add(Act2BossRelicId);
            }
        }

        if (actNumber >= 3 && catalog.Relics.ContainsKey(Act3BossRelicId))
        {
            relics.Add(Act3BossRelicId);
        }

        List<ItemDefId> equippedItems = [];
        if (actNumber >= 2 && TryResolveItem(catalog, Act2ItemCandidates, out ItemDefId act2Item))
        {
            equippedItems.Add(act2Item);
        }

        if (actNumber >= 3 && TryResolveItem(catalog, Act3SecondItemCandidates, out ItemDefId act3Item))
        {
            equippedItems.Add(act3Item);
        }

        int maxHpBonus = actNumber >= 3 ? 20 : actNumber == 2 ? 10 : 0;
        int commanderMaxHp = commanderUnit.BaseStats.MaxHp + maxHpBonus;

        return new ProgressionProfile(
            RunDeckCards: runDeckCards,
            RelicIds: relics,
            CommanderMaxHp: commanderMaxHp,
            CommanderEquippedItemIds: equippedItems);
    }

    private static List<EncounterDefinition> ResolveCuratedGauntlet(IContentCatalog catalog)
    {
        List<EncounterDefinition> gauntlet = new(CuratedGauntletSpecs.Length);
        foreach ((string preferredId, int act, EncounterTier tier) in CuratedGauntletSpecs)
        {
            var id = new EncounterDefId(preferredId);
            if (catalog.Encounters.TryGetValue(id, out EncounterDefinition? enc))
            {
                gauntlet.Add(enc);
                continue;
            }

            EncounterDefinition? fallback = catalog.Encounters.Values
                .Where(e => e.ActNumber == act && e.Tier == tier)
                .OrderBy(e => e.Id.Value, StringComparer.Ordinal)
                .FirstOrDefault();

            if (fallback is not null)
            {
                gauntlet.Add(fallback);
            }
        }

        return gauntlet;
    }

    private static Dictionary<string, List<CardDefId>> BuildFactionDraftPools(
        IContentCatalog catalog,
        bool includeStarters)
    {
        var result = new Dictionary<string, List<CardDefId>>(StringComparer.OrdinalIgnoreCase);
        foreach (CommanderDefId commanderId in Commanders)
        {
            if (!catalog.Commanders.TryGetValue(commanderId, out CommanderDefinition? commander))
            {
                continue;
            }

            List<CardDefId> pool = catalog.Cards.Values
                .Where(c => (includeStarters || c.Rarity != CardRarity.Starter) &&
                            (string.Equals(c.FactionTag, commander.FactionTag, StringComparison.OrdinalIgnoreCase) ||
                             string.Equals(c.FactionTag, "neutral", StringComparison.OrdinalIgnoreCase)))
                .OrderBy(c => c.Id.Value, StringComparer.Ordinal)
                .Select(c => c.Id)
                .ToList();

            result[commander.FactionTag] = pool;
        }

        return result;
    }

    private static List<RunCardEntry> BuildMultiDraftDeck(
        IReadOnlyList<RunCardEntry> baseDeck,
        CardDefId targetCardId,
        List<CardDefId> draftPool,
        DeterministicRng rng)
    {
        List<RunCardEntry> deck = new(baseDeck.Count + 4);
        deck.AddRange(baseDeck);

        int nextId = deck.Count + 1;
        deck.Add(new RunCardEntry(nextId++, targetCardId, UpgradeLevel: 0));
        deck.Add(new RunCardEntry(nextId++, targetCardId, UpgradeLevel: 0));

        if (draftPool.Count > 0)
        {
            for (int i = 0; i < 2; i++)
            {
                CardDefId extra = draftPool[rng.NextInt(draftPool.Count)];
                deck.Add(new RunCardEntry(nextId++, extra, UpgradeLevel: 0));
            }
        }

        return deck;
    }

    private static ProgressionProfile WithInjectedCopies(
        ProgressionProfile profile,
        CardDefId cardId,
        int copies)
    {
        List<RunCardEntry> deck = new(profile.RunDeckCards.Count + copies);
        deck.AddRange(profile.RunDeckCards);

        int nextId = deck.Count + 1;
        for (int i = 0; i < copies; i++)
        {
            deck.Add(new RunCardEntry(nextId++, cardId, UpgradeLevel: 0));
        }

        return profile with { RunDeckCards = deck };
    }

    private static List<CommanderDefId> ResolveCommandersForFaction(
        IContentCatalog catalog,
        string factionTag)
    {
        if (string.Equals(factionTag, "aegis", StringComparison.OrdinalIgnoreCase))
        {
            return FilterExistingCommanders(catalog, new CommanderDefId("vaelis"));
        }

        if (string.Equals(factionTag, "ossuary", StringComparison.OrdinalIgnoreCase))
        {
            return FilterExistingCommanders(catalog, new CommanderDefId("kaelen"));
        }

        if (string.Equals(factionTag, "chrono", StringComparison.OrdinalIgnoreCase))
        {
            return FilterExistingCommanders(catalog, new CommanderDefId("vexia"));
        }

        if (string.Equals(factionTag, "forge", StringComparison.OrdinalIgnoreCase))
        {
            return FilterExistingCommanders(catalog, new CommanderDefId("solarius"));
        }

        if (string.Equals(factionTag, "eclipse", StringComparison.OrdinalIgnoreCase))
        {
            return FilterExistingCommanders(catalog, new CommanderDefId("selene"));
        }

        if (string.Equals(factionTag, "kinetic", StringComparison.OrdinalIgnoreCase))
        {
            return FilterExistingCommanders(catalog, new CommanderDefId("varek"));
        }

        return FilterExistingCommanders(catalog, Commanders);
    }

    private static List<CommanderDefId> FilterExistingCommanders(
        IContentCatalog catalog,
        params CommanderDefId[] ids) =>
        ids.Where(catalog.Commanders.ContainsKey).ToList();

    private static CommanderDefId ResolveAuditCommanderForCard(string factionTag)
    {
        if (string.Equals(factionTag, "ossuary", StringComparison.OrdinalIgnoreCase))
        {
            return new("kaelen");
        }

        if (string.Equals(factionTag, "chrono", StringComparison.OrdinalIgnoreCase))
        {
            return new("vexia");
        }

        if (string.Equals(factionTag, "forge", StringComparison.OrdinalIgnoreCase))
        {
            return new("solarius");
        }

        if (string.Equals(factionTag, "eclipse", StringComparison.OrdinalIgnoreCase))
        {
            return new("selene");
        }

        if (string.Equals(factionTag, "kinetic", StringComparison.OrdinalIgnoreCase))
        {
            return new("varek");
        }

        return new("vaelis");
    }

    private static RelicDefId? PickRandomUnownedRelic(
        IReadOnlyList<RelicDefId> pool,
        IReadOnlyList<RelicDefId> owned,
        DeterministicRng rng)
    {
        List<RelicDefId> available = pool.Where(r => !owned.Contains(r)).ToList();
        return available.Count > 0 ? available[rng.NextInt(available.Count)] : null;
    }

    private static void UpgradeRandomCard(List<RunCardEntry> deck, DeterministicRng rng)
    {
        List<int> eligibleIndices = [];
        for (int i = 0; i < deck.Count; i++)
        {
            if (deck[i].UpgradeLevel == 0)
            {
                eligibleIndices.Add(i);
            }
        }

        if (eligibleIndices.Count == 0)
        {
            return;
        }

        int chosenIndex = eligibleIndices[rng.NextInt(eligibleIndices.Count)];
        deck[chosenIndex] = deck[chosenIndex] with { UpgradeLevel = deck[chosenIndex].UpgradeLevel + 1 };
    }

    private static bool TryResolveItem(
        IContentCatalog catalog,
        IReadOnlyList<ItemDefId> candidates,
        out ItemDefId resolved)
    {
        foreach (ItemDefId candidate in candidates)
        {
            if (catalog.Items.ContainsKey(candidate))
            {
                resolved = candidate;
                return true;
            }
        }

        resolved = default;
        return false;
    }

    private static string EvaluateParityFlag(double winDiff, double hpDiff)
    {
        if (winDiff > 8.0 || hpDiff > 15.0)
        {
            return "[OP COMMANDER]";
        }

        if (winDiff < -8.0 || hpDiff < -15.0)
        {
            return "[WEAK COMMANDER]";
        }

        return "PARITY OK";
    }

    private static double ComputeMedian(IEnumerable<double> values)
    {
        List<double> sorted = values.Order().ToList();
        if (sorted.Count == 0)
        {
            return 0.0;
        }

        int mid = sorted.Count / 2;
        return sorted.Count % 2 == 1
            ? sorted[mid]
            : (sorted[mid - 1] + sorted[mid]) * 0.5;
    }

    private static string GetModeLabel(BattleModeKind mode) =>
        mode == BattleModeKind.TacticalClash ? "Tactical" : "Blitz";

    internal sealed record CommanderProgressionAdditions(
        CardDefId[] Act2Cards,
        RelicDefId Act2RareRelic,
        CardDefId[] Act3Cards);

    internal sealed record ProgressionProfile(
        IReadOnlyList<RunCardEntry> RunDeckCards,
        IReadOnlyList<RelicDefId> RelicIds,
        int CommanderMaxHp,
        IReadOnlyList<ItemDefId> CommanderEquippedItemIds);

    private sealed record EncounterAggregateRow(
        string CommanderId,
        string ModeLabel,
        int ActNumber,
        string EncounterId,
        EncounterTier Tier,
        double WinRatePercent,
        double AvgHpLeft,
        double AvgHpLeftPercent,
        double AvgPulses,
        double AvgUnattributedDot,
        string Status);

    private sealed record UnitTelemetryRow(
        string UnitDefId,
        string Faction,
        UnitClass Class,
        int Cost,
        int Deploys,
        double AvgDmgPerDeploy,
        double DmgPerEnergy,
        double AvgShieldHealPerDeploy,
        double AvgStatusPerDeploy,
        double AvgKillsPerDeploy,
        double SurvivalPercent,
        double EfficiencyScore);

    private sealed record GauntletMetrics(
        double WinRatePercent,
        double AvgHpLeftPercent,
        double AvgPulses,
        double InjectedCardPlayRatePercent);

    private sealed record CardAuditRow(
        string CardId,
        string Faction,
        CardType Type,
        CardRarity Rarity,
        string CostLabel,
        double PlayRatePercent,
        double WinDelta,
        double HpPctDelta,
        double PulsesDelta,
        double ImpactScore,
        string Flag);

    private sealed record DraftTrialOutcome(
        int FightsCleared,
        int FightsSimulated,
        double FinalHpPercent,
        long TotalUnattributedDot);

    private sealed record DraftSummaryRow(
        string CommanderId,
        double Act1ClearPercent,
        double Act2ClearPercent,
        double FullClearPercent,
        double AvgFightsCleared,
        double AvgHpRemainingPercent,
        double AvgUnattributedDotPerFight);
}
