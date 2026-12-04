import type {
  AssetKind,
  BackdropTierId,
  RenderResponse,
  TierId,
} from "../../types/studio";
import { MiniPixelCanvas, type TierPreviewBuffer } from "./MiniPixelCanvas";

const UNIT_TIERS: { id: TierId; label: string }[] = [
  { id: "standard", label: "Standard" },
  { id: "elite", label: "Elite" },
  { id: "champion", label: "Champion" },
];

const BACKDROP_LAYERS: { id: BackdropTierId; label: string; readOnly?: boolean }[] = [
  { id: "composite", label: "Composite", readOnly: true },
  { id: "sky", label: "Sky" },
  { id: "far", label: "Far" },
  { id: "near", label: "Near" },
];

interface TierPreviewPanelProps {
  activeKind: AssetKind;
  open: boolean;
  onToggleOpen: () => void;
  tier: TierId;
  onSelectTier: (tier: TierId) => void;
  backdropLayer: BackdropTierId;
  onSelectBackdropLayer: (layer: BackdropTierId) => void;
  boardBytes: Uint8Array | null;
  boardWidth: number;
  boardHeight: number;
  tierPreviews: Partial<Record<TierId, TierPreviewBuffer>>;
  renderData: RenderResponse | null;
}

export function TierPreviewPanel({
  activeKind,
  open,
  onToggleOpen,
  tier,
  onSelectTier,
  backdropLayer,
  onSelectBackdropLayer,
  boardBytes,
  boardWidth,
  boardHeight,
  tierPreviews,
  renderData,
}: TierPreviewPanelProps) {
  const title =
    activeKind === "unitforge"
      ? "Board & Tiers"
      : activeKind === "backdrop"
        ? "Backdrop Layers"
        : "SDF Output";

  return (
    <div className="inspector-section">
      <div className="panel-header clickable" onClick={onToggleOpen}>
        <span>{title}</span>
        <span className="pill-count">{open ? "−" : "+"}</span>
      </div>

      {open && activeKind === "unitforge" && (
        <>
          <div className="board-pedestal-wrap">
            <MiniPixelCanvas
              bytes={boardBytes}
              width={boardWidth}
              height={boardHeight}
              displaySize={96}
              className="board-preview-canvas"
            />
            <div className="board-pedestal-caption">
              <strong>Board Live ({boardWidth}×{boardHeight})</strong>
              <span className="muted">Includes live draft polish</span>
              <span className="muted">
                {renderData
                  ? `${renderData.pixelScale.pixelsPerMeter.toFixed(0)} px/m · ${renderData.anchor.mode}`
                  : "Rendering…"}
              </span>
            </div>
          </div>
          <div className="tier-strip">
            {UNIT_TIERS.map((t) => {
              const buf = tierPreviews[t.id];
              return (
                <button
                  key={t.id}
                  type="button"
                  className={`tier-card ${tier === t.id ? "active" : ""}`}
                  onClick={() => onSelectTier(t.id)}
                >
                  <MiniPixelCanvas
                    bytes={buf?.bytes ?? null}
                    width={buf?.width ?? 64}
                    height={buf?.height ?? 64}
                    displaySize={64}
                    className="tier-thumb"
                  />
                  <span className="tier-label">{t.label}</span>
                </button>
              );
            })}
          </div>
        </>
      )}

      {open && activeKind === "backdrop" && (
        <div className="sdf-summary-box">
          <div className="backdrop-layer-pills">
            {BACKDROP_LAYERS.map((layer) => (
              <button
                key={layer.id}
                type="button"
                className={`stage-pill ${backdropLayer === layer.id ? "active" : ""}`}
                title={
                  layer.readOnly
                    ? "Preview only — client ArtLibrary loads sky, far, and near tiers"
                    : `Edit ${layer.label} parallax tier`
                }
                onClick={() => onSelectBackdropLayer(layer.id)}
              >
                {layer.label}
                {layer.readOnly ? " (RO)" : ""}
              </button>
            ))}
          </div>
          <div className="muted" style={{ fontSize: 10.5, marginTop: 6 }}>
            {backdropLayer === "composite"
              ? "Composite is preview-only. Switch to Sky, Far, or Near to paint overrides."
              : `Editing "${backdropLayer}" tier (${renderData?.width ?? 0}×${renderData?.height ?? 0}).`}
          </div>
        </div>
      )}

      {open && activeKind !== "unitforge" && activeKind !== "backdrop" && (
        <div className="sdf-summary-box">
          <div style={{ fontSize: 11.5 }}>
            <strong>{activeKind.toUpperCase()}</strong> ·{" "}
            {renderData ? `${renderData.width}×${renderData.height}px` : "—"}
          </div>
          <div className="muted" style={{ fontSize: 10.5, marginTop: 4 }}>
            Overrides apply directly to the SDF rasterized default tier.
          </div>
        </div>
      )}
    </div>
  );
}
