using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board;

/// <summary>
/// Tilted 2.5D tabletop standee unit token for the 3D hex battlefield.
/// Renders a grounded obsidian hex pedestal with faction emission, an illustrated
/// standee card pitched toward the camera, and optional hero/boss aura lighting.
/// </summary>
public sealed partial class UnitStandee3D : Node3D
{
    private const string StandeeShaderPath = "res://Shaders/token_standee.gdshader";
    private const float InterpSpeed = 14.0f;
    private const float LungeDecaySpeed = 16.0f;
    private const float SpawnDropDuration = 0.28f;
    private const float StandeeTiltDeg = -34.0f;
    private const float MeleeDuration = 0.26f;
    private const float MeleeAnticipationEnd = 0.05f;
    private const float MeleeStrikeEnd = 0.13f;
    private const float RangedRecoilDuration = 0.18f;
    private const float AbilityCastDuration = 0.26f;

    private MeshInstance3D? _pedestalBase;
    private MeshInstance3D? _pedestalRim;
    private MeshInstance3D? _apexHaloRing;
    private MeshInstance3D? _standeeMesh;
    private OmniLight3D? _auraLight;

    private StandardMaterial3D? _pedestalRimMat;
    private StandardMaterial3D? _apexHaloMat;
    private ShaderMaterial? _standeeShaderMat;
    private StandardMaterial3D? _standeeFallbackMat;

    private UnitSnapshot? _snapshot;
    private UnitDefId _cachedPortraitDefId;
    private Texture2D? _cachedPortrait;
    private Color _currentRimColor = AstralPalette.PlayerAccent;
    private Color _hitFlashColor = Colors.White;
    private int _lastSizeTier = -1;

    private Vector3 _baseWorldPos;
    private Vector3 _targetWorldPos;
    private Vector3 _lungeOffset;
    private float _hitFlash;
    private float _hitFlashDecayRate = 4.5f;
    private float _spawnDrop;
    private float _promoteScale;
    private float _animTime;
    private float _phaseSeed;
    private bool _built;
    private bool _initialized;

    private float _meleeAnimTime = -1.0f;
    private Vector3 _meleeDir = Vector3.Right;
    private bool _meleeIsCrit;

    private float _rangedRecoilTime = -1.0f;
    private Vector3 _rangedRecoilDir = Vector3.Right;
    private float _rangedRecoilDist = 0.18f;

    private float _abilityCastTime = -1.0f;

    private float _hitRecoilTime = -1.0f;
    private float _hitRecoilDuration = 0.22f;
    private Vector3 _hitRecoilDir = Vector3.Back;
    private float _hitRecoilTiltDeg = 14.0f;

    private bool _isPickedUp;
    private float _pickupLift;
    private Vector3? _dragPreviewPos;

    private Node3D? _cosmeticRoot;
    private Node3D? _cosmeticCrownPivot;
    private Node3D? _cosmeticAuraPivot;
    private Node3D? _cosmeticMantlePivot;
    private HeroCosmeticDefinition? _frameCosmetic;
    private string _cosmeticKey = string.Empty;

    /// <summary>Latest synchronized unit snapshot.</summary>
    public UnitSnapshot? Snapshot => _snapshot;

    /// <summary>True for Commanders and Bosses, which render at larger hero scale with aura light.</summary>
    public bool IsLarge => _snapshot?.Profile.UnitClass is UnitClass.Commander or UnitClass.Boss;

    /// <summary>True for Legendary Champion heroes with golden heroic treatment.</summary>
    public bool IsHero => _snapshot?.Profile.IsLegendaryHero == true;

    /// <summary>World-space anchor above the standee's head for projected 2D telemetry.</summary>
    public Vector3 HeadWorldPosition => GlobalPosition + new Vector3(0.0f, IsLarge ? 1.65f : IsHero ? 1.52f : 1.38f, 0.0f);

    public override void _Ready()
    {
        EnsureBuilt();
    }

