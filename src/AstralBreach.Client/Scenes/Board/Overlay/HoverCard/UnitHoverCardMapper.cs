using System.Globalization;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Overlay.HoverCard;

/// <summary>
/// Maps a living unit's snapshot and Domain combat readout into the compact floating tactical card shown when
/// hovering a standee live or during Tactical Freeze.
/// </summary>
internal static class UnitHoverCardMapper
{
    /// <summary>Builds the hover card readout for <paramref name="unit"/> on <paramref name="battlefield"/>.</summary>
    public static UnitHoverCardModel Map(UnitSnapshot unit, BattlefieldSnapshot battlefield)
    {
        ArgumentNullException.ThrowIfNull(unit);
        ArgumentNullException.ThrowIfNull(battlefield);

        UnitCombatSnapshot? combat = battlefield.CombatOf(unit.Id);
        Color accent = unit.Faction == Faction.Player ? AstralPalette.PlayerAccent : AstralPalette.EnemyAccent;
        var lines = new List<UnitHoverCardLine> { VitalsLine(unit, combat), StatsLine(unit, combat) };
        AddIfPresent(lines, combat is not null ? CooldownsLine(combat) : null);
        AddIfPresent(lines, StatusesLine(unit, combat));
        AddIfPresent(lines, combat?.Target is { } target ? TargetLine(target, battlefield) : null);
        AddIfPresent(lines, combat is { CommanderThreat: > 0.0 }
            ? new UnitHoverCardLine("THREAT  HITTING COMMANDER (PEEL ACTIVE)", AstralPalette.EnemyAccent)
            : null);
        AddIfPresent(lines, KitLine(unit));

        return new UnitHoverCardModel(
            Header: HeaderOf(unit),
            Subtitle: SubtitleOf(unit),
            Accent: accent,
            Lines: [.. lines],
            TargetHex: combat?.Target?.TargetPosition,
            AttackRange: unit.Stats.Strike.Range);
    }

    private static void AddIfPresent(List<UnitHoverCardLine> lines, UnitHoverCardLine? line)
    {
        if (line is not null)
        {
            lines.Add(line);
        }
    }

    private static string HeaderOf(UnitSnapshot unit)
    {
        int stars = PromotionStages.Stars(unit.Loadout.Stage);
        return $"{unit.Profile.Name}  {new string('★', stars)}";
    }

    private static string SubtitleOf(UnitSnapshot unit)
    {
        string side = unit.Profile.UnitClass == UnitClass.Boss
            ? "BOSS"
            : unit.Faction == Faction.Player ? "ALLY" : "ENEMY";
        return $"{side}  ·  {BadgeText.For(unit.Profile.MovementArchetype)}  ·  {BadgeText.For(unit.Profile.UnitClass)}";
    }

    private static UnitHoverCardLine VitalsLine(UnitSnapshot unit, UnitCombatSnapshot? combat)
    {
        var parts = new List<string>
        {
            $"HP {unit.Condition.CurrentHp}/{unit.Stats.MaxHp}"
        };
        if (unit.Condition.Shield > 0)
        {
            parts.Add($"SHD +{unit.Condition.Shield}");
        }

        if (unit.Stats.MaxMana > 0)
        {
            string mana = $"MP {(int)Math.Floor(unit.Condition.Mana)}/{unit.Stats.MaxMana}";
            string? tag = CastTag(unit, combat);
            parts.Add(tag is null ? mana : $"{mana} [{tag}]");
        }

        return new UnitHoverCardLine(string.Join("  ·  ", parts), AstralPalette.TextPrimary);
    }

    private static string? CastTag(UnitSnapshot unit, UnitCombatSnapshot? combat)
    {
        if (unit.Condition.IsFrozen)
        {
            int ticks = combat?.Cooldowns.FreezeTicksRemaining ?? 0;
            return ticks > 0 ? $"FROZEN {Seconds(ticks)}" : "FROZEN";
        }

        if (combat is { Cooldowns.BlinkRecoveryTicksRemaining: > 0 })
        {
            return $"RECOVER {Seconds(combat.Cooldowns.BlinkRecoveryTicksRemaining)}";
        }

        if (combat is { CanCastAbility: true })
        {
            return "READY";
        }

        return combat?.Target is { WillCastAbilitySoon: true } ? "SOON" : null;
    }

    private static UnitHoverCardLine StatsLine(UnitSnapshot unit, UnitCombatSnapshot? combat)
    {
        int liveAtk = combat?.EffectiveAttackDamage ?? unit.Stats.Attack;
        int atkDelta = liveAtk - unit.Loadout.TierBaseline.Attack;
        int armDelta = unit.Stats.Armor - unit.Loadout.TierBaseline.Armor;
        double liveHaste = combat?.EffectiveHaste ?? unit.Stats.Strike.Haste;
        double hasteDelta = liveHaste - unit.Loadout.TierBaseline.Haste;

        string text = string.Create(
            CultureInfo.InvariantCulture,
            $"ATK {liveAtk}{SignedInt(atkDelta)}  ARM {unit.Stats.Armor}{SignedInt(armDelta)}  RNG {unit.Stats.Strike.Range}  HST {liveHaste:0.00}{SignedDouble(hasteDelta)}");
        return new UnitHoverCardLine(text, AstralPalette.TextSecondary);
    }

