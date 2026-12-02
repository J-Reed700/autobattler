using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board.Effects.Cues;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using Godot;
using static AstralBreach.Client.Scenes.Board.Geometry.BoardGeometry;

namespace AstralBreach.Client.Scenes.Board.Effects.Handlers;

/// <summary>
/// Damage landing: the victim flinches, the amount pops up over an impact flash and burst, a shield that the hit
/// emptied shatters, and heavy or critical hits kick the camera.
/// </summary>
internal sealed class DamageDealtEffect : BoardEventEffect<DamageDealtEvent>
{
    private const int HeavyHit = 18;
    private const int PunchingHit = 22;

    public override void Show(DamageDealtEvent ev, EffectBatch batch, ICollection<IBoardCue> cues)
    {
        Vector3 hit = Above(batch.Units.LocateOr(ev.TargetId, ev.TargetPosition), 0.75f);
        bool isCritical = ev.SourceId.HasValue && batch.IsCriticalHit(ev.Tick, ev.SourceId.Value, ev.TargetId);
        ShowFlinch(ev, batch, isCritical, cues);

        UnitSnapshot? victim = batch.SnapshotOf(ev.TargetId);
        bool isBioHit = IsBioHit(ev, batch, victim);
        Color color = isCritical ? AstralPalette.Gold : DamageColor(ev.Damage.DamageType, isBioHit);
        ShowAmount(ev.Damage, hit, color, isCritical, cues);
        ShowImpact(ev.Damage, hit, color, isCritical, isBioHit, cues);

        if (ev.Damage.ShieldAbsorbed > 0 && (victim is null || victim.Condition.Shield <= 0) && !batch.IsShieldBroken(ev.TargetId))
        {
            batch.BreakShield(ev.TargetId);
            ShowShieldBreak(hit, cues);
        }

        ShowCameraKick(ev.Damage, isCritical, cues);
    }

    private static void ShowFlinch(DamageDealtEvent ev, EffectBatch batch, bool isCritical, ICollection<IBoardCue> cues)
    {
        if (!batch.Units.TryGetStandee(ev.TargetId, out _))
        {
            return;
        }

        cues.Add(new HitFlashCue(ev.TargetId, isCritical));
        if (ev.SourceId.HasValue && batch.Units.TryLocate(ev.SourceId.Value, out UnitLocation source))
        {
            cues.Add(new HitRecoilCue(ev.TargetId, source.Position, isCritical ? 0.30f : 0.17f, isCritical));
        }
    }

    private static bool IsBioHit(DamageDealtEvent ev, EffectBatch batch, UnitSnapshot? victim)
    {
        if (!ev.SourceId.HasValue)
        {
            // Blight's flux ticks have no source unit, yet still burst as spores.
            return ev.Damage.DamageType == DamageType.Flux && victim?.Condition.Statuses.ContainsKey(StatusType.Blight) == true;
        }

        // A source with no standee shows no weapon, so its hit bursts plain.
        return batch.Units.TryGetStandee(ev.SourceId.Value, out BoardUnit source) && WeaponVfxProfiles.For(source.Snapshot).IsBio;
    }

    private static Color DamageColor(DamageType type, bool isBioHit) => type switch
    {
        DamageType.Kinetic => AstralPalette.HpRed,
        DamageType.Flux => isBioHit ? BoardPalette.BioLime : AstralPalette.FluxViolet,
        DamageType.True => AstralPalette.Gold,
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, "The damage type has no color.")
    };

    private static void ShowAmount(LandedDamage damage, Vector3 hit, Color color, bool isCritical, ICollection<IBoardCue> cues)
    {
        string label = isCritical
            ? $"CRIT! -{damage.FinalAmount}"
            : damage.ShieldAbsorbed > 0 && damage.HpDamage == 0
                ? $"(-{damage.ShieldAbsorbed} SHD)"
                : $"-{damage.FinalAmount}";
        int fontSize = isCritical ? 20 : (damage.IsAbilityDamage ? 17 : 15);
        cues.Add(new FloatingTextCue(Above(hit, 0.35f), label, color, fontSize, FloatingTextCue.CalloutDuration));
        cues.Add(new FlashCue(hit, color, isCritical ? 3.6f : (damage.IsAbilityDamage ? 3.2f : 1.8f), isCritical ? 0.24f : 0.18f));
    }

    private static void ShowImpact(LandedDamage damage, Vector3 hit, Color color, bool isCritical, bool isBioHit, ICollection<IBoardCue> cues)
    {
        Color burstColor = isCritical ? AstralPalette.Gold : (isBioHit ? BoardPalette.BioLime : color);
        cues.Add(new ImpactBurstCue(
            hit,
            burstColor,
            isBioHit ? ImpactBurstStyle.SporeBurst : ImpactBurstStyle.Starburst,
            isCritical ? 1.75f : (damage.IsAbilityDamage ? 1.40f : 1.08f),
            isCritical ? 0.28f : 0.21f));

        bool heavyOrCrit = isCritical || damage.FinalAmount >= HeavyHit;
        cues.Add(new SparkBurstCue(hit, heavyOrCrit ? AstralPalette.Gold : color, heavyOrCrit ? 10 : 4, heavyOrCrit ? 1.2f : 0.9f));
    }

    private static void ShowShieldBreak(Vector3 hit, ICollection<IBoardCue> cues)
    {
        cues.Add(new RingCue(hit - new Vector3(0.0f, 0.65f, 0.0f), AstralPalette.ShieldCyan, 0.40f, 1.35f, 0.34f));
        cues.Add(new ImpactBurstCue(hit, AstralPalette.ShieldCyan, ImpactBurstStyle.ShieldRipple, 1.65f, 0.30f));
        cues.Add(new SparkBurstCue(hit, AstralPalette.ShieldCyan, 8, 1.15f));
        cues.Add(new FloatingTextCue(Above(hit, 0.72f), "SHIELD BROKEN!", AstralPalette.ShieldCyan, 15, 1.0f));
    }

    private static void ShowCameraKick(LandedDamage damage, bool isCritical, ICollection<IBoardCue> cues)
    {
        if (isCritical)
        {
            cues.Add(new CameraShakeCue(0.38f));
            cues.Add(new CameraPunchCue(0.42f));
            cues.Add(new HitstopCue(0.055f));
        }
        else if (damage.FinalAmount >= HeavyHit || damage.IsAbilityDamage)
        {
            cues.Add(new CameraShakeCue(damage.IsAbilityDamage ? 0.32f : 0.22f));
            if (damage.FinalAmount >= PunchingHit)
            {
                cues.Add(new CameraPunchCue(0.22f));
            }
        }
    }
}
