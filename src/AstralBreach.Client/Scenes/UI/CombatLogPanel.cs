using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// Sleek matte telemetry combat log displaying IBM Plex Mono entries with muted timestamps,
/// crisp off-white actor names, and restrained semantic accents for damage, crits, shields, and kills.
/// </summary>
public sealed partial class CombatLogPanel : PanelContainer
{
    private const int MaxEntries = 140;

    // Restrained Monolith Tactical BBCode hex signals (derived from AstralPalette)
    private const string HexDim = "#636E80";       // TextDim
    private const string HexMuted = "#8B97AA";     // TextMuted
    private const string HexSecondary = "#9EAABB"; // TextSecondary
    private const string HexActor = "#ECEFF4";     // TextPrimary
    private const string HexBrass = "#D2A65A";     // AccentBrass
    private const string HexBrassBright = "#E6BE78";
    private const string HexDamage = "#C85360";    // EnemyAccent
    private const string HexShield = "#7CB5D1";    // ShieldCyan
    private const string HexAlly = "#6FACCF";      // PlayerAccent
    private const string HexKillEnemy = "#5BAF86"; // HpGreen

    private sealed record LogEntry(string BbLine, bool IsCommanderFocus);

    private readonly Dictionary<UnitId, (string Name, Faction Faction)> _knownUnits = [];
    private readonly List<LogEntry> _entries = [];
    private readonly List<string> _commanderEvents = [];
    private string? _killingBlowSummary;

    private RichTextLabel? _logText;
    private Label? _countLabel;
    private Button? _allFilterButton;
    private Button? _cmdFilterButton;
    private IContentCatalog? _catalog;
    private bool _commanderFilterOnly;
    private bool _uiBuilt;

    public string? KillingBlowSummary => _killingBlowSummary;
    public IReadOnlyList<string> RecentCommanderEvents => _commanderEvents;

    public override void _Ready()
    {
        BuildUiIfNeeded();
    }

    public void ResetForBattle(IContentCatalog catalog, BattleSnapshot initialSnapshot)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(initialSnapshot);

        BuildUiIfNeeded();
        _catalog = catalog;
        _knownUnits.Clear();
        _entries.Clear();
        _commanderEvents.Clear();
        _killingBlowSummary = null;

