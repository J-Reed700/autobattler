using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// Non-blocking tactical combat bark overlay displaying short personality lines for the active
/// Player Commander (upper-left of battlefield) and Enemy Bosses (upper-right of battlefield).
/// </summary>
public sealed partial class CommanderBarkOverlay : Control
{
    public enum BarkTrigger
    {
        BattleStart,
        BossStart,
        UnitPromoted,
        BigHit,
        CommanderDamaged,
        Victory
    }

    private const float DisplayDurationSeconds = 3.2f;
    private const float SlideInSeconds = 0.24f;
    private const float FadeOutSeconds = 0.40f;
    private const float SlideDistancePx = 28.0f;
    private const float CommanderCooldownSeconds = 6.0f;

    private const float ArenaLeftMargin = 196.0f;
    private const float ArenaRightMargin = 320.0f;
    private const float ArenaTopMargin = 64.0f;
    private const float ToastMaxWidth = 348.0f;

    private sealed class BarkSlot
    {
        public required Control AnchorRoot;
        public required PanelContainer Panel;
        public required ColorRect AccentStrip;
        public required PanelContainer PortraitFrame;
        public required TextureRect PortraitRect;
        public required Label SpeakerLabel;
        public required Label BarkLabel;
        public required bool IsRightAligned;
        public bool Active;
        public float DelayRemaining;
        public float Elapsed;
    }

    private static readonly Dictionary<string, string> CommanderSpeakerTags = new(StringComparer.OrdinalIgnoreCase)
    {
        ["commander_vaelis"] = "VAELIS",
        ["commander_ossuary"] = "KAELEN",
        ["commander_vexia"] = "VEXIA",
        ["commander_solarius"] = "SOLARIUS",
        ["commander_selene"] = "SELENE",
        ["commander_varek"] = "VAREK"
    };

    private static readonly Dictionary<string, string> CommanderDefaultFactions = new(StringComparer.OrdinalIgnoreCase)
    {
        ["commander_vaelis"] = "aegis",
        ["commander_ossuary"] = "ossuary",
        ["commander_vexia"] = "chrono",
        ["commander_solarius"] = "forge",
        ["commander_selene"] = "eclipse",
        ["commander_varek"] = "kinetic"
    };

