using System.Globalization;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// Matte obsidian side dossier displaying a hovered unit's combat telemetry
/// or a hovered card with clickable Keyword Glossary micro-tags.
/// </summary>
public partial class UnitInspectorPanel : PanelContainer
{
    private const float PanelMinWidth = 296.0f;

    private ColorRect? _topStrip;
    private VBoxContainer? _contentBox;
    private IContentCatalog? _catalog;
    private bool _uiBuilt;

    private (UnitSnapshot Unit, UnitDefinition Def)? _pendingUnit;
    private CardSnapshot? _pendingCard;

    public override void _Ready()
    {
        BuildUiIfNeeded();
        MouseFilter = MouseFilterEnum.Pass;
        CustomMinimumSize = new Vector2(PanelMinWidth, 0.0f);

        if (_pendingUnit.HasValue)
        {
            ShowUnit(_pendingUnit.Value.Unit, _pendingUnit.Value.Def);
        }
        else if (_pendingCard is not null)
        {
            ShowCard(_pendingCard);
        }
        else
        {
            Clear();
        }
    }

    public void BindCatalog(IContentCatalog? catalog)
    {
        _catalog = catalog;
    }

    public void ShowUnit(UnitSnapshot unit, UnitDefinition def)
    {
        ArgumentNullException.ThrowIfNull(unit);
        ArgumentNullException.ThrowIfNull(def);

        _pendingUnit = (unit, def);
        _pendingCard = null;

        if (!_uiBuilt || _contentBox is null)
        {
            return;
        }

        ClearContentBox();

        Color teamStripColor = unit.Faction == Faction.Player
            ? AstralPalette.PlayerAccent
            : AstralPalette.EnemyAccent;
        ApplyDossierChrome(teamStripColor);

        // Header: Inset Portrait + Mono Eyebrow + Chakra Petch Name
        var titleRow = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        titleRow.AddThemeConstantOverride("separation", 10);
        _contentBox.AddChild(titleRow);

        Texture2D? portrait = ArtRegistry.GetUnitPortrait(unit.Profile.DefId);
        if (portrait is not null)
        {
            var portraitFrame = new PanelContainer
            {
                CustomMinimumSize = new Vector2(46, 46),
                SizeFlagsVertical = SizeFlags.ShrinkCenter,
                MouseFilter = MouseFilterEnum.Ignore
            };
            StyleBoxFlat frameStyle = AstralUiKit.MakeInsetTrayStyle(AstralPalette.Hairline, cornerRadius: 2);
            frameStyle.ContentMarginLeft = 1.0f;
            frameStyle.ContentMarginRight = 1.0f;
            frameStyle.ContentMarginTop = 1.0f;
            frameStyle.ContentMarginBottom = 1.0f;
            portraitFrame.AddThemeStyleboxOverride("panel", frameStyle);
            titleRow.AddChild(portraitFrame);

            portraitFrame.AddChild(new TextureRect
            {
                Texture = portrait,
                ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
                MouseFilter = MouseFilterEnum.Ignore
            });
        }

        var headerCol = new VBoxContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ShrinkCenter,
            MouseFilter = MouseFilterEnum.Ignore
        };
        headerCol.AddThemeConstantOverride("separation", 2);
        titleRow.AddChild(headerCol);

        string factionTag = unit.Profile.UnitClass == UnitClass.Boss
            ? "BOSS"
            : unit.Faction == Faction.Player ? "ALLY" : "HOSTILE";
        string tierRoman = unit.Loadout.Tier switch
        {
            1 => "T1",
            2 => "T2",
            3 => "T3",
            4 => "T4",
            _ => $"T{unit.Loadout.Tier}"
        };
        string eyebrowText = $"{factionTag} · {tierRoman} · {FormatArchetype(unit.Profile.MovementArchetype).ToUpperInvariant()}";
        var eyebrowLabel = MakeMonoLabel(eyebrowText, 9, teamStripColor.Lerp(AstralPalette.TextSecondary, 0.35f), bold: true, letterSpacing: 1);
        headerCol.AddChild(eyebrowLabel);

        var nameLabel = MakeDisplayLabel(unit.Profile.Name, 15, AstralPalette.TextPrimary, bold: false);
        nameLabel.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        nameLabel.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        headerCol.AddChild(nameLabel);

        // Micro-tags: Class / Hero / Archetype / Targeting / Traits / Special flags
        var tagRow = new HFlowContainer { MouseFilter = MouseFilterEnum.Pass };
        tagRow.AddThemeConstantOverride("h_separation", 4);
        tagRow.AddThemeConstantOverride("v_separation", 4);
        _contentBox.AddChild(tagRow);

        if (unit.Profile.IsLegendaryHero)
        {
            tagRow.AddChild(MakeClickableKeywordBadge("HERO", AstralPalette.AccentBrass, "legendary_hero"));
        }

        (string tierBadgeText, Color tierBadgeColor) = unit.Loadout.Tier switch
        {
            >= 3 => ("★★★ APEX", AstralPalette.TierApexGold),
            2 => ("★★ VETERAN", AstralPalette.ForgeMoltenGold),
            _ => ("★ TIER 1", AstralPalette.TextSecondary)
        };
        tagRow.AddChild(MakeClickableKeywordBadge(tierBadgeText, tierBadgeColor, "ascension"));

        tagRow.AddChild(MakeMicroTag(unit.Profile.UnitClass.ToString().ToUpperInvariant(), AstralPalette.TextMuted));
        tagRow.AddChild(MakeClickableKeywordBadge(
            FormatArchetype(unit.Profile.MovementArchetype).ToUpperInvariant(),
            AstralPalette.PlayerAccent,
            ResolveArchetypeGlossaryId(unit.Profile.MovementArchetype)));

        if (def.Reforming)
        {
            tagRow.AddChild(MakeClickableKeywordBadge("REFORMING", AstralPalette.HpGreen, "reforming"));
        }