    public override void _Process(double delta)
    {
        if (!_built)
        {
            return;
        }

        float dt = (float)delta;
        _animTime += dt;

        // Smooth world position interpolation (tracks drag preview when actively picked up)
        Vector3 desiredWorldPos = _isPickedUp && _dragPreviewPos.HasValue ? _dragPreviewPos.Value : _targetWorldPos;
        float posT = Mathf.Clamp(dt * (_isPickedUp ? 18.0f : InterpSpeed), 0.0f, 1.0f);
        if (_baseWorldPos.DistanceSquaredTo(desiredWorldPos) > 0.0001f)
        {
            _baseWorldPos = _baseWorldPos.Lerp(desiredWorldPos, posT);
        }
        else
        {
            _baseWorldPos = desiredWorldPos;
        }

        // Smooth vertical levitation lift when picked up during Command Phase
        float targetLift = _isPickedUp ? 0.38f : 0.0f;
        _pickupLift = Mathf.Lerp(_pickupLift, targetLift, Mathf.Clamp(dt * 14.0f, 0.0f, 1.0f));
        if (Mathf.Abs(_pickupLift - targetLift) < 0.002f)
        {
            _pickupLift = targetLift;
        }

        // Smooth attack lunge decay
        float lungeT = Mathf.Clamp(dt * LungeDecaySpeed, 0.0f, 1.0f);
        if (_lungeOffset.LengthSquared() > 0.0001f)
        {
            _lungeOffset = _lungeOffset.Lerp(Vector3.Zero, lungeT);
        }
        else
        {
            _lungeOffset = Vector3.Zero;
        }

        float dropY = 0.0f;
        float spawnScale = 1.0f;
        if (_spawnDrop > 0.0f)
        {
            _spawnDrop = Mathf.Max(0.0f, _spawnDrop - (dt / SpawnDropDuration));
            float p = 1.0f - _spawnDrop;
            dropY = 1.35f * _spawnDrop * _spawnDrop;
            spawnScale = p < 0.72f
                ? Mathf.Lerp(0.72f, 1.05f, Mathf.Clamp(p / 0.72f, 0.0f, 1.0f))
                : Mathf.Lerp(1.05f, 1.0f, Mathf.Clamp((p - 0.72f) / 0.28f, 0.0f, 1.0f));
        }

        EvaluateMeleeChoreography(
            dt,
            out Vector3 meleeOffset,
            out float meleeHopY,
            out float meleePitchDeg,
            out float meleeRollDeg,
            out Vector3 meleeScale);

        EvaluateRangedRecoil(
            dt,
            out Vector3 rangedOffset,
            out float rangedPitchDeg,
            out float rangedRollDeg,
            out Vector3 rangedScale);

        EvaluateAbilityCast(dt, out float abilityHopY, out Vector3 abilityScale);
        EvaluateHitRecoil(dt, out float hitPitchDeg, out float hitRollDeg, out Vector3 hitScale);

        Position = _baseWorldPos + _lungeOffset + meleeOffset + rangedOffset + new Vector3(0.0f, dropY + _pickupLift, 0.0f);
        Scale = Vector3.One * (spawnScale * (1.0f + (0.18f * _pickupLift)));

        // Subtle idle breathing bob + promote scale burst + kinetic 2.5D card choreography
        float baseStandeeY = IsLarge ? 0.86f : IsHero ? 0.83f : 0.78f;
        float bob = 0.028f * Mathf.Sin((_animTime * 2.5f) + _phaseSeed);
        if (_standeeMesh is not null)
        {
            _standeeMesh.Position = new Vector3(0.0f, baseStandeeY + bob + meleeHopY + abilityHopY, 0.0f);
            _standeeMesh.RotationDegrees = new Vector3(
                StandeeTiltDeg + meleePitchDeg + rangedPitchDeg + hitPitchDeg,
                0.0f,
                meleeRollDeg + rangedRollDeg + hitRollDeg);

            if (_promoteScale > 0.0f)
            {
                _promoteScale = Mathf.Max(0.0f, _promoteScale - (dt * 2.4f));
            }

            float promoteFactor = 1.0f + (0.28f * _promoteScale);
            Vector3 cardScale = Vector3.One * promoteFactor;
            cardScale *= meleeScale;
            cardScale *= rangedScale;
            cardScale *= abilityScale;
            cardScale *= hitScale;
            _standeeMesh.Scale = cardScale;
        }

        // Smooth hit flash decay
        if (_hitFlash > 0.0f)
        {
            _hitFlash = Mathf.Max(0.0f, _hitFlash - (dt * _hitFlashDecayRate));
            ApplyHitFlashUniforms();
        }

        // Radiant golden Apex Tier 3 pedestal halo animation
        if (_apexHaloRing is { Visible: true })
        {
            float pulse = 1.0f + (0.045f * Mathf.Sin((_animTime * 3.8f) + _phaseSeed));
            float baseScale = IsLarge ? 1.18f : IsHero ? 1.12f : 1.08f;
            _apexHaloRing.Scale = new Vector3(baseScale * pulse, 1.0f, baseScale * pulse);
            _apexHaloRing.RotationDegrees = new Vector3(0.0f, (_animTime * 28.0f) % 360.0f, 0.0f);
        }

        if (_cosmeticCrownPivot is not null)
        {
            float crownBob = 0.032f * Mathf.Sin((_animTime * 3.1f) + _phaseSeed);
            _cosmeticCrownPivot.Position = new Vector3(0.0f, 1.62f + crownBob, -0.10f);
            _cosmeticCrownPivot.RotationDegrees = new Vector3(0.0f, (_animTime * 34.0f) % 360.0f, 0.0f);
        }

        if (_cosmeticAuraPivot is not null)
        {
            _cosmeticAuraPivot.RotationDegrees = new Vector3(0.0f, -((_animTime * 42.0f) % 360.0f), 0.0f);
            float auraPulse = 1.0f + (0.04f * Mathf.Sin(_animTime * 3.2f));
            _cosmeticAuraPivot.Scale = new Vector3(auraPulse, 1.0f, auraPulse);
        }

        if (_cosmeticMantlePivot is not null)
        {
            float mantleSway = 2.6f * Mathf.Sin((_animTime * 2.4f) + _phaseSeed);
            _cosmeticMantlePivot.RotationDegrees = new Vector3(StandeeTiltDeg * 0.45f, 0.0f, mantleSway);
        }
    }

    /// <summary>Synchronizes visual state and target world position from a domain snapshot.</summary>
    public void SyncState(UnitSnapshot snapshot, Vector3 targetWorldPos, bool instant)
    {
        EnsureBuilt();

        _snapshot = snapshot;
        _phaseSeed = (snapshot.Id.Value * 1.37f) % Mathf.Tau;
        _targetWorldPos = targetWorldPos;

        if (!_initialized || instant)
        {
            _baseWorldPos = targetWorldPos;
            if (_spawnDrop <= 0.0f)
            {
                Position = targetWorldPos;
            }
            _initialized = true;
        }

        RefreshVisualMaterials(snapshot);
    }

