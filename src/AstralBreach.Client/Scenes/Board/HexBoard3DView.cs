using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;
using Godot;

namespace AstralBreach.Client.Scenes.Board;

/// <summary>
/// Tilted 2.5D/3D hex battlefield renderer inside a SubViewport with beveled obsidian slabs,
/// tilted standee tokens, atmospheric monoliths/particles, 3D combat VFX, and a pixel-sharp
/// projected 2D tactical telemetry overlay.
/// </summary>
public sealed partial class HexBoard3DView : Control
{
    public const float HexRadius3D = 0.92f;
    private const float HexSlabOuterRadius = 0.88f;
    private const float HexSlabTopRadius = 0.81f;
    private const float HexSlabHeight = 0.34f;
    private const float HexTopY = HexSlabHeight * 0.5f; // 0.17f

    private const string HexTileShaderPath = "res://Shaders/hex_tile.gdshader";
    private const string AstralSkyShaderPath = "res://Shaders/astral_sky.gdshader";
    private const string SlashArcShaderPath = "res://Shaders/vfx_slash_arc.gdshader";
    private const string EnergyBeamShaderPath = "res://Shaders/vfx_energy_beam.gdshader";
    private const string ImpactBurstShaderPath = "res://Shaders/vfx_impact_burst.gdshader";
    private const int MaxActiveSparks = 48;
    private const int MaxActiveShaderVfx = 64;

    private static readonly float Sqrt3 = Mathf.Sqrt(3.0f);
    private static readonly float BoardOffsetX;
    private static readonly float BoardOffsetZ;

    private static readonly Vector3 BaseCameraPos = new(0.0f, 9.6f, 8.8f);
    private static readonly Vector3 CameraLookTarget = new(0.0f, -0.3f, 0.35f);
    private const float BaseCameraFov = 38.0f;

    static HexBoard3DView()
    {
        HexCoord minHex = HexCoord.FromOffset(0, 0);
        HexCoord maxHex = HexCoord.FromOffset(BattlefieldGrid.DefaultColumns - 1, BattlefieldGrid.DefaultRows - 1);
        float minX = HexRadius3D * Sqrt3 * (minHex.Q + (minHex.R * 0.5f));
        float maxX = HexRadius3D * Sqrt3 * (maxHex.Q + (maxHex.R * 0.5f));
        float minZ = HexRadius3D * 1.5f * minHex.R;
        float maxZ = HexRadius3D * 1.5f * maxHex.R;
        BoardOffsetX = (minX + maxX) * 0.5f;
        BoardOffsetZ = (minZ + maxZ) * 0.5f;
    }

    private sealed class HexTileVisual
    {
        public required HexCoord Coord;
        public required MeshInstance3D Mesh;
        public ShaderMaterial? ShaderMat;
        public StandardMaterial3D? FallbackMat;
    }

    private sealed class MonolithProp
    {
        public required Node3D Root;
        public required StandardMaterial3D RuneMaterial;
        public bool IsLeftSide;
        public float BaseY;
        public float Phase;
        public float Speed;
    }

    private sealed class ShaderVfx3D
    {
        public required MeshInstance3D Mesh;
        public ShaderMaterial? ShaderMat;
        public StandardMaterial3D? FallbackMat;
        public required Color BaseColor;
        public float Lifetime;
        public float MaxLifetime;
        public Vector3? StartPos;
        public Vector3? EndPos;
        public float StartScale = 1.0f;
        public float EndScale = 1.0f;
    }

    private readonly record struct WeaponVfxProfile(
        Color PrimaryColor,
        Color AccentColor,
        bool UsesDirectionalBolt,
        float ImpactBurstStyle);

    private sealed class RingEffect3D
    {
        public required MeshInstance3D Mesh;
        public required StandardMaterial3D Material;
        public required Color BaseColor;
        public float StartScale;
        public float EndScale;
        public float Lifetime;
        public float MaxLifetime;
    }

    private sealed class SparkParticle3D
    {
        public required MeshInstance3D Mesh;
        public required StandardMaterial3D Material;
        public required Color BaseColor;
        public Vector3 Velocity;
        public Vector3 Spin;
        public float BaseScale;
        public float GravityScale;
        public float Lifetime;
        public float MaxLifetime;
    }

    private sealed class FlashLight3D
    {
        public required OmniLight3D Light;
        public float StartEnergy;
        public float Lifetime;
        public float MaxLifetime;
    }

    private sealed class FloatingText3D
    {
        public Vector3 WorldPos;
        public string Text = string.Empty;
        public Color Color;
        public int FontSize;
        public float Lifetime;
        public float MaxLifetime;
    }

    private enum HexHighlightKind
    {
        None,
        ValidTarget,
        Promote,
        CommanderStep,
        Reposition,
        RepositionSwap
    }

    private readonly Dictionary<HexCoord, HexTileVisual> _hexTiles = [];
    private readonly Dictionary<UnitId, UnitStandee3D> _standees = [];
    private readonly Dictionary<UnitId, (bool IsHighValue, Vector3 WorldPos)> _recentlyRemovedUnits = [];
    private readonly List<MonolithProp> _monoliths = [];
    private readonly List<ShaderVfx3D> _shaderVfx3D = [];
    private readonly List<RingEffect3D> _rings3D = [];
    private readonly List<SparkParticle3D> _sparks3D = [];
    private readonly List<FlashLight3D> _flashLights = [];
    private readonly List<FloatingText3D> _floatingTexts = [];
    private readonly Random _vfxRng = new(0xA574A1);

    private SubViewportContainer _viewportContainer = null!;
    private SubViewport _viewport = null!;
    private Camera3D _camera = null!;
    private DirectionalLight3D? _keyLight;
    private OmniLight3D? _playerRimLight;
    private OmniLight3D? _enemyRimLight;
    private ShaderMaterial? _voidShaderMat;
    private StandardMaterial3D? _voidFallbackMat;
    private Shader? _slashArcShader;
    private Shader? _energyBeamShader;
    private Shader? _impactBurstShader;
    private BoxMesh? _sparkMesh;
    private Node3D _boardRoot = null!;
    private Node3D _standeeLayer = null!;
    private Node3D _vfxLayer = null!;
    private Control _overlay = null!;

    private BattleSession? _session;
    private IReadOnlyList<HeroCosmeticDefinition> _playerCommanderCosmetics = [];
    private BattleSnapshot? _snapshot;
    private CardSnapshot? _selectedCard;
    private bool _commanderStepMode;
    private UnitId? _pickedUpUnitId;
    private UnitId? _dragCandidateUnitId;
    private HexCoord _dragOriginHex;
    private Vector2 _dragStartScreenPos;
    private bool _isDraggingUnit;
    private HexCoord? _hoveredHex;
    private Vector2 _mousePos;
    private Vector2? _cardOriginGlobal;
    private float _animTime;
    private float _shakeIntensity;
    private float _cameraPunch;
    private int _currentActNumber = 1;
    private Color _actKeyLightColor = new(0.84f, 0.90f, 1.0f, 1.0f);
    private Color _actPlayerRimColor = AstralPalette.PlayerAccent;
    private bool _polarityLightingActive;
    private BattlePolarity _activePolarity = BattlePolarity.Solar;
    private Color _currentKeyLightColor = new(0.84f, 0.90f, 1.0f, 1.0f);
    private float _currentKeyLightEnergy = 1.25f;
    private Color _currentPlayerRimColor = AstralPalette.PlayerAccent;
    private bool _built;

    public event Action<HexCoord>? HexClicked;
    public event Action<HexCoord?>? HexHovered;
    public event Action<float>? HitstopRequested;
    public event Action<UnitId?>? UnitPickupChanged;
    public event Action<UnitId, HexCoord>? UnitRepositionRequested;

    /// <summary>Converts axial hex coordinates to centered 3D XZ world coordinates (y = 0).</summary>
    public static Vector3 HexToWorld3D(HexCoord hex)
    {
        float rawX = HexRadius3D * Sqrt3 * (hex.Q + (hex.R * 0.5f));
        float rawZ = HexRadius3D * 1.5f * hex.R;
        return new Vector3(rawX - BoardOffsetX, 0.0f, rawZ - BoardOffsetZ);
    }

    /// <summary>Inverse cube-rounding projection from 3D XZ plane to axial <see cref="HexCoord"/>.</summary>
    public static HexCoord World3DToHex(Vector3 worldPos)
    {
        float px = worldPos.X + BoardOffsetX;
        float pz = worldPos.Z + BoardOffsetZ;
        float fq = (((Sqrt3 / 3.0f) * px) - ((1.0f / 3.0f) * pz)) / HexRadius3D;
        float fr = ((2.0f / 3.0f) * pz) / HexRadius3D;
        float fs = -fq - fr;

        int q = Mathf.RoundToInt(fq);
        int r = Mathf.RoundToInt(fr);
        int s = Mathf.RoundToInt(fs);

        float dq = Mathf.Abs(q - fq);
        float dr = Mathf.Abs(r - fr);
        float ds = Mathf.Abs(s - fs);

        if (dq > dr && dq > ds)
        {
            q = -r - s;
        }
        else if (dr > ds)
        {
            r = -q - s;
        }

        return new HexCoord(q, r);
    }

    public override void _Ready()
    {
        MouseFilter = MouseFilterEnum.Stop;
        EnsureSceneBuilt();
        MouseExited += OnMouseExited;
    }

    public void BindSession(BattleSession session, BattleSnapshot snapshot, bool resetActors = false)
    {
        EnsureSceneBuilt();
        _session = session;
        _snapshot = snapshot;

        if (resetActors)
        {
            ClearVfx3D();
            _recentlyRemovedUnits.Clear();
            _shakeIntensity = 0.0f;
            _cameraPunch = 0.0f;
        }

        bool polarityActive = snapshot.Conduit > 0 || HasEclipsePlayerUnit(snapshot);
        SetPolarityTheme(snapshot.Polarity, polarityActive, instant: resetActors);

        SyncStandees(snapshot, instant: resetActors);
        UpdateHexTileMaterials();
        _overlay.QueueRedraw();
    }

    /// <summary>Applies a brief, purely visual camera dolly-in, FOV kick, and micro-shake on heavy impacts.</summary>
    public void TriggerCameraPunch(float intensity)
    {
        float clamped = Mathf.Clamp(intensity, 0.0f, 1.0f);
        if (clamped <= 0.001f)
        {
            return;
        }

        _cameraPunch = Mathf.Clamp(_cameraPunch + clamped, 0.0f, 1.0f);
        AddCameraShake(clamped * 0.42f);
    }

    /// <summary>Triggers a dramatic visual camera punch and subtle standee shockwave on Boss encounter arrival.</summary>
    public void TriggerBossArrivalImpact()
    {
        EnsureSceneBuilt();
        TriggerCameraPunch(0.68f);
        HitstopRequested?.Invoke(0.060f);

        foreach (UnitStandee3D standee in _standees.Values)
        {
            if (standee.Snapshot?.UnitClass == UnitClass.Boss)
            {
                Vector3 bossPos = standee.Position;
                SpawnRing3D(bossPos + new Vector3(0.0f, 0.10f, 0.0f), AstralPalette.BossAccent, 0.55f, 2.25f, 0.62f);
                SpawnImpactFlash(bossPos + new Vector3(0.0f, 1.05f, 0.0f), AstralPalette.EnemyAccent, 4.4f, 0.36f);
                SpawnSparkBurst3D(bossPos + new Vector3(0.0f, 0.85f, 0.0f), AstralPalette.BossAccent, 12, speedScale: 1.3f);
                TriggerNearbyStandeeRecoil(bossPos, standee.Snapshot.Id, strength: 0.14f);
                break;
            }
        }
    }

    /// <summary>Smoothly shifts the 3D directional key light warmth for Eclipse Solar vs Umbral Polarity.</summary>
    public void SetPolarityTheme(BattlePolarity polarity, bool active, bool instant = false)
    {
        _activePolarity = polarity;
        _polarityLightingActive = active;

        if (_built && instant)
        {
            ApplyPolarityLightingInstant();
        }
    }

    /// <summary>Applies act-specific sky shader, directional/rim lighting, and monolith crystal colors.</summary>
    public void SetActTheme(int actNumber)
    {
        _currentActNumber = actNumber;
        if (_built)
        {
            ApplyActTheme(actNumber);
        }
    }

    public void SetInteractionState(
        CardSnapshot? selectedCard,
        bool commanderStepMode,
        Vector2? cardOriginGlobal,
        UnitId? pickedUpUnitId = null)
    {
        _selectedCard = selectedCard;
        _commanderStepMode = commanderStepMode;
        _cardOriginGlobal = cardOriginGlobal;
        _pickedUpUnitId = pickedUpUnitId;

        if (!_pickedUpUnitId.HasValue)
        {
            _dragCandidateUnitId = null;
            _isDraggingUnit = false;
        }

        if (_built)
        {
            SyncPickedUpStandeeVisuals();
            UpdateHexTileMaterials();
            _overlay.QueueRedraw();
        }
    }