        if (unit.Stats.ThornsDamage > 0)
        {
            tagRow.AddChild(MakeClickableKeywordBadge($"THORNS {unit.Stats.ThornsDamage}", AstralPalette.FluxViolet, "thorns"));
        }

        if (unit.Condition.IsFrozen)
        {
            tagRow.AddChild(MakeClickableKeywordBadge("FROZEN", AstralPalette.ShieldCyan, "freeze"));
        }

        AddTraitBadges(unit.Profile.Traits);

        var targetLabel = MakeMonoLabel(
            $"TARGET: {FormatTargeting(unit.Profile.TargetingPriority).ToUpperInvariant()}",
            10,
            AstralPalette.TextDim,
            bold: false);
        _contentBox.AddChild(targetLabel);

        _contentBox.AddChild(MakeHairlineRule());

        // Vitals: restrained sage HP, frosted steel Shield, slate cobalt Mana
        _contentBox.AddChild(MakeVitalBar("HP", $"{unit.Condition.CurrentHp} / {unit.Stats.MaxHp}", unit.Condition.CurrentHp, Math.Max(1, unit.Stats.MaxHp), AstralPalette.HpGreen));

        if (unit.Condition.Shield > 0)
        {
            _contentBox.AddChild(MakeVitalBar("SHD", $"{unit.Condition.Shield}", unit.Condition.Shield, Math.Max(unit.Stats.MaxHp, unit.Condition.Shield), AstralPalette.ShieldCyan));
        }

        if (unit.Stats.MaxMana > 0)
        {
            _contentBox.AddChild(MakeVitalBar("MANA", $"{(int)Math.Floor(unit.Condition.Mana)} / {unit.Stats.MaxMana}", unit.Condition.Mana, unit.Stats.MaxMana, AstralPalette.ManaBlue));
        }
        else
        {
            _contentBox.AddChild(MakeMonoLabel("MANA: PASSIVE", 10, AstralPalette.TextDim, bold: false));
        }

        // Tabular IBM Plex Mono Stat Grid inside recessed AstralUiKit.MakeInsetTrayStyle() cells
        // Uses live ATK, FLX, ARM from UnitSnapshot so Armament/Forge/Kinetic buffs show immediately.
        UnitStats baselineStats = ComputeTierStats(def.BaseStats, unit.Loadout.Tier);
        int liveAtk = unit.Stats.Attack;
        int liveFlx = unit.Stats.Flux;
        int liveArm = unit.Stats.Armor;
        int liveRng = baselineStats.Range;
        double liveHst = baselineStats.Haste;
        if (_catalog is not null && unit.Loadout.AttachedAugments.Count > 0)
        {
            for (int i = 0; i < unit.Loadout.AttachedAugments.Count; i++)
            {
                if (_catalog.Augments.TryGetValue(unit.Loadout.AttachedAugments[i], out TriggerDefinition? aug))
                {
                    liveRng = Math.Max(0, liveRng + aug.BonusRange);
                    if (liveHst > 0.0 && Math.Abs(aug.BonusHaste) > 1e-6)
                    {
                        liveHst = Math.Round(Math.Max(0.1, liveHst + aug.BonusHaste), 3);
                    }
                }
            }
        }

        var statsGrid = new GridContainer
        {
            Columns = 4,
            MouseFilter = MouseFilterEnum.Ignore,
            SizeFlagsHorizontal = SizeFlags.ExpandFill
        };
        statsGrid.AddThemeConstantOverride("h_separation", 4);
        statsGrid.AddThemeConstantOverride("v_separation", 4);
        _contentBox.AddChild(statsGrid);

        statsGrid.AddChild(MakeStatCell("HP", unit.Condition.CurrentHp.ToString(CultureInfo.InvariantCulture), AstralPalette.HpGreen));
        statsGrid.AddChild(MakeStatCell("SHD", unit.Condition.Shield.ToString(CultureInfo.InvariantCulture), unit.Condition.Shield > 0 ? AstralPalette.ShieldCyan : AstralPalette.TextDim));
        statsGrid.AddChild(MakeStatCell(
            "ATK",
            liveAtk.ToString(CultureInfo.InvariantCulture),
            liveAtk > baselineStats.Attack ? AstralPalette.ForgeMoltenGold : AstralPalette.TextPrimary));
        statsGrid.AddChild(MakeStatCell(
            "FLX",
            liveFlx.ToString(CultureInfo.InvariantCulture),
            liveFlx > baselineStats.Flux ? AstralPalette.EclipseViolet : AstralPalette.FluxViolet));
        statsGrid.AddChild(MakeStatCell(
            "ARM",
            liveArm.ToString(CultureInfo.InvariantCulture),
            liveArm > baselineStats.Armor ? AstralPalette.ArmamentArmor : AstralPalette.AccentBrass));
        statsGrid.AddChild(MakeStatCell(
            "RNG",
            liveRng.ToString(CultureInfo.InvariantCulture),
            liveRng > baselineStats.Range ? AstralPalette.ForgeMoltenGold : AstralPalette.TextPrimary));
        statsGrid.AddChild(MakeStatCell(
            "HST",
            liveHst.ToString("0.0#", CultureInfo.InvariantCulture),
            liveHst > baselineStats.Haste + 1e-6 ? AstralPalette.ForgeMoltenGold : AstralPalette.PlayerAccent));

        // Unit Ascension Status (Tier 2+ unlocked bonus or next Tier preview)
        AddAscensionSection(unit, def);

        // Active Ability
        if (def.ActiveAbility is not null)
        {
            _contentBox.AddChild(MakeSubCard(
                $"ACTIVE · {def.ActiveAbility.Name}",
                def.ActiveAbility.Description,
                AstralPalette.ManaBlue));
        }

        // Innate Triggers
        if (def.InnateTriggers is { Count: > 0 })
        {
            for (int i = 0; i < def.InnateTriggers.Count; i++)
            {
                TriggerDefinition trig = def.InnateTriggers[i];
                _contentBox.AddChild(MakeSubCard(
                    $"INNATE · {trig.Name}",
                    trig.Description,
                    AstralPalette.AccentBrass));
            }
        }