        IndexUnits(initialSnapshot);
        AppendRaw($"[color={HexBrass}]── BATTLE ENGAGED · WAVE {initialSnapshot.Forecast.CurrentWave}/{initialSnapshot.Forecast.TotalWaves} ──[/color]", isCommanderFocus: true);
        RefreshDisplay();
    }

    public void RecordEvents(BattleSnapshot currentSnapshot, IReadOnlyList<IDomainEvent> events)
    {
        ArgumentNullException.ThrowIfNull(currentSnapshot);
        ArgumentNullException.ThrowIfNull(events);

        BuildUiIfNeeded();
        IndexUnits(currentSnapshot);

        if (events.Count == 0)
        {
            return;
        }

        bool changed = false;
        for (int i = 0; i < events.Count; i++)
        {
            string? line = FormatEvent(events[i], out bool isCommanderHighlight, out bool isCommanderFocus, out string? plainSummary);
            if (!string.IsNullOrEmpty(line))
            {
                AppendRaw(line, isCommanderFocus);
                changed = true;
            }

            if (isCommanderHighlight && !string.IsNullOrEmpty(plainSummary))
            {
                _commanderEvents.Add(plainSummary);
                if (_commanderEvents.Count > 12)
                {
                    _commanderEvents.RemoveAt(0);
                }
            }
        }

        if (changed)
        {
            RefreshDisplay();
        }
    }

    public void AppendSystemNote(string message)
    {
        if (string.IsNullOrWhiteSpace(message))
        {
            return;
        }

        BuildUiIfNeeded();
        AppendRaw($"[color={HexMuted}]· {EscapeBb(message)}[/color]", isCommanderFocus: false);
        RefreshDisplay();
    }

    private void IndexUnits(BattleSnapshot snap)
    {
        for (int i = 0; i < snap.Battlefield.Units.Count; i++)
        {
            UnitSnapshot u = snap.Battlefield.Units[i];
            _knownUnits[u.Id] = (u.Profile.Name, u.Faction);
        }
    }

    private string? FormatEvent(IDomainEvent evt, out bool isCommanderHighlight, out bool isCommanderFocus, out string? plainSummary)
    {
        isCommanderHighlight = false;
        isCommanderFocus = false;
        plainSummary = null;
        string timeTag = $"[color={HexDim}][{BattleTime.SecondsAt(evt.Tick):0.0}s][/color]";

        switch (evt)
        {
            case PulseStartedEvent p:
                isCommanderFocus = true;
                return $"{timeTag} [b][color={HexBrass}]── PULSE {p.PulseNumber} ──[/color][/b]";

            case UnitDeployedEvent d:
            {
                string unitName = _catalog is not null && _catalog.Units.TryGetValue(d.UnitDefId, out UnitDefinition? def)
                    ? def.Name
                    : d.UnitDefId.Value;
                _knownUnits[d.UnitId] = (unitName, d.Faction);
                if (d.Faction == Faction.Enemy && d.Tick > 0)
                {
                    isCommanderFocus = true;
                    return $"{timeTag} [color={HexDamage}]BREACH[/color] [color={HexActor}]{EscapeBb(unitName)}[/color]";
                }

                string tagColor = d.Faction == Faction.Player ? HexAlly : HexDamage;
                string verb = d.Faction == Faction.Player ? "DEPLOY" : "BREACH";
                return $"{timeTag} [color={tagColor}]{verb}[/color] [color={HexActor}]{EscapeBb(unitName)}[/color]";
            }

            case UnitPromotedEvent pr:
            {
                string name = ResolveUnitName(pr.UnitId);
                return $"{timeTag} [color={HexBrass}]PROMOTE[/color] [color={HexActor}]{EscapeBb(name)}[/color] [color={HexSecondary}]→ T{pr.NewTier}[/color]";
            }

            case AttackExecutedEvent atk when atk.IsCritical:
            {
                string attacker = ResolveUnitName(atk.AttackerId);
                string target = ResolveUnitName(atk.TargetId);
                if (target.Contains("Commander", StringComparison.OrdinalIgnoreCase))
                {
                    isCommanderFocus = true;
                }

                return $"{timeTag} [b][color={HexBrassBright}]CRIT[/color][/b] [color={HexActor}]{EscapeBb(attacker)}[/color] [color={HexDim}]→[/color] [color={HexActor}]{EscapeBb(target)}[/color] [color={HexBrassBright}]({atk.Damage})[/color]";
            }

            case AbilityCastEvent cast:
            {
                string caster = ResolveUnitName(cast.CasterId);
                string abilityName = ResolveAbilityName(cast.AbilityId);
                string tagColor = IsPlayerUnit(cast.CasterId) ? HexAlly : HexSecondary;
                return $"{timeTag} [color={tagColor}]CAST[/color] [color={HexActor}]{EscapeBb(caster)}[/color] [color={HexDim}]·[/color] [color={HexSecondary}]{EscapeBb(abilityName)}[/color]";
            }

            case DamageDealtEvent dmg:
            {
                bool targetIsPlayer = IsPlayerUnit(dmg.TargetId);
                string targetName = ResolveUnitName(dmg.TargetId);
                string sourceName = dmg.SourceId.HasValue ? ResolveUnitName(dmg.SourceId.Value) : "Hazard";
                string amountBb = FormatDamageBreakdownBb(dmg.Damage);

                bool isCommanderTarget = targetName.Contains("Commander", StringComparison.OrdinalIgnoreCase);
                if (isCommanderTarget && dmg.Damage.HpDamage > 0)
                {
                    isCommanderHighlight = true;
                    isCommanderFocus = true;
                    string plainBreakdown = FormatDamageBreakdownPlain(dmg.Damage);
                    plainSummary = $"[{BattleTime.SecondsAt(evt.Tick):0.0}s] {sourceName} hit {targetName} for {plainBreakdown} ({dmg.Damage.DamageType})";
                    return $"{timeTag} [b][color={HexDamage}]WARN[/color][/b] [color={HexActor}]{EscapeBb(sourceName)}[/color] [color={HexDim}]→[/color] [color={HexActor}]{EscapeBb(targetName)}[/color]: {amountBb}";
                }

                // Keep non-commander basic log concise so log stays readable without noise.
                if (dmg.Damage.HpDamage >= 8 || dmg.Damage.IsAbilityDamage || !targetIsPlayer)
                {
                    return $"{timeTag} [color={HexActor}]{EscapeBb(sourceName)}[/color] [color={HexDim}]→[/color] [color={HexActor}]{EscapeBb(targetName)}[/color]: {amountBb}";
                }

                return null;
            }

            case CommanderDamagedEvent cd:
            {
                string cmdName = ResolveUnitName(cd.CommanderId);
                isCommanderHighlight = true;
                isCommanderFocus = true;
                plainSummary = $"[{BattleTime.SecondsAt(evt.Tick):0.0}s] {cmdName} took {cd.HpDamage} HP damage (Remaining HP: {cd.RemainingHp})";
                if (cd.RemainingHp <= 0)
                {
                    _killingBlowSummary ??= plainSummary;
                }

                return $"{timeTag} [b][color={HexDamage}]CMD -{cd.HpDamage} HP[/color][/b] [color={HexActor}]{EscapeBb(cmdName)}[/color] [color={HexSecondary}]({cd.RemainingHp} left)[/color]";
            }

            case UnitDiedEvent died:
            {
                string victim = ResolveUnitName(died.UnitId);
                string killer = died.KillerId.HasValue ? ResolveUnitName(died.KillerId.Value) : "DoT";
                isCommanderFocus = true;
                bool isCommander = victim.Contains("Commander", StringComparison.OrdinalIgnoreCase);
                if (isCommander)
                {
                    isCommanderHighlight = true;
                    plainSummary = $"[{BattleTime.SecondsAt(evt.Tick):0.0}s] FATAL BLOW: {victim} was slain by {killer}!";
                    _killingBlowSummary = plainSummary;
                    return $"{timeTag} [b][color={HexDamage}]FATAL[/color][/b] [color={HexActor}]{EscapeBb(victim)}[/color] [color={HexDamage}]slain by[/color] [color={HexActor}]{EscapeBb(killer)}[/color]";
                }

                string killColor = died.Faction == Faction.Player ? HexDamage : HexKillEnemy;
                return $"{timeTag} [b][color={killColor}]KILL[/color][/b] [color={HexActor}]{EscapeBb(victim)}[/color] [color={HexDim}]by[/color] [color={HexActor}]{EscapeBb(killer)}[/color]";
            }

            case StatusAppliedEvent st when st.TriggeredFreeze:
            {
                string victim = ResolveUnitName(st.TargetId);
                return $"{timeTag} [color={HexShield}]STASIS[/color] [color={HexActor}]{EscapeBb(victim)}[/color] [color={HexShield}]frozen[/color]";
            }

            default:
                return null;
        }
    }

    private static string FormatDamageBreakdownBb(LandedDamage damage)
    {
        if (damage.ShieldAbsorbed > 0 && damage.HpDamage > 0)
        {
            return $"[color={HexShield}]-{damage.ShieldAbsorbed} shd[/color] [color={HexDamage}]-{damage.HpDamage} HP[/color]";
        }

        if (damage.ShieldAbsorbed > 0)
        {
            return $"[color={HexShield}]-{damage.ShieldAbsorbed} shd[/color]";
        }

        return $"[color={HexDamage}]-{damage.HpDamage} HP[/color]";
    }

    private static string FormatDamageBreakdownPlain(LandedDamage damage)
    {
        if (damage.ShieldAbsorbed > 0 && damage.HpDamage > 0)
        {
            return $"{damage.FinalAmount} ({damage.ShieldAbsorbed} shd, {damage.HpDamage} HP)";
        }

        return damage.ShieldAbsorbed > 0
            ? $"{damage.ShieldAbsorbed} shd"
            : $"{damage.HpDamage} HP";
    }

    private string ResolveUnitName(UnitId id)
    {
        return _knownUnits.TryGetValue(id, out (string Name, Faction Faction) info)
            ? info.Name
            : $"Unit#{id.Value}";
    }

    private bool IsPlayerUnit(UnitId id)
    {
        return _knownUnits.TryGetValue(id, out (string Name, Faction Faction) info) && info.Faction == Faction.Player;
    }

    private string ResolveAbilityName(AbilityDefId abilityId)
    {
        if (_catalog is not null)
        {
            foreach (UnitDefinition u in _catalog.Units.Values)
            {
                if (u.Kit.ActiveAbility is not null && u.Kit.ActiveAbility.Id == abilityId)
                {
                    return u.Kit.ActiveAbility.Name;
                }
            }
        }

        return abilityId.Value;
    }

    private void AppendRaw(string bbLine, bool isCommanderFocus)
    {
        _entries.Add(new LogEntry(bbLine, isCommanderFocus));
        if (_entries.Count > MaxEntries)
        {
            _entries.RemoveAt(0);
        }
    }

    private void RefreshDisplay()
    {
        List<string> visibleLines = new(_entries.Count);
        for (int i = 0; i < _entries.Count; i++)
        {
            if (!_commanderFilterOnly || _entries[i].IsCommanderFocus)
            {
                visibleLines.Add(_entries[i].BbLine);
            }
        }

        if (_logText is not null)
        {
            _logText.Text = visibleLines.Count > 0
                ? string.Join("\n", visibleLines)
                : $"[color={HexDim}]No Commander-focus telemetry recorded yet.[/color]";
        }

        if (_countLabel is not null)
        {
            _countLabel.Text = _commanderFilterOnly
                ? $"{visibleLines.Count}/{_entries.Count}"
                : $"{_entries.Count}";
        }

        UpdateFilterButtonStyles();
    }

    private void BuildUiIfNeeded()
    {
        if (_uiBuilt)
        {
            return;
        }

        _uiBuilt = true;
        CustomMinimumSize = new Vector2(296, 175);

        var logBg = new Color(
            AstralPalette.SurfaceInset.R,
            AstralPalette.SurfaceInset.G,
            AstralPalette.SurfaceInset.B,
            0.92f);
        AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeTacticalPanel(
                logBg,
                AstralPalette.Hairline,
                cornerRadius: 3,
                borderWidth: 1,
                shadowSize: 8));

        var outerMargin = new MarginContainer { MouseFilter = MouseFilterEnum.Pass };
        outerMargin.AddThemeConstantOverride("margin_left", 10);
        outerMargin.AddThemeConstantOverride("margin_right", 10);
        outerMargin.AddThemeConstantOverride("margin_top", 8);
        outerMargin.AddThemeConstantOverride("margin_bottom", 8);
        AddChild(outerMargin);

        var vbox = new VBoxContainer { MouseFilter = MouseFilterEnum.Pass };
        vbox.AddThemeConstantOverride("separation", 6);
        outerMargin.AddChild(vbox);

        // Clean architectural header row
        var headerRow = new HBoxContainer { MouseFilter = MouseFilterEnum.Pass };
        headerRow.AddThemeConstantOverride("separation", 6);
        vbox.AddChild(headerRow);

        var title = new Label
        {
            Text = "COMBAT LOG",
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            VerticalAlignment = VerticalAlignment.Center
        };
        AstralUiKit.StyleEyebrowLabel(title, AstralPalette.TextDim, fontSize: 10);
        headerRow.AddChild(title);

        _countLabel = new Label
        {
            Text = "0",
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Center,
            MouseFilter = MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleMonoLabel(_countLabel, 10, AstralPalette.TextDim, bold: true);
        headerRow.AddChild(_countLabel);

        _allFilterButton = CreateFilterButton("ALL", "Show all combat telemetry events");
        _allFilterButton.Pressed += () => SetCommanderFilter(false);
        headerRow.AddChild(_allFilterButton);

        _cmdFilterButton = CreateFilterButton("CMD", "Show only Commander damage, fatal hits, waves, and pulse dividers");
        _cmdFilterButton.Pressed += () => SetCommanderFilter(true);
        headerRow.AddChild(_cmdFilterButton);

        vbox.AddChild(new ColorRect
        {
            Color = AstralPalette.Hairline,
            CustomMinimumSize = new Vector2(0.0f, 1.0f),
            MouseFilter = MouseFilterEnum.Ignore
        });

        _logText = new RichTextLabel
        {
            BbcodeEnabled = true,
            ScrollFollowing = true,
            SelectionEnabled = true,
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        if (ArtRegistry.MonoFont is not null)
        {
            _logText.AddThemeFontOverride("normal_font", ArtRegistry.MonoFont);
            _logText.AddThemeFontOverride("italics_font", ArtRegistry.MonoFont);
        }
        if (ArtRegistry.MonoBoldFont is not null)
        {
            _logText.AddThemeFontOverride("bold_font", ArtRegistry.MonoBoldFont);
            _logText.AddThemeFontOverride("bold_italics_font", ArtRegistry.MonoBoldFont);
        }
        _logText.AddThemeFontSizeOverride("normal_font_size", 11);
        _logText.AddThemeFontSizeOverride("bold_font_size", 11);
        _logText.AddThemeColorOverride("default_color", AstralPalette.TextSecondary);
        vbox.AddChild(_logText);

        UpdateFilterButtonStyles();
    }

    private void SetCommanderFilter(bool commanderOnly)
    {
        if (_commanderFilterOnly == commanderOnly)
        {
            return;
        }

        _commanderFilterOnly = commanderOnly;
        RefreshDisplay();
    }

    private void UpdateFilterButtonStyles()
    {
        if (_allFilterButton is not null)
        {
            AstralUiKit.ApplySegmentedState(_allFilterButton, !_commanderFilterOnly, AstralPalette.AccentBrass);
            ApplyCompactFilterPadding(_allFilterButton);
        }

        if (_cmdFilterButton is not null)
        {
            AstralUiKit.ApplySegmentedState(_cmdFilterButton, _commanderFilterOnly, AstralPalette.EnemyAccent);
            ApplyCompactFilterPadding(_cmdFilterButton);
        }
    }

    private static Button CreateFilterButton(string text, string tooltip)
    {
        var btn = new Button
        {
            Text = text,
            TooltipText = tooltip,
            CustomMinimumSize = new Vector2(36.0f, 22.0f),
            FocusMode = FocusModeEnum.None,
            MouseDefaultCursorShape = CursorShape.PointingHand
        };
        btn.AddThemeFontSizeOverride("font_size", 10);
        if (ArtRegistry.MonoBoldFont is not null)
        {
            btn.AddThemeFontOverride("font", new FontVariation { BaseFont = ArtRegistry.MonoBoldFont, SpacingGlyph = 1 });
        }
        return btn;
    }

    private static void ApplyCompactFilterPadding(Button btn)
    {
        foreach (string state in new[] { "normal", "hover", "pressed" })
        {
            if (btn.GetThemeStylebox(state) is StyleBoxFlat sb)
            {
                sb.ContentMarginLeft = 7.0f;
                sb.ContentMarginRight = 7.0f;
                sb.ContentMarginTop = 2.0f;
                sb.ContentMarginBottom = 2.0f;
            }
        }
    }

    private static string EscapeBb(string text) => text.Replace("[", "[lb]", StringComparison.Ordinal);
}