    private static UnitHoverCardLine? CooldownsLine(UnitCombatSnapshot combat)
    {
        UnitCooldownsSnapshot cd = combat.Cooldowns;
        var parts = new List<string>();
        if (cd.AttackIntervalTicks > 0.0)
        {
            string atk = cd.AttackTicksRemaining <= 0.0
                ? $"ATK READY ({Seconds(cd.AttackIntervalTicks)})"
                : $"ATK {Seconds(cd.AttackTicksRemaining)}/{Seconds(cd.AttackIntervalTicks)}";
            parts.Add(atk);
        }

        if (cd.MoveTicksRemaining > 0)
        {
            parts.Add($"MOVE {Seconds(cd.MoveTicksRemaining)}");
        }

        if (cd.DashTicksRemaining > 0)
        {
            parts.Add($"DASH {Seconds(cd.DashTicksRemaining)}");
        }

        if (cd.BlinkRecoveryTicksRemaining > 0)
        {
            parts.Add($"BLINK CD {Seconds(cd.BlinkRecoveryTicksRemaining)}");
        }

        return parts.Count == 0
            ? null
            : new UnitHoverCardLine("CD  " + string.Join("  ·  ", parts), AstralPalette.AccentBrass);
    }

    private static UnitHoverCardLine? StatusesLine(UnitSnapshot unit, UnitCombatSnapshot? combat)
    {
        var tags = new List<string>();
        if (unit.Condition.IsFrozen)
        {
            int ticks = combat?.Cooldowns.FreezeTicksRemaining ?? 0;
            tags.Add(ticks > 0 ? $"FROZEN {Seconds(ticks)}" : "FROZEN");
        }

        if (combat is { IsTaunted: true })
        {
            tags.Add("TAUNTED");
        }

        foreach (StatusType status in Enum.GetValues<StatusType>())
        {
            if (unit.Condition.Statuses.TryGetValue(status, out int stacks) && stacks > 0)
            {
                tags.Add($"{StatusLabel(status)} ×{stacks}");
            }
        }

        return tags.Count == 0
            ? null
            : new UnitHoverCardLine(string.Join("  ·  ", tags), AstralPalette.FluxViolet);
    }

    private static UnitHoverCardLine TargetLine(UnitTargetSnapshot target, BattlefieldSnapshot battlefield)
    {
        string targetName = battlefield.Units.FirstOrDefault(u => u.Id == target.TargetUnitId)?.Profile.Name ?? "TARGET";
        string range = target.IsInRange ? "IN RANGE" : "CLOSING";
        string lockTag = target.IsLocked ? " · LOCKED" : string.Empty;
        string text = $"TARGET  {targetName}  [{ReasonLabel(target.Reason)} · {range}{lockTag}]";
        Color color = target.Reason is TargetReason.Taunted or TargetReason.Guarded or TargetReason.CommanderDefense
            ? AstralPalette.ShieldCyan
            : AstralPalette.SolarAmber;
        return new UnitHoverCardLine(text, color);
    }

    private static UnitHoverCardLine? KitLine(UnitSnapshot unit)
    {
        var parts = new List<string>();
        if (unit.Profile.Behavior.ActiveAbility is { } ability)
        {
            parts.Add($"CAST  {ability.Name}");
        }

        if (unit.Loadout.AttachedAugments.Count > 0)
        {
            parts.Add($"AUG ×{unit.Loadout.AttachedAugments.Count}");
        }

        if (unit.Loadout.EquippedItemIds.Count > 0)
        {
            parts.Add($"GEAR ×{unit.Loadout.EquippedItemIds.Count}");
        }

        return parts.Count == 0
            ? null
            : new UnitHoverCardLine(string.Join("  ·  ", parts), AstralPalette.ManaBlue);
    }

    private static string StatusLabel(StatusType status) => status switch
    {
        StatusType.PlasmaBurn => "BURN",
        StatusType.RiftBleed => "BLEED",
        StatusType.Stasis => "STASIS",
        StatusType.Overload => "OVERLOAD",
        StatusType.Blight => "BLIGHT",
        _ => throw new ArgumentOutOfRangeException(nameof(status), status, "Unhandled status type.")
    };

    private static string ReasonLabel(TargetReason reason) => reason switch
    {
        TargetReason.Role => "ROLE",
        TargetReason.Threat => "THREAT",
        TargetReason.Taunted => "TAUNTED",
        TargetReason.Guarded => "GUARD",
        TargetReason.CommanderHunt => "CMD HUNT",
        TargetReason.CommanderDefense => "PEELING",
        _ => throw new ArgumentOutOfRangeException(nameof(reason), reason, "Unhandled target reason.")
    };

    private static string Seconds(double ticks) =>
        string.Create(CultureInfo.InvariantCulture, $"{ticks / BattleTempo.TicksPerSecond:0.0}s");

    private static string SignedInt(int delta) => delta switch
    {
        > 0 => string.Create(CultureInfo.InvariantCulture, $"(+{delta})"),
        < 0 => string.Create(CultureInfo.InvariantCulture, $"({delta})"),
        0 => string.Empty
    };

    private static string SignedDouble(double delta) => delta switch
    {
        >= 0.01 => string.Create(CultureInfo.InvariantCulture, $"(+{delta:0.00})"),
        <= -0.01 => string.Create(CultureInfo.InvariantCulture, $"({delta:0.00})"),
        _ => string.Empty
    };
}