    private static readonly Dictionary<string, Dictionary<BarkTrigger, string[]>> CommanderBarks = new(StringComparer.OrdinalIgnoreCase)
    {
        ["commander_vaelis"] = new()
        {
            [BarkTrigger.BattleStart] =
            [
                "Formation tight. Do not scratch the paint.",
                "Check your firing arcs. I will not repeat the briefing.",
                "Standard sweep. Shields up, chatter down."
            ],
            [BarkTrigger.BossStart] =
            [
                "That turret costs more than this moon. Cover it.",
                "Big target, sloppy footwork. Box it in.",
                "Heavy contact ahead. Hold the line by the numbers."
            ],
            [BarkTrigger.UnitPromoted] =
            [
                "Finally—someone promoted to competent.",
                "Field commission approved. Earn the stripes.",
                "Good. Now hold that corner like you mean it."
            ],
            [BarkTrigger.BigHit] =
            [
                "Clean shot. Log it and keep moving.",
                "Right through the seam. Textbook.",
                "That is what calibrated optics buy you."
            ],
            [BarkTrigger.CommanderDamaged] =
            [
                "Watch the flank! Who cleared that lane?",
                "Hull nick on my quarter. Tighten up.",
                "Dented my pauldrons. Unacceptable."
            ],
            [BarkTrigger.Victory] =
            [
                "Sector clear. Sweep the scrap before we move.",
                "Ahead of schedule. Barely.",
                "Acceptable work. Debrief in five."
            ]
        },
        ["commander_ossuary"] = new()
        {
            [BarkTrigger.BattleStart] =
            [
                "Lovely soil here. Shame about the tenants.",
                "Sun's out, spores out. Let's plant something.",
                "Mind your boots—the seedlings bite."
            ],
            [BarkTrigger.BossStart] =
            [
                "Oh, heavy armor. Crunchy.",
                "My, what a generous compost heap!",
                "Look at all that marrow waiting to sprout."
            ],
            [BarkTrigger.UnitPromoted] =
            [
                "Look at you—already in full bloom!",
                "Pruned, fed, and twice as hungry.",
                "Grew a fresh set of teeth overnight."
            ],
            [BarkTrigger.BigHit] =
            [
                "Feed the bloom. Nothing goes to waste.",
                "Ooh, popped right open!",
                "Fresh mulch on aisle three."
            ],
            [BarkTrigger.CommanderDamaged] =
            [
                "Careful! You'll bruise the cuttings.",
                "Rude. That took weeks to regrow.",
                "Ow—spilled my favorite spores."
            ],
            [BarkTrigger.Victory] =
            [
                "Tidy harvest. The reef thanks you.",
                "All weeded out. Smells like rain.",
                "Everything's rooted nicely. Shall we?"
            ]
        },
        ["commander_vexia"] = new()
        {
            [BarkTrigger.BattleStart] =
            [
                "Already watched this fight. You lose in six seconds.",
                "Let's skip to the part where they stop moving.",
                "Clock's running. Try to keep up."
            ],
            [BarkTrigger.BossStart] =
            [
                "Big frame, glacial windup. Boring.",
                "Killed this thing twice tomorrow. Let's make it three.",
                "Too slow to live, too stubborn to drop."
            ],
            [BarkTrigger.UnitPromoted] =
            [
                "Good. Faster cuts, shorter shift.",
                "Sharp enough now. Don't waste a tick.",
                "Finally moving at my speed."
            ],
            [BarkTrigger.BigHit] =
            [
                "Too slow. Try again last week.",
                "Stopped clock. Still dead.",
                "Right on the second."
            ],
            [BarkTrigger.CommanderDamaged] =
            [
                "Lucky graze. Won't happen next loop.",
                "That stung. Rewinding my patience.",
                "Sloppy timeline. Fixing it."
            ],
            [BarkTrigger.Victory] =
            [
                "Three seconds over par. Still counts.",
                "Done before the tea cooled.",
                "Next sector. I hate waiting."
            ]
        },
        ["commander_solarius"] = new()
        {
            [BarkTrigger.BattleStart] =
            [
                "Back to the anvil. Hit it until it shines.",
                "Stoke the bellows! Let's test fresh steel.",
                "Step up and see what real metalwork looks like."
            ],
            [BarkTrigger.BossStart] =
            [
                "Hah! Finally something heavy enough to hammer!",
                "Big slab of scrap. Let's melt it down.",
                "Heat the tongs—this one's gonna take a swing."
            ],
            [BarkTrigger.UnitPromoted] =
            [
                "Now THAT is real iron.",
                "Tempered in battle—no finer edge!",
                "Brighter, heavier, sharper. My best work yet!"
            ],
            [BarkTrigger.BigHit] =
            [
                "Pour more starlight on it!",
                "Hear that ring? Pure strike!",
                "Sparks flying—just how I like it!"
            ],
            [BarkTrigger.CommanderDamaged] =
            [
                "Hah! Barely scratched the apron!",
                "Good swing—my turn with the sledge.",
                "Hot hit! Woke my arms right up."
            ],
            [BarkTrigger.Victory] =
            [
                "Stamped, cooled, and finished.",
                "Nothing holds up to a proper hammer.",
                "Sweep the slag. We've got more to forge."
            ]
        },
        ["commander_selene"] = new()
        {
            [BarkTrigger.BattleStart] =
            [
                "Sun burns. Moon collects.",
                "Watch the tide turn. Step when I say.",
                "Two halves, one edge. Begin."
            ],
            [BarkTrigger.BossStart] =
            [
                "Wrong phase, wrong fight.",
                "Even giants cast long shadows.",
                "Daylight will crack it. Night will finish it."
            ],
            [BarkTrigger.UnitPromoted] =
            [
                "Aligned and sharpened. Hold the cycle.",
                "Light and dusk answer in step.",
                "Stronger on the turn."
            ],
            [BarkTrigger.BigHit] =
            [
                "Shadows always catch up.",
                "Caught squarely in the flare.",
                "Clean cut between light and dark."
            ],
            [BarkTrigger.CommanderDamaged] =
            [
                "A sting in the dark. Shift the veil.",
                "They reached past the guard. Close it.",
                "Let them burn their hands on the barrier."
            ],
            [BarkTrigger.Victory] =
            [
                "Cycle closed. Quiet skies ahead.",
                "The balance settles. Move on.",
                "Dusk takes the field."
            ]
        },
        ["commander_varek"] = new()
        {
            [BarkTrigger.BattleStart] =
            [
                "Wall's right behind 'em. You know what to do.",
                "Less talking, more slamming!",
                "Boots locked, thrusters hot—break the door down!"
            ],
            [BarkTrigger.BossStart] =
            [
                "Oh yeah! A wall that punches back!",
                "Bigger they are, louder the crunch!",
                "First one to dent it buys drinks!"
            ],
            [BarkTrigger.UnitPromoted] =
            [
                "Now you're built for a headbutt!",
                "Heavy metal! Put that shoulder into it!",
                "Bigger boosters, bigger bruise!"
            ],
            [BarkTrigger.BigHit] =
            [
                "BOOM! Check the dent on that one!",
                "Sent 'em into next Tuesday!",
                "Right through the floorboards!"
            ],
            [BarkTrigger.CommanderDamaged] =
            [
                "Hit me harder—I'm still awake!",
                "Ha! That all you packed?!",
                "Good shot! Now eat bumper!"
            ],
            [BarkTrigger.Victory] =
            [
                "Cleared the room! Anybody else?!",
                "Not a single wall left standing. Nice.",
                "Thrusters cooling. Who's next?"
            ]
        }
    };

