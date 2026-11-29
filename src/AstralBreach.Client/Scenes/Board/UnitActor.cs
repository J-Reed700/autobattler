using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board;

/// <summary>
/// Procedural Dark Fantasy × Sci-Fi unit renderer with 60fps position interpolation,
/// hit-flash, attack lunge, promote burst, HP/Shield/Mana bars, and status badges.
/// </summary>
public sealed partial class UnitActor : Node2D
{
    private const float InterpSpeed = 14.0f;

    private UnitSnapshot? _snapshot;
    private Vector2 _targetPos;
    private Vector2 _lungeOffset;
    private float _hitFlash;
    private float _promoteFlash;
    private float _pulseTime;
    private bool _initialized;

    public UnitId UnitId => _snapshot?.Id ?? default;
    public UnitSnapshot? Snapshot => _snapshot;

    public void SyncState(UnitSnapshot snapshot, Vector2 worldPosition, bool instant = false)
    {
        _snapshot = snapshot;
        _targetPos = worldPosition;

        if (!_initialized || instant)
        {
            Position = worldPosition;
            _initialized = true;
        }

        QueueRedraw();
    }

    public void TriggerHitFlash()
    {
        _hitFlash = 1.0f;
        QueueRedraw();
    }

    public void TriggerPromoteBurst()
    {
        _promoteFlash = 1.0f;
        QueueRedraw();
    }

    public void TriggerAttackLunge(Vector2 towardWorldPos)
    {
        Vector2 dir = (towardWorldPos - Position).Normalized();
        _lungeOffset = dir * 14.0f;
        QueueRedraw();
    }

    public void TriggerBlinkTo(Vector2 newWorldPos)
    {
        _targetPos = newWorldPos;
        Position = newWorldPos;
        _promoteFlash = 0.75f;
        QueueRedraw();
    }

    public override void _Process(double delta)
    {
        float dt = (float)delta;
        _pulseTime += dt;

        bool dirty = false;
        if (Position.DistanceSquaredTo(_targetPos) > 0.25f)
        {
            Position = Position.Lerp(_targetPos, Mathf.Clamp(dt * InterpSpeed, 0.0f, 1.0f));
            dirty = true;
        }
        else if (Position != _targetPos)
        {
            Position = _targetPos;
            dirty = true;
        }

        if (_lungeOffset.LengthSquared() > 0.25f)
        {
            _lungeOffset = _lungeOffset.Lerp(Vector2.Zero, Mathf.Clamp(dt * 16.0f, 0.0f, 1.0f));
            dirty = true;
        }
        else if (_lungeOffset != Vector2.Zero)
        {
            _lungeOffset = Vector2.Zero;
            dirty = true;
        }

        if (_hitFlash > 0.0f)
        {
            _hitFlash = Mathf.Max(0.0f, _hitFlash - (dt * 4.5f));
            dirty = true;
        }

        if (_promoteFlash > 0.0f)
        {
            _promoteFlash = Mathf.Max(0.0f, _promoteFlash - (dt * 2.2f));
            dirty = true;
        }

        if (_snapshot is not null &&
            (_snapshot.UnitClass == UnitClass.Commander ||
             _snapshot.UnitClass == UnitClass.Boss ||
             _snapshot.Tier >= 3 ||
             _snapshot.IsFrozen))
        {
            dirty = true; // subtle ambient aura pulse
        }

        if (dirty)
        {
            QueueRedraw();
        }
    }

