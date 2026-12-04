using PixelForge.Studio.Server.Web;

namespace PixelForge.Studio.Server.PixelOverrides;

/// <summary>Shifts saved semantic and RGBA override coordinates when a unit's camera anchor drifts.</summary>
public sealed class OverrideMigrator
{
    private readonly OverrideStore _store;

    /// <summary>Initializes the override migrator.</summary>
    public OverrideMigrator(OverrideStore store)
    {
        ArgumentNullException.ThrowIfNull(store);
        _store = store;
    }

    /// <summary>
    /// Shifts all semantic ops and RGBA pixels in the specified tier by <c>(dx, dy)</c>,
    /// clipping out-of-bounds coordinates, updates the tier anchor, and saves atomically.
    /// </summary>
    public OverrideDocument? AlignTier(string unitId, AlignOverridesRequest request, string assetKind = "unitforge")
    {
        string safeId = SafePathGuard.ValidateId(unitId, nameof(unitId));
        string kind = SafePathGuard.NormalizeAssetKind(assetKind);
        ArgumentNullException.ThrowIfNull(request);

        OverrideDocument? existing = _store.Load(safeId, kind);
        if (existing is null)
        {
            return null;
        }

        string tierKey = SafePathGuard.NormalizeTierKey(request.Tier);
        if (!existing.Tiers.TryGetValue(tierKey, out PfoTierData? tierData))
        {
            return existing;
        }

        (int width, int height) = ResolveCanvasBounds(tierData, tierKey, kind);
        PfoTierData alignedTier = new()
        {
            CanvasSize = [width, height],
            Anchor = request.NewAnchor ?? ShiftAnchor(tierData.Anchor, request.Dx, request.Dy),
            SemanticLayers = [.. tierData.SemanticLayers.Select(l => ShiftSemanticLayer(l, request.Dx, request.Dy, width, height))],
            RgbaLayers = [.. tierData.RgbaLayers.Select(l => ShiftRgbaLayer(l, request.Dx, request.Dy, width, height))],
        };

        OverrideDocument updated = BuildUpdatedDocument(existing, tierKey, alignedTier);
        return _store.Save(safeId, updated, kind);
    }

    private static OverrideDocument BuildUpdatedDocument(
        OverrideDocument existing,
        string tierKey,
        PfoTierData alignedTier)
    {
        Dictionary<string, PfoTierData> updatedTiers = new(existing.Tiers, StringComparer.OrdinalIgnoreCase)
        {
            [tierKey] = alignedTier,
        };

        return new OverrideDocument
        {
            SchemaVersion = existing.SchemaVersion,
            AssetKind = existing.AssetKind,
            UnitId = existing.UnitId,
            Spec = existing.Spec,
            UpdatedAt = existing.UpdatedAt,
            ProceduralTweaks = existing.ProceduralTweaks,
            Tiers = updatedTiers,
        };
    }

    private static PfoSemanticLayer ShiftSemanticLayer(PfoSemanticLayer layer, int dx, int dy, int width, int height)
    {
        List<PfoSemanticOp> shifted = [];
        foreach (PfoSemanticOp op in layer.Ops)
        {
            int nx = op.X + dx;
            int ny = op.Y + dy;
            if ((uint)nx < (uint)width && (uint)ny < (uint)height)
            {
                shifted.Add(new PfoSemanticOp
                {
                    X = nx,
                    Y = ny,
                    Op = op.Op,
                    Kind = op.Kind,
                    Material = op.Material,
                    Tone = op.Tone,
                    ToneDelta = op.ToneDelta,
                });
            }
        }

        return new PfoSemanticLayer
        {
            Id = layer.Id,
            Name = layer.Name,
            Stage = layer.Stage,
            Visible = layer.Visible,
            Locked = layer.Locked,
            Ops = shifted,
        };
    }

    private static PfoRgbaLayer ShiftRgbaLayer(PfoRgbaLayer layer, int dx, int dy, int width, int height)
    {
        List<PfoRgbaPixel> shifted = [];
        foreach (PfoRgbaPixel px in layer.Pixels)
        {
            int nx = px.X + dx;
            int ny = px.Y + dy;
            if ((uint)nx < (uint)width && (uint)ny < (uint)height)
            {
                shifted.Add(new PfoRgbaPixel { X = nx, Y = ny, Rgba = px.Rgba });
            }
        }

        return new PfoRgbaLayer
        {
            Id = layer.Id,
            Name = layer.Name,
            Visible = layer.Visible,
            Locked = layer.Locked,
            Opacity = layer.Opacity,
            BlendMode = layer.BlendMode,
            Pixels = shifted,
        };
    }

    private static PfoAnchorData? ShiftAnchor(PfoAnchorData? anchor, int dx, int dy)
    {
        if (anchor is null)
        {
            return null;
        }

        return new PfoAnchorData
        {
            Mode = anchor.Mode,
            PixelWorldSize = anchor.PixelWorldSize,
            FaceCenterPx = anchor.FaceCenterPx is { Length: 2 } f ? [f[0] + dx, f[1] + dy] : null,
            SilhouetteBboxPx = anchor.SilhouetteBboxPx is { Length: 4 } b ? [b[0] + dx, b[1] + dy, b[2], b[3]] : null,
            CameraTarget = anchor.CameraTarget,
        };
    }

    private static (int Width, int Height) ResolveCanvasBounds(PfoTierData tierData, string tierKey, string assetKind)
    {
        if (tierData.CanvasSize is { Length: 2 } && tierData.CanvasSize[0] > 0 && tierData.CanvasSize[1] > 0)
        {
            return (tierData.CanvasSize[0], tierData.CanvasSize[1]);
        }

        return (assetKind, tierKey) switch
        {
            (_, "board_96") => (96, 96),
            ("backdrop", _) => (320, 180),
            ("emblem", _) => (64, 64),
            ("card", _) => (160, 80),
            _ => (150, 150),
        };
    }
}