    private static readonly Dictionary<string, string[]> BossTaunts = new(StringComparer.OrdinalIgnoreCase)
    {
        ["obsidian_warden"] =
        [
            "Perimeter sealed. Trespassers get ground to dust.",
            "You crossed the gate. You do not cross back.",
            "Armor locked. Come break yourselves on the hull."
        ],
        ["boss_scrapyard_sovereign"] =
        [
            "Welcome to the crusher pit. Wipe your boots on the turrets.",
            "That hull armor you're wearing? Looks like scrap metal to me.",
            "Drop chutes hot. Let's see how you dance around live rotary fire."
        ],
        ["forge_colossus"] =
        [
            "FURNACE OPEN. STEP INTO THE CRUCIBLE.",
            "Small hammers. Loud mouths. Feed the slag pit.",
            "My pistons were built to flatten better crews than yours."
        ],
        ["boss_eclipse_archon"] =
        [
            "Half sun, half razor. Pick whichever side kills you slower.",
            "Your timing's off by half a phase. Step in and burn.",
            "Light blinds. Dusk finishes. Hold still."
        ],
        ["singularity_core"] =
        [
            "Gravity bends inward. So will your line.",
            "Every fleet ends at the event horizon.",
            "Come closer. There is no escape velocity here."
        ],
        ["boss_apex_leviathan"] =
        [
            "Four hundred tons of bad intentions coming down lane two.",
            "Hope you bolted your boots to the floor.",
            "Nothing on this grid survives a full-burn hull ram."
        ]
    };

    private static readonly string[] FallbackBossTaunts =
    [
        "Target acquired. You picked the wrong sector.",
        "Stand your ground. It will not save you.",
        "Hull breach inbound. Prepare to scatter."
    ];

    private readonly Dictionary<string, int> _lineCursor = new(StringComparer.OrdinalIgnoreCase);
    private readonly Random _rng = new();

    private BarkSlot _commanderSlot = null!;
    private BarkSlot _bossSlot = null!;
    private float _commanderCooldownRemaining;
    private bool _built;

    public override void _Ready()
    {
        EnsureBuilt();
    }

    public void ResetForBattle()
    {
        EnsureBuilt();
        _commanderCooldownRemaining = 0.0f;
        HideSlot(_commanderSlot);
        HideSlot(_bossSlot);
    }

    public void TryTriggerCommanderBark(
        UnitDefId commanderUnitDefId,
        string? factionTag,
        BarkTrigger trigger,
        bool force = false)
    {
        EnsureBuilt();

        if (!force && _commanderCooldownRemaining > 0.0f)
        {
            return;
        }

        string id = commanderUnitDefId.Value;
        string? line = PickCommanderLine(id, trigger);
        if (string.IsNullOrWhiteSpace(line))
        {
            return;
        }

        string speaker = CommanderSpeakerTags.TryGetValue(id, out string? tag)
            ? tag
            : FormatFallbackSpeaker(id);
        string resolvedFaction = !string.IsNullOrWhiteSpace(factionTag)
            ? factionTag!
            : CommanderDefaultFactions.TryGetValue(id, out string? defaultTag)
                ? defaultTag
                : "aegis";
        Color accent = AstralPalette.ForFaction(resolvedFaction);

        ShowSlot(_commanderSlot, commanderUnitDefId, speaker, line, accent, delaySeconds: 0.0f);
        _commanderCooldownRemaining = CommanderCooldownSeconds;
    }