    public void ProcessVisualEvents(IReadOnlyList<IDomainEvent> events)
    {
        EnsureSceneBuilt();

        var critHits = new HashSet<(int Tick, UnitId SourceId, UnitId TargetId)>();
        var shieldBrokenThisBatch = new HashSet<UnitId>();
        foreach (IDomainEvent ev in events)
        {
            if (ev is AttackExecutedEvent atk && atk.IsCritical)
            {
                critHits.Add((atk.Tick, atk.AttackerId, atk.TargetId));
            }
        }

        foreach (IDomainEvent ev in events)
        {
            switch (ev)
            {
                case UnitDeployedEvent dep:
                    if (_standees.TryGetValue(dep.UnitId, out UnitStandee3D? depStandee))
                    {
                        depStandee.TriggerSpawnDrop();
                        Vector3 depFloor = HexToWorld3D(dep.Position) + new Vector3(0.0f, HexTopY, 0.0f);
                        if (depStandee.Snapshot?.UnitClass == UnitClass.Boss)
                        {
                            SpawnRing3D(depFloor + new Vector3(0.0f, 0.10f, 0.0f), AstralPalette.BossAccent, 0.55f, 2.25f, 0.62f);
                            SpawnSparkBurst3D(depFloor + new Vector3(0.0f, 0.85f, 0.0f), AstralPalette.BossAccent, 14, speedScale: 1.35f);
                            SpawnImpactFlash(depFloor + new Vector3(0.0f, 1.05f, 0.0f), AstralPalette.EnemyAccent, 4.4f, 0.36f);
                            TriggerCameraPunch(0.68f);
                            HitstopRequested?.Invoke(0.065f);
                            TriggerNearbyStandeeRecoil(depFloor, dep.UnitId, strength: 0.14f);
                        }
                        else if (depStandee.IsHero)
                        {
                            SpawnRing3D(depFloor + new Vector3(0.0f, 0.08f, 0.0f), AstralPalette.Gold, 0.45f, 1.85f, 0.52f);
                            SpawnSparkBurst3D(depFloor + new Vector3(0.0f, 0.75f, 0.0f), AstralPalette.Gold, 12, speedScale: 1.25f);
                            SpawnImpactFlash(depFloor + new Vector3(0.0f, 0.90f, 0.0f), AstralPalette.Gold, 4.0f, 0.30f);
                            TriggerCameraPunch(0.40f);
                            HitstopRequested?.Invoke(0.065f);
                        }
                        else
                        {
                            Color depCol = dep.Faction == Faction.Player ? AstralPalette.PlayerAccent : AstralPalette.EnemyAccent;
                            SpawnRing3D(depFloor + new Vector3(0.0f, 0.07f, 0.0f), depCol, 0.30f, 1.15f, 0.34f);
                        }
                    }
                    break;

                case AttackExecutedEvent atk:
                    if (_standees.TryGetValue(atk.AttackerId, out UnitStandee3D? attacker) &&
                        TryResolveUnitWorld(atk.TargetId, out Vector3 atkTargetPos, out HexCoord? atkTargetHex))
                    {
                        WeaponVfxProfile profile = ResolveWeaponVfxProfile(attacker.Snapshot);
                        HexCoord fromHex = attacker.Snapshot?.Position ?? World3DToHex(attacker.Position);
                        HexCoord toHex = atkTargetHex ?? World3DToHex(atkTargetPos);
                        int hexDist = fromHex.DistanceTo(toHex);

                        Vector3 from3D = attacker.Position + new Vector3(0.0f, 0.78f, 0.0f);
                        Vector3 to3D = atkTargetPos + new Vector3(0.0f, 0.75f, 0.0f);
                        Color attackColor = atk.IsCritical ? AstralPalette.Gold : profile.PrimaryColor;

                        if (hexDist <= 1)
                        {
                            attacker.TriggerMeleeAttack(atkTargetPos, atk.IsCritical);
                            SpawnSlashArc25D(attacker.Position, atkTargetPos, attackColor, atk.IsCritical);
                        }
                        else
                        {
                            attacker.TriggerRangedRecoil(atkTargetPos, isAbility: false);
                            Vector3 delta = to3D - from3D;
                            Vector3 dir = delta.LengthSquared() > 1e-5f ? delta.Normalized() : Vector3.Right;
                            SpawnImpactBurst25D(from3D + (dir * 0.35f), profile.PrimaryColor, style: 0.0f, scale: 0.72f, duration: 0.13f);

                            if (profile.UsesDirectionalBolt)
                            {
                                SpawnDirectionalBolt25D(from3D, to3D, attackColor, duration: 0.12f);
                            }
                            else
                            {
                                SpawnEnergyBeam25D(
                                    from3D,
                                    to3D,
                                    attackColor,
                                    width: atk.IsCritical ? 0.44f : 0.28f,
                                    duration: atk.IsCritical ? 0.22f : 0.16f);
                            }
                        }
                    }
                    break;

                case DamageDealtEvent dmg:
                    Vector3 hitWorld = ResolveUnitOrHexWorld(dmg.TargetId, dmg.TargetPosition) + new Vector3(0.0f, 0.75f, 0.0f);
                    bool isCritical = dmg.SourceId.HasValue && critHits.Contains((dmg.Tick, dmg.SourceId.Value, dmg.TargetId));
                    if (_standees.TryGetValue(dmg.TargetId, out UnitStandee3D? victim))
                    {
                        victim.TriggerHitFlash(isCritical);
                        if (dmg.SourceId.HasValue && TryResolveUnitWorld(dmg.SourceId.Value, out Vector3 srcPos, out _))
                        {
                            victim.TriggerHitRecoil(srcPos, isCritical ? 0.30f : 0.17f, isCritical);
                        }
                    }

                    UnitSnapshot? victimSnap = _snapshot?.Units.FirstOrDefault(u => u.Id == dmg.TargetId);
                    UnitSnapshot? sourceSnap = dmg.SourceId.HasValue
                        ? (_standees.TryGetValue(dmg.SourceId.Value, out UnitStandee3D? srcStandee)
                            ? srcStandee.Snapshot
                            : _snapshot?.Units.FirstOrDefault(u => u.Id == dmg.SourceId.Value))
                        : null;
                    WeaponVfxProfile srcProfile = ResolveWeaponVfxProfile(sourceSnap);
                    bool isBioHit = srcProfile.ImpactBurstStyle > 0.5f ||
                        (dmg.DamageType == DamageType.Flux &&
                         (!dmg.SourceId.HasValue && victimSnap?.Statuses.ContainsKey(StatusType.Blight) == true));

                    Color dmgCol = isCritical
                        ? AstralPalette.Gold
                        : dmg.DamageType switch
                        {
                            DamageType.Flux => isBioHit ? new Color(0.55f, 1.0f, 0.35f, 1.0f) : AstralPalette.FluxViolet,
                            DamageType.True => AstralPalette.Gold,
                            _ => AstralPalette.HpRed
                        };
                    string label = isCritical
                        ? $"CRIT! -{dmg.FinalAmount}"
                        : dmg.ShieldAbsorbed > 0 && dmg.HpDamage == 0
                            ? $"(-{dmg.ShieldAbsorbed} SHD)"
                            : $"-{dmg.FinalAmount}";
                    int fontSize = isCritical ? 20 : (dmg.IsAbilityDamage ? 17 : 15);
                    SpawnFloatingText(hitWorld + new Vector3(0.0f, 0.35f, 0.0f), label, dmgCol, fontSize);
                    SpawnImpactFlash(hitWorld, dmgCol, isCritical ? 3.6f : (dmg.IsAbilityDamage ? 3.2f : 1.8f), isCritical ? 0.24f : 0.18f);

                    Color burstCol = isCritical ? AstralPalette.Gold : (isBioHit ? new Color(0.55f, 1.0f, 0.35f, 1.0f) : dmgCol);
                    SpawnImpactBurst25D(
                        hitWorld,
                        burstCol,
                        style: isBioHit ? 1.0f : 0.0f,
                        scale: isCritical ? 1.75f : (dmg.IsAbilityDamage ? 1.40f : 1.08f),
                        duration: isCritical ? 0.28f : 0.21f);

                    bool heavyOrCrit = isCritical || dmg.FinalAmount >= 18;
                    SpawnSparkBurst3D(
                        hitWorld,
                        heavyOrCrit ? AstralPalette.Gold : dmgCol,
                        heavyOrCrit ? 10 : 4,
                        speedScale: heavyOrCrit ? 1.2f : 0.9f);

                    if (dmg.ShieldAbsorbed > 0 && (victimSnap is null || victimSnap.Shield <= 0) && shieldBrokenThisBatch.Add(dmg.TargetId))
                    {
                        SpawnRing3D(hitWorld - new Vector3(0.0f, 0.65f, 0.0f), AstralPalette.ShieldCyan, 0.40f, 1.35f, 0.34f);
                        SpawnImpactBurst25D(hitWorld, AstralPalette.ShieldCyan, style: 2.0f, scale: 1.65f, duration: 0.30f);
                        SpawnSparkBurst3D(hitWorld, AstralPalette.ShieldCyan, 8, speedScale: 1.15f);
                        SpawnFloatingText(hitWorld + new Vector3(0.0f, 0.72f, 0.0f), "SHIELD BROKEN!", AstralPalette.ShieldCyan, 15, 1.0f);
                    }

                    if (isCritical)
                    {
                        AddCameraShake(0.38f);
                        TriggerCameraPunch(0.42f);
                        HitstopRequested?.Invoke(0.055f);
                    }
                    else if (dmg.FinalAmount >= 18 || dmg.IsAbilityDamage)
                    {
                        AddCameraShake(dmg.IsAbilityDamage ? 0.32f : 0.22f);
                        if (dmg.FinalAmount >= 22)
                        {
                            TriggerCameraPunch(0.22f);
                        }
                    }
                    break;

                case ShieldGainedEvent shd:
                    if (_standees.TryGetValue(shd.TargetId, out UnitStandee3D? shdStandee))
                    {
                        SpawnRing3D(shdStandee.Position + new Vector3(0.0f, 0.08f, 0.0f), AstralPalette.ShieldCyan, 0.45f, 1.15f, 0.32f);
                        SpawnImpactBurst25D(shdStandee.Position + new Vector3(0.0f, 0.82f, 0.0f), AstralPalette.ShieldCyan, style: 2.0f, scale: 1.45f, duration: 0.32f);
                        SpawnFloatingText(shdStandee.HeadWorldPosition, $"+{shd.Amount} SHD", AstralPalette.ShieldCyan, 13);
                    }
                    break;

                case HealAppliedEvent heal:
                    if (_standees.TryGetValue(heal.TargetId, out UnitStandee3D? healStandee))
                    {
                        SpawnFloatingText(healStandee.HeadWorldPosition, $"+{heal.Amount} HP", AstralPalette.HpGreen, 13);
                    }
                    break;

                case AbilityCastEvent cast:
                    if (_standees.TryGetValue(cast.CasterId, out UnitStandee3D? caster))
                    {
                        caster.TriggerAbilityCast();
                        WeaponVfxProfile castProfile = ResolveWeaponVfxProfile(caster.Snapshot);
                        bool isBoss = caster.Snapshot?.UnitClass == UnitClass.Boss;
                        Color castCol = isBoss
                            ? AstralPalette.BossAccent
                            : (castProfile.ImpactBurstStyle > 0.5f ? castProfile.PrimaryColor : AstralPalette.FluxViolet);

                        SpawnRing3D(caster.Position + new Vector3(0.0f, 0.10f, 0.0f), AstralPalette.ManaBlue, 0.50f, 1.55f, 0.42f);
                        SpawnImpactFlash(caster.Position + new Vector3(0.0f, 0.85f, 0.0f), castCol, 3.6f, 0.28f);
                        SpawnImpactBurst25D(
                            caster.Position + new Vector3(0.0f, 0.88f, 0.0f),
                            castCol,
                            style: castProfile.ImpactBurstStyle,
                            scale: isBoss ? 1.85f : 1.45f,
                            duration: 0.28f);

                        if (isBoss)
                        {
                            AddCameraShake(0.65f);
                            HitstopRequested?.Invoke(0.065f);
                        }

                        if (cast.PrimaryTargetId.HasValue && TryResolveUnitWorld(cast.PrimaryTargetId.Value, out Vector3 castTargetPos, out HexCoord? castTargetHex))
                        {
                            HexCoord castFromHex = caster.Snapshot?.Position ?? World3DToHex(caster.Position);
                            HexCoord castToHex = castTargetHex ?? World3DToHex(castTargetPos);
                            int castHexDist = castFromHex.DistanceTo(castToHex);

                            if (castHexDist <= 1)
                            {
                                Color cleaveCol = isBoss ? AstralPalette.BossAccent : AstralPalette.Gold.Lerp(AstralPalette.FluxViolet, 0.45f);
                                SpawnSlashArc25D(caster.Position, castTargetPos, cleaveCol, isCritical: true);
                            }
                            else
                            {
                                Vector3 castFrom3D = caster.Position + new Vector3(0.0f, 0.85f, 0.0f);
                                Vector3 castTo3D = castTargetPos + new Vector3(0.0f, 0.78f, 0.0f);
                                if (castProfile.UsesDirectionalBolt)
                                {
                                    SpawnDirectionalBolt25D(castFrom3D, castTo3D, castCol, duration: 0.14f, boltLength: 1.65f, boltWidth: 0.56f);
                                }
                                else
                                {
                                    SpawnEnergyBeam25D(castFrom3D, castTo3D, castCol, width: isBoss ? 0.62f : 0.48f, duration: 0.24f);
                                }

                                SpawnImpactBurst25D(
                                    castTo3D,
                                    castCol,
                                    style: castProfile.ImpactBurstStyle,
                                    scale: isBoss ? 1.75f : 1.45f,
                                    duration: 0.26f);
                            }
                        }
                    }
                    break;

                case StatusAppliedEvent st:
                    if (TryResolveUnitWorld(st.TargetId, out Vector3 statusPos, out _))
                    {
                        SpawnSparkBurst3D(
                            statusPos + new Vector3(0.0f, 0.68f, 0.0f),
                            ResolveStatusBurstColor(st.Status),
                            4,
                            speedScale: 0.75f);
                    }

                    if (st.TriggeredFreeze && _standees.TryGetValue(st.TargetId, out UnitStandee3D? frozen))
                    {
                        SpawnRing3D(frozen.Position + new Vector3(0.0f, 0.10f, 0.0f), AstralPalette.ShieldCyan, 0.40f, 1.25f, 0.46f);
                        SpawnFloatingText(frozen.HeadWorldPosition, "FROZEN!", AstralPalette.ShieldCyan, 16);
                    }
                    break;

                case UnitBlinkedEvent blink:
                    Vector3 fromWorld = HexToWorld3D(blink.From) + new Vector3(0.0f, HexTopY + 0.65f, 0.0f);
                    Vector3 toFloor = HexToWorld3D(blink.To) + new Vector3(0.0f, HexTopY, 0.0f);
                    SpawnEnergyBeam25D(fromWorld, toFloor + new Vector3(0.0f, 0.65f, 0.0f), AstralPalette.PlayerAccent, width: 0.26f, duration: 0.24f);
                    SpawnRing3D(toFloor + new Vector3(0.0f, 0.06f, 0.0f), AstralPalette.PlayerAccent, 0.35f, 1.25f, 0.36f);
                    if (_standees.TryGetValue(blink.UnitId, out UnitStandee3D? blinkStandee))
                    {
                        blinkStandee.TriggerBlinkTo(toFloor);
                    }
                    break;

                case UnitPromotedEvent promo:
                    Vector3 promoFloor = HexToWorld3D(promo.Position) + new Vector3(0.0f, HexTopY, 0.0f);
                    SpawnRing3D(promoFloor + new Vector3(0.0f, 0.08f, 0.0f), AstralPalette.Gold, 0.50f, 1.80f, 0.56f);
                    SpawnSparkBurst3D(promoFloor + new Vector3(0.0f, 0.80f, 0.0f), AstralPalette.Gold, 12, speedScale: 1.25f);
                    SpawnImpactFlash(promoFloor + new Vector3(0.0f, 0.9f, 0.0f), AstralPalette.Gold, 4.2f, 0.35f);
                    SpawnFloatingText(promoFloor + new Vector3(0.0f, 1.55f, 0.0f), $"PROMOTED ★{promo.NewTier}!", AstralPalette.Gold, 18, 1.15f);
                    if (_standees.TryGetValue(promo.UnitId, out UnitStandee3D? promoStandee))
                    {
                        promoStandee.TriggerPromoteBurst();
                    }

                    TriggerCameraPunch(promo.NewTier >= 3 ? 0.52f : 0.32f);
                    HitstopRequested?.Invoke(promo.NewTier >= 3 ? 0.062f : 0.040f);
                    break;

                case UnitDiedEvent died:
                    Vector3 deathFloor = HexToWorld3D(died.LastPosition) + new Vector3(0.0f, HexTopY, 0.0f);
                    Color deathCol = died.Faction == Faction.Player ? AstralPalette.HpRed : AstralPalette.FluxViolet;
                    SpawnRing3D(deathFloor + new Vector3(0.0f, 0.08f, 0.0f), deathCol, 0.35f, 1.45f, 0.45f);
                    SpawnSparkBurst3D(deathFloor + new Vector3(0.0f, 0.70f, 0.0f), deathCol, 12, speedScale: 1.2f);
                    SpawnImpactFlash(deathFloor + new Vector3(0.0f, 0.7f, 0.0f), deathCol, 3.8f, 0.28f);
                    AddCameraShake(0.42f);
                    bool isHighValueDeath = _recentlyRemovedUnits.TryGetValue(died.UnitId, out var removedInfo) && removedInfo.IsHighValue;
                    TriggerCameraPunch(isHighValueDeath ? 0.52f : 0.26f);
                    HitstopRequested?.Invoke(isHighValueDeath ? 0.075f : 0.032f);
                    break;

                case PolarityShiftedEvent pol:
                    SetPolarityTheme(pol.NewPolarity, active: true);
                    Color polColor = pol.NewPolarity == BattlePolarity.Solar
                        ? AstralPalette.SolarAmber
                        : AstralPalette.UmbralViolet;
                    Vector3 boardCenter = new(0.0f, HexTopY + 0.12f, 0.0f);
                    SpawnRing3D(boardCenter, polColor, 0.85f, 3.20f, 0.62f);
                    SpawnImpactFlash(boardCenter + new Vector3(0.0f, 1.15f, 0.0f), polColor, 3.8f, 0.36f);
                    TriggerCameraPunch(0.30f);
                    break;
            }
        }

        _recentlyRemovedUnits.Clear();
    }