    public override void _Draw()
    {
        if (_snapshot is null)
        {
            return;
        }

        Vector2 c = _lungeOffset;
        Color baseColor = ResolveFactionTint(_snapshot);

        if (_hitFlash > 0.0f)
        {
            baseColor = baseColor.Lerp(Colors.White, _hitFlash * 0.85f);
        }

        // Ambient ground halo for Commander, Boss, or Tier 3 Apex units
        if (_snapshot.UnitClass == UnitClass.Commander || _snapshot.UnitClass == UnitClass.Boss || _snapshot.Tier >= 3)
        {
            bool isApexTier = _snapshot.Tier >= 3 && _snapshot.UnitClass != UnitClass.Boss;
            Color haloBase = isApexTier ? AstralPalette.TierApexGold : baseColor;
            float pulse = 1.0f + (0.08f * Mathf.Sin(_pulseTime * 3.5f));
            Color halo = new(haloBase.R, haloBase.G, haloBase.B, isApexTier ? 0.24f : 0.20f);
            DrawCircle(c, 32.0f * pulse, halo);
            DrawArc(c, 32.0f * pulse, 0, Mathf.Tau, 32, new Color(haloBase.R, haloBase.G, haloBase.B, isApexTier ? 0.82f : 0.65f), isApexTier ? 2.4f : 2.0f, true);
        }

        if (_promoteFlash > 0.0f)
        {
            float radius = 26.0f + ((1.0f - _promoteFlash) * 26.0f);
            DrawArc(c, radius, 0, Mathf.Tau, 28, new Color(AstralPalette.Gold.R, AstralPalette.Gold.G, AstralPalette.Gold.B, _promoteFlash), 3.0f, true);
        }

        // Shield ring if unit has active Hardlight Shield
        if (_snapshot.Shield > 0)
        {
            DrawArc(c, 27.0f, 0, Mathf.Tau, 24, new Color(AstralPalette.ShieldCyan.R, AstralPalette.ShieldCyan.G, AstralPalette.ShieldCyan.B, 0.85f), 2.5f, true);
        }

        // Frozen Stasis crystal shell
        if (_snapshot.IsFrozen)
        {
            DrawColoredPolygon(MakeRegularPoly(c, 26.0f, 6, 0.0f), new Color(0.45f, 0.88f, 1.0f, 0.32f));
        }

        DrawArchetypeSilhouette(c, baseColor, _snapshot);

        Font font = ThemeDB.FallbackFont;
        // Prominent golden Tier stars above unit (★★ Veteran / ★★★ Apex)
        if (_snapshot.Tier >= 2)
        {
            bool isApex = _snapshot.Tier >= 3;
            string stars = new('★', Math.Min(_snapshot.Tier, 4));
            Color starColor = isApex ? AstralPalette.TierApexGold : AstralPalette.ForgeMoltenGold;
            float pillW = isApex ? 44.0f : 32.0f;
            float pillH = 16.0f;
            var starPill = new Rect2(c + new Vector2(-pillW * 0.5f, -44.0f), new Vector2(pillW, pillH));
            DrawRect(starPill, new Color(0.06f, 0.05f, 0.03f, 0.90f));
            DrawRect(starPill, starColor, false, isApex ? 1.5f : 1.0f);
            DrawString(font, c + new Vector2(-pillW * 0.5f, -31.5f), stars, HorizontalAlignment.Center, pillW, isApex ? 14 : 13, starColor);
        }

        // Short monogram inside silhouette
        string glyph = GetUnitMonogram(_snapshot.DefId.Value);
        DrawString(font, c + new Vector2(-12, 5), glyph, HorizontalAlignment.Center, 24, 12, Colors.White);

        // Bars below unit
        DrawStatBars(c, _snapshot);
        DrawStatusChips(c, _snapshot, font);
    }