    /// <summary>Equips strictly cosmetic 3D attachments (Crown, Aura, Frame, Mantle) on this Commander standee.</summary>
    public void ApplyHeroCosmetics(IReadOnlyList<HeroCosmeticDefinition>? cosmetics)
    {
        EnsureBuilt();

        string key = cosmetics is { Count: > 0 }
            ? string.Join('|', cosmetics.OrderBy(c => c.Slot).Select(c => c.Id.Value))
            : string.Empty;
        if (string.Equals(key, _cosmeticKey, StringComparison.Ordinal))
        {
            return;
        }

        _cosmeticKey = key;
        _frameCosmetic = null;
        _cosmeticCrownPivot = null;
        _cosmeticAuraPivot = null;
        _cosmeticMantlePivot = null;

        if (_cosmeticRoot is not null)
        {
            foreach (Node child in _cosmeticRoot.GetChildren())
            {
                _cosmeticRoot.RemoveChild(child);
                child.QueueFree();
            }
        }
        else
        {
            _cosmeticRoot = new Node3D { Name = "HeroCosmeticsRoot" };
            AddChild(_cosmeticRoot);
        }

        if (cosmetics is { Count: > 0 })
        {
            for (int i = 0; i < cosmetics.Count; i++)
            {
                HeroCosmeticDefinition cos = cosmetics[i];
                Color primary = ParseHexColor(cos.PrimaryColorHex, AstralPalette.Gold);
                Color secondary = ParseHexColor(cos.SecondaryColorHex, AstralPalette.PlayerAccent);

                switch (cos.Slot)
                {
                    case CosmeticSlot.Frame:
                        _frameCosmetic = cos;
                        break;
                    case CosmeticSlot.Crown:
                        BuildCrownCosmetic(cos.VisualStyleKey, primary, secondary);
                        break;
                    case CosmeticSlot.Aura:
                        BuildAuraCosmetic(cos.VisualStyleKey, primary, secondary);
                        break;
                    case CosmeticSlot.Mantle:
                        BuildMantleCosmetic(cos.VisualStyleKey, primary, secondary);
                        break;
                }
            }
        }

        if (_snapshot is not null)
        {
            RefreshVisualMaterials(_snapshot);
        }
    }

    /// <summary>Lifts or drops the standee visually when the player picks it up to reposition before a clash.</summary>
    public void SetPickedUp(bool pickedUp, Vector3? dragPreviewWorldPos = null)
    {
        _isPickedUp = pickedUp;
        _dragPreviewPos = pickedUp ? dragPreviewWorldPos : null;
    }

    /// <summary>Triggers a directional 3-phase Anticipation -> Snap-Strike -> Follow-Through melee choreography.</summary>
    public void TriggerMeleeAttack(Vector3 targetWorldPos, bool isCritical = false)
    {
        _meleeDir = ResolveHorizontalDirection(targetWorldPos - _baseWorldPos);
        _meleeIsCrit = isCritical;
        _meleeAnimTime = 0.0f;
    }

    /// <summary>Triggers a directional attack lunge toward the target's 3D world position.</summary>
    public void TriggerAttackLunge(Vector3 targetWorldPos)
    {
        TriggerMeleeAttack(targetWorldPos, isCritical: false);
    }

    /// <summary>Triggers a crisp kickback, backward tilt, and horizontal squash-pop when firing ranged attacks or abilities.</summary>
    public void TriggerRangedRecoil(Vector3 targetWorldPos, bool isAbility = false)
    {
        _rangedRecoilDir = ResolveHorizontalDirection(targetWorldPos - _baseWorldPos);
        _rangedRecoilDist = isAbility ? 0.24f : 0.18f;
        _rangedRecoilTime = 0.0f;
    }

    /// <summary>Triggers an energetic levitation hop and radiant scale swell for ability casts.</summary>
    public void TriggerAbilityCast()
    {
        _abilityCastTime = 0.0f;
    }

    /// <summary>Triggers a crisp directional knockback recoil, impact tilt, and squash-pop away from the damage source.</summary>
    public void TriggerHitRecoil(Vector3 sourceWorldPos, float strength = 0.22f, bool isCritical = false)
    {
        Vector3 awayDir = ResolveHorizontalDirection(_baseWorldPos - sourceWorldPos);
        _lungeOffset = awayDir * strength;
        _hitRecoilDir = awayDir;
        _hitRecoilTiltDeg = isCritical ? 20.0f : 14.0f;
        _hitRecoilDuration = isCritical ? 0.26f : 0.20f;
        _hitRecoilTime = 0.0f;
    }

    /// <summary>Triggers an animated spawn drop-in from above with a subtle scale pop.</summary>
    public void TriggerSpawnDrop()
    {
        _spawnDrop = 1.0f;
        Position = _baseWorldPos + _lungeOffset + new Vector3(0.0f, 1.35f, 0.0f);
        Scale = Vector3.One * 0.72f;
    }

    /// <summary>Triggers a brief white or critical gold-white emissive hit flash on the standee card.</summary>
    public void TriggerHitFlash(bool isCritical = false)
    {
        _hitFlash = 1.0f;
        _hitFlashColor = isCritical ? new Color(1.0f, 0.88f, 0.35f) : Colors.White;
        _hitFlashDecayRate = isCritical ? 3.2f : 4.5f;
        ApplyHitFlashUniforms();
    }

    /// <summary>Immediately teleports the standee to a new hex position with a scale burst.</summary>
    public void TriggerBlinkTo(Vector3 newWorldPos)
    {
        _targetWorldPos = newWorldPos;
        _baseWorldPos = newWorldPos;
        _lungeOffset = Vector3.Zero;
        _meleeAnimTime = -1.0f;
        _rangedRecoilTime = -1.0f;
        Position = newWorldPos;
        _promoteScale = 0.65f;
    }

    /// <summary>Triggers a golden scale burst upon unit promotion.</summary>
    public void TriggerPromoteBurst()
    {
        _promoteScale = 1.0f;
    }

    private Vector3 ResolveHorizontalDirection(Vector3 delta)
    {
        delta.Y = 0.0f;
        if (delta.LengthSquared() > 0.001f)
        {
            return delta.Normalized();
        }

        return _snapshot?.Faction == Faction.Enemy ? Vector3.Left : Vector3.Right;
    }