    public override void _Process(double delta)
    {
        if (!_built)
        {
            return;
        }

        float dt = (float)delta;
        _animTime += dt;

        UpdateCameraMotion(dt);
        UpdatePolarityLighting(dt);
        UpdateMonoliths();
        UpdateVfx3D(dt);

        if (_snapshot is not null)
        {
            _overlay.QueueRedraw();
        }
    }

    public override void _GuiInput(InputEvent @event)
    {
        if (@event is InputEventMouseMotion motion)
        {
            _mousePos = motion.Position;
            UpdateHover(motion.Position);

            if (_dragCandidateUnitId.HasValue && !_isDraggingUnit &&
                motion.Position.DistanceTo(_dragStartScreenPos) >= 8.0f)
            {
                _isDraggingUnit = true;
                _pickedUpUnitId = _dragCandidateUnitId;
                UnitPickupChanged?.Invoke(_pickedUpUnitId);
                SyncPickedUpStandeeVisuals();
                UpdateHexTileMaterials();
            }

            if (_isDraggingUnit)
            {
                SyncPickedUpStandeeVisuals();
            }

            if (_selectedCard is not null || _pickedUpUnitId.HasValue)
            {
                _overlay.QueueRedraw();
            }
        }
        else if (@event is InputEventMouseButton btn && btn.ButtonIndex == MouseButton.Left)
        {
            _mousePos = btn.Position;
            UpdateHover(btn.Position);

            if (btn.Pressed)
            {
                if (_hoveredHex.HasValue)
                {
                    // Start a drag/click candidate when pressing on a repositionable unit placed this round.
                    if (_selectedCard is null && !_commanderStepMode && !_pickedUpUnitId.HasValue && _snapshot is not null)
                    {
                        UnitSnapshot? candidate = _snapshot.Units.FirstOrDefault(u => u.Position == _hoveredHex.Value);
                        if (candidate is not null && candidate.CanReposition)
                        {
                            _dragCandidateUnitId = candidate.Id;
                            _dragOriginHex = _hoveredHex.Value;
                            _dragStartScreenPos = btn.Position;
                            _isDraggingUnit = false;
                            AcceptEvent();
                            return;
                        }
                    }

                    HexClicked?.Invoke(_hoveredHex.Value);
                    AcceptEvent();
                }
            }
            else if (_dragCandidateUnitId.HasValue)
            {
                UnitId candId = _dragCandidateUnitId.Value;
                HexCoord originHex = _dragOriginHex;
                bool wasDrag = _isDraggingUnit;
                _dragCandidateUnitId = null;
                _isDraggingUnit = false;

                if (wasDrag)
                {
                    if (_hoveredHex.HasValue && _hoveredHex.Value != originHex)
                    {
                        UnitRepositionRequested?.Invoke(candId, _hoveredHex.Value);
                    }
                    else
                    {
                        _pickedUpUnitId = null;
                        UnitPickupChanged?.Invoke(null);
                        SyncPickedUpStandeeVisuals();
                        UpdateHexTileMaterials();
                        _overlay.QueueRedraw();
                    }
                }
                else
                {
                    // Quick click without dragging -> click-to-pickup flow in BattleScreen.
                    HexClicked?.Invoke(originHex);
                }

                AcceptEvent();
            }
        }
        else if (@event is InputEventMouseButton rbtn && rbtn.Pressed && rbtn.ButtonIndex == MouseButton.Right)
        {
            if (_pickedUpUnitId.HasValue || _dragCandidateUnitId.HasValue)
            {
                _pickedUpUnitId = null;
                _dragCandidateUnitId = null;
                _isDraggingUnit = false;
                UnitPickupChanged?.Invoke(null);
                SyncPickedUpStandeeVisuals();
                UpdateHexTileMaterials();
                _overlay.QueueRedraw();
                AcceptEvent();
            }
        }
    }

    private void OnMouseExited()
    {
        if (_hoveredHex.HasValue)
        {
            _hoveredHex = null;
            HexHovered?.Invoke(null);
            UpdateHexTileMaterials();
            _overlay.QueueRedraw();
        }
    }

    private void EnsureSceneBuilt()
    {
        if (_built)
        {
            return;
        }

        _built = true;

        _viewportContainer = new SubViewportContainer
        {
            Name = "BoardViewportContainer",
            Stretch = true,
            MouseFilter = MouseFilterEnum.Ignore
        };
        _viewportContainer.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        AddChild(_viewportContainer);

        _viewport = new SubViewport
        {
            Name = "BoardViewport",
            RenderTargetUpdateMode = SubViewport.UpdateMode.Always,
            Msaa3D = Viewport.Msaa.Msaa4X,
            OwnWorld3D = true,
            TransparentBg = false
        };
        _viewportContainer.AddChild(_viewport);

        BuildEnvironmentAndCamera();
        BuildLightingRig();
        BuildAtmosphericBackdrop();
        BuildHexBoardSlabs();

        _standeeLayer = new Node3D { Name = "StandeeLayer" };
        _viewport.AddChild(_standeeLayer);

        _vfxLayer = new Node3D { Name = "Vfx3DLayer" };
        _viewport.AddChild(_vfxLayer);
        PreloadVfxShaders();

        _overlay = new Control
        {
            Name = "TacticalOverlay2D",
            MouseFilter = MouseFilterEnum.Ignore
        };
        _overlay.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        _overlay.Draw += OnOverlayDraw;
        AddChild(_overlay);

        if (_currentActNumber != 1)
        {
            ApplyActTheme(_currentActNumber);
        }
        else
        {
            ApplyPolarityLightingInstant();
        }
    }

    private void BuildEnvironmentAndCamera()
    {
        var env = new Godot.Environment
        {
            BackgroundMode = Godot.Environment.BGMode.Color,
            BackgroundColor = new Color(0x06 / 255.0f, 0x08 / 255.0f, 0x12 / 255.0f, 1.0f),
            AmbientLightSource = Godot.Environment.AmbientSource.Color,
            AmbientLightColor = new Color(0.15f, 0.18f, 0.30f, 1.0f),
            AmbientLightEnergy = 0.65f,
            TonemapMode = Godot.Environment.ToneMapper.Aces,
            GlowEnabled = true,
            GlowIntensity = 0.75f,
            GlowBloom = 0.25f,
            GlowHdrThreshold = 0.9f,
            FogEnabled = true,
            FogLightColor = new Color(0x0C / 255.0f, 0x10 / 255.0f, 0x24 / 255.0f, 1.0f),
            FogDensity = 0.018f
        };
        _viewport.AddChild(new WorldEnvironment { Name = "WorldEnv", Environment = env });

        _camera = new Camera3D
        {
            Name = "BattleCamera3D",
            Fov = BaseCameraFov,
            Current = true,
            Position = BaseCameraPos
        };
        _viewport.AddChild(_camera);
        _camera.LookAtFromPosition(BaseCameraPos, CameraLookTarget, Vector3.Up);
    }

    private void BuildLightingRig()
    {
        _keyLight = new DirectionalLight3D
        {
            Name = "StarlightKey",
            LightColor = new Color(0.84f, 0.90f, 1.0f, 1.0f),
            LightEnergy = 1.25f,
            ShadowEnabled = true
        };
        _viewport.AddChild(_keyLight);
        _keyLight.LookAtFromPosition(new Vector3(-7.0f, 12.0f, 6.0f), Vector3.Zero, Vector3.Up);

        _playerRimLight = new OmniLight3D
        {
            Name = "PlayerCyanRim",
            Position = new Vector3(-5.5f, 3.2f, 1.5f),
            LightColor = AstralPalette.PlayerAccent,
            LightEnergy = 2.4f,
            OmniRange = 12.0f
        };
        _viewport.AddChild(_playerRimLight);

        _enemyRimLight = new OmniLight3D
        {
            Name = "EnemyCrimsonRim",
            Position = new Vector3(5.5f, 3.2f, -1.0f),
            LightColor = new Color(0.94f, 0.26f, 0.58f, 1.0f),
            LightEnergy = 2.4f,
            OmniRange = 12.0f
        };
        _viewport.AddChild(_enemyRimLight);
    }

    private void BuildAtmosphericBackdrop()
    {
        // Abyssal cosmic void plane beneath the floating hex platform
        var voidMesh = new PlaneMesh { Size = new Vector2(54.0f, 40.0f) };
        Shader? skyShader = ArtRegistry.LoadShaderSafe(AstralSkyShaderPath);
        Material voidMat;
        if (skyShader is not null)
        {
            _voidShaderMat = new ShaderMaterial { Shader = skyShader };
            _voidShaderMat.SetShaderParameter("drift_speed", 0.025f);
            _voidShaderMat.SetShaderParameter("nebula_intensity", 0.95f);
            _voidShaderMat.SetShaderParameter("star_density", 1.1f);
            _voidShaderMat.SetShaderParameter("uv_scale", 3.8f);
            voidMat = _voidShaderMat;
        }
        else
        {
            _voidFallbackMat = new StandardMaterial3D
            {
                ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
                AlbedoColor = new Color(0.03f, 0.04f, 0.09f, 1.0f)
            };
            voidMat = _voidFallbackMat;
        }

        _viewport.AddChild(new MeshInstance3D
        {
            Name = "AbyssalVoidPlane",
            Mesh = voidMesh,
            MaterialOverride = voidMat,
            Position = new Vector3(0.0f, -1.6f, -1.0f)
        });

        // Distant softly tinted astral breach horizon backdrop
        Texture2D? backdropTex = ArtRegistry.GetBackdrop("bg_astral_breach");
        if (backdropTex is not null)
        {
            var bgMat = new StandardMaterial3D
            {
                ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
                Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
                AlbedoTexture = backdropTex,
                AlbedoColor = new Color(0.45f, 0.48f, 0.70f, 0.42f),
                CullMode = BaseMaterial3D.CullModeEnum.Disabled
            };
            var bgPlane = new MeshInstance3D
            {
                Name = "AstralHorizonBackdrop",
                Mesh = new QuadMesh { Size = new Vector2(36.0f, 19.0f) },
                MaterialOverride = bgMat,
                Position = new Vector3(0.0f, 1.4f, -11.5f),
                RotationDegrees = new Vector3(-18.0f, 0.0f, 0.0f)
            };
            _viewport.AddChild(bgPlane);
        }

        // 8 floating fractured obsidian monolith pillars around the arena perimeter
        BuildPerimeterMonoliths();

        // Rising astral dust embers
        var emberMat = new ParticleProcessMaterial
        {
            EmissionShape = ParticleProcessMaterial.EmissionShapeEnum.Box,
            EmissionBoxExtents = new Vector3(7.5f, 0.4f, 5.2f),
            Gravity = new Vector3(0.0f, 0.34f, 0.0f),
            InitialVelocityMin = 0.12f,
            InitialVelocityMax = 0.40f,
            ScaleMin = 0.6f,
            ScaleMax = 1.4f,
            Color = new Color(0.48f, 0.86f, 1.0f, 0.72f)
        };
        var emberDrawMat = new StandardMaterial3D
        {
            ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
            Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
            BlendMode = BaseMaterial3D.BlendModeEnum.Add,
            BillboardMode = BaseMaterial3D.BillboardModeEnum.Particles,
            AlbedoColor = new Color(0.58f, 0.90f, 1.0f, 0.65f)
        };
        var embers = new GpuParticles3D
        {
            Name = "AstralDustEmbers",
            Amount = 96,
            Lifetime = 5.5f,
            Preprocess = 2.0f,
            Emitting = true,
            ProcessMaterial = emberMat,
            DrawPass1 = new QuadMesh
            {
                Size = new Vector2(0.08f, 0.08f),
                Material = emberDrawMat
            },
            Position = new Vector3(0.0f, -0.3f, 0.0f)
        };
        _viewport.AddChild(embers);
    }