        // Active Statuses
        if (unit.Condition.Statuses.Count > 0)
        {
            var statusHeader = MakeMonoLabel("STATUSES", 9, AstralPalette.TextDim, bold: true, letterSpacing: 1);
            _contentBox.AddChild(statusHeader);

            var statusFlow = new HFlowContainer { MouseFilter = MouseFilterEnum.Pass };
            statusFlow.AddThemeConstantOverride("h_separation", 4);
            statusFlow.AddThemeConstantOverride("v_separation", 4);
            _contentBox.AddChild(statusFlow);

            foreach (KeyValuePair<StatusType, int> kv in unit.Condition.Statuses.OrderBy(k => k.Key))
            {
                if (kv.Value <= 0)
                {
                    continue;
                }

                string badgeText = $"{AstralPalette.ShortStatusLabel(kv.Key)} {kv.Value}";
                statusFlow.AddChild(MakeClickableKeywordBadge(
                    badgeText,
                    AstralPalette.ForStatus(kv.Key),
                    ResolveStatusGlossaryId(kv.Key)));
            }
        }

        // Attached Armaments & Augments
        if (unit.Loadout.AttachedAugments.Count > 0)
        {
            _contentBox.AddChild(MakeMonoLabel("ARMAMENTS & AUGMENTS", 9, AstralPalette.TextDim, bold: true, letterSpacing: 1));
            for (int i = 0; i < unit.Loadout.AttachedAugments.Count; i++)
            {
                AugmentDefId augId = unit.Loadout.AttachedAugments[i];
                if (_catalog is not null && _catalog.Augments.TryGetValue(augId, out TriggerDefinition? augDef))
                {
                    string slotCategory = string.IsNullOrWhiteSpace(augDef.SlotCategory)
                        ? "AUGMENT"
                        : augDef.SlotCategory.Trim().ToUpperInvariant();
                    Color slotColor = AstralPalette.ForArmamentCategory(augDef.SlotCategory);
                    string? statBonuses = FormatTriggerStatBonuses(augDef);
                    _contentBox.AddChild(MakeArmamentSubCard(slotCategory, augDef.Name, statBonuses, augDef.Description, slotColor));
                }
                else
                {
                    _contentBox.AddChild(MakeArmamentSubCard(
                        "AUGMENT",
                        FormatIdAsTitle(augId.Value),
                        null,
                        "Attached tactical augment.",
                        AstralPalette.ForCardType(CardType.Augment)));
                }
            }
        }