    private void EvaluateMeleeChoreography(
        float dt,
        out Vector3 offset,
        out float hopY,
        out float pitchDeg,
        out float rollDeg,
        out Vector3 scale)
    {
        offset = Vector3.Zero;
        hopY = 0.0f;
        pitchDeg = 0.0f;
        rollDeg = 0.0f;
        scale = Vector3.One;

        if (_meleeAnimTime < 0.0f)
        {
            return;
        }

        _meleeAnimTime += dt;
        if (_meleeAnimTime >= MeleeDuration)
        {
            _meleeAnimTime = -1.0f;
            return;
        }

        float strikeDist = _meleeIsCrit ? 0.64f : 0.50f;
        float peakHop = _meleeIsCrit ? 0.09f : 0.06f;
        var anticipationScale = new Vector3(1.06f, 0.92f, 1.0f);
        var strikeScale = new Vector3(0.90f, 1.14f, 1.0f);

        if (_meleeAnimTime < MeleeAnticipationEnd)
        {
            float t = _meleeAnimTime / MeleeAnticipationEnd;
            float ease = 1.0f - ((1.0f - t) * (1.0f - t));
            offset = _meleeDir * Mathf.Lerp(0.0f, -0.14f, ease);
            hopY = Mathf.Lerp(0.0f, -0.02f, ease);
            pitchDeg = Mathf.Lerp(0.0f, -10.0f, ease);
            rollDeg = Mathf.Lerp(0.0f, _meleeDir.X * 8.0f, ease);
            scale = Vector3.One.Lerp(anticipationScale, ease);
        }
        else if (_meleeAnimTime < MeleeStrikeEnd)
        {
            float t = (_meleeAnimTime - MeleeAnticipationEnd) / (MeleeStrikeEnd - MeleeAnticipationEnd);
            float ease = 1.0f - Mathf.Pow(1.0f - t, 3.0f);
            offset = _meleeDir * Mathf.Lerp(-0.14f, strikeDist, ease);
            hopY = Mathf.Lerp(-0.02f, peakHop, ease);
            pitchDeg = Mathf.Lerp(-10.0f, 14.0f, ease);
            rollDeg = Mathf.Lerp(_meleeDir.X * 8.0f, -_meleeDir.X * 11.0f, ease);
            scale = anticipationScale.Lerp(strikeScale, ease);
        }
        else
        {
            float t = (_meleeAnimTime - MeleeStrikeEnd) / (MeleeDuration - MeleeStrikeEnd);
            float spring = Mathf.Exp(-5.5f * t) * Mathf.Cos(t * Mathf.Pi * 1.5f);
            offset = _meleeDir * (strikeDist * spring);
            hopY = peakHop * Mathf.Max(0.0f, spring);
            pitchDeg = 14.0f * spring;
            rollDeg = -_meleeDir.X * 11.0f * spring;
            scale = Vector3.One + ((strikeScale - Vector3.One) * spring);
        }
    }

    private void EvaluateRangedRecoil(
        float dt,
        out Vector3 offset,
        out float pitchDeg,
        out float rollDeg,
        out Vector3 scale)
    {
        offset = Vector3.Zero;
        pitchDeg = 0.0f;
        rollDeg = 0.0f;
        scale = Vector3.One;

        if (_rangedRecoilTime < 0.0f)
        {
            return;
        }

        _rangedRecoilTime += dt;
        if (_rangedRecoilTime >= RangedRecoilDuration)
        {
            _rangedRecoilTime = -1.0f;
            return;
        }

        float u = _rangedRecoilTime / RangedRecoilDuration;
        float env = u < 0.18f
            ? u / 0.18f
            : Mathf.Pow(1.0f - ((u - 0.18f) / 0.82f), 2.1f);

        offset = -_rangedRecoilDir * (_rangedRecoilDist * env);
        pitchDeg = -10.0f * env;
        rollDeg = _rangedRecoilDir.X * 7.0f * env;
        scale = Vector3.One.Lerp(new Vector3(1.08f, 0.92f, 1.0f), env);
    }

    private void EvaluateAbilityCast(float dt, out float hopY, out Vector3 scale)
    {
        hopY = 0.0f;
        scale = Vector3.One;

        if (_abilityCastTime < 0.0f)
        {
            return;
        }

        _abilityCastTime += dt;
        if (_abilityCastTime >= AbilityCastDuration)
        {
            _abilityCastTime = -1.0f;
            return;
        }

        float u = _abilityCastTime / AbilityCastDuration;
        float hopEnv = Mathf.Sin(Mathf.Pow(u, 0.72f) * Mathf.Pi);
        float swellEnv = Mathf.Sin(Mathf.Pow(u, 0.65f) * Mathf.Pi);
        hopY = 0.24f * hopEnv;
        scale = Vector3.One.Lerp(new Vector3(1.12f, 1.12f, 1.0f), swellEnv);
    }

    private void EvaluateHitRecoil(
        float dt,
        out float pitchDeg,
        out float rollDeg,
        out Vector3 scale)
    {
        pitchDeg = 0.0f;
        rollDeg = 0.0f;
        scale = Vector3.One;

        if (_hitRecoilTime < 0.0f)
        {
            return;
        }

        _hitRecoilTime += dt;
        if (_hitRecoilTime >= _hitRecoilDuration)
        {
            _hitRecoilTime = -1.0f;
            return;
        }

        float u = _hitRecoilTime / _hitRecoilDuration;
        float env = u < 0.15f
            ? u / 0.15f
            : Mathf.Pow(1.0f - ((u - 0.15f) / 0.85f), 2.0f);

        pitchDeg = ((_hitRecoilDir.Z * _hitRecoilTiltDeg) - (0.35f * _hitRecoilTiltDeg)) * env;
        rollDeg = -_hitRecoilDir.X * _hitRecoilTiltDeg * env;
        scale = Vector3.One.Lerp(new Vector3(1.16f, 0.85f, 1.0f), env);
    }