    private void BuildPerimeterMonoliths()
    {
        var monolithRoot = new Node3D { Name = "Monoliths" };
        _viewport.AddChild(monolithRoot);

        var bodyMat = new StandardMaterial3D
        {
            AlbedoColor = new Color(0.045f, 0.055f, 0.095f, 1.0f),
            Metallic = 0.68f,
            Roughness = 0.34f
        };

        // Angles chosen around perimeter avoiding bottom-center camera sightline
        float[] anglesDeg = [-155f, -125f, -95f, -65f, -25f, 12f, 168f, 205f];
        for (int i = 0; i < anglesDeg.Length; i++)
        {
            float rad = Mathf.DegToRad(anglesDeg[i]);
            float x = Mathf.Cos(rad) * 8.1f;
            float z = Mathf.Sin(rad) * 5.6f;
            float baseY = -0.55f + ((i % 3) * 0.25f);
            float height = 2.2f + ((i % 4) * 0.55f);

            var pillar = new Node3D
            {
                Name = $"Monolith_{i}",
                Position = new Vector3(x, baseY, z),
                RotationDegrees = new Vector3((i % 2 == 0 ? 5.0f : -4.0f), -anglesDeg[i] + 90.0f, (i % 3 - 1) * 4.5f)
            };

            pillar.AddChild(new MeshInstance3D
            {
                Mesh = new BoxMesh { Size = new Vector3(0.58f, height, 0.48f) },
                MaterialOverride = bodyMat
            });

            Color runeCol = x < 0.0f ? AstralPalette.PlayerAccent : AstralPalette.FluxViolet;
            var runeMat = new StandardMaterial3D
            {
                AlbedoColor = runeCol.Darkened(0.3f),
                EmissionEnabled = true,
                Emission = runeCol,
                EmissionEnergyMultiplier = 1.9f
            };
            pillar.AddChild(new MeshInstance3D
            {
                Mesh = new BoxMesh { Size = new Vector3(0.10f, height * 0.65f, 0.06f) },
                MaterialOverride = runeMat,
                Position = new Vector3(0.0f, 0.08f, 0.24f)
            });

            monolithRoot.AddChild(pillar);
            _monoliths.Add(new MonolithProp
            {
                Root = pillar,
                RuneMaterial = runeMat,
                IsLeftSide = x < 0.0f,
                BaseY = baseY,
                Phase = i * 0.85f,
                Speed = 1.15f + ((i % 3) * 0.2f)
            });
        }
    }

    private void BuildHexBoardSlabs()
    {
        _boardRoot = new Node3D { Name = "HexBoardSlabs" };
        _viewport.AddChild(_boardRoot);

        ArrayMesh hexPrismMesh = CreateBeveledHexPrismMesh(HexSlabOuterRadius, HexSlabTopRadius, HexSlabHeight);
        Shader? hexShader = ArtRegistry.LoadShaderSafe(HexTileShaderPath);

        for (int row = 0; row < BattlefieldGrid.DefaultRows; row++)
        {
            for (int col = 0; col < BattlefieldGrid.DefaultColumns; col++)
            {
                HexCoord coord = HexCoord.FromOffset(col, row);
                Vector3 pos = HexToWorld3D(coord);

                ShaderMaterial? sm = null;
                StandardMaterial3D? fb = null;
                Material mat;
                if (hexShader is not null)
                {
                    sm = new ShaderMaterial { Shader = hexShader };
                    mat = sm;
                }
                else
                {
                    fb = new StandardMaterial3D
                    {
                        Metallic = 0.35f,
                        Roughness = 0.35f,
                        EmissionEnabled = true
                    };
                    mat = fb;
                }

                var slab = new MeshInstance3D
                {
                    Name = $"Hex_{col}_{row}",
                    Mesh = hexPrismMesh,
                    MaterialOverride = mat,
                    Position = pos
                };
                _boardRoot.AddChild(slab);

                _hexTiles[coord] = new HexTileVisual
                {
                    Coord = coord,
                    Mesh = slab,
                    ShaderMat = sm,
                    FallbackMat = fb
                };
            }
        }

        UpdateHexTileMaterials();
    }

    private static ArrayMesh CreateBeveledHexPrismMesh(float outerRadius, float topRadius, float height)
    {
        float topY = height * 0.5f;
        float bevelY = topY - 0.06f;
        float botY = -height * 0.5f;

        var topRing = new Vector3[6];
        var shoulderRing = new Vector3[6];
        var bottomRing = new Vector3[6];

        for (int i = 0; i < 6; i++)
        {
            float angle = Mathf.DegToRad((60.0f * i) - 30.0f);
            float cos = Mathf.Cos(angle);
            float sin = Mathf.Sin(angle);
            topRing[i] = new Vector3(topRadius * cos, topY, topRadius * sin);
            shoulderRing[i] = new Vector3(outerRadius * cos, bevelY, outerRadius * sin);
            bottomRing[i] = new Vector3(outerRadius * cos, botY, outerRadius * sin);
        }

        var topCenter = new Vector3(0.0f, topY, 0.0f);
        var botCenter = new Vector3(0.0f, botY, 0.0f);

        var st = new SurfaceTool();
        st.Begin(Mesh.PrimitiveType.Triangles);

        void EmitTri(Vector3 a, Vector3 b, Vector3 c)
        {
            EmitVertex(st, a, outerRadius);
            EmitVertex(st, b, outerRadius);
            EmitVertex(st, c, outerRadius);
        }

        for (int i = 0; i < 6; i++)
        {
            int next = (i + 1) % 6;

            // Top face (+Y normal, Godot CW front-face winding)
            EmitTri(topCenter, topRing[i], topRing[next]);

            // Chamfered bevel skirt (outward + upward normal)
            EmitTri(topRing[next], topRing[i], shoulderRing[i]);
            EmitTri(topRing[next], shoulderRing[i], shoulderRing[next]);

            // Vertical outer wall (outward normal)
            EmitTri(shoulderRing[next], shoulderRing[i], bottomRing[i]);
            EmitTri(shoulderRing[next], bottomRing[i], bottomRing[next]);

            // Bottom cap (-Y normal)
            EmitTri(botCenter, bottomRing[next], bottomRing[i]);
        }

        st.GenerateNormals();
        return st.Commit();
    }

    private static void EmitVertex(SurfaceTool st, Vector3 pos, float outerRadius)
    {
        // Aligned with hex_tile.gdshader sdHexagon(UV - 0.5, 0.485)
        float u = 0.5f + (0.485f * (pos.X / outerRadius));
        float v = 0.5f + (0.485f * (pos.Z / outerRadius));
        st.SetUV(new Vector2(u, v));
        st.AddVertex(pos);
    }

    private void SyncStandees(BattleSnapshot snapshot, bool instant)
    {
        var aliveIds = new HashSet<UnitId>();
        foreach (UnitSnapshot unit in snapshot.Units)
        {
            aliveIds.Add(unit.Id);
            bool isNew = !_standees.TryGetValue(unit.Id, out UnitStandee3D? standee);
            if (isNew || standee is null)
            {
                standee = new UnitStandee3D { Name = $"Standee_{unit.Id.Value}" };
                _standeeLayer.AddChild(standee);
                _standees[unit.Id] = standee;
            }

            Vector3 targetPos = HexToWorld3D(unit.Position) + new Vector3(0.0f, HexTopY, 0.0f);
            standee.SyncState(unit, targetPos, instant || isNew);
            if (unit.UnitClass == UnitClass.Commander && unit.Faction == Faction.Player)
            {
                standee.ApplyHeroCosmetics(_playerCommanderCosmetics);
            }
        }

        var deadIds = _standees.Keys.Where(id => !aliveIds.Contains(id)).ToList();
        foreach (UnitId deadId in deadIds)
        {
            UnitStandee3D deadStandee = _standees[deadId];
            if (!instant)
            {
                _recentlyRemovedUnits[deadId] = (deadStandee.IsLarge || deadStandee.IsHero, deadStandee.Position);
            }

            deadStandee.QueueFree();
            _standees.Remove(deadId);
        }

        SyncPickedUpStandeeVisuals();
    }

    /// <summary>Updates the 3D Hero Cosmetic trophies rendered on the player's Commander standee.</summary>
    public void SetPlayerCommanderCosmetics(IReadOnlyList<HeroCosmeticDefinition>? cosmetics)
    {
        _playerCommanderCosmetics = cosmetics ?? [];
        foreach (UnitStandee3D standee in _standees.Values)
        {
            if (standee.Snapshot is { UnitClass: UnitClass.Commander, Faction: Faction.Player })
            {
                standee.ApplyHeroCosmetics(_playerCommanderCosmetics);
            }
        }
    }

    private void SyncPickedUpStandeeVisuals()
    {
        Vector3? dragPreviewWorldPos = null;
        if (_pickedUpUnitId.HasValue && _isDraggingUnit && _hoveredHex.HasValue && _session is not null)
        {
            if (_session.Battle.IsValidRepositionDestination(_pickedUpUnitId.Value, _hoveredHex.Value))
            {
                dragPreviewWorldPos = HexToWorld3D(_hoveredHex.Value) + new Vector3(0.0f, HexTopY, 0.0f);
            }
        }

        foreach ((UnitId id, UnitStandee3D standee) in _standees)
        {
            bool picked = _pickedUpUnitId.HasValue && _pickedUpUnitId.Value == id;
            standee.SetPickedUp(picked, picked ? dragPreviewWorldPos : null);
        }
    }

    private void UpdateHexTileMaterials()
    {
        UnitSnapshot? commander = _snapshot?.Units.FirstOrDefault(u => u.UnitClass == UnitClass.Commander && u.Faction == Faction.Player);

        foreach (HexTileVisual tile in _hexTiles.Values)
        {
            (Color baseCol, Color edgeCol) = GetZoneColors3D(tile.Coord);
            HexHighlightKind highlight = ClassifyHighlight(tile.Coord, commander);

            Color highlightCol = highlight switch
            {
                HexHighlightKind.Promote => AstralPalette.Gold,
                HexHighlightKind.RepositionSwap => AstralPalette.AccentBrass,
                HexHighlightKind.CommanderStep => AstralPalette.HpGreen,
                HexHighlightKind.Reposition => AstralPalette.PlayerAccent,
                _ => AstralPalette.PlayerAccent
            };
            float highlightStrength = highlight != HexHighlightKind.None ? 0.88f : 0.0f;
            float hoverStrength = _hoveredHex.HasValue && _hoveredHex.Value == tile.Coord ? 1.0f : 0.0f;
            float breachStrength = _snapshot is not null && _snapshot.UpcomingBreaches.Any(b => b.Position == tile.Coord) ? 1.0f : 0.0f;

            if (tile.ShaderMat is not null)
            {
                tile.ShaderMat.SetShaderParameter("base_color", baseCol);
                tile.ShaderMat.SetShaderParameter("edge_color", edgeCol);
                tile.ShaderMat.SetShaderParameter("highlight_color", highlightCol);
                tile.ShaderMat.SetShaderParameter("highlight_strength", highlightStrength);
                tile.ShaderMat.SetShaderParameter("hover_strength", hoverStrength);
                tile.ShaderMat.SetShaderParameter("breach_strength", breachStrength);
            }
            else if (tile.FallbackMat is not null)
            {
                Color albedo = baseCol;
                Color emission = edgeCol * 0.25f;

                if (highlightStrength > 0.0f)
                {
                    albedo = albedo.Lerp(highlightCol, 0.32f);
                    emission = highlightCol * 0.65f;
                }

                if (breachStrength > 0.0f)
                {
                    albedo = albedo.Lerp(AstralPalette.BreachWarning, 0.35f);
                    emission = AstralPalette.BreachWarning * 0.85f;
                }

                if (hoverStrength > 0.0f)
                {
                    albedo = albedo.Lerp(Colors.White, 0.28f);
                    emission = AstralPalette.HoverOutline * 0.8f;
                }

                tile.FallbackMat.AlbedoColor = albedo;
                tile.FallbackMat.Emission = emission;
            }
        }
    }

    private (Color BaseColor, Color EdgeColor) GetZoneColors3D(HexCoord coord)
    {
        if (_session is not null)
        {
            if (_session.Battle.Grid.IsInStartingZone(Faction.Player, coord))
            {
                return (new Color(0.06f, 0.11f, 0.20f, 1.0f), new Color(0.18f, 0.56f, 0.82f, 1.0f));
            }

            if (_session.Battle.Grid.IsInStartingZone(Faction.Enemy, coord))
            {
                return (new Color(0.16f, 0.06f, 0.11f, 1.0f), new Color(0.68f, 0.22f, 0.36f, 1.0f));
            }

            return (new Color(0.08f, 0.08f, 0.14f, 1.0f), new Color(0.36f, 0.30f, 0.56f, 1.0f));
        }

        (int col, _) = coord.ToOffset();
        if (col <= 2)
        {
            return (new Color(0.06f, 0.11f, 0.20f, 1.0f), new Color(0.18f, 0.56f, 0.82f, 1.0f));
        }

        if (col >= 4)
        {
            return (new Color(0.16f, 0.06f, 0.11f, 1.0f), new Color(0.68f, 0.22f, 0.36f, 1.0f));
        }

        return (new Color(0.08f, 0.08f, 0.14f, 1.0f), new Color(0.36f, 0.30f, 0.56f, 1.0f));
    }