        // Equipped Cybernetic Gear
        AddEquippedGearSection(unit.Loadout.EquippedItemIds);
    }

    public void ShowCard(CardSnapshot card)
    {
        ArgumentNullException.ThrowIfNull(card);

        _pendingCard = card;
        _pendingUnit = null;

        if (!_uiBuilt || _contentBox is null)
        {
            return;
        }

        ClearContentBox();

        bool hasArmamentCategory = card.Profile.CardType == CardType.Augment &&
                                   !string.IsNullOrWhiteSpace(card.Payload.AugmentSlotCategory);
        Color typeColor = AstralPalette.ForCardType(card.Profile.CardType, card.Payload.AugmentSlotCategory);
        ApplyDossierChrome(typeColor);

        // Header: Cost square + optional ★ Star cost + Mono eyebrow + Chakra Petch name
        var titleRow = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        titleRow.AddThemeConstantOverride("separation", 6);
        _contentBox.AddChild(titleRow);

        var costPanel = new PanelContainer
        {
            CustomMinimumSize = new Vector2(26, 26),
            SizeFlagsVertical = SizeFlags.ShrinkCenter,
            MouseFilter = MouseFilterEnum.Ignore
        };
        StyleBoxFlat costStyle = AstralUiKit.MakeTacticalPanel(AstralPalette.AccentBrass, AstralPalette.AccentBrass, cornerRadius: 2, borderWidth: 0, shadowSize: 0);
        costStyle.ContentMarginLeft = 4.0f;
        costStyle.ContentMarginRight = 4.0f;
        costStyle.ContentMarginTop = 0.0f;
        costStyle.ContentMarginBottom = 0.0f;
        costPanel.AddThemeStyleboxOverride("panel", costStyle);
        titleRow.AddChild(costPanel);

        string costText = card.Cost.IsXCost
            ? (card.Loadout.UpgradeLevel > 0 ? $"X+{card.Loadout.UpgradeLevel}" : "X")
            : card.Cost.EffectiveCost.ToString(CultureInfo.InvariantCulture);
        var costLbl = MakeMonoLabel(costText, 13, AstralPalette.TextOnBrass, bold: true);
        costLbl.HorizontalAlignment = HorizontalAlignment.Center;
        costLbl.VerticalAlignment = VerticalAlignment.Center;
        costPanel.AddChild(costLbl);

        if (card.Cost.StarCost > 0)
        {
            var starPanel = new PanelContainer
            {
                CustomMinimumSize = new Vector2(30, 26),
                SizeFlagsVertical = SizeFlags.ShrinkCenter,
                MouseFilter = MouseFilterEnum.Ignore
            };
            StyleBoxFlat starStyle = AstralUiKit.MakeTacticalPanel(
                new Color(0.18f, 0.13f, 0.04f, 0.96f),
                AstralPalette.ForgeMoltenGold,
                cornerRadius: 2,
                borderWidth: 1,
                shadowSize: 0);
            starStyle.ContentMarginLeft = 4.0f;
            starStyle.ContentMarginRight = 4.0f;
            starStyle.ContentMarginTop = 0.0f;
            starStyle.ContentMarginBottom = 0.0f;
            starPanel.AddThemeStyleboxOverride("panel", starStyle);
            titleRow.AddChild(starPanel);

            var starLbl = MakeMonoLabel($"★{card.Cost.StarCost}", 11, AstralPalette.ForgeMoltenGold, bold: true);
            starLbl.HorizontalAlignment = HorizontalAlignment.Center;
            starLbl.VerticalAlignment = VerticalAlignment.Center;
            starPanel.AddChild(starLbl);
        }

        var titleCol = new VBoxContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ShrinkCenter,
            MouseFilter = MouseFilterEnum.Ignore
        };
        titleCol.AddThemeConstantOverride("separation", 1);
        titleRow.AddChild(titleCol);

        string baseTypeLabel = hasArmamentCategory
            ? $"ARMAMENT · {card.Payload.AugmentSlotCategory!.Trim().ToUpperInvariant()}"
            : card.Profile.CardType.ToString().ToUpperInvariant();
        string eyebrow = card.Payload.IsLegendaryHero
            ? $"{baseTypeLabel} · HERO"
            : baseTypeLabel;
        titleCol.AddChild(MakeMonoLabel(eyebrow, 9, typeColor.Lerp(AstralPalette.TextSecondary, 0.25f), bold: true, letterSpacing: 1));

        var nameLabel = MakeDisplayLabel(
            card.Loadout.UpgradeLevel > 0 ? $"{card.Profile.Name} +{card.Loadout.UpgradeLevel}" : card.Profile.Name,
            15,
            AstralPalette.TextPrimary,
            bold: false);
        nameLabel.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        nameLabel.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        titleCol.AddChild(nameLabel);

        if (card.Payload.DeployUnitDefId.HasValue)
        {
            Texture2D? cardPortrait = ArtRegistry.GetUnitPortrait(card.Payload.DeployUnitDefId.Value);
            if (cardPortrait is not null)
            {
                var portraitFrame = new PanelContainer
                {
                    MouseFilter = MouseFilterEnum.Ignore
                };
                StyleBoxFlat frameStyle = AstralUiKit.MakeInsetTrayStyle(AstralPalette.Hairline, cornerRadius: 2);
                frameStyle.ContentMarginLeft = 1.0f;
                frameStyle.ContentMarginRight = 1.0f;
                frameStyle.ContentMarginTop = 1.0f;
                frameStyle.ContentMarginBottom = 1.0f;
                portraitFrame.AddThemeStyleboxOverride("panel", frameStyle);
                _contentBox.AddChild(portraitFrame);

                portraitFrame.AddChild(new TextureRect
                {
                    Texture = cardPortrait,
                    CustomMinimumSize = new Vector2(0, 88),
                    ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                    StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
                    MouseFilter = MouseFilterEnum.Ignore
                });
            }
        }

        // Micro-tags
        var tagRow = new HFlowContainer { MouseFilter = MouseFilterEnum.Pass };
        tagRow.AddThemeConstantOverride("h_separation", 4);
        tagRow.AddThemeConstantOverride("v_separation", 4);
        _contentBox.AddChild(tagRow);

        if (card.Payload.IsLegendaryHero)
        {
            tagRow.AddChild(MakeClickableKeywordBadge("HERO · ONCE", AstralPalette.AccentBrass, "legendary_hero"));
        }

        if (hasArmamentCategory)
        {
            string slotTag = card.Payload.AugmentSlotCategory!.Trim().ToUpperInvariant();
            string slotGlossary = ResolveArmamentSlotGlossaryId(card.Payload.AugmentSlotCategory);
            tagRow.AddChild(MakeClickableKeywordBadge(slotTag, typeColor, slotGlossary));
        }

        if (card.Payload.StarsGranted > 0)
        {
            tagRow.AddChild(MakeClickableKeywordBadge($"+★{card.Payload.StarsGranted} STARS", AstralPalette.ForgeMoltenGold, "stars"));
        }

        tagRow.AddChild(MakeMicroTag(FormatTargetRule(card.Profile.TargetRule).ToUpperInvariant(), AstralPalette.TextMuted));
        if (card.IsFractured)
        {
            tagRow.AddChild(MakeClickableKeywordBadge("FRACTURED", AstralPalette.EnemyAccent, "fracture"));
        }

        if (card.Payload.DeployUnitDefId.HasValue &&
            _catalog is not null &&
            _catalog.Units.TryGetValue(card.Payload.DeployUnitDefId.Value, out UnitDefinition? uDef) &&
            uDef.Traits is { Count: > 0 })
        {
            AddTraitBadges(uDef.Traits);
        }

        if (!string.IsNullOrWhiteSpace(card.Loadout.EnchantmentName))
        {
            string enchDesc = card.Loadout.EnchantmentId.HasValue && _catalog is not null &&
                              _catalog.Enchantments.TryGetValue(card.Loadout.EnchantmentId.Value, out var enchDef)
                ? enchDef.Description
                : "Forge-enchanted unit chassis.";
            _contentBox.AddChild(MakeSubCard($"ENCHANT · {card.Loadout.EnchantmentName}", enchDesc, AstralPalette.FluxViolet));
        }

        _contentBox.AddChild(MakeHairlineRule());

        // Card Description (clickable glossary links)
        var descRich = new GlossaryRichText
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill
        };
        descRich.SetGlossaryText(card.Profile.Description, 12, AstralPalette.TextSecondary);
        _contentBox.AddChild(descRich);

        // Equipped Cybernetic Gear
        AddEquippedGearSection(card.Loadout.EquippedItemIds);

        // Understated Clickable Keyword Micro-Tags
        string keywordSource = card.IsFractured
            ? $"{card.Profile.Name}\n{card.Profile.Description}\nFractured"
            : $"{card.Profile.Name}\n{card.Profile.Description}";
        IReadOnlyList<(string Keyword, string Explanation)> keywords = KeywordGlossary.ExtractKeywords(keywordSource);

        if (keywords.Count > 0)
        {
            _contentBox.AddChild(MakeHairlineRule());
            _contentBox.AddChild(MakeMonoLabel("CODEX KEYWORDS", 9, AstralPalette.TextDim, bold: true, letterSpacing: 1));

            var keywordFlow = new HFlowContainer { MouseFilter = MouseFilterEnum.Pass };
            keywordFlow.AddThemeConstantOverride("h_separation", 4);
            keywordFlow.AddThemeConstantOverride("v_separation", 4);
            _contentBox.AddChild(keywordFlow);

            for (int i = 0; i < keywords.Count; i++)
            {
                string keywordTitle = keywords[i].Keyword;
                GlossaryEntry? entry = KeywordGlossary.FindById(keywordTitle);
                if (entry is not null)
                {
                    keywordFlow.AddChild(MakeClickableKeywordBadge(entry.Title.ToUpperInvariant(), entry.Accent, entry.Id));
                }
            }
        }
    }

    public void Clear()
    {
        _pendingUnit = null;
        _pendingCard = null;

        if (!_uiBuilt || _contentBox is null)
        {
            return;
        }

        ClearContentBox();
        ApplyDossierChrome(AstralPalette.HairlineStrong);

        _contentBox.AddChild(MakeMonoLabel("TACTICAL DOSSIER", 10, AstralPalette.TextDim, bold: true, letterSpacing: 2));
        var hint = MakeBodyLabel(
            "Hover any unit on the hex battlefield or card in hand to inspect combat telemetry and keywords.",
            11,
            AstralPalette.TextSecondary);
        hint.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        _contentBox.AddChild(hint);
    }

    private void BuildUiIfNeeded()
    {
        if (_uiBuilt)
        {
            return;
        }

        _uiBuilt = true;

        var outerVBox = new VBoxContainer
        {
            MouseFilter = MouseFilterEnum.Pass,
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        outerVBox.AddThemeConstantOverride("separation", 0);
        AddChild(outerVBox);

        _topStrip = AstralUiKit.CreateAccentStrip(AstralPalette.HairlineStrong, thickness: 2.0f);
        outerVBox.AddChild(_topStrip);

        var margin = new MarginContainer
        {
            MouseFilter = MouseFilterEnum.Pass,
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        margin.AddThemeConstantOverride("margin_left", 12);
        margin.AddThemeConstantOverride("margin_right", 12);
        margin.AddThemeConstantOverride("margin_top", 10);
        margin.AddThemeConstantOverride("margin_bottom", 10);
        outerVBox.AddChild(margin);

        var scroll = new ScrollContainer
        {
            MouseFilter = MouseFilterEnum.Pass,
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        margin.AddChild(scroll);

        _contentBox = new VBoxContainer
        {
            MouseFilter = MouseFilterEnum.Pass,
            SizeFlagsHorizontal = SizeFlags.ExpandFill
        };
        _contentBox.AddThemeConstantOverride("separation", 7);
        scroll.AddChild(_contentBox);
    }

    private void ClearContentBox()
    {
        if (_contentBox is null)
        {
            return;
        }

        foreach (Node child in _contentBox.GetChildren())
        {
            _contentBox.RemoveChild(child);
            child.QueueFree();
        }
    }

    private void ApplyDossierChrome(Color topStripColor)
    {
        var bg = new Color(
            AstralPalette.SurfaceBase.R,
            AstralPalette.SurfaceBase.G,
            AstralPalette.SurfaceBase.B,
            0.94f);
        StyleBoxFlat style = AstralUiKit.MakeTacticalPanel(
            bg,
            AstralPalette.Hairline,
            cornerRadius: 3,
            borderWidth: 1,
            shadowSize: 10);
        style.ContentMarginLeft = 1.0f;
        style.ContentMarginRight = 1.0f;
        style.ContentMarginTop = 1.0f;
        style.ContentMarginBottom = 1.0f;
        AddThemeStyleboxOverride("panel", style);

        if (_topStrip is not null)
        {
            _topStrip.Color = topStripColor;
        }
    }

    private void AddTraitBadges(IReadOnlyList<UnitTrait>? traits)
    {
        if (_contentBox is null || traits is null || traits.Count == 0)
        {
            return;
        }

        var traitFlow = new HFlowContainer { MouseFilter = MouseFilterEnum.Pass };
        traitFlow.AddThemeConstantOverride("h_separation", 4);
        traitFlow.AddThemeConstantOverride("v_separation", 4);
        _contentBox.AddChild(traitFlow);

        for (int i = 0; i < traits.Count; i++)
        {
            UnitTrait trait = traits[i];
            traitFlow.AddChild(MakeClickableKeywordBadge(
                trait.ToString().ToUpperInvariant(),
                AstralPalette.ForTrait(trait),
                ResolveTraitGlossaryId(trait)));
        }
    }

    private void AddEquippedGearSection(IReadOnlyList<ItemDefId> itemIds)
    {
        if (_contentBox is null || itemIds.Count == 0)
        {
            return;
        }

        _contentBox.AddChild(MakeMonoLabel("CYBERNETIC GEAR", 9, AstralPalette.TextDim, bold: true, letterSpacing: 1));
        for (int i = 0; i < itemIds.Count; i++)
        {
            ItemDefId itemId = itemIds[i];
            if (_catalog is not null && _catalog.Items.TryGetValue(itemId, out ItemDefinition? itemDef))
            {
                _contentBox.AddChild(MakeSubCard(
                    $"{itemDef.Name} · {itemDef.Rarity.ToString().ToUpperInvariant()}",
                    itemDef.Description,
                    AstralUiKit.ForItemRarity(itemDef.Rarity)));
            }
            else
            {
                _contentBox.AddChild(MakeSubCard(
                    FormatIdAsTitle(itemId.Value),
                    "Equipped cybernetic gear.",
                    AstralPalette.AccentBrass));
            }
        }
    }

    private static UnitStats ComputeTierStats(UnitStats baseStats, int tier)
    {
        UnitStats current = baseStats;
        for (int t = 1; t < tier; t++)
        {
            current = current.WithPromotionBonus();
        }

        return current;
    }

    private static Label MakeDisplayLabel(string text, int fontSize, Color color, bool bold = false)
    {
        var label = new Label
        {
            Text = text,
            MouseFilter = MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleDisplayLabel(label, fontSize, color, bold, letterSpacing: 0);
        return label;
    }

    private static Label MakeMonoLabel(
        string text,
        int fontSize,
        Color color,
        bool bold = false,
        int letterSpacing = 0,
        HorizontalAlignment align = HorizontalAlignment.Left)
    {
        var label = new Label
        {
            Text = text,
            MouseFilter = MouseFilterEnum.Ignore,
            HorizontalAlignment = align
        };
        AstralUiKit.StyleMonoLabel(label, fontSize, color, bold, letterSpacing);
        return label;
    }

    private static Label MakeBodyLabel(string text, int fontSize, Color color, bool semiBold = false)
    {
        var label = new Label
        {
            Text = text,
            MouseFilter = MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleBodyLabel(label, fontSize, color, semiBold);
        return label;
    }

    private static ColorRect MakeHairlineRule()
    {
        return new ColorRect
        {
            MouseFilter = MouseFilterEnum.Ignore,
            CustomMinimumSize = new Vector2(0, 1.0f),
            Color = AstralPalette.Hairline
        };
    }

    private static Button MakeClickableKeywordBadge(string text, Color accent, string glossaryId)
    {
        GlossaryEntry? entry = KeywordGlossary.FindById(glossaryId);
        var btn = new Button
        {
            Text = text,
            FocusMode = FocusModeEnum.None,
            SizeFlagsVertical = SizeFlags.ShrinkCenter,
            MouseDefaultCursorShape = CursorShape.PointingHand,
            TooltipText = entry is not null
                ? $"{entry.Title} — Click to open Codex"
                : "Click to open Codex"
        };

        StyleBoxFlat normal = AstralUiKit.MakePillStyle(accent, bgAlpha: 0.14f, cornerRadius: 2);
        normal.ContentMarginLeft = 6;
        normal.ContentMarginRight = 6;
        normal.ContentMarginTop = 2;
        normal.ContentMarginBottom = 2;

        StyleBoxFlat hover = AstralUiKit.MakePillStyle(accent, bgAlpha: 0.30f, cornerRadius: 2);
        hover.BorderColor = AstralPalette.HairlineStrong;
        hover.BgColor = AstralPalette.SurfaceHover;
        hover.ContentMarginLeft = 6;
        hover.ContentMarginRight = 6;
        hover.ContentMarginTop = 2;
        hover.ContentMarginBottom = 2;

        StyleBoxFlat pressed = AstralUiKit.MakePillStyle(accent, bgAlpha: 0.42f, cornerRadius: 2);
        pressed.ContentMarginLeft = 6;
        pressed.ContentMarginRight = 6;
        pressed.ContentMarginTop = 2;
        pressed.ContentMarginBottom = 2;

        btn.AddThemeStyleboxOverride("normal", normal);
        btn.AddThemeStyleboxOverride("hover", hover);
        btn.AddThemeStyleboxOverride("pressed", pressed);
        btn.AddThemeStyleboxOverride("focus", normal);

        Font? monoFont = ArtRegistry.MonoBoldFont ?? ArtRegistry.MonoFont;
        if (monoFont is not null)
        {
            btn.AddThemeFontOverride("font", new FontVariation { BaseFont = monoFont, SpacingGlyph = 1 });
        }
        btn.AddThemeFontSizeOverride("font_size", 9);
        btn.AddThemeColorOverride("font_color", accent.Lerp(AstralPalette.TextPrimary, 0.45f));
        btn.AddThemeColorOverride("font_hover_color", AstralPalette.TextPrimary);
        btn.AddThemeColorOverride("font_pressed_color", AstralPalette.AccentBrass);
        btn.Pressed += () => GlossaryHub.Open(glossaryId);
        return btn;
    }

    private void AddAscensionSection(UnitSnapshot unit, UnitDefinition def)
    {
        if (_contentBox is null)
        {
            return;
        }

        if (unit.Loadout.Tier >= 2)
        {
            string? unlocked = !string.IsNullOrWhiteSpace(unit.Loadout.UnlockedTierSummary)
                ? unit.Loadout.UnlockedTierSummary
                : unit.Loadout.Tier >= 3 && !string.IsNullOrWhiteSpace(def.Tier3BonusSummary)
                    ? def.Tier3BonusSummary
                    : def.Tier2BonusSummary;

            string title = unit.Loadout.Tier >= 3 ? "★★★ APEX ASCENSION" : "★★ VETERAN ASCENSION";
            Color accent = unit.Loadout.Tier >= 3 ? AstralPalette.TierApexGold : AstralPalette.ForgeMoltenGold;

            if (!string.IsNullOrWhiteSpace(unlocked))
            {
                string body = unit.Loadout.Tier == 2 && !string.IsNullOrWhiteSpace(def.Tier3BonusSummary)
                    ? $"{unlocked}\nNext (★★★ Apex): {def.Tier3BonusSummary}"
                    : unlocked;
                _contentBox.AddChild(MakeSubCard(title, body, accent));
            }
            else if (unit.Loadout.Tier == 2 && !string.IsNullOrWhiteSpace(def.Tier3BonusSummary))
            {
                _contentBox.AddChild(MakeSubCard("NEXT ASCENSION · ★★★ APEX", def.Tier3BonusSummary, AstralPalette.TierApexGold));
            }

            return;
        }

        // Tier 1 unit: show next Tier Ascension preview if defined on the unit
        List<string> previewLines = [];
        if (!string.IsNullOrWhiteSpace(def.Tier2BonusSummary))
        {
            previewLines.Add($"★★ Veteran: {def.Tier2BonusSummary}");
        }
        if (!string.IsNullOrWhiteSpace(def.Tier3BonusSummary))
        {
            previewLines.Add($"★★★ Apex: {def.Tier3BonusSummary}");
        }

        if (previewLines.Count > 0)
        {
            _contentBox.AddChild(MakeSubCard(
                "ASCENSION PREVIEW",
                string.Join("\n", previewLines),
                AstralPalette.TextSecondary));
        }
    }

    private static PanelContainer MakeArmamentSubCard(
        string slotCategory,
        string name,
        string? statBonuses,
        string description,
        Color accent)
    {
        var panel = new PanelContainer
        {
            MouseFilter = MouseFilterEnum.Pass
        };
        StyleBoxFlat style = AstralUiKit.MakeInsetTrayStyle(AstralPalette.Hairline, cornerRadius: 2);
        style.BorderWidthLeft = 2;
        style.BorderColor = new Color(
            Mathf.Lerp(AstralPalette.Hairline.R, accent.R, 0.65f),
            Mathf.Lerp(AstralPalette.Hairline.G, accent.G, 0.65f),
            Mathf.Lerp(AstralPalette.Hairline.B, accent.B, 0.65f),
            0.94f);
        panel.AddThemeStyleboxOverride("panel", style);

        var margin = new MarginContainer { MouseFilter = MouseFilterEnum.Pass };
        margin.AddThemeConstantOverride("margin_left", 8);
        margin.AddThemeConstantOverride("margin_right", 8);
        margin.AddThemeConstantOverride("margin_top", 5);
        margin.AddThemeConstantOverride("margin_bottom", 5);
        panel.AddChild(margin);

        var vbox = new VBoxContainer { MouseFilter = MouseFilterEnum.Pass };
        vbox.AddThemeConstantOverride("separation", 3);
        margin.AddChild(vbox);

        var headerRow = new HBoxContainer { MouseFilter = MouseFilterEnum.Pass };
        headerRow.AddThemeConstantOverride("separation", 5);
        vbox.AddChild(headerRow);

        string slotGlossary = ResolveArmamentSlotGlossaryId(slotCategory);
        headerRow.AddChild(MakeClickableKeywordBadge($"[{slotCategory}]", accent, slotGlossary));

        Color mutedTitle = accent.Lerp(AstralPalette.TextPrimary, 0.45f);
        var titleLabel = MakeMonoLabel(name.ToUpperInvariant(), 10, mutedTitle, bold: true);
        titleLabel.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        titleLabel.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        headerRow.AddChild(titleLabel);

        if (!string.IsNullOrWhiteSpace(statBonuses))
        {
            var bonusLabel = MakeMonoLabel(statBonuses, 9, AstralPalette.ForgeMoltenGold, bold: true);
            bonusLabel.AutowrapMode = TextServer.AutowrapMode.WordSmart;
            vbox.AddChild(bonusLabel);
        }

        if (!string.IsNullOrWhiteSpace(description))
        {
            var bodyRich = new GlossaryRichText
            {
                SizeFlagsHorizontal = SizeFlags.ExpandFill
            };
            bodyRich.SetGlossaryText(description, 11, AstralPalette.TextSecondary);
            vbox.AddChild(bodyRich);
        }

        return panel;
    }

    private static string? FormatTriggerStatBonuses(TriggerDefinition trigger)
    {
        List<string> parts = [];
        if (trigger.BonusMaxHp != 0)
        {
            parts.Add($"+{trigger.BonusMaxHp} HP");
        }
        if (trigger.BonusAttack != 0)
        {
            parts.Add($"+{trigger.BonusAttack} ATK");
        }
        if (trigger.BonusFlux != 0)
        {
            parts.Add($"+{trigger.BonusFlux} FLX");
        }
        if (trigger.BonusArmor != 0)
        {
            parts.Add($"+{trigger.BonusArmor} ARM");
        }
        if (Math.Abs(trigger.BonusHaste) > 1e-6)
        {
            parts.Add($"+{trigger.BonusHaste.ToString("0.0#", CultureInfo.InvariantCulture)} HST");
        }
        if (Math.Abs(trigger.BonusLeech) > 1e-6)
        {
            int pct = (int)Math.Round(trigger.BonusLeech * 100.0);
            parts.Add($"+{pct}% LEECH");
        }
        if (trigger.BonusRange != 0)
        {
            parts.Add($"+{trigger.BonusRange} RNG");
        }
        if (trigger.BonusThorns != 0)
        {
            parts.Add($"+{trigger.BonusThorns} THORNS");
        }
        if (trigger.GrantShieldOnAttach > 0)
        {
            parts.Add($"+{trigger.GrantShieldOnAttach} SHD");
        }
        if (trigger.PromotesTargetOnAttach)
        {
            parts.Add("PROMOTES");
        }

        return parts.Count > 0 ? string.Join(" · ", parts) : null;
    }

    private static string ResolveArmamentSlotGlossaryId(string? slotCategory) => (slotCategory ?? string.Empty).Trim().ToLowerInvariant() switch
    {
        "weapon" => "weapon",
        "armor" => "armor",
        "aura" => "aura",
        _ => "augment"
    };

    private static string ResolveTraitGlossaryId(UnitTrait trait) => $"trait_{trait.ToString().ToLowerInvariant()}";

    private static string ResolveStatusGlossaryId(StatusType status) => status switch
    {
        StatusType.PlasmaBurn => "plasma_burn",
        StatusType.RiftBleed => "rift_bleed",
        StatusType.Stasis => "stasis",
        StatusType.Overload => "overload",
        StatusType.Blight => "blight",
        _ => "stasis"
    };

    private static string ResolveArchetypeGlossaryId(MovementArchetype archetype) => archetype switch
    {
        MovementArchetype.Bulwark => "bulwark",
        MovementArchetype.Vanguard => "vanguard",
        MovementArchetype.Skirmisher => "skirmisher",
        MovementArchetype.PhaseStalker => "phase_stalker",
        MovementArchetype.Anchor => "anchor",
        MovementArchetype.Swarm => "trait_swarm",
        _ => "vanguard"
    };

    private static PanelContainer MakeMicroTag(string text, Color accent) =>
        AstralUiKit.CreateBadge(text, accent, fontSize: 9);

    private static Control MakeVitalBar(string caption, string valueText, double value, double max, Color fillColor)
    {
        var box = new VBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        box.AddThemeConstantOverride("separation", 2);

        var row = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        box.AddChild(row);

        var cap = MakeMonoLabel(caption, 9, AstralPalette.TextDim, bold: true, letterSpacing: 1);
        cap.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        row.AddChild(cap);

        var valLbl = MakeMonoLabel(valueText, 11, AstralPalette.TextPrimary, bold: true, align: HorizontalAlignment.Right);
        row.AddChild(valLbl);

        var bar = new ProgressBar
        {
            MouseFilter = MouseFilterEnum.Ignore,
            MinValue = 0,
            MaxValue = Math.Max(1.0, max),
            Value = Math.Clamp(value, 0.0, Math.Max(1.0, max)),
            ShowPercentage = false,
            CustomMinimumSize = new Vector2(0, 6)
        };

        StyleBoxFlat track = AstralUiKit.MakeInsetTrayStyle(AstralPalette.Hairline, cornerRadius: 2);
        StyleBoxFlat fill = AstralUiKit.MakeTacticalPanel(fillColor, fillColor, cornerRadius: 2, borderWidth: 0, shadowSize: 0);

        bar.AddThemeStyleboxOverride("background", track);
        bar.AddThemeStyleboxOverride("fill", fill);
        box.AddChild(bar);

        return box;
    }

    private static PanelContainer MakeStatCell(string key, string value, Color valueColor)
    {
        var cell = new PanelContainer
        {
            MouseFilter = MouseFilterEnum.Ignore,
            SizeFlagsHorizontal = SizeFlags.ExpandFill
        };
        StyleBoxFlat style = AstralUiKit.MakeInsetTrayStyle(AstralPalette.Hairline, cornerRadius: 2);
        cell.AddThemeStyleboxOverride("panel", style);

        var margin = new MarginContainer { MouseFilter = MouseFilterEnum.Ignore };
        margin.AddThemeConstantOverride("margin_left", 4);
        margin.AddThemeConstantOverride("margin_right", 4);
        margin.AddThemeConstantOverride("margin_top", 3);
        margin.AddThemeConstantOverride("margin_bottom", 3);
        cell.AddChild(margin);

        var vbox = new VBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        vbox.AddThemeConstantOverride("separation", 1);
        margin.AddChild(vbox);

        vbox.AddChild(MakeMonoLabel(key, 9, AstralPalette.TextDim, bold: true, letterSpacing: 1, align: HorizontalAlignment.Center));
        vbox.AddChild(MakeMonoLabel(value, 12, valueColor, bold: true, align: HorizontalAlignment.Center));
        return cell;
    }

    private static PanelContainer MakeSubCard(string title, string body, Color accent)
    {
        var panel = new PanelContainer
        {
            MouseFilter = MouseFilterEnum.Pass
        };
        StyleBoxFlat style = AstralUiKit.MakeInsetTrayStyle(AstralPalette.Hairline, cornerRadius: 2);
        style.BorderWidthLeft = 2;
        style.BorderColor = new Color(
            Mathf.Lerp(AstralPalette.Hairline.R, accent.R, 0.55f),
            Mathf.Lerp(AstralPalette.Hairline.G, accent.G, 0.55f),
            Mathf.Lerp(AstralPalette.Hairline.B, accent.B, 0.55f),
            0.90f);
        panel.AddThemeStyleboxOverride("panel", style);

        var margin = new MarginContainer { MouseFilter = MouseFilterEnum.Pass };
        margin.AddThemeConstantOverride("margin_left", 8);
        margin.AddThemeConstantOverride("margin_right", 8);
        margin.AddThemeConstantOverride("margin_top", 5);
        margin.AddThemeConstantOverride("margin_bottom", 5);
        panel.AddChild(margin);

        var vbox = new VBoxContainer { MouseFilter = MouseFilterEnum.Pass };
        vbox.AddThemeConstantOverride("separation", 2);
        margin.AddChild(vbox);

        Color mutedTitle = accent.Lerp(AstralPalette.TextPrimary, 0.40f);
        var titleLabel = MakeMonoLabel(title.ToUpperInvariant(), 10, mutedTitle, bold: true);
        titleLabel.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        vbox.AddChild(titleLabel);

        var bodyRich = new GlossaryRichText
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill
        };
        bodyRich.SetGlossaryText(body, 11, AstralPalette.TextSecondary);
        vbox.AddChild(bodyRich);

        return panel;
    }

    private static string FormatArchetype(MovementArchetype archetype) => archetype switch
    {
        MovementArchetype.PhaseStalker => "Phase Stalker",
        _ => archetype.ToString()
    };

    private static string FormatTargeting(TargetingPriority priority) => priority switch
    {
        TargetingPriority.LowestHp => "Lowest HP",
        TargetingPriority.HighestMana => "Highest Mana",
        TargetingPriority.CommanderHunter => "Commander Hunter",
        _ => priority.ToString()
    };

    private static string FormatTargetRule(CardTargetRule rule) => rule switch
    {
        CardTargetRule.DeployOrPromoteHex => "Deploy / Promote",
        CardTargetRule.EmptyDeployHex => "Empty Deploy Hex",
        CardTargetRule.AnyAlly => "Any Ally",
        CardTargetRule.AnyEnemy => "Any Enemy",
        CardTargetRule.AnyUnit => "Any Unit",
        CardTargetRule.AnyHex => "Any Hex",
        CardTargetRule.OpenHexForCommander => "Open Hex",
        _ => "Instant"
    };

    private static string FormatIdAsTitle(string rawId)
    {
        string trimmed = rawId.StartsWith("aug_", StringComparison.OrdinalIgnoreCase)
            ? rawId[4..]
            : rawId;
        string spaced = trimmed.Replace('_', ' ');
        return CultureInfo.InvariantCulture.TextInfo.ToTitleCase(spaced);
    }
}