    private void EnsureBuilt()
    {
        if (_built)
        {
            return;
        }

        _built = true;

        // 1. Grounded Hex Pedestal Base (dark metallic obsidian 6-sided cylinder)
        var baseMesh = new CylinderMesh
        {
            TopRadius = 0.56f,
            BottomRadius = 0.60f,
            Height = 0.08f,
            RadialSegments = 6,
            Rings = 1
        };
        var baseMat = new StandardMaterial3D
        {
            AlbedoColor = new Color(0.055f, 0.065f, 0.105f, 1.0f),
            Metallic = 0.78f,
            Roughness = 0.28f
        };
        _pedestalBase = new MeshInstance3D
        {
            Name = "PedestalBase",
            Mesh = baseMesh,
            MaterialOverride = baseMat,
            Position = new Vector3(0.0f, 0.04f, 0.0f),
            RotationDegrees = new Vector3(0.0f, 30.0f, 0.0f)
        };
        AddChild(_pedestalBase);

        // Glowing 6-sided faction rim ring around pedestal base
        var rimMesh = new CylinderMesh
        {
            TopRadius = 0.585f,
            BottomRadius = 0.615f,
            Height = 0.026f,
            RadialSegments = 6,
            Rings = 1
        };
        _pedestalRimMat = new StandardMaterial3D
        {
            AlbedoColor = AstralPalette.PlayerAccent.Darkened(0.35f),
            EmissionEnabled = true,
            Emission = AstralPalette.PlayerAccent,
            EmissionEnergyMultiplier = 1.85f,
            Roughness = 0.3f
        };
        _pedestalRim = new MeshInstance3D
        {
            Name = "PedestalRim",
            Mesh = rimMesh,
            MaterialOverride = _pedestalRimMat,
            Position = new Vector3(0.0f, 0.02f, 0.0f),
            RotationDegrees = new Vector3(0.0f, 30.0f, 0.0f)
        };
        AddChild(_pedestalRim);

        // Radiant golden Tier 3 Apex halo ring around pedestal
        var apexTorus = new TorusMesh
        {
            InnerRadius = 0.62f,
            OuterRadius = 0.69f,
            Rings = 24,
            RingSegments = 8
        };
        _apexHaloMat = new StandardMaterial3D
        {
            AlbedoColor = AstralPalette.TierApexGold,
            EmissionEnabled = true,
            Emission = AstralPalette.TierApexGold,
            EmissionEnergyMultiplier = 2.4f,
            Roughness = 0.2f,
            Metallic = 0.5f
        };
        _apexHaloRing = new MeshInstance3D
        {
            Name = "ApexHaloRing",
            Mesh = apexTorus,
            MaterialOverride = _apexHaloMat,
            Position = new Vector3(0.0f, 0.045f, 0.0f),
            Visible = false
        };
        AddChild(_apexHaloRing);

        // 2. Tilted 2.5D Illustrated Standee Card
        var quadMesh = new QuadMesh
        {
            Size = new Vector2(1.28f, 1.28f)
        };

        Shader? standeeShader = ArtRegistry.LoadShaderSafe(StandeeShaderPath);
        Material standeeMat;
        if (standeeShader is not null)
        {
            _standeeShaderMat = new ShaderMaterial
            {
                Shader = standeeShader
            };
            standeeMat = _standeeShaderMat;
        }
        else
        {
            _standeeFallbackMat = new StandardMaterial3D
            {
                Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
                CullMode = BaseMaterial3D.CullModeEnum.Disabled,
                Roughness = 0.45f,
                Metallic = 0.1f,
                EmissionEnabled = true,
                Emission = AstralPalette.PlayerAccent,
                EmissionEnergyMultiplier = 0.35f
            };
            standeeMat = _standeeFallbackMat;
        }

        _standeeMesh = new MeshInstance3D
        {
            Name = "StandeeCard",
            Mesh = quadMesh,
            MaterialOverride = standeeMat,
            Position = new Vector3(0.0f, 0.78f, 0.0f),
            RotationDegrees = new Vector3(StandeeTiltDeg, 0.0f, 0.0f)
        };
        AddChild(_standeeMesh);

        // 3. Subtle Hovering Pedestal Glow Light (activated for Commanders & Bosses)
        _auraLight = new OmniLight3D
        {
            Name = "HeroAuraLight",
            Position = new Vector3(0.0f, 0.55f, 0.35f),
            OmniRange = 3.2f,
            LightEnergy = 1.4f,
            LightColor = AstralPalette.Gold,
            Visible = false
        };
        AddChild(_auraLight);
    }