    private void UpdateHover(Vector2 localPos)
    {
        if (_session is null || !_camera.IsInsideTree() || _viewport.Size.X <= 1 || _viewport.Size.Y <= 1)
        {
            return;
        }

        float sx = Size.X > 1.0f ? _viewport.Size.X / Size.X : 1.0f;
        float sy = Size.Y > 1.0f ? _viewport.Size.Y / Size.Y : 1.0f;
        Vector2 vpPos = new(localPos.X * sx, localPos.Y * sy);

        Vector3 rayOrigin = _camera.ProjectRayOrigin(vpPos);
        Vector3 rayDir = _camera.ProjectRayNormal(vpPos);

        HexCoord? resolved = null;
        if (Mathf.Abs(rayDir.Y) > 1e-5f)
        {
            float t = (HexTopY - rayOrigin.Y) / rayDir.Y;
            if (t > 0.0f)
            {
                Vector3 hit = rayOrigin + (rayDir * t);
                HexCoord candidate = World3DToHex(hit);
                if (_session.Battle.Grid.IsInBounds(candidate))
                {
                    resolved = candidate;
                }
            }
        }

        if (resolved != _hoveredHex)
        {
            _hoveredHex = resolved;
            HexHovered?.Invoke(_hoveredHex);
            UpdateHexTileMaterials();
            _overlay.QueueRedraw();
        }
    }

    private void UpdateCameraMotion(float dt)
    {
        if (!_camera.IsInsideTree())
        {
            return;
        }

        _shakeIntensity = Mathf.Max(0.0f, _shakeIntensity - (dt * 3.8f));
        _cameraPunch = Mathf.Max(0.0f, _cameraPunch - (dt * 4.8f));

        Vector3 sway = new(
            Mathf.Sin(_animTime * 0.45f) * 0.055f,
            Mathf.Cos(_animTime * 0.35f) * 0.035f,
            0.0f);

        Vector3 shake = Vector3.Zero;
        if (_shakeIntensity > 0.001f)
        {
            float mag = _shakeIntensity * 0.16f;
            shake = new Vector3(
                Mathf.Sin(_animTime * 52.0f) * mag,
                Mathf.Cos(_animTime * 61.0f) * mag * 0.7f,
                Mathf.Sin(_animTime * 43.0f) * mag * 0.5f);
        }

        float punchEase = _cameraPunch * _cameraPunch;
        Vector3 lookDir = (CameraLookTarget - BaseCameraPos).Normalized();
        Vector3 punchOffset = lookDir * (punchEase * 0.48f);
        _camera.Fov = BaseCameraFov - (punchEase * 1.65f);

        _camera.LookAtFromPosition(BaseCameraPos + sway + shake + punchOffset, CameraLookTarget, Vector3.Up);
    }

    private void UpdatePolarityLighting(float dt)
    {
        (Color targetKeyCol, float targetKeyEnergy, Color targetRimCol) = ResolveTargetLighting();
        float t = Mathf.Clamp(dt * 4.5f, 0.0f, 1.0f);

        _currentKeyLightColor = _currentKeyLightColor.Lerp(targetKeyCol, t);
        _currentKeyLightEnergy = Mathf.Lerp(_currentKeyLightEnergy, targetKeyEnergy, t);
        _currentPlayerRimColor = _currentPlayerRimColor.Lerp(targetRimCol, t);

        if (_keyLight is not null)
        {
            _keyLight.LightColor = _currentKeyLightColor;
            _keyLight.LightEnergy = _currentKeyLightEnergy;
        }

        if (_playerRimLight is not null)
        {
            _playerRimLight.LightColor = _currentPlayerRimColor;
        }
    }

    private void ApplyPolarityLightingInstant()
    {
        (Color targetKeyCol, float targetKeyEnergy, Color targetRimCol) = ResolveTargetLighting();
        _currentKeyLightColor = targetKeyCol;
        _currentKeyLightEnergy = targetKeyEnergy;
        _currentPlayerRimColor = targetRimCol;

        if (_keyLight is not null)
        {
            _keyLight.LightColor = _currentKeyLightColor;
            _keyLight.LightEnergy = _currentKeyLightEnergy;
        }

        if (_playerRimLight is not null)
        {
            _playerRimLight.LightColor = _currentPlayerRimColor;
        }
    }

    private (Color KeyColor, float KeyEnergy, Color PlayerRimColor) ResolveTargetLighting()
    {
        if (!_polarityLightingActive)
        {
            return (_actKeyLightColor, 1.25f, _actPlayerRimColor);
        }

        if (_activePolarity == BattlePolarity.Solar)
        {
            Color solarKey = _actKeyLightColor.Lerp(new Color(1.0f, 0.84f, 0.54f, 1.0f), 0.52f);
            Color solarRim = _actPlayerRimColor.Lerp(AstralPalette.SolarAmber, 0.38f);
            return (solarKey, 1.38f, solarRim);
        }

        Color umbralKey = _actKeyLightColor.Lerp(new Color(0.68f, 0.72f, 1.0f, 1.0f), 0.52f);
        Color umbralRim = _actPlayerRimColor.Lerp(AstralPalette.UmbralViolet, 0.38f);
        return (umbralKey, 1.14f, umbralRim);
    }

    private static bool HasEclipsePlayerUnit(BattleSnapshot snapshot)
    {
        if (snapshot.ActiveTraits is not null)
        {
            for (int i = 0; i < snapshot.ActiveTraits.Count; i++)
            {
                if (snapshot.ActiveTraits[i].Trait == UnitTrait.Eclipse &&
                    snapshot.ActiveTraits[i].UniqueUnitCount > 0)
                {
                    return true;
                }
            }
        }

        for (int i = 0; i < snapshot.Units.Count; i++)
        {
            UnitSnapshot u = snapshot.Units[i];
            if (u.Faction == Faction.Player && u.Traits is not null && u.Traits.Contains(UnitTrait.Eclipse))
            {
                return true;
            }
        }

        return false;
    }

    private void TriggerNearbyStandeeRecoil(Vector3 epicenter, UnitId excludeUnitId, float strength)
    {
        foreach ((UnitId id, UnitStandee3D standee) in _standees)
        {
            if (id == excludeUnitId)
            {
                continue;
            }

            if (standee.Position.DistanceSquaredTo(epicenter) <= 22.0f)
            {
                standee.TriggerHitRecoil(epicenter, strength, isCritical: false);
            }
        }
    }

    private void UpdateMonoliths()
    {
        foreach (MonolithProp m in _monoliths)
        {
            Vector3 p = m.Root.Position;
            p.Y = m.BaseY + (Mathf.Sin((_animTime * m.Speed) + m.Phase) * 0.18f);
            m.Root.Position = p;
        }
    }

    private void UpdateVfx3D(float dt)
    {
        for (int i = _shaderVfx3D.Count - 1; i >= 0; i--)
        {
            ShaderVfx3D vfx = _shaderVfx3D[i];
            vfx.Lifetime -= dt;
            if (vfx.Lifetime <= 0.0f)
            {
                vfx.Mesh.QueueFree();
                _shaderVfx3D.RemoveAt(i);
                continue;
            }

            float progress = 1.0f - Mathf.Clamp(vfx.Lifetime / vfx.MaxLifetime, 0.0f, 1.0f);
            vfx.ShaderMat?.SetShaderParameter("progress", progress);
            if (vfx.FallbackMat is not null)
            {
                float alpha = 1.0f - progress;
                vfx.FallbackMat.AlbedoColor = new Color(vfx.BaseColor.R, vfx.BaseColor.G, vfx.BaseColor.B, alpha);
            }

            if (vfx.StartPos.HasValue && vfx.EndPos.HasValue)
            {
                Vector3 pos = vfx.StartPos.Value.Lerp(vfx.EndPos.Value, progress);
                pos.Y += Mathf.Sin(progress * Mathf.Pi) * 0.08f;
                vfx.Mesh.Position = pos;
            }

            if (!Mathf.IsEqualApprox(vfx.StartScale, vfx.EndScale))
            {
                float scale = Mathf.Lerp(vfx.StartScale, vfx.EndScale, progress);
                vfx.Mesh.Scale = Vector3.One * scale;
            }
        }

        for (int i = _rings3D.Count - 1; i >= 0; i--)
        {
            RingEffect3D r = _rings3D[i];
            r.Lifetime -= dt;
            if (r.Lifetime <= 0.0f)
            {
                r.Mesh.QueueFree();
                _rings3D.RemoveAt(i);
                continue;
            }

            float t = 1.0f - Mathf.Clamp(r.Lifetime / r.MaxLifetime, 0.0f, 1.0f);
            float scale = Mathf.Lerp(r.StartScale, r.EndScale, t);
            r.Mesh.Scale = new Vector3(scale, 1.0f, scale);
            r.Material.AlbedoColor = new Color(r.BaseColor.R, r.BaseColor.G, r.BaseColor.B, (1.0f - t) * 0.9f);
        }

        for (int i = _sparks3D.Count - 1; i >= 0; i--)
        {
            SparkParticle3D s = _sparks3D[i];
            s.Lifetime -= dt;
            if (s.Lifetime <= 0.0f)
            {
                s.Mesh.QueueFree();
                _sparks3D.RemoveAt(i);
                continue;
            }

            s.Velocity.Y -= 9.8f * s.GravityScale * dt;
            s.Velocity *= Mathf.Max(0.0f, 1.0f - (1.8f * dt));
            s.Mesh.Position += s.Velocity * dt;
            s.Mesh.Rotation += s.Spin * dt;

            float ratio = Mathf.Clamp(s.Lifetime / s.MaxLifetime, 0.0f, 1.0f);
            s.Mesh.Scale = Vector3.One * (s.BaseScale * (0.25f + (0.75f * ratio)));
            s.Material.AlbedoColor = new Color(s.BaseColor.R, s.BaseColor.G, s.BaseColor.B, ratio);
        }

        for (int i = _flashLights.Count - 1; i >= 0; i--)
        {
            FlashLight3D fl = _flashLights[i];
            fl.Lifetime -= dt;
            if (fl.Lifetime <= 0.0f)
            {
                fl.Light.QueueFree();
                _flashLights.RemoveAt(i);
                continue;
            }

            float alpha = Mathf.Clamp(fl.Lifetime / fl.MaxLifetime, 0.0f, 1.0f);
            fl.Light.LightEnergy = fl.StartEnergy * alpha;
        }

        for (int i = _floatingTexts.Count - 1; i >= 0; i--)
        {
            FloatingText3D ft = _floatingTexts[i];
            ft.Lifetime -= dt;
            ft.WorldPos += new Vector3(0.0f, 1.05f * dt, 0.0f);
            if (ft.Lifetime <= 0.0f)
            {
                _floatingTexts.RemoveAt(i);
            }
        }
    }

    private void ClearVfx3D()
    {
        foreach (ShaderVfx3D vfx in _shaderVfx3D)
        {
            vfx.Mesh.QueueFree();
        }
        _shaderVfx3D.Clear();

        foreach (RingEffect3D r in _rings3D)
        {
            r.Mesh.QueueFree();
        }
        _rings3D.Clear();

        foreach (SparkParticle3D s in _sparks3D)
        {
            s.Mesh.QueueFree();
        }
        _sparks3D.Clear();

        foreach (FlashLight3D fl in _flashLights)
        {
            fl.Light.QueueFree();
        }
        _flashLights.Clear();

        _floatingTexts.Clear();
    }

    private void ApplyActTheme(int actNumber)
    {
        Vector3 skyIndigo;
        Vector3 skyViolet;
        Vector3 skyCyan;
        Color keyCol;
        Color playerRimCol;
        Color enemyRimCol;
        Color leftMonolithCol;
        Color rightMonolithCol;

        switch (actNumber)
        {
            case 2:
                // Act 2: Sunken Forge-Spire
                skyIndigo = new Vector3(0.14f, 0.06f, 0.03f);
                skyViolet = new Vector3(0.48f, 0.14f, 0.05f);
                skyCyan = new Vector3(0.95f, 0.56f, 0.14f);
                keyCol = new Color(1.0f, 0.86f, 0.72f, 1.0f);
                playerRimCol = new Color(1.0f, 0.62f, 0.20f, 1.0f);
                enemyRimCol = new Color(0.96f, 0.30f, 0.12f, 1.0f);
                leftMonolithCol = new Color(1.0f, 0.50f, 0.14f, 1.0f);
                rightMonolithCol = new Color(0.95f, 0.34f, 0.08f, 1.0f);
                break;

            case 3:
                // Act 3: Singularity Sanctum
                skyIndigo = new Vector3(0.07f, 0.02f, 0.14f);
                skyViolet = new Vector3(0.42f, 0.08f, 0.55f);
                skyCyan = new Vector3(0.95f, 0.72f, 0.24f);
                keyCol = new Color(0.92f, 0.84f, 1.0f, 1.0f);
                playerRimCol = new Color(0.76f, 0.36f, 1.0f, 1.0f);
                enemyRimCol = new Color(0.98f, 0.76f, 0.28f, 1.0f);
                leftMonolithCol = new Color(0.98f, 0.76f, 0.26f, 1.0f);
                rightMonolithCol = new Color(0.76f, 0.36f, 1.0f, 1.0f);
                break;

            default:
                // Act 1: Astral Perimeter
                skyIndigo = new Vector3(0.055f, 0.075f, 0.195f);
                skyViolet = new Vector3(0.240f, 0.105f, 0.420f);
                skyCyan = new Vector3(0.095f, 0.440f, 0.660f);
                keyCol = new Color(0.84f, 0.90f, 1.0f, 1.0f);
                playerRimCol = AstralPalette.PlayerAccent;
                enemyRimCol = new Color(0.94f, 0.26f, 0.58f, 1.0f);
                leftMonolithCol = AstralPalette.PlayerAccent;
                rightMonolithCol = AstralPalette.FluxViolet;
                break;
        }

        if (_voidShaderMat is not null)
        {
            _voidShaderMat.SetShaderParameter("palette_indigo", skyIndigo);
            _voidShaderMat.SetShaderParameter("palette_violet", skyViolet);
            _voidShaderMat.SetShaderParameter("palette_cyan", skyCyan);
        }
        else if (_voidFallbackMat is not null)
        {
            _voidFallbackMat.AlbedoColor = new Color(skyIndigo.X, skyIndigo.Y, skyIndigo.Z, 1.0f);
        }

        _actKeyLightColor = keyCol;
        _actPlayerRimColor = playerRimCol;
        ApplyPolarityLightingInstant();

        if (_enemyRimLight is not null)
        {
            _enemyRimLight.LightColor = enemyRimCol;
        }

        foreach (MonolithProp monolith in _monoliths)
        {
            Color runeCol = monolith.IsLeftSide ? leftMonolithCol : rightMonolithCol;
            monolith.RuneMaterial.AlbedoColor = runeCol.Darkened(0.3f);
            monolith.RuneMaterial.Emission = runeCol;
        }
    }

