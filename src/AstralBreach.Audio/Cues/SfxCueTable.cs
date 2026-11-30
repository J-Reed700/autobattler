using System.Collections.Frozen;
using System.Collections.Immutable;
using AstralBreach.Audio.Recipes;

namespace AstralBreach.Audio.Cues;

/// <summary>Every cue as data: its recipe, mix volume, per-cue voice throttle, pitch jitter and override file name.</summary>
public static class SfxCueTable
{
    /// <summary>One entry per <see cref="SfxCueId"/>, in declaration order.</summary>
    public static ImmutableArray<SfxCue> All { get; } =
    [
        new(SfxCueId.UiClick, "ui_click", () => new UiClickRecipe(), volumeDb: -12.0f, cooldownMs: 25, pitchJitter: 0.03f),
        new(SfxCueId.CardSelect, "card_select", () => new CardSelectRecipe(), volumeDb: -11.0f, cooldownMs: 35, pitchJitter: 0.04f),
        new(SfxCueId.Deploy, "deploy", () => new DeployRecipe(), volumeDb: -7.5f, cooldownMs: 45, pitchJitter: 0.04f),
        new(SfxCueId.Promote, "promote", () => new PromoteRecipe(), volumeDb: -7.0f, cooldownMs: 80, pitchJitter: 0.0f),
        new(SfxCueId.Attack, "attack", () => new AttackRecipe(), volumeDb: -8.0f, cooldownMs: 45, pitchJitter: 0.08f),
        new(SfxCueId.AbilityCast, "ability_cast", () => new AbilityCastRecipe(), volumeDb: -7.5f, cooldownMs: 65, pitchJitter: 0.05f),
        new(SfxCueId.Shield, "shield", () => new ShieldRecipe(), volumeDb: -9.0f, cooldownMs: 50, pitchJitter: 0.04f),
        new(SfxCueId.Damage, "damage", () => new DamageRecipe(), volumeDb: -8.0f, cooldownMs: 45, pitchJitter: 0.08f),
        new(SfxCueId.Purchase, "purchase", () => new PurchaseRecipe(), volumeDb: -9.0f, cooldownMs: 50, pitchJitter: 0.03f),
        new(SfxCueId.Victory, "victory", () => new VictoryRecipe(), volumeDb: -7.5f, cooldownMs: 200, pitchJitter: 0.0f),
        new(SfxCueId.Defeat, "defeat", () => new DefeatRecipe(), volumeDb: -7.5f, cooldownMs: 200, pitchJitter: 0.0f),
        new(SfxCueId.CriticalHit, "critical_hit", () => new CriticalHitRecipe(), volumeDb: -6.5f, cooldownMs: 55, pitchJitter: 0.07f),
        new(SfxCueId.ShieldBreak, "shield_break", () => new ShieldBreakRecipe(), volumeDb: -7.5f, cooldownMs: 60, pitchJitter: 0.06f),
        new(SfxCueId.UnitDeath, "unit_death", () => new UnitDeathRecipe(), volumeDb: -7.5f, cooldownMs: 60, pitchJitter: 0.06f),
        new(SfxCueId.HeroDeploy, "hero_deploy", () => new HeroDeployRecipe(), volumeDb: -6.5f, cooldownMs: 120, pitchJitter: 0.0f),
        new(SfxCueId.WaveHorn, "wave_horn", () => new WaveHornRecipe(), volumeDb: -7.0f, cooldownMs: 180, pitchJitter: 0.0f),
        new(SfxCueId.ActClear, "act_clear", () => new ActClearRecipe(), volumeDb: -7.0f, cooldownMs: 200, pitchJitter: 0.0f),
        new(SfxCueId.StatusProc, "status_proc", () => new StatusProcRecipe(), volumeDb: -9.0f, cooldownMs: 45, pitchJitter: 0.08f),
        new(SfxCueId.KnockbackCollision, "knockback_collision", () => new KnockbackCollisionRecipe(), volumeDb: -7.5f, cooldownMs: 50, pitchJitter: 0.08f),
        new(SfxCueId.PolarityShift, "polarity_shift", () => new PolarityShiftRecipe(), volumeDb: -8.5f, cooldownMs: 50, pitchJitter: 0.05f),
    ];

    // Declared after All: static initializers run in text order, and a second row for one id throws here.
    private static readonly FrozenDictionary<SfxCueId, SfxCue> ById = All.ToFrozenDictionary(cue => cue.Id);

    /// <summary>The row for <paramref name="id"/>; throws when the table has none, which a test rules out.</summary>
    public static SfxCue Get(SfxCueId id) =>
        ById.TryGetValue(id, out SfxCue? cue) ? cue : throw new KeyNotFoundException($"No cue table row for {id}.");
}