    private void RefreshVisualMaterials(UnitSnapshot snapshot)
    {
        bool large = IsLarge;
        bool hero = snapshot.Profile.IsLegendaryHero;
        bool isApex = snapshot.Loadout.Tier >= 3;
        int sizeTier = large ? 3 : hero ? 2 : isApex ? 1 : 0;
        if (sizeTier != _lastSizeTier)
        {
            _lastSizeTier = sizeTier;
            float pedestalScale = large ? 1.18f : hero ? 1.12f : isApex ? 1.07f : 1.0f;
            if (_pedestalBase is not null)
            {
                _pedestalBase.Scale = new Vector3(pedestalScale, 1.0f, pedestalScale);
            }

            if (_pedestalRim is not null)
            {
                _pedestalRim.Scale = new Vector3(pedestalScale, 1.0f, pedestalScale);
            }

            if (_standeeMesh?.Mesh is QuadMesh quad)
            {
                float cardSize = large ? 1.55f : hero ? 1.28f * 1.12f : isApex ? 1.28f * 1.07f : 1.28f;
                quad.Size = new Vector2(cardSize, cardSize);
            }
        }

        if (_cachedPortrait is null || _cachedPortraitDefId != snapshot.Profile.DefId)
        {
            _cachedPortraitDefId = snapshot.Profile.DefId;
            _cachedPortrait = ArtRegistry.GetUnitPortrait(snapshot.Profile.DefId);
        }

        _currentRimColor = ResolveRimColor(snapshot);
        if (_frameCosmetic is not null &&
            snapshot.Profile.UnitClass == UnitClass.Commander &&
            snapshot.Faction == Faction.Player)
        {
            _currentRimColor = ParseHexColor(_frameCosmetic.PrimaryColorHex, _currentRimColor);
        }

        if (_pedestalRimMat is not null)
        {
            Color rimColor = isApex
                ? _currentRimColor.Lerp(AstralPalette.TierApexGold, 0.55f)
                : _currentRimColor;
            _pedestalRimMat.AlbedoColor = rimColor.Darkened(0.35f);
            _pedestalRimMat.Emission = rimColor;
            _pedestalRimMat.EmissionEnergyMultiplier = _frameCosmetic is not null ? 2.55f : isApex ? 2.60f : snapshot.Loadout.Tier >= 2 ? 2.15f : 1.85f;
        }

        if (_apexHaloRing is not null)
        {
            _apexHaloRing.Visible = isApex;
        }

        if (_auraLight is not null)
        {
            _auraLight.Visible = large || hero || isApex;
            _auraLight.LightColor = isApex && !large
                ? AstralPalette.TierApexGold
                : hero && !large
                    ? AstralPalette.Gold
                    : _currentRimColor;
            _auraLight.LightEnergy = isApex && !large ? 1.80f : hero && !large ? 1.65f : 1.4f;
        }

        float blightStacks = snapshot.Condition.Statuses.TryGetValue(StatusType.Blight, out int blight) ? blight : 0.0f;
        float blightAmount = Mathf.Clamp(blightStacks / 5.0f, 0.0f, 1.0f);
        float burnStacks = snapshot.Condition.Statuses.TryGetValue(StatusType.PlasmaBurn, out int burn) ? burn : 0.0f;
        float burnAmount = Mathf.Clamp(burnStacks / 5.0f, 0.0f, 1.0f);
        float bleedStacks = snapshot.Condition.Statuses.TryGetValue(StatusType.RiftBleed, out int bleed) ? bleed : 0.0f;
        float bleedAmount = Mathf.Clamp(bleedStacks / 5.0f, 0.0f, 1.0f);
        float overloadStacks = snapshot.Condition.Statuses.TryGetValue(StatusType.Overload, out int overload) ? overload : 0.0f;
        float overloadAmount = Mathf.Clamp(overloadStacks / 4.0f, 0.0f, 1.0f);
        float frozenAmount = snapshot.Condition.IsFrozen ? 1.0f : 0.0f;
        float tierGlow = snapshot.Loadout.Tier >= 3
            ? 1.0f
            : snapshot.Loadout.Tier == 2
                ? 0.58f
                : 0.0f;
        if (hero || (_frameCosmetic is not null && snapshot.Profile.UnitClass == UnitClass.Commander && snapshot.Faction == Faction.Player))
        {
            // Drive golden/prismatic foil shimmer in token_standee.gdshader
            tierGlow = Mathf.Max(tierGlow, 0.90f);
        }
        float shieldAmount = snapshot.Stats.MaxHp > 0
            ? Mathf.Clamp((float)snapshot.Condition.Shield / snapshot.Stats.MaxHp, 0.0f, 1.0f)
            : 0.0f;

        if (_standeeShaderMat is not null)
        {
            if (_cachedPortrait is not null)
            {
                _standeeShaderMat.SetShaderParameter("portrait_tex", _cachedPortrait);
            }

            _standeeShaderMat.SetShaderParameter("rim_color", _currentRimColor);
            _standeeShaderMat.SetShaderParameter(
                "inner_glow_color",
                new Color(_currentRimColor.R, _currentRimColor.G, _currentRimColor.B, 0.45f));
            _standeeShaderMat.SetShaderParameter("frozen_amount", frozenAmount);
            _standeeShaderMat.SetShaderParameter("blight_amount", blightAmount);
            _standeeShaderMat.SetShaderParameter("burn_amount", burnAmount);
            _standeeShaderMat.SetShaderParameter("bleed_amount", bleedAmount);
            _standeeShaderMat.SetShaderParameter("overload_amount", overloadAmount);
            _standeeShaderMat.SetShaderParameter("tier_glow", tierGlow);
            _standeeShaderMat.SetShaderParameter("shield_amount", shieldAmount);
            _standeeShaderMat.SetShaderParameter("is_commander", large ? 1.0f : 0.0f);
            ApplyHitFlashUniforms();
        }
        else if (_standeeFallbackMat is not null)
        {
            _standeeFallbackMat.AlbedoTexture = _cachedPortrait;
            _standeeFallbackMat.AlbedoColor = snapshot.Condition.IsFrozen
                ? new Color(0.65f, 0.92f, 1.0f, 1.0f)
                : blightAmount > 0.0f
                    ? Colors.White.Lerp(new Color(0.65f, 0.95f, 0.45f, 1.0f), blightAmount * 0.4f)
                    : Colors.White;
            ApplyHitFlashUniforms();
        }
    }