    private void PreloadVfxShaders()
    {
        _slashArcShader ??= ArtRegistry.LoadShaderSafe(SlashArcShaderPath);
        _energyBeamShader ??= ArtRegistry.LoadShaderSafe(EnergyBeamShaderPath);
        _impactBurstShader ??= ArtRegistry.LoadShaderSafe(ImpactBurstShaderPath);
    }

    private static Shader? GetOrLoadVfxShader(ref Shader? cache, string path)
    {
        cache ??= ArtRegistry.LoadShaderSafe(path);
        return cache;
    }

    private static (Material Mat, ShaderMaterial? ShaderMat, StandardMaterial3D? FallbackMat) CreateVfxMaterial(
        Shader? shader,
        Color baseColor,
        int renderPriority)
    {
        if (shader is not null)
        {
            var shaderMat = new ShaderMaterial
            {
                Shader = shader,
                RenderPriority = renderPriority
            };
            return (shaderMat, shaderMat, null);
        }

        var fallbackMat = new StandardMaterial3D
        {
            ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
            Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
            BlendMode = BaseMaterial3D.BlendModeEnum.Add,
            CullMode = BaseMaterial3D.CullModeEnum.Disabled,
            EmissionEnabled = true,
            Emission = baseColor,
            EmissionEnergyMultiplier = 1.8f,
            AlbedoColor = baseColor,
            RenderPriority = renderPriority
        };
        return (fallbackMat, null, fallbackMat);
    }

    private Basis ComputeRibbonBasis(Vector3 referencePos, Vector3 dirNormalized)
    {
        Vector3 camPos = _camera.IsInsideTree() ? _camera.GlobalPosition : BaseCameraPos;
        Vector3 toCam = camPos - referencePos;
        Vector3 camDir = toCam.LengthSquared() > 1e-5f ? toCam.Normalized() : Vector3.Back;

        Vector3 xAxis = dirNormalized;
        Vector3 yAxis = camDir.Cross(xAxis);
        if (yAxis.LengthSquared() < 1e-4f)
        {
            yAxis = xAxis.Cross(Vector3.Up);
            if (yAxis.LengthSquared() < 1e-4f)
            {
                yAxis = Vector3.Right;
            }
        }

        yAxis = yAxis.Normalized();
        Vector3 zAxis = xAxis.Cross(yAxis).Normalized();
        return new Basis(xAxis, yAxis, zAxis);
    }

    private void AddShaderVfx(
        MeshInstance3D mesh,
        ShaderMaterial? shaderMat,
        StandardMaterial3D? fallbackMat,
        Color baseColor,
        float duration,
        Vector3? startPos = null,
        Vector3? endPos = null,
        float startScale = 1.0f,
        float endScale = 1.0f)
    {
        if (_shaderVfx3D.Count >= MaxActiveShaderVfx)
        {
            _shaderVfx3D[0].Mesh.QueueFree();
            _shaderVfx3D.RemoveAt(0);
        }

        mesh.Scale = Vector3.One * startScale;
        _vfxLayer.AddChild(mesh);

        _shaderVfx3D.Add(new ShaderVfx3D
        {
            Mesh = mesh,
            ShaderMat = shaderMat,
            FallbackMat = fallbackMat,
            BaseColor = baseColor,
            Lifetime = duration,
            MaxLifetime = duration,
            StartPos = startPos,
            EndPos = endPos,
            StartScale = startScale,
            EndScale = endScale
        });
    }

    private static WeaponVfxProfile ResolveWeaponVfxProfile(UnitSnapshot? snap)
    {
        if (snap is null)
        {
            return new WeaponVfxProfile(AstralPalette.PlayerAccent, AstralPalette.Gold, UsesDirectionalBolt: false, ImpactBurstStyle: 0.0f);
        }

        string id = snap.DefId.Value.ToLowerInvariant();
        Color bioLime = new(0.55f, 1.0f, 0.35f, 1.0f);

        if (snap.Traits is { Count: > 0 })
        {
            for (int i = 0; i < snap.Traits.Count; i++)
            {
                switch (snap.Traits[i])
                {
                    case UnitTrait.Forge:
                        return new WeaponVfxProfile(AstralPalette.ForgeMoltenGold, AstralPalette.TierApexGold, UsesDirectionalBolt: false, ImpactBurstStyle: 0.0f);
                    case UnitTrait.Eclipse:
                        return new WeaponVfxProfile(AstralPalette.EclipseViolet, AstralPalette.SolarAmber, UsesDirectionalBolt: false, ImpactBurstStyle: 0.0f);
                    case UnitTrait.Kinetic:
                        return new WeaponVfxProfile(AstralPalette.KineticCrimson, AstralPalette.Gold, UsesDirectionalBolt: true, ImpactBurstStyle: 0.0f);
                }
            }
        }

        if (ContainsAny(id, "forge", "solarius", "starforged"))
        {
            return new WeaponVfxProfile(AstralPalette.ForgeMoltenGold, AstralPalette.TierApexGold, UsesDirectionalBolt: false, ImpactBurstStyle: 0.0f);
        }

        if (ContainsAny(id, "eclipse", "selene", "solar", "umbral"))
        {
            return new WeaponVfxProfile(AstralPalette.EclipseViolet, AstralPalette.SolarAmber, UsesDirectionalBolt: false, ImpactBurstStyle: 0.0f);
        }

        if (ContainsAny(id, "kinetic", "varek", "vector"))
        {
            return new WeaponVfxProfile(AstralPalette.KineticCrimson, AstralPalette.Gold, UsesDirectionalBolt: true, ImpactBurstStyle: 0.0f);
        }

        if (ContainsAny(id, "ossuary", "blight", "plague", "spore", "chitin", "void_leech", "nanite", "morthos", "bone_drone", "soul_furnace"))
        {
            Color primary = ContainsAny(id, "ossuary", "morthos", "chitin", "soul_furnace")
                ? AstralPalette.ReefOrchid
                : bioLime;
            Color accent = primary == AstralPalette.ReefOrchid ? bioLime : AstralPalette.ReefOrchid;
            return new WeaponVfxProfile(primary, accent, UsesDirectionalBolt: true, ImpactBurstStyle: 1.0f);
        }

        if (ContainsAny(id, "chrono", "vexia", "temporal", "vex9", "rift_obelisk"))
        {
            return new WeaponVfxProfile(AstralPalette.ChronoEmerald, AstralPalette.Gold, UsesDirectionalBolt: false, ImpactBurstStyle: 0.0f);
        }

        if (snap.Faction == Faction.Enemy)
        {
            Color enemyColor = snap.UnitClass == UnitClass.Boss ? AstralPalette.BossAccent : AstralPalette.EnemyAccent;
            bool isNeedleBolt = snap.UnitClass == UnitClass.Swarm || ContainsAny(id, "wraith", "stalker", "hound", "drone", "wisp");
            return new WeaponVfxProfile(enemyColor, AstralPalette.Gold, UsesDirectionalBolt: isNeedleBolt, ImpactBurstStyle: 0.0f);
        }

        if (ContainsAny(id, "vaelis", "aegis", "flux", "railgunner", "phase_stalker", "arc_sentinel", "seraphina", "hardlight", "mana_relay", "aether"))
        {
            return new WeaponVfxProfile(AstralPalette.PlayerAccent, AstralPalette.Gold, UsesDirectionalBolt: false, ImpactBurstStyle: 0.0f);
        }

        return new WeaponVfxProfile(AstralPalette.PlayerAccent, AstralPalette.Gold, UsesDirectionalBolt: false, ImpactBurstStyle: 0.0f);
    }