    private void DrawArchetypeSilhouette(Vector2 c, Color color, UnitSnapshot snap)
    {
        Color darkCore = new(0.06f, 0.07f, 0.12f, 0.96f);
        float scale = snap.UnitClass is UnitClass.Commander or UnitClass.Boss ? 1.25f
            : snap.UnitClass == UnitClass.Swarm ? 0.78f
            : 1.0f;

        Vector2[] outer = snap.MovementArchetype switch
        {
            MovementArchetype.Bulwark => MakeRegularPoly(c, 22.0f * scale, 6, Mathf.Pi / 6.0f),
            MovementArchetype.PhaseStalker => MakeDiamond(c, 24.0f * scale, 16.0f * scale),
            MovementArchetype.Anchor => MakeRegularPoly(c, 19.0f * scale, 4, Mathf.Pi / 4.0f),
            MovementArchetype.Swarm => MakeRegularPoly(c, 18.0f * scale, 3, -Mathf.Pi / 2.0f),
            MovementArchetype.Skirmisher => MakeRegularPoly(c, 20.0f * scale, 5, -Mathf.Pi / 2.0f),
            _ => MakeRegularPoly(c, 21.0f * scale, 8, Mathf.Pi / 8.0f)
        };

        DrawColoredPolygon(outer, darkCore);
        DrawPolyline([.. outer, outer[0]], color, 2.8f, true);

        // Inner rune accent
        Vector2[] inner = MakeRegularPoly(c, 12.5f * scale, outer.Length, 0.0f);
        DrawColoredPolygon(inner, new Color(color.R, color.G, color.B, 0.28f));

        // Augment indicator pips along right rim
        for (int i = 0; i < snap.AttachedAugments.Count; i++)
        {
            Vector2 pip = c + new Vector2(20.0f, -12.0f + (i * 8.0f));
            DrawCircle(pip, 3.5f, AstralPalette.Gold);
        }
    }

    private void DrawStatBars(Vector2 c, UnitSnapshot snap)
    {
        const float w = 52.0f;
        const float hpH = 6.0f;
        const float manaH = 4.0f;
        Vector2 barOrigin = c + new Vector2(-w * 0.5f, 26.0f);

        // HP Track
        DrawRect(new Rect2(barOrigin, new Vector2(w, hpH)), new Color(0.05f, 0.06f, 0.10f, 0.92f));
        float hpRatio = snap.MaxHp > 0 ? Mathf.Clamp((float)snap.CurrentHp / snap.MaxHp, 0.0f, 1.0f) : 0.0f;
        Color hpColor = snap.Faction == Faction.Player ? AstralPalette.HpGreen : AstralPalette.HpRed;
        DrawRect(new Rect2(barOrigin, new Vector2(w * hpRatio, hpH)), hpColor);

        // Shield overlay bar (cyan strip at top of HP bar)
        if (snap.Shield > 0 && snap.MaxHp > 0)
        {
            float shieldRatio = Mathf.Clamp((float)snap.Shield / snap.MaxHp, 0.0f, 1.0f);
            DrawRect(new Rect2(barOrigin + new Vector2(0, -3.0f), new Vector2(w * shieldRatio, 2.5f)), AstralPalette.ShieldCyan);
        }

        // Mana Track
        if (snap.MaxMana > 0)
        {
            Vector2 manaOrigin = barOrigin + new Vector2(0, hpH + 2.0f);
            DrawRect(new Rect2(manaOrigin, new Vector2(w, manaH)), new Color(0.05f, 0.06f, 0.10f, 0.92f));
            float manaRatio = Mathf.Clamp((float)(snap.Mana / snap.MaxMana), 0.0f, 1.0f);
            DrawRect(new Rect2(manaOrigin, new Vector2(w * manaRatio, manaH)), AstralPalette.ManaBlue);
        }
    }

    private void DrawStatusChips(Vector2 c, UnitSnapshot snap, Font font)
    {
        if (snap.Statuses.Count == 0 && !snap.IsFrozen)
        {
            return;
        }

        float x = c.X - 28.0f;
        float y = c.Y - 26.0f;

        if (snap.IsFrozen)
        {
            DrawRect(new Rect2(new Vector2(x, y - 10), new Vector2(36, 12)), new Color(0.10f, 0.38f, 0.52f, 0.92f));
            DrawString(font, new Vector2(x + 2, y), "FRZ", HorizontalAlignment.Left, -1, 9, Colors.White);
            x += 38.0f;
        }

        foreach ((StatusType status, int stacks) in snap.Statuses)
        {
            if (stacks <= 0)
            {
                continue;
            }

            Color col = AstralPalette.ForStatus(status);
            DrawRect(new Rect2(new Vector2(x, y - 10), new Vector2(30, 12)), new Color(col.R * 0.25f, col.G * 0.25f, col.B * 0.25f, 0.92f));
            DrawString(font, new Vector2(x + 2, y), $"{AstralPalette.ShortStatusLabel(status)}{stacks}", HorizontalAlignment.Left, -1, 9, col);
            x += 32.0f;
        }
    }