    private void ApplyHitFlashUniforms()
    {
        if (_standeeShaderMat is not null)
        {
            _standeeShaderMat.SetShaderParameter("hit_flash", _hitFlash);
            _standeeShaderMat.SetShaderParameter(
                "hit_flash_color",
                new Vector3(_hitFlashColor.R, _hitFlashColor.G, _hitFlashColor.B));
        }
        else if (_standeeFallbackMat is not null)
        {
            Color baseEmission = _currentRimColor;
            _standeeFallbackMat.Emission = baseEmission.Lerp(_hitFlashColor, _hitFlash);
            _standeeFallbackMat.EmissionEnergyMultiplier = 0.35f + (_hitFlash * 2.2f);
        }
    }

    private static Color ResolveRimColor(UnitSnapshot snap)
    {
        if (snap.Profile.UnitClass == UnitClass.Boss)
        {
            return AstralPalette.FluxViolet;
        }

        if (snap.Profile.UnitClass == UnitClass.Commander)
        {
            return AstralPalette.Gold;
        }

        if (snap.Faction == Faction.Enemy)
        {
            return AstralPalette.EnemyAccent;
        }

        if (snap.Profile.IsLegendaryHero)
        {
            return AstralPalette.Gold;
        }

        if (snap.Profile.Traits is { Count: > 0 })
        {
            for (int i = 0; i < snap.Profile.Traits.Count; i++)
            {
                switch (snap.Profile.Traits[i])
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

        if (snap.Profile.DefId.Value.Contains("forge", StringComparison.OrdinalIgnoreCase) ||
            snap.Profile.DefId.Value.Contains("solarius", StringComparison.OrdinalIgnoreCase) ||
            snap.Profile.DefId.Value.Contains("starforged", StringComparison.OrdinalIgnoreCase))
        {
            return AstralPalette.ForgeMoltenGold;
        }

        if (snap.Profile.DefId.Value.Contains("eclipse", StringComparison.OrdinalIgnoreCase) ||
            snap.Profile.DefId.Value.Contains("selene", StringComparison.OrdinalIgnoreCase) ||
            snap.Profile.DefId.Value.Contains("solar", StringComparison.OrdinalIgnoreCase) ||
            snap.Profile.DefId.Value.Contains("umbral", StringComparison.OrdinalIgnoreCase))
        {
            return AstralPalette.EclipseViolet;
        }

        if (snap.Profile.DefId.Value.Contains("kinetic", StringComparison.OrdinalIgnoreCase) ||
            snap.Profile.DefId.Value.Contains("varek", StringComparison.OrdinalIgnoreCase) ||
            snap.Profile.DefId.Value.Contains("vector", StringComparison.OrdinalIgnoreCase))
        {
            return AstralPalette.KineticCrimson;
        }

        if (snap.Profile.DefId.Value.Contains("chrono", StringComparison.OrdinalIgnoreCase) ||
            snap.Profile.DefId.Value.Contains("vexia", StringComparison.OrdinalIgnoreCase) ||
            snap.Profile.DefId.Value.Contains("temporal", StringComparison.OrdinalIgnoreCase) ||
            snap.Profile.DefId.Value.Contains("rift_obelisk", StringComparison.OrdinalIgnoreCase))
        {
            return AstralPalette.ChronoEmerald;
        }

        if (snap.Profile.UnitClass == UnitClass.Swarm ||
            snap.Profile.DefId.Value.Contains("ossuary", StringComparison.OrdinalIgnoreCase) ||
            snap.Profile.DefId.Value.Contains("blight", StringComparison.OrdinalIgnoreCase) ||
            snap.Profile.DefId.Value.Contains("plague", StringComparison.OrdinalIgnoreCase) ||
            snap.Profile.DefId.Value.Contains("chitin", StringComparison.OrdinalIgnoreCase) ||
            snap.Profile.DefId.Value.Contains("void_leech", StringComparison.OrdinalIgnoreCase) ||
            snap.Profile.DefId.Value.Contains("nanite", StringComparison.OrdinalIgnoreCase))
        {
            return AstralPalette.ReefOrchid;
        }

        if (snap.Profile.UnitClass == UnitClass.Banner)
        {
            return AstralPalette.ForCardType(CardType.Banner);
        }

        return AstralPalette.PlayerAccent;
    }

    private void BuildCrownCosmetic(string styleKey, Color primary, Color secondary)
    {
        if (_cosmeticRoot is null)
        {
            return;
        }

        _cosmeticCrownPivot = new Node3D
        {
            Name = "CosmeticCrownPivot",
            Position = new Vector3(0.0f, 1.62f, -0.10f)
        };
        _cosmeticRoot.AddChild(_cosmeticCrownPivot);

        StandardMaterial3D pMat = MakeCosmeticMat(primary, emissionEnergy: 2.3f);
        StandardMaterial3D sMat = MakeCosmeticMat(secondary, emissionEnergy: 2.0f);

        if (styleKey == "tri_spire" || styleKey == "ember_crest")
        {
            for (int i = 0; i < 3; i++)
            {
                float angle = Mathf.DegToRad((i - 1) * 32.0f);
                var spike = new MeshInstance3D
                {
                    Mesh = new PrismMesh { Size = new Vector3(0.11f, i == 1 ? 0.28f : 0.21f, 0.08f) },
                    MaterialOverride = i == 1 ? pMat : sMat,
                    Position = new Vector3(Mathf.Sin(angle) * 0.18f, i == 1 ? 0.06f : 0.0f, Mathf.Cos(angle) * 0.05f),
                    RotationDegrees = new Vector3(0.0f, 0.0f, (1 - i) * 16.0f)
                };
                _cosmeticCrownPivot.AddChild(spike);
            }
        }
        else if (styleKey == "crescent_horns" || styleKey == "laurel_arc")
        {
            for (int side = -1; side <= 1; side += 2)
            {
                var horn = new MeshInstance3D
                {
                    Mesh = new CylinderMesh { TopRadius = 0.015f, BottomRadius = 0.055f, Height = 0.28f, RadialSegments = 8 },
                    MaterialOverride = pMat,
                    Position = new Vector3(side * 0.20f, 0.05f, 0.0f),
                    RotationDegrees = new Vector3(0.0f, 0.0f, -side * 34.0f)
                };
                _cosmeticCrownPivot.AddChild(horn);
            }

            var bead = new MeshInstance3D
            {
                Mesh = new SphereMesh { Radius = 0.065f, RadialSegments = 12, Rings = 6 },
                MaterialOverride = sMat,
                Position = new Vector3(0.0f, 0.08f, 0.0f)
            };
            _cosmeticCrownPivot.AddChild(bead);
        }
        else if (styleKey == "orbit_diadem")
        {
            for (int r = 0; r < 2; r++)
            {
                var ring = new MeshInstance3D
                {
                    Mesh = new TorusMesh { InnerRadius = 0.16f + (r * 0.05f), OuterRadius = 0.195f + (r * 0.05f), Rings = 20, RingSegments = 8 },
                    MaterialOverride = r == 0 ? pMat : sMat,
                    RotationDegrees = new Vector3(r == 0 ? 18.0f : -22.0f, 0.0f, r == 0 ? 12.0f : -14.0f)
                };
                _cosmeticCrownPivot.AddChild(ring);
            }
        }
        else
        {
            var halo = new MeshInstance3D
            {
                Mesh = new TorusMesh { InnerRadius = 0.18f, OuterRadius = 0.225f, Rings = 20, RingSegments = 8 },
                MaterialOverride = pMat,
                RotationDegrees = new Vector3(12.0f, 0.0f, 0.0f)
            };
            _cosmeticCrownPivot.AddChild(halo);
        }
    }

    private void BuildAuraCosmetic(string styleKey, Color primary, Color secondary)
    {
        if (_cosmeticRoot is null)
        {
            return;
        }

        _cosmeticAuraPivot = new Node3D
        {
            Name = "CosmeticAuraPivot",
            Position = new Vector3(0.0f, 0.10f, 0.0f)
        };
        _cosmeticRoot.AddChild(_cosmeticAuraPivot);

        StandardMaterial3D pMat = MakeCosmeticMat(primary, emissionEnergy: 2.15f);
        StandardMaterial3D sMat = MakeCosmeticMat(secondary, emissionEnergy: 1.95f);

        int count = 6;
        float radius = 0.74f;
        for (int i = 0; i < count; i++)
        {
            float angle = (Mathf.Tau * i) / count;
            Mesh moteMesh = styleKey is "frost_orbit" or "hex_shards"
                ? new BoxMesh { Size = new Vector3(0.075f, 0.12f, 0.075f) }
                : new SphereMesh { Radius = 0.055f, RadialSegments = 10, Rings = 6 };
            var mote = new MeshInstance3D
            {
                Mesh = moteMesh,
                MaterialOverride = (i % 2 == 0) ? pMat : sMat,
                Position = new Vector3(Mathf.Cos(angle) * radius, 0.06f + ((i % 2) * 0.08f), Mathf.Sin(angle) * radius),
                RotationDegrees = new Vector3(22.0f, Mathf.RadToDeg(angle), 18.0f)
            };
            _cosmeticAuraPivot.AddChild(mote);
        }

        if (styleKey is "corona_rings" or "kinetic_bands")
        {
            var band = new MeshInstance3D
            {
                Mesh = new TorusMesh { InnerRadius = 0.68f, OuterRadius = 0.725f, Rings = 28, RingSegments = 8 },
                MaterialOverride = sMat,
                Position = new Vector3(0.0f, -0.02f, 0.0f)
            };
            _cosmeticAuraPivot.AddChild(band);
        }
    }

    private void BuildMantleCosmetic(string styleKey, Color primary, Color secondary)
    {
        if (_cosmeticRoot is null)
        {
            return;
        }

        _cosmeticMantlePivot = new Node3D
        {
            Name = "CosmeticMantlePivot",
            Position = new Vector3(0.0f, 0.84f, -0.20f)
        };
        _cosmeticRoot.AddChild(_cosmeticMantlePivot);

        StandardMaterial3D pMat = MakeCosmeticMat(primary, emissionEnergy: 1.85f);
        StandardMaterial3D sMat = MakeCosmeticMat(secondary, emissionEnergy: 1.65f);

        for (int side = -1; side <= 1; side += 2)
        {
            int tiers = styleKey is "wing_pinions" or "clock_blades" or "bone_spines" ? 2 : 1;
            for (int t = 0; t < tiers; t++)
            {
                var fin = new MeshInstance3D
                {
                    Mesh = new BoxMesh { Size = new Vector3(0.42f - (t * 0.10f), 0.12f, 0.04f) },
                    MaterialOverride = t == 0 ? pMat : sMat,
                    Position = new Vector3(side * (0.58f - (t * 0.06f)), 0.14f - (t * 0.22f), -0.04f),
                    RotationDegrees = new Vector3(0.0f, -side * 16.0f, side * (22.0f - (t * 18.0f)))
                };
                _cosmeticMantlePivot.AddChild(fin);
            }
        }
    }

    private static StandardMaterial3D MakeCosmeticMat(Color color, float emissionEnergy) => new()
    {
        AlbedoColor = color,
        EmissionEnabled = true,
        Emission = color,
        EmissionEnergyMultiplier = emissionEnergy,
        Metallic = 0.55f,
        Roughness = 0.24f
    };

    private static Color ParseHexColor(string? hex, Color fallback)
    {
        if (!string.IsNullOrWhiteSpace(hex) && Color.HtmlIsValid(hex))
        {
            return Color.FromHtml(hex);
        }

        return fallback;
    }
}