    public void ShowBossEntranceTaunt(UnitDefId bossUnitDefId, string? bossDisplayName, float delaySeconds = 0.45f)
    {
        EnsureBuilt();

        string id = bossUnitDefId.Value;
        string[] lines = BossTaunts.TryGetValue(id, out string[]? specific) && specific.Length > 0
            ? specific
            : FallbackBossTaunts;
        string line = PickCyclingLine($"boss:{id}", lines);
        string speaker = !string.IsNullOrWhiteSpace(bossDisplayName)
            ? bossDisplayName.Trim().ToUpperInvariant()
            : FormatFallbackSpeaker(id);

        ShowSlot(_bossSlot, bossUnitDefId, speaker, line, AstralPalette.EnemyAccent, delaySeconds);
    }

    public override void _Process(double delta)
    {
        if (!_built)
        {
            return;
        }

        float dt = (float)delta;
        if (_commanderCooldownRemaining > 0.0f)
        {
            _commanderCooldownRemaining = MathF.Max(0.0f, _commanderCooldownRemaining - dt);
        }

        UpdateSlot(_commanderSlot, dt);
        UpdateSlot(_bossSlot, dt);
    }

    private void EnsureBuilt()
    {
        if (_built)
        {
            return;
        }

        _built = true;
        MouseFilter = MouseFilterEnum.Ignore;
        SetAnchorsPreset(LayoutPreset.FullRect);
        ZIndex = 40;

        _commanderSlot = BuildSlot(isRightAligned: false);
        _bossSlot = BuildSlot(isRightAligned: true);
    }