    private static Vector2[] MakeRegularPoly(Vector2 center, float radius, int sides, float angleOffset)
    {
        var pts = new Vector2[sides];
        for (int i = 0; i < sides; i++)
        {
            float a = angleOffset + (Mathf.Tau * i / sides);
            pts[i] = center + new Vector2(radius * Mathf.Cos(a), radius * Mathf.Sin(a));
        }

        return pts;
    }

    private static Vector2[] MakeDiamond(Vector2 center, float halfW, float halfH) =>
    [
        center + new Vector2(0, -halfH),
        center + new Vector2(halfW, 0),
        center + new Vector2(0, halfH),
        center + new Vector2(-halfW, 0)
    ];

    private static Color ResolveFactionTint(UnitSnapshot snap)
    {
        if (snap.UnitClass == UnitClass.Boss)
        {
            return AstralPalette.BossAccent;
        }

        if (snap.UnitClass == UnitClass.Commander)
        {
            return AstralPalette.Gold;
        }

        if (snap.Faction == Faction.Enemy)
        {
            return AstralPalette.EnemyAccent;
        }

        if (snap.UnitClass == UnitClass.Banner)
        {
            return AstralPalette.ForCardType(CardType.Banner);
        }

        if (snap.Traits is { Count: > 0 })
        {
            for (int i = 0; i < snap.Traits.Count; i++)
            {
                switch (snap.Traits[i])
                {
                    case UnitTrait.Forge:
                        return AstralPalette.ForgeMoltenGold;
                    case UnitTrait.Eclipse:
                        return AstralPalette.EclipseViolet;
                    case UnitTrait.Kinetic:
                        return AstralPalette.KineticCrimson;
                    case UnitTrait.Chrono:
                        return AstralPalette.ChronoEmerald;
                    case UnitTrait.Swarm:
                    case UnitTrait.Blight:
                        return AstralPalette.ReefOrchid;
                }
            }
        }

        string id = snap.DefId.Value;
        if (id.Contains("forge", StringComparison.OrdinalIgnoreCase) ||
            id.Contains("solarius", StringComparison.OrdinalIgnoreCase))
        {
            return AstralPalette.ForgeMoltenGold;
        }

        if (id.Contains("eclipse", StringComparison.OrdinalIgnoreCase) ||
            id.Contains("selene", StringComparison.OrdinalIgnoreCase) ||
            id.Contains("solar", StringComparison.OrdinalIgnoreCase) ||
            id.Contains("umbral", StringComparison.OrdinalIgnoreCase))
        {
            return AstralPalette.EclipseViolet;
        }

        if (id.Contains("kinetic", StringComparison.OrdinalIgnoreCase) ||
            id.Contains("varek", StringComparison.OrdinalIgnoreCase))
        {
            return AstralPalette.KineticCrimson;
        }

        if (id.Contains("chrono", StringComparison.OrdinalIgnoreCase) ||
            id.Contains("vexia", StringComparison.OrdinalIgnoreCase))
        {
            return AstralPalette.ChronoEmerald;
        }

        if (id.Contains("ossuary", StringComparison.OrdinalIgnoreCase) ||
            id.Contains("blight", StringComparison.OrdinalIgnoreCase))
        {
            return AstralPalette.ReefOrchid;
        }

        return AstralPalette.PlayerAccent;
    }

    private static string GetUnitMonogram(string defId) => defId switch
    {
        "commander_vaelis" => "VL",
        "aegis_bulwark" => "BW",
        "flux_battery" => "FB",
        "railgunner" => "RG",
        "phase_stalker" => "PS",
        "bone_drone" => "DR",
        "hardlight_pylon" => "PY",
        "mana_relay" => "MR",
        "breach_trooper" => "BT",
        "plasma_marksman" => "PM",
        "void_assassin" => "VA",
        "obsidian_warden" => "OW",
        _ => "UN"
    };
}