    private static bool ContainsAny(string haystack, params string[] needles)
    {
        foreach (string needle in needles)
        {
            if (haystack.Contains(needle, StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Spawns a Hades-style 2.5D crescent slash arc over the target impact zone (plus X-cross on crit).</summary>
    private void SpawnSlashArc25D(Vector3 attackerPos, Vector3 targetPos, Color color, bool isCritical, bool flipDir = false)
    {
        Vector3 toAttacker = attackerPos - targetPos;
        toAttacker.Y = 0.0f;
        Vector3 offsetDir = toAttacker.LengthSquared() > 1e-5f ? toAttacker.Normalized() : Vector3.Left;

        Vector3 impactPos = targetPos + (offsetDir * 0.18f) + new Vector3(0.0f, 0.85f, 0.0f);
        float quadSize = isCritical ? 2.35f : 1.85f;
        float duration = isCritical ? 0.26f : 0.20f;

        Shader? shader = GetOrLoadVfxShader(ref _slashArcShader, SlashArcShaderPath);
        (Material mat, ShaderMaterial? shaderMat, StandardMaterial3D? fallbackMat) = CreateVfxMaterial(shader, color, renderPriority: 10);
        if (shaderMat is not null)
        {
            Color coreCol = flipDir
                ? AstralPalette.Gold.Lightened(0.45f)
                : (isCritical ? Colors.White : color.Lightened(0.65f));
            shaderMat.SetShaderParameter("progress", 0.0f);
            shaderMat.SetShaderParameter("slash_color", color);
            shaderMat.SetShaderParameter("core_color", coreCol);
            shaderMat.SetShaderParameter("flip_dir", flipDir ? -1.0f : 1.0f);
        }

        Vector3 strikeDir = -offsetDir;
        float yawRad = Mathf.Clamp(strikeDir.X * 0.28f, -0.35f, 0.35f);
        float strikeRollRad = Mathf.Atan2(-strikeDir.Z, strikeDir.X) + (flipDir ? -0.65f : 0.35f);

        var mesh = new MeshInstance3D
        {
            Mesh = new QuadMesh { Size = new Vector2(quadSize, quadSize) },
            MaterialOverride = mat,
            Position = impactPos,
            Rotation = new Vector3(Mathf.DegToRad(-28.0f), yawRad, 0.0f)
        };
        mesh.RotateObjectLocal(Vector3.Back, strikeRollRad);
        AddShaderVfx(mesh, shaderMat, fallbackMat, color, duration, startScale: 0.90f, endScale: 1.08f);

        if (isCritical && !flipDir)
        {
            SpawnSlashArc25D(attackerPos, targetPos, AstralPalette.Gold, isCritical: true, flipDir: true);
        }
    }

    /// <summary>Spawns a camera-oriented 2.5D energy/rail/chrono ribbon beam stretched from source to target.</summary>
    private void SpawnEnergyBeam25D(Vector3 fromPos, Vector3 toPos, Color color, float width, float duration)
    {
        Vector3 delta = toPos - fromPos;
        float length = delta.Length();
        if (length < 0.05f)
        {
            return;
        }

        Vector3 mid = (fromPos + toPos) * 0.5f;
        Basis basis = ComputeRibbonBasis(mid, delta / length);

        Shader? shader = GetOrLoadVfxShader(ref _energyBeamShader, EnergyBeamShaderPath);
        (Material mat, ShaderMaterial? shaderMat, StandardMaterial3D? fallbackMat) = CreateVfxMaterial(shader, color, renderPriority: 10);
        if (shaderMat is not null)
        {
            shaderMat.SetShaderParameter("progress", 0.0f);
            shaderMat.SetShaderParameter("beam_color", color);
            shaderMat.SetShaderParameter("core_color", color.Lightened(0.65f));
            shaderMat.SetShaderParameter("is_bolt", 0.0f);
            shaderMat.SetShaderParameter("pulse_speed", 12.0f);
        }

        var mesh = new MeshInstance3D
        {
            Mesh = new QuadMesh { Size = new Vector2(length, width) },
            MaterialOverride = mat,
            Transform = new Transform3D(basis, mid)
        };
        AddShaderVfx(mesh, shaderMat, fallbackMat, color, duration);
    }

    /// <summary>Spawns a fast, velocity-aligned directional bio-dart or needle bolt between source and target.</summary>
    private void SpawnDirectionalBolt25D(
        Vector3 fromPos,
        Vector3 toPos,
        Color color,
        float duration,
        float boltLength = 1.35f,
        float boltWidth = 0.42f)
    {
        Vector3 delta = toPos - fromPos;
        float dist = delta.Length();
        if (dist < 0.05f)
        {
            return;
        }

        float actualLength = Mathf.Min(boltLength, Mathf.Max(0.55f, dist * 0.85f));
        Basis basis = ComputeRibbonBasis(fromPos, delta / dist);

        Shader? shader = GetOrLoadVfxShader(ref _energyBeamShader, EnergyBeamShaderPath);
        (Material mat, ShaderMaterial? shaderMat, StandardMaterial3D? fallbackMat) = CreateVfxMaterial(shader, color, renderPriority: 10);
        if (shaderMat is not null)
        {
            shaderMat.SetShaderParameter("progress", 0.0f);
            shaderMat.SetShaderParameter("beam_color", color);
            shaderMat.SetShaderParameter("core_color", color.Lightened(0.60f));
            shaderMat.SetShaderParameter("is_bolt", 1.0f);
            shaderMat.SetShaderParameter("pulse_speed", 16.0f);
        }

        var mesh = new MeshInstance3D
        {
            Mesh = new QuadMesh { Size = new Vector2(actualLength, boltWidth) },
            MaterialOverride = mat,
            Transform = new Transform3D(basis, fromPos)
        };
        AddShaderVfx(mesh, shaderMat, fallbackMat, color, duration, startPos: fromPos, endPos: toPos);
    }

    /// <summary>Spawns a stylized 2.5D impact starburst (0), bioluminescent spore burst (1), or hex shield ripple (2).</summary>
    private void SpawnImpactBurst25D(Vector3 worldPos, Color color, float style, float scale, float duration)
    {
        Shader? shader = GetOrLoadVfxShader(ref _impactBurstShader, ImpactBurstShaderPath);
        (Material mat, ShaderMaterial? shaderMat, StandardMaterial3D? fallbackMat) = CreateVfxMaterial(shader, color, renderPriority: 12);
        if (shaderMat is not null)
        {
            shaderMat.SetShaderParameter("progress", 0.0f);
            shaderMat.SetShaderParameter("burst_color", color);
            shaderMat.SetShaderParameter("core_color", color.Lightened(0.65f));
            shaderMat.SetShaderParameter("burst_style", style);
        }

        var mesh = new MeshInstance3D
        {
            Mesh = new QuadMesh { Size = new Vector2(scale, scale) },
            MaterialOverride = mat,
            Position = worldPos,
            RotationDegrees = new Vector3(-34.0f, 0.0f, 0.0f)
        };
        AddShaderVfx(mesh, shaderMat, fallbackMat, color, duration);
    }

    private void SpawnSparkBurst3D(Vector3 origin, Color color, int count, float speedScale = 1.0f)
    {
        _sparkMesh ??= new BoxMesh { Size = new Vector3(0.085f, 0.085f, 0.085f) };

        for (int i = 0; i < count; i++)
        {
            if (_sparks3D.Count >= MaxActiveSparks)
            {
                break;
            }

            var mat = new StandardMaterial3D
            {
                ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
                Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
                BlendMode = BaseMaterial3D.BlendModeEnum.Add,
                AlbedoColor = color
            };

            float angle = ((float)_vfxRng.NextDouble()) * Mathf.Tau;
            float horiz = (1.6f + ((float)_vfxRng.NextDouble() * 2.4f)) * speedScale;
            float vert = (1.8f + ((float)_vfxRng.NextDouble() * 2.8f)) * speedScale;
            float baseScale = 0.75f + ((float)_vfxRng.NextDouble() * 0.65f);
            float lifetime = 0.30f + ((float)_vfxRng.NextDouble() * 0.22f);

            var mesh = new MeshInstance3D
            {
                Mesh = _sparkMesh,
                MaterialOverride = mat,
                Position = origin,
                Rotation = new Vector3(
                    (float)_vfxRng.NextDouble() * Mathf.Pi,
                    (float)_vfxRng.NextDouble() * Mathf.Pi,
                    (float)_vfxRng.NextDouble() * Mathf.Pi),
                Scale = Vector3.One * baseScale
            };
            _vfxLayer.AddChild(mesh);

            _sparks3D.Add(new SparkParticle3D
            {
                Mesh = mesh,
                Material = mat,
                BaseColor = color,
                Velocity = new Vector3(Mathf.Cos(angle) * horiz, vert, Mathf.Sin(angle) * horiz),
                Spin = new Vector3(
                    ((float)_vfxRng.NextDouble() - 0.5f) * 14.0f,
                    ((float)_vfxRng.NextDouble() - 0.5f) * 14.0f,
                    ((float)_vfxRng.NextDouble() - 0.5f) * 14.0f),
                BaseScale = baseScale,
                GravityScale = 1.0f,
                Lifetime = lifetime,
                MaxLifetime = lifetime
            });
        }
    }

    private void SpawnRing3D(Vector3 center, Color color, float startScale, float endScale, float duration)
    {
        var mat = new StandardMaterial3D
        {
            ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
            Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
            BlendMode = BaseMaterial3D.BlendModeEnum.Add,
            AlbedoColor = color
        };

        var torus = new TorusMesh
        {
            InnerRadius = 0.78f,
            OuterRadius = 0.92f,
            Rings = 24,
            RingSegments = 8
        };

        var mesh = new MeshInstance3D
        {
            Mesh = torus,
            MaterialOverride = mat,
            Position = center,
            Scale = new Vector3(startScale, 1.0f, startScale)
        };
        _vfxLayer.AddChild(mesh);

        _rings3D.Add(new RingEffect3D
        {
            Mesh = mesh,
            Material = mat,
            BaseColor = color,
            StartScale = startScale,
            EndScale = endScale,
            Lifetime = duration,
            MaxLifetime = duration
        });
    }

    private void SpawnImpactFlash(Vector3 worldPos, Color color, float energy, float duration)
    {
        var light = new OmniLight3D
        {
            Position = worldPos,
            LightColor = color,
            LightEnergy = energy,
            OmniRange = 3.8f
        };
        _vfxLayer.AddChild(light);

        _flashLights.Add(new FlashLight3D
        {
            Light = light,
            StartEnergy = energy,
            Lifetime = duration,
            MaxLifetime = duration
        });
    }

    private void SpawnFloatingText(Vector3 worldPos, string text, Color color, int fontSize = 15, float duration = 0.90f)
    {
        _floatingTexts.Add(new FloatingText3D
        {
            WorldPos = worldPos,
            Text = text,
            Color = color,
            FontSize = fontSize,
            Lifetime = duration,
            MaxLifetime = duration
        });
    }

    private void AddCameraShake(float amount)
    {
        _shakeIntensity = Mathf.Clamp(_shakeIntensity + amount, 0.0f, 1.0f);
    }

    private Vector3 ResolveUnitOrHexWorld(UnitId unitId, HexCoord fallbackHex)
    {
        if (_standees.TryGetValue(unitId, out UnitStandee3D? standee))
        {
            return standee.Position;
        }

        if (_recentlyRemovedUnits.TryGetValue(unitId, out var removed))
        {
            return removed.WorldPos;
        }

        return HexToWorld3D(fallbackHex) + new Vector3(0.0f, HexTopY, 0.0f);
    }

    private bool TryResolveUnitWorld(UnitId unitId, out Vector3 worldPos, out HexCoord? hexCoord)
    {
        if (_standees.TryGetValue(unitId, out UnitStandee3D? standee))
        {
            worldPos = standee.Position;
            hexCoord = standee.Snapshot?.Position;
            return true;
        }

        if (_recentlyRemovedUnits.TryGetValue(unitId, out var removed))
        {
            worldPos = removed.WorldPos;
            hexCoord = World3DToHex(removed.WorldPos);
            return true;
        }

        worldPos = Vector3.Zero;
        hexCoord = null;
        return false;
    }

    private static Color ResolveStatusBurstColor(StatusType status) => status switch
    {
        StatusType.PlasmaBurn => new Color(1.0f, 0.45f, 0.12f, 1.0f),
        StatusType.Blight => new Color(0.24f, 0.94f, 0.36f, 1.0f),
        StatusType.Overload => new Color(0.76f, 0.36f, 1.0f, 1.0f),
        StatusType.RiftBleed => new Color(0.95f, 0.14f, 0.28f, 1.0f),
        StatusType.Stasis => new Color(0.35f, 0.88f, 1.0f, 1.0f),
        _ => AstralPalette.TextPrimary
    };

    private bool TryProject(Vector3 worldPos, out Vector2 screenPos)
    {
        if (!_camera.IsInsideTree() || _viewport.Size.X <= 1 || _viewport.Size.Y <= 1 || _camera.IsPositionBehind(worldPos))
        {
            screenPos = Vector2.Zero;
            return false;
        }

        Vector2 raw = _camera.UnprojectPosition(worldPos);
        float invX = Size.X > 1.0f ? Size.X / _viewport.Size.X : 1.0f;
        float invY = Size.Y > 1.0f ? Size.Y / _viewport.Size.Y : 1.0f;
        screenPos = new Vector2(raw.X * invX, raw.Y * invY);
        return true;
    }

    private void OnOverlayDraw()
    {
        if (_snapshot is null || !_camera.IsInsideTree() || _viewport.Size.X <= 1 || _viewport.Size.Y <= 1)
        {
            return;
        }

        Font font = ThemeDB.FallbackFont;
        float pulse = 0.65f + (0.35f * Mathf.Sin(_animTime * 4.5f));

        DrawUpcomingBreaches(font, pulse);
        DrawEnemyIntents(font);
        DrawUnitTelemetry(font);
        DrawHoveredActionCue(font);
        DrawFloatingTexts(font);
        DrawTargetingArc();
    }

    private void DrawUpcomingBreaches(Font font, float pulse)
    {
        if (_snapshot is null)
        {
            return;
        }

        foreach (PendingBreachSnapshot breach in _snapshot.UpcomingBreaches)
        {
            Vector3 world = HexToWorld3D(breach.Position) + new Vector3(0.0f, HexTopY + 0.08f, 0.0f);
            if (!TryProject(world, out Vector2 pt))
            {
                continue;
            }

            string text = $"BREACH P{breach.SpawnPulse}";
            Color bg = new(0.18f, 0.06f, 0.04f, 0.86f);
            Color fg = new(AstralPalette.BreachWarning.R, AstralPalette.BreachWarning.G, AstralPalette.BreachWarning.B, 0.72f + (0.28f * pulse));
            var badgeRect = new Rect2(pt + new Vector2(-38.0f, -10.0f), new Vector2(76.0f, 18.0f));
            _overlay.DrawRect(badgeRect, bg);
            _overlay.DrawRect(badgeRect, fg, false, 1.5f);
            _overlay.DrawString(font, pt + new Vector2(-38.0f, 3.0f), text, HorizontalAlignment.Center, 76.0f, 10, fg);
        }
    }

    private void DrawEnemyIntents(Font font)
    {
        if (_snapshot is null || _snapshot.Phase != BattlePhase.Command || _snapshot.EnemyIntents is null)
        {
            return;
        }

        foreach (EnemyIntentSnapshot intent in _snapshot.EnemyIntents)
        {
            if (!intent.TargetPosition.HasValue)
            {
                continue;
            }

            Vector3 fromWorld = ResolveUnitOrHexWorld(intent.EnemyUnitId, intent.EnemyPosition) + new Vector3(0.0f, 0.85f, 0.0f);
            Vector3 toWorld = HexToWorld3D(intent.TargetPosition.Value) + new Vector3(0.0f, HexTopY + 0.55f, 0.0f);
            if (!TryProject(fromWorld, out Vector2 fromPx) || !TryProject(toWorld, out Vector2 toPx))
            {
                continue;
            }

            float dist = fromPx.DistanceTo(toPx);
            Vector2 mid = ((fromPx + toPx) * 0.5f) + new Vector2(0.0f, -(24.0f + (dist * 0.12f)));
            Color arcCol = intent.WillCastAbilitySoon
                ? new Color(1.0f, 0.55f, 0.18f, 0.90f)
                : new Color(0.96f, 0.28f, 0.36f, 0.82f);

            DrawDashedQuadraticBezier(fromPx, mid, toPx, arcCol, 2.2f);

            // Arrowhead at target
            Vector2 dir = (toPx - mid).Normalized();
            Vector2 perp = new(-dir.Y, dir.X);
            Vector2[] arrow =
            [
                toPx,
                toPx - (dir * 10.0f) + (perp * 5.0f),
                toPx - (dir * 10.0f) - (perp * 5.0f)
            ];
            _overlay.DrawColoredPolygon(arrow, arcCol);

            // Damage badge near curve apex
            Vector2 badgePos = (0.25f * fromPx) + (0.5f * mid) + (0.25f * toPx);
            string badgeText = $"{(intent.WillCastAbilitySoon ? "★" : "⚔")}{intent.PredictedDamage}";
            var pill = new Rect2(badgePos + new Vector2(-20.0f, -9.0f), new Vector2(40.0f, 16.0f));
            _overlay.DrawRect(pill, new Color(0.10f, 0.04f, 0.06f, 0.90f));
            _overlay.DrawRect(pill, arcCol, false, 1.2f);
            _overlay.DrawString(font, badgePos + new Vector2(-20.0f, 3.0f), badgeText, HorizontalAlignment.Center, 40.0f, 10, Colors.White);
        }
    }

    private void DrawUnitTelemetry(Font font)
    {
        if (_snapshot is null)
        {
            return;
        }

        foreach (UnitSnapshot snap in _snapshot.Units)
        {
            if (!_standees.TryGetValue(snap.Id, out UnitStandee3D? standee))
            {
                continue;
            }

            // Tier stars & Status chips above standee head
            if (TryProject(standee.HeadWorldPosition + new Vector3(0.0f, 0.10f, 0.0f), out Vector2 headPx))
            {
                if (snap.Tier >= 2)
                {
                    bool isApex = snap.Tier >= 3;
                    string stars = new('★', Math.Min(snap.Tier, 4));
                    Color starColor = isApex ? AstralPalette.TierApexGold : AstralPalette.ForgeMoltenGold;
                    float pillW = isApex ? 48.0f : 34.0f;
                    float pillH = 16.0f;
                    var starRect = new Rect2(headPx + new Vector2(-pillW * 0.5f, -26.0f), new Vector2(pillW, pillH));
                    if (isApex)
                    {
                        float glowAlpha = 0.24f + (0.14f * Mathf.Sin(_animTime * 4.5f));
                        _overlay.DrawRect(starRect.Grow(2.0f), new Color(starColor.R, starColor.G, starColor.B, glowAlpha));
                    }

                    _overlay.DrawRect(starRect, new Color(0.06f, 0.05f, 0.03f, 0.90f));
                    _overlay.DrawRect(starRect, starColor, false, isApex ? 1.6f : 1.1f);
                    _overlay.DrawString(font, headPx + new Vector2(-pillW * 0.5f, -13.0f), stars, HorizontalAlignment.Center, pillW, isApex ? 14 : 13, starColor);
                }

                DrawStatusChips2D(headPx + new Vector2(0.0f, snap.Tier >= 2 ? -32.0f : -12.0f), snap, font);
            }

            // HP / Shield / Mana bars anchored at base of pedestal
            Vector3 barAnchor = standee.GlobalPosition + new Vector3(0.0f, 0.02f, 0.62f);
            if (!TryProject(barAnchor, out Vector2 barPx))
            {
                continue;
            }

            const float w = 60.0f;
            const float hpH = 7.0f;
            const float manaH = 4.0f;
            Vector2 origin = barPx + new Vector2(-w * 0.5f, -4.0f);

            // Backdrop plate
            _overlay.DrawRect(new Rect2(origin + new Vector2(-2.0f, -3.0f), new Vector2(w + 4.0f, snap.MaxMana > 0 ? 20.0f : 14.0f)), new Color(0.03f, 0.04f, 0.08f, 0.84f));

            // HP Track + Fill
            _overlay.DrawRect(new Rect2(origin, new Vector2(w, hpH)), new Color(0.08f, 0.09f, 0.14f, 0.95f));
            float hpRatio = snap.MaxHp > 0 ? Mathf.Clamp((float)snap.CurrentHp / snap.MaxHp, 0.0f, 1.0f) : 0.0f;
            Color hpColor = snap.Faction == Faction.Player ? AstralPalette.HpGreen : AstralPalette.HpRed;
            _overlay.DrawRect(new Rect2(origin, new Vector2(w * hpRatio, hpH)), hpColor);

            // Shield cyan overlay strip
            if (snap.Shield > 0 && snap.MaxHp > 0)
            {
                float shieldRatio = Mathf.Clamp((float)snap.Shield / snap.MaxHp, 0.0f, 1.0f);
                _overlay.DrawRect(new Rect2(origin + new Vector2(0.0f, -2.5f), new Vector2(w * shieldRatio, 2.5f)), AstralPalette.ShieldCyan);
            }

            // Crisp numeric HP
            string hpLabel = snap.Shield > 0 ? $"{snap.CurrentHp}+{snap.Shield}" : $"{snap.CurrentHp}";
            _overlay.DrawString(font, origin + new Vector2(1.0f, -3.0f), hpLabel, HorizontalAlignment.Center, w, 9, Colors.Black);
            _overlay.DrawString(font, origin + new Vector2(0.0f, -4.0f), hpLabel, HorizontalAlignment.Center, w, 9, Colors.White);

            // Mana Track + Fill
            if (snap.MaxMana > 0)
            {
                Vector2 manaOrigin = origin + new Vector2(0.0f, hpH + 2.0f);
                _overlay.DrawRect(new Rect2(manaOrigin, new Vector2(w, manaH)), new Color(0.08f, 0.09f, 0.14f, 0.95f));
                float manaRatio = Mathf.Clamp((float)(snap.Mana / snap.MaxMana), 0.0f, 1.0f);
                _overlay.DrawRect(new Rect2(manaOrigin, new Vector2(w * manaRatio, manaH)), AstralPalette.ManaBlue);
            }
        }
    }

    private void DrawStatusChips2D(Vector2 center, UnitSnapshot snap, Font font)
    {
        if (snap.Statuses.Count == 0 && !snap.IsFrozen)
        {
            return;
        }

        var chips = new List<(string Text, Color Color)>();
        if (snap.IsFrozen)
        {
            chips.Add(("FRZ", AstralPalette.ShieldCyan));
        }

        foreach ((StatusType status, int stacks) in snap.Statuses)
        {
            if (stacks > 0)
            {
                chips.Add(($"{AstralPalette.ShortStatusLabel(status)}{stacks}", AstralPalette.ForStatus(status)));
            }
        }

        if (chips.Count == 0)
        {
            return;
        }

        const float chipW = 32.0f;
        const float gap = 2.0f;
        float totalW = (chips.Count * chipW) + ((chips.Count - 1) * gap);
        float x = center.X - (totalW * 0.5f);
        float y = center.Y;

        foreach ((string text, Color col) in chips)
        {
            var rect = new Rect2(new Vector2(x, y - 11.0f), new Vector2(chipW, 13.0f));
            _overlay.DrawRect(rect, new Color(col.R * 0.22f, col.G * 0.22f, col.B * 0.22f, 0.92f));
            _overlay.DrawRect(rect, new Color(col.R, col.G, col.B, 0.7f), false, 1.0f);
            _overlay.DrawString(font, new Vector2(x, y - 1.0f), text, HorizontalAlignment.Center, chipW, 9, col);
            x += chipW + gap;
        }
    }

    private void DrawHoveredActionCue(Font font)
    {
        if (!_hoveredHex.HasValue || _snapshot is null || _session is null)
        {
            return;
        }

        UnitSnapshot? commander = _snapshot.Units.FirstOrDefault(u => u.UnitClass == UnitClass.Commander && u.Faction == Faction.Player);
        HexHighlightKind highlight = ClassifyHighlight(_hoveredHex.Value, commander);

        string cue;
        Color cueCol;
        if (highlight != HexHighlightKind.None)
        {
            cue = highlight switch
            {
                HexHighlightKind.Promote => "PROMOTE ★",
                HexHighlightKind.CommanderStep => "STEP HERE",
                HexHighlightKind.Reposition => "MOVE HERE",
                HexHighlightKind.RepositionSwap => "SWAP",
                _ => _selectedCard?.CardType switch
                {
                    CardType.Unit => "DEPLOY",
                    CardType.Banner => "ANCHOR",
                    CardType.Augment => !string.IsNullOrWhiteSpace(_selectedCard.AugmentSlotCategory)
                        ? $"EQUIP {_selectedCard.AugmentSlotCategory.Trim().ToUpperInvariant()}"
                        : "AUGMENT",
                    _ => "CAST"
                }
            };

            cueCol = highlight switch
            {
                HexHighlightKind.Promote => AstralPalette.AccentBrass,
                HexHighlightKind.RepositionSwap => AstralPalette.AccentBrass,
                HexHighlightKind.CommanderStep => AstralPalette.HpGreen,
                _ => AstralPalette.PlayerAccent
            };
        }
        else if (_selectedCard is null && !_commanderStepMode && !_pickedUpUnitId.HasValue)
        {
            UnitSnapshot? hoveredUnit = _snapshot.Units.FirstOrDefault(u => u.Position == _hoveredHex.Value);
            if (hoveredUnit is null || !hoveredUnit.CanReposition)
            {
                return;
            }

            cue = "DRAG / MOVE";
            cueCol = AstralPalette.AccentBrass;
        }
        else
        {
            return;
        }

        Vector3 world = HexToWorld3D(_hoveredHex.Value) + new Vector3(0.0f, HexTopY + 0.35f, 0.0f);
        if (!TryProject(world, out Vector2 pt))
        {
            return;
        }

        var rect = new Rect2(pt + new Vector2(-46.0f, -12.0f), new Vector2(92.0f, 20.0f));
        _overlay.DrawRect(rect, new Color(AstralPalette.SurfaceBase.R, AstralPalette.SurfaceBase.G, AstralPalette.SurfaceBase.B, 0.94f));
        _overlay.DrawRect(rect, cueCol, false, 1.0f);
        _overlay.DrawString(font, pt + new Vector2(-46.0f, 2.0f), cue, HorizontalAlignment.Center, 92.0f, 10, cueCol);
    }

    private void DrawFloatingTexts(Font font)
    {
        foreach (FloatingText3D ft in _floatingTexts)
        {
            if (!TryProject(ft.WorldPos, out Vector2 px))
            {
                continue;
            }

            float alpha = Mathf.Clamp(ft.Lifetime / ft.MaxLifetime, 0.0f, 1.0f);
            Color shadow = new(0.0f, 0.0f, 0.0f, alpha * 0.9f);
            Color col = new(ft.Color.R, ft.Color.G, ft.Color.B, alpha);
            _overlay.DrawString(font, px + new Vector2(-49.0f, 1.0f), ft.Text, HorizontalAlignment.Center, 100.0f, ft.FontSize, shadow);
            _overlay.DrawString(font, px + new Vector2(-50.0f, 0.0f), ft.Text, HorizontalAlignment.Center, 100.0f, ft.FontSize, col);
        }
    }

    private void DrawTargetingArc()
    {
        if (_pickedUpUnitId.HasValue && _snapshot is not null)
        {
            UnitSnapshot? pickedUnit = _snapshot.Units.FirstOrDefault(u => u.Id == _pickedUpUnitId.Value);
            if (pickedUnit is not null)
            {
                Vector3 originWorld = HexToWorld3D(pickedUnit.Position) + new Vector3(0.0f, HexTopY + 0.35f, 0.0f);
                if (TryProject(originWorld, out Vector2 originScreen))
                {
                    Vector2 targetScreen = _mousePos;
                    if (_hoveredHex.HasValue && _session is not null &&
                        _session.Battle.IsValidRepositionDestination(_pickedUpUnitId.Value, _hoveredHex.Value))
                    {
                        Vector3 destWorld = HexToWorld3D(_hoveredHex.Value) + new Vector3(0.0f, HexTopY + 0.12f, 0.0f);
                        if (TryProject(destWorld, out Vector2 snappedScreen))
                        {
                            targetScreen = snappedScreen;
                        }
                    }

                    Vector2 arcMid = ((originScreen + targetScreen) * 0.5f) + new Vector2(0.0f, -48.0f);
                    Color arcCol = AstralPalette.AccentBrass;
                    DrawDashedQuadraticBezier(originScreen, arcMid, targetScreen, arcCol, 2.5f);
                    _overlay.DrawCircle(targetScreen, 5.5f, arcCol);
                }
            }

            return;
        }

        if (_selectedCard is null || !_cardOriginGlobal.HasValue)
        {
            return;
        }

        Vector2 localOrigin = _cardOriginGlobal.Value - GlobalPosition;
        Vector2 mid = ((localOrigin + _mousePos) * 0.5f) + new Vector2(0.0f, -65.0f);
        Color arcColor = AstralPalette.ForCardType(_selectedCard.CardType);

        const int segments = 24;
        var pts = new Vector2[segments + 1];
        for (int i = 0; i <= segments; i++)
        {
            float t = (float)i / segments;
            float u = 1.0f - t;
            pts[i] = (u * u * localOrigin) + (2.0f * u * t * mid) + (t * t * _mousePos);
        }

        _overlay.DrawPolyline(pts, new Color(arcColor.R, arcColor.G, arcColor.B, 0.35f), 7.0f, true);
        _overlay.DrawPolyline(pts, arcColor, 3.0f, true);
        _overlay.DrawCircle(_mousePos, 6.5f, arcColor);
    }

    private void DrawDashedQuadraticBezier(Vector2 p0, Vector2 p1, Vector2 p2, Color color, float width)
    {
        const int segments = 18;
        float dashPhase = (_animTime * 2.5f) % 1.0f;
        for (int i = 0; i < segments; i++)
        {
            float t0 = (float)i / segments;
            float t1 = (i + 0.58f) / segments;
            float s0 = Mathf.Clamp(t0 + (dashPhase / segments), 0.0f, 1.0f);
            float s1 = Mathf.Clamp(t1 + (dashPhase / segments), 0.0f, 1.0f);
            if (s1 <= s0)
            {
                continue;
            }

            Vector2 a = EvalQuadBezier(p0, p1, p2, s0);
            Vector2 b = EvalQuadBezier(p0, p1, p2, s1);
            _overlay.DrawLine(a, b, color, width, true);
        }
    }

    private static Vector2 EvalQuadBezier(Vector2 p0, Vector2 p1, Vector2 p2, float t)
    {
        float u = 1.0f - t;
        return (u * u * p0) + (2.0f * u * t * p1) + (t * t * p2);
    }

    private HexHighlightKind ClassifyHighlight(HexCoord hex, UnitSnapshot? commander)
    {
        if (_session is null || _snapshot is null)
        {
            return HexHighlightKind.None;
        }

        if (_pickedUpUnitId.HasValue)
        {
            if (!_session.Battle.IsValidRepositionDestination(_pickedUpUnitId.Value, hex))
            {
                return HexHighlightKind.None;
            }

            return _session.Battle.Grid.IsOccupied(hex)
                ? HexHighlightKind.RepositionSwap
                : HexHighlightKind.Reposition;
        }

        if (_commanderStepMode && commander is not null && _snapshot.CommanderStepAvailable)
        {
            return commander.Position.DistanceTo(hex) == 1 && !_session.Battle.Grid.IsOccupied(hex)
                ? HexHighlightKind.CommanderStep
                : HexHighlightKind.None;
        }

        if (_selectedCard is null)
        {
            return HexHighlightKind.None;
        }

        UnitSnapshot? occ = _snapshot.Units.FirstOrDefault(u => u.Position == hex);
        return _selectedCard.TargetRule switch
        {
            CardTargetRule.DeployOrPromoteHex =>
                occ is not null && occ.Faction == Faction.Player && occ.DefId == _selectedCard.DeployUnitDefId
                    ? HexHighlightKind.Promote
                    : _session.Battle.IsValidPlayerDeployHex(hex)
                        ? HexHighlightKind.ValidTarget
                        : HexHighlightKind.None,

            CardTargetRule.EmptyDeployHex =>
                _session.Battle.IsValidPlayerDeployHex(hex) ? HexHighlightKind.ValidTarget : HexHighlightKind.None,

            CardTargetRule.AnyAlly =>
                occ is not null && occ.Faction == Faction.Player ? HexHighlightKind.ValidTarget : HexHighlightKind.None,

            CardTargetRule.AnyEnemy =>
                occ is not null && occ.Faction == Faction.Enemy ? HexHighlightKind.ValidTarget : HexHighlightKind.None,

            CardTargetRule.AnyUnit =>
                occ is not null ? HexHighlightKind.ValidTarget : HexHighlightKind.None,

            CardTargetRule.AnyHex => HexHighlightKind.ValidTarget,

            CardTargetRule.None => HexHighlightKind.ValidTarget,

            CardTargetRule.OpenHexForCommander =>
                occ is null ? HexHighlightKind.ValidTarget : HexHighlightKind.None,

            _ => HexHighlightKind.None
        };
    }
}