    private BarkSlot BuildSlot(bool isRightAligned)
    {
        var anchorRoot = new Control
        {
            MouseFilter = MouseFilterEnum.Ignore,
            Visible = false
        };

        if (isRightAligned)
        {
            anchorRoot.AnchorLeft = 1.0f;
            anchorRoot.AnchorRight = 1.0f;
            anchorRoot.AnchorTop = 0.0f;
            anchorRoot.AnchorBottom = 0.0f;
            anchorRoot.OffsetLeft = -(ArenaRightMargin + ToastMaxWidth);
            anchorRoot.OffsetRight = -ArenaRightMargin;
            anchorRoot.OffsetTop = ArenaTopMargin;
            anchorRoot.OffsetBottom = ArenaTopMargin + 74.0f;
        }
        else
        {
            anchorRoot.AnchorLeft = 0.0f;
            anchorRoot.AnchorRight = 0.0f;
            anchorRoot.AnchorTop = 0.0f;
            anchorRoot.AnchorBottom = 0.0f;
            anchorRoot.OffsetLeft = ArenaLeftMargin;
            anchorRoot.OffsetRight = ArenaLeftMargin + ToastMaxWidth;
            anchorRoot.OffsetTop = ArenaTopMargin;
            anchorRoot.OffsetBottom = ArenaTopMargin + 74.0f;
        }

        AddChild(anchorRoot);

        var panel = new PanelContainer
        {
            MouseFilter = MouseFilterEnum.Ignore,
            CustomMinimumSize = new Vector2(260.0f, 62.0f)
        };
        panel.SetAnchorsPreset(isRightAligned ? LayoutPreset.TopRight : LayoutPreset.TopLeft);
        panel.GrowHorizontal = isRightAligned ? GrowDirection.Begin : GrowDirection.End;
        anchorRoot.AddChild(panel);

        var outerHBox = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        outerHBox.AddThemeConstantOverride("separation", 0);
        panel.AddChild(outerHBox);

        ColorRect accentStrip = AstralUiKit.CreateAccentStrip(AstralPalette.AccentBrass, thickness: 3.0f, vertical: true);

        var contentMargin = new MarginContainer
        {
            MouseFilter = MouseFilterEnum.Ignore,
            SizeFlagsHorizontal = SizeFlags.ExpandFill
        };
        contentMargin.AddThemeConstantOverride("margin_left", 9);
        contentMargin.AddThemeConstantOverride("margin_right", 11);
        contentMargin.AddThemeConstantOverride("margin_top", 7);
        contentMargin.AddThemeConstantOverride("margin_bottom", 7);

        if (isRightAligned)
        {
            outerHBox.AddChild(contentMargin);
            outerHBox.AddChild(accentStrip);
        }
        else
        {
            outerHBox.AddChild(accentStrip);
            outerHBox.AddChild(contentMargin);
        }

        var row = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        row.AddThemeConstantOverride("separation", 10);
        contentMargin.AddChild(row);

        var portraitFrame = new PanelContainer
        {
            CustomMinimumSize = new Vector2(50.0f, 50.0f),
            SizeFlagsVertical = SizeFlags.ShrinkCenter,
            MouseFilter = MouseFilterEnum.Ignore
        };
        var portraitRect = new TextureRect
        {
            CustomMinimumSize = new Vector2(48.0f, 48.0f),
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
            MouseFilter = MouseFilterEnum.Ignore
        };
        portraitFrame.AddChild(portraitRect);

        var textCol = new VBoxContainer
        {
            MouseFilter = MouseFilterEnum.Ignore,
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ShrinkCenter
        };
        textCol.AddThemeConstantOverride("separation", 2);

        var speakerLabel = new Label
        {
            Text = string.Empty,
            HorizontalAlignment = isRightAligned ? HorizontalAlignment.Right : HorizontalAlignment.Left,
            MouseFilter = MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleMonoLabel(speakerLabel, 10, AstralPalette.AccentBrass, bold: true, letterSpacing: 2);
        textCol.AddChild(speakerLabel);

        var barkLabel = new Label
        {
            Text = string.Empty,
            CustomMinimumSize = new Vector2(180.0f, 0.0f),
            HorizontalAlignment = isRightAligned ? HorizontalAlignment.Right : HorizontalAlignment.Left,
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
            MouseFilter = MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleBodyLabel(barkLabel, 12, AstralPalette.TextPrimary, semiBold: true);
        textCol.AddChild(barkLabel);

        if (isRightAligned)
        {
            row.AddChild(textCol);
            row.AddChild(portraitFrame);
        }
        else
        {
            row.AddChild(portraitFrame);
            row.AddChild(textCol);
        }

        return new BarkSlot
        {
            AnchorRoot = anchorRoot,
            Panel = panel,
            AccentStrip = accentStrip,
            PortraitFrame = portraitFrame,
            PortraitRect = portraitRect,
            SpeakerLabel = speakerLabel,
            BarkLabel = barkLabel,
            IsRightAligned = isRightAligned
        };
    }

    private static void ShowSlot(
        BarkSlot slot,
        UnitDefId portraitDefId,
        string speakerTag,
        string barkText,
        Color accent,
        float delaySeconds)
    {
        Texture2D? portrait = ArtRegistry.GetUnitPortrait(portraitDefId);
        slot.PortraitRect.Texture = portrait;
        slot.PortraitFrame.Visible = portrait is not null;

        Color bgColor = new(
            Mathf.Lerp(AstralPalette.SurfaceBase.R, accent.R, 0.06f),
            Mathf.Lerp(AstralPalette.SurfaceBase.G, accent.G, 0.06f),
            Mathf.Lerp(AstralPalette.SurfaceBase.B, accent.B, 0.06f),
            0.94f);
        Color borderColor = AstralPalette.HairlineStrong.Lerp(accent, 0.55f);

        StyleBoxFlat panelStyle = AstralUiKit.MakeTacticalPanel(
            bgColor,
            borderColor,
            cornerRadius: 3,
            borderWidth: 1,
            shadowSize: 12);
        panelStyle.ContentMarginLeft = 0.0f;
        panelStyle.ContentMarginRight = 0.0f;
        panelStyle.ContentMarginTop = 0.0f;
        panelStyle.ContentMarginBottom = 0.0f;
        slot.Panel.AddThemeStyleboxOverride("panel", panelStyle);

        StyleBoxFlat frameStyle = AstralUiKit.MakeInsetTrayStyle(accent.Lerp(AstralPalette.HairlineStrong, 0.25f), cornerRadius: 2);
        frameStyle.ContentMarginLeft = 1.0f;
        frameStyle.ContentMarginRight = 1.0f;
        frameStyle.ContentMarginTop = 1.0f;
        frameStyle.ContentMarginBottom = 1.0f;
        slot.PortraitFrame.AddThemeStyleboxOverride("panel", frameStyle);

        slot.AccentStrip.Color = accent;
        slot.SpeakerLabel.Text = speakerTag;
        slot.SpeakerLabel.AddThemeColorOverride("font_color", accent.Lerp(AstralPalette.TextPrimary, 0.18f));
        slot.BarkLabel.Text = $"\"{barkText}\"";

        slot.Active = true;
        slot.DelayRemaining = MathF.Max(0.0f, delaySeconds);
        slot.Elapsed = 0.0f;
        slot.AnchorRoot.Visible = slot.DelayRemaining <= 0.0f;
        slot.AnchorRoot.Modulate = new Color(1.0f, 1.0f, 1.0f, 0.0f);

        float startOffset = slot.IsRightAligned ? SlideDistancePx : -SlideDistancePx;
        slot.Panel.Position = new Vector2(startOffset, 0.0f);
    }

    private static void HideSlot(BarkSlot slot)
    {
        slot.Active = false;
        slot.DelayRemaining = 0.0f;
        slot.Elapsed = 0.0f;
        slot.AnchorRoot.Visible = false;
        slot.AnchorRoot.Modulate = new Color(1.0f, 1.0f, 1.0f, 0.0f);
    }

    private static void UpdateSlot(BarkSlot slot, float dt)
    {
        if (!slot.Active)
        {
            return;
        }

        if (slot.DelayRemaining > 0.0f)
        {
            slot.DelayRemaining = MathF.Max(0.0f, slot.DelayRemaining - dt);
            if (slot.DelayRemaining > 0.0f)
            {
                return;
            }

            slot.AnchorRoot.Visible = true;
        }

        slot.Elapsed += dt;
        if (slot.Elapsed >= DisplayDurationSeconds)
        {
            HideSlot(slot);
            return;
        }

        float sign = slot.IsRightAligned ? 1.0f : -1.0f;
        float alpha;
        float slideX;

        if (slot.Elapsed < SlideInSeconds)
        {
            float u = Mathf.Clamp(slot.Elapsed / SlideInSeconds, 0.0f, 1.0f);
            float easeOut = 1.0f - MathF.Pow(1.0f - u, 3.0f);
            alpha = easeOut;
            slideX = sign * SlideDistancePx * (1.0f - easeOut);
        }
        else if (slot.Elapsed > DisplayDurationSeconds - FadeOutSeconds)
        {
            float u = Mathf.Clamp((slot.Elapsed - (DisplayDurationSeconds - FadeOutSeconds)) / FadeOutSeconds, 0.0f, 1.0f);
            float easeIn = u * u;
            alpha = 1.0f - easeIn;
            slideX = sign * (SlideDistancePx * 0.45f) * easeIn;
        }
        else
        {
            alpha = 1.0f;
            slideX = 0.0f;
        }

        slot.AnchorRoot.Modulate = new Color(1.0f, 1.0f, 1.0f, alpha);
        float basePanelX = slot.IsRightAligned
            ? MathF.Max(0.0f, slot.AnchorRoot.Size.X - slot.Panel.Size.X)
            : 0.0f;
        slot.Panel.Position = new Vector2(basePanelX + slideX, 0.0f);
    }

    private string? PickCommanderLine(string commanderUnitDefId, BarkTrigger trigger)
    {
        if (!CommanderBarks.TryGetValue(commanderUnitDefId, out Dictionary<BarkTrigger, string[]>? triggerMap) ||
            !triggerMap.TryGetValue(trigger, out string[]? lines) ||
            lines.Length == 0)
        {
            return null;
        }

        return PickCyclingLine($"{commanderUnitDefId}:{trigger}", lines);
    }

    private string PickCyclingLine(string key, string[] lines)
    {
        if (lines.Length == 1)
        {
            return lines[0];
        }

        if (!_lineCursor.TryGetValue(key, out int nextIndex))
        {
            nextIndex = _rng.Next(lines.Length);
        }

        string selected = lines[nextIndex % lines.Length];
        _lineCursor[key] = (nextIndex + 1) % lines.Length;
        return selected;
    }

    private static string FormatFallbackSpeaker(string rawId)
    {
        if (string.IsNullOrWhiteSpace(rawId))
        {
            return "COMMANDER";
        }

        string cleaned = rawId.Replace("commander_", string.Empty, StringComparison.OrdinalIgnoreCase)
            .Replace('_', ' ')
            .Trim();
        return cleaned.Length > 0 ? cleaned.ToUpperInvariant() : "COMMANDER";
    }
}
