import { useEffect, useRef } from "react";
import { Eye, EyeOff, Lock, RotateCcw, Sliders, Trash2 } from "lucide-react";
import type {
  PaletteRampDto,
  PfoTierData,
  ProceduralTweaks,
  TierId,
} from "../types/studio";
import { parseHexRgba, toHexRgba } from "../utils/pixelMath";

export interface TierPreviewBuffer {
  bytes: Uint8Array;
  width: number;
  height: number;
}

interface RightInspectorProps {
  activeTier: TierId;
  onSelectTier: (tier: TierId) => void;
  tierPreviews: Partial<Record<TierId, TierPreviewBuffer>>;
  boardPreview: TierPreviewBuffer | null;
  palette: PaletteRampDto[];
  selectedMaterial: string;
  selectedTone: number;
  selectedColor: string;
  onSelectSwatch: (material: string, tone: number, hex: string) => void;
  onSelectCustomColor: (hex: string) => void;
  tierData: PfoTierData;
  activeLayerKind: "rgba" | "semantic";
  onActivateLayer: (kind: "rgba" | "semantic") => void;
  onToggleLayerVisible: (kind: "rgba" | "semantic") => void;
  onChangeRgbaOpacity: (opacity: number) => void;
  onChangeRgbaBlendMode: (mode: "normal" | "multiply" | "add") => void;
  onChangeSemanticStage: (stage: "pre_outline" | "post_outline") => void;
  onClearLayer: (kind: "rgba" | "semantic") => void;
  tweaks: ProceduralTweaks;
  onChangeTweaks: (next: ProceduralTweaks) => void;
}

function MiniPixelCanvas({
  buffer,
  width,
  height,
  hexPedestal,
  className,
}: {
  buffer: TierPreviewBuffer | null | undefined;
  width: number;
  height: number;
  hexPedestal?: boolean;
  className?: string;
}) {
  const ref = useRef<HTMLCanvasElement | null>(null);

  useEffect(() => {
    const canvas = ref.current;
    if (!canvas) return;
    const ctx = canvas.getContext("2d");
    if (!ctx) return;
    ctx.imageSmoothingEnabled = false;
    ctx.clearRect(0, 0, width, height);

    if (hexPedestal) {
      // Dark arena hex pedestal backdrop
      ctx.fillStyle = "#10141d";
      ctx.fillRect(0, 0, width, height);

      const cx = width / 2;
      const cy = height * 0.77;
      const rx = 34;
      const ry = 13;

      ctx.save();
      ctx.beginPath();
      for (let i = 0; i < 6; i++) {
        const ang = (Math.PI / 3) * i;
        const hx = cx + Math.cos(ang) * rx;
        const hy = cy + Math.sin(ang) * ry;
        if (i === 0) ctx.moveTo(hx, hy);
        else ctx.lineTo(hx, hy);
      }
      ctx.closePath();
      ctx.fillStyle = "#1c2333";
      ctx.fill();
      ctx.strokeStyle = "#33415c";
      ctx.lineWidth = 1.25;
      ctx.stroke();
      ctx.restore();
    }

    if (buffer && buffer.bytes.length >= buffer.width * buffer.height * 4) {
      const off = document.createElement("canvas");
      off.width = buffer.width;
      off.height = buffer.height;
      const octx = off.getContext("2d");
      if (octx) {
        const img = new ImageData(
          new Uint8ClampedArray(buffer.bytes),
          buffer.width,
          buffer.height
        );
        octx.putImageData(img, 0, 0);
        ctx.drawImage(off, 0, 0, width, height);
      }
    }
  }, [buffer, width, height, hexPedestal]);

  return (
    <canvas
      ref={ref}
      width={width}
      height={height}
      className={className}
      style={{ imageRendering: "pixelated" }}
    />
  );
}

export function RightInspector({
  activeTier,
  onSelectTier,
  tierPreviews,
  boardPreview,
  palette,
  selectedMaterial,
  selectedTone,
  selectedColor,
  onSelectSwatch,
  onSelectCustomColor,
  tierData,
  activeLayerKind,
  onActivateLayer,
  onToggleLayerVisible,
  onChangeRgbaOpacity,
  onChangeRgbaBlendMode,
  onChangeSemanticStage,
  onClearLayer,
  tweaks,
  onChangeTweaks,
}: RightInspectorProps) {
  const semLayer = tierData.semanticLayers[0];
  const rgbaLayer = tierData.rgbaLayers[0];
  const [cr, cg, cb, ca] = parseHexRgba(selectedColor);
  const rgbInputVal = `#${cr.toString(16).padStart(2, "0")}${cg
    .toString(16)
    .padStart(2, "0")}${cb.toString(16).padStart(2, "0")}`;

  return (
    <aside className="panel right-inspector">
      {/* Live 96px Board & 3-Tier Strip */}
      <section className="inspector-section">
        <div className="panel-header">
          <span className="panel-title">Live Board &amp; Tiers</span>
          <span className="panel-meta">96px / 1x</span>
        </div>

        <div className="board-pedestal-wrap">
          <MiniPixelCanvas
            buffer={boardPreview}
            width={96}
            height={96}
            hexPedestal
            className="board-preview-canvas"
          />
          <div className="board-pedestal-caption">
            <span>1× Arena Hex (96×96)</span>
            <span className="muted">True board scale</span>
          </div>
        </div>

        <div className="tier-strip" role="group" aria-label="Unit tier">
          {(["standard", "elite", "champion"] as TierId[]).map((tier) => (
            <button
              key={tier}
              type="button"
              className={`tier-card ${activeTier === tier ? "active" : ""}`}
              onClick={() => onSelectTier(tier)}
            >
              <MiniPixelCanvas
                buffer={tierPreviews[tier]}
                width={64}
                height={64}
                className="tier-thumb"
              />
              <span className="tier-label">
                {tier === "standard" ? "Std" : tier === "elite" ? "Elite" : "Champ"}
              </span>
            </button>
          ))}
        </div>
      </section>

      {/* OKLCH ScenePalette Ramp Grid */}
      <section className="inspector-section">
        <div className="panel-header">
          <span className="panel-title">OKLCH ScenePalette</span>
          <span className="panel-meta mono">
            {selectedMaterial} T{selectedTone}
          </span>
        </div>

        <div className="palette-grid">
          {palette.length === 0 && (
            <div className="empty-state-sm">Palette loads on render</div>
          )}
          {palette.map((ramp) => (
            <div key={ramp.material} className="palette-row">
              <span
                className={`palette-slot-name ${
                  selectedMaterial === ramp.material ? "active" : ""
                }`}
                title={`${ramp.material}${ramp.emissive ? " (Emissive)" : ""}${
                  ramp.specular ? " (Specular)" : ""
                }`}
              >
                {ramp.material}
              </span>
              <div className="palette-swatches">
                {ramp.colors.map((hex, idx) => {
                  const isSel =
                    selectedMaterial === ramp.material && selectedTone === idx;
                  return (
                    <button
                      key={`${ramp.material}-${idx}`}
                      type="button"
                      className={`swatch-btn ${isSel ? "selected" : ""}`}
                      style={{ backgroundColor: hex }}
                      title={`${ramp.material} T${idx} ${hex}`}
                      onClick={() => onSelectSwatch(ramp.material, idx, hex)}
                    />
                  );
                })}
              </div>
            </div>
          ))}
        </div>

        <div className="custom-rgba-bar">
          <label className="color-picker-wrap" title="Custom RGBA Color">
            <input
              type="color"
              value={rgbInputVal}
              onChange={(e) => {
                const [nr, ng, nb] = parseHexRgba(e.target.value);
                onSelectCustomColor(toHexRgba(nr, ng, nb, ca));
              }}
            />
            <span className="color-preview" style={{ backgroundColor: selectedColor }} />
          </label>
          <input
            type="text"
            className="input-xs mono"
            value={selectedColor}
            onChange={(e) => {
              const v = e.target.value;
              if (/^#[0-9a-fA-F]{6,8}$/.test(v)) {
                onSelectCustomColor(v);
              }
            }}
            aria-label="Hex RGBA color"
          />
          <label className="alpha-slider" title="Brush Alpha">
            <span className="muted">A</span>
            <input
              type="range"
              min={0}
              max={255}
              value={ca}
              onChange={(e) =>
                onSelectCustomColor(toHexRgba(cr, cg, cb, Number(e.target.value)))
              }
            />
          </label>
        </div>
      </section>

      {/* Layer Stack */}
      <section className="inspector-section">
        <div className="panel-header">
          <span className="panel-title">Layer Stack</span>
          <span className="panel-meta">.pfo v1</span>
        </div>

        <div className="layer-stack">
          {/* RGBA Polish Layer */}
          <div
            className={`layer-card ${activeLayerKind === "rgba" ? "active" : ""}`}
            onClick={() => onActivateLayer("rgba")}
            role="button"
            tabIndex={0}
            onKeyDown={(e) => e.key === "Enter" && onActivateLayer("rgba")}
          >
            <div className="layer-row-top">
              <button
                type="button"
                className="icon-btn-xs"
                onClick={(e) => {
                  e.stopPropagation();
                  onToggleLayerVisible("rgba");
                }}
                title="Toggle RGBA layer visibility"
              >
                {rgbaLayer?.visible ? <Eye size={13} /> : <EyeOff size={13} />}
              </button>
              <span className="layer-name">RGBA Polish</span>
              <span className="layer-count mono">
                {rgbaLayer?.pixels.length ?? 0}px
              </span>
              <button
                type="button"
                className="icon-btn-xs danger"
                onClick={(e) => {
                  e.stopPropagation();
                  onClearLayer("rgba");
                }}
                title="Clear RGBA layer"
              >
                <Trash2 size={12} />
              </button>
            </div>
            <div
              className="layer-row-sub"
              onClick={(e) => e.stopPropagation()}
            >
              <select
                className="select-xs"
                value={rgbaLayer?.blendMode ?? "normal"}
                onChange={(e) =>
                  onChangeRgbaBlendMode(
                    e.target.value as "normal" | "multiply" | "add"
                  )
                }
                aria-label="RGBA blend mode"
              >
                <option value="normal">Normal</option>
                <option value="multiply">Multiply</option>
                <option value="add">Add</option>
              </select>
              <input
                type="range"
                min={0}
                max={100}
                value={Math.round((rgbaLayer?.opacity ?? 1) * 100)}
                onChange={(e) =>
                  onChangeRgbaOpacity(Number(e.target.value) / 100)
                }
                aria-label="RGBA opacity"
              />
              <span className="mono muted">
                {Math.round((rgbaLayer?.opacity ?? 1) * 100)}%
              </span>
            </div>
          </div>

          {/* Semantic Override Layer */}
          <div
            className={`layer-card ${activeLayerKind === "semantic" ? "active" : ""}`}
            onClick={() => onActivateLayer("semantic")}
            role="button"
            tabIndex={0}
            onKeyDown={(e) => e.key === "Enter" && onActivateLayer("semantic")}
          >
            <div className="layer-row-top">
              <button
                type="button"
                className="icon-btn-xs"
                onClick={(e) => {
                  e.stopPropagation();
                  onToggleLayerVisible("semantic");
                }}
                title="Toggle Semantic override visibility"
              >
                {semLayer?.visible ? <Eye size={13} /> : <EyeOff size={13} />}
              </button>
              <span className="layer-name">Semantic Override</span>
              <span className="layer-count mono">
                {semLayer?.ops.length ?? 0}op
              </span>
              <button
                type="button"
                className="icon-btn-xs danger"
                onClick={(e) => {
                  e.stopPropagation();
                  onClearLayer("semantic");
                }}
                title="Clear Semantic layer"
              >
                <Trash2 size={12} />
              </button>
            </div>
            <div
              className="layer-row-sub"
              onClick={(e) => e.stopPropagation()}
            >
              <span className="muted">Hook:</span>
              <button
                type="button"
                className={`stage-pill ${
                  semLayer?.stage === "pre_outline" ? "active" : ""
                }`}
                onClick={() => onChangeSemanticStage("pre_outline")}
              >
                pre_outline
              </button>
              <button
                type="button"
                className={`stage-pill ${
                  semLayer?.stage === "post_outline" ? "active" : ""
                }`}
                onClick={() => onChangeSemanticStage("post_outline")}
              >
                post_outline
              </button>
            </div>
          </div>

          {/* Procedural Base */}
          <div className="layer-card locked">
            <div className="layer-row-top">
              <Lock size={12} className="muted" />
              <span className="layer-name">Procedural Base</span>
              <span className="live-pill">LIVE</span>
            </div>
          </div>
        </div>
      </section>

      {/* Procedural Tweaks */}
      <section className="inspector-section">
        <div className="panel-header">
          <span className="panel-title">
            <Sliders size={12} /> Procedural Tweaks
          </span>
          <button
            type="button"
            className="btn-ghost-xs"
            onClick={() =>
              onChangeTweaks({
                extraYawDeg: 0,
                posePhase: 0.3,
                lightMood: "Portrait",
              })
            }
            title="Reset procedural tweaks"
          >
            <RotateCcw size={11} />
          </button>
        </div>

        <div className="tweaks-grid">
          <label className="tweak-row">
            <span>Yaw</span>
            <input
              type="range"
              min={-45}
              max={45}
              step={1}
              value={tweaks.extraYawDeg}
              onChange={(e) =>
                onChangeTweaks({
                  ...tweaks,
                  extraYawDeg: Number(e.target.value),
                })
              }
            />
            <span className="mono">{tweaks.extraYawDeg}°</span>
          </label>
          <label className="tweak-row">
            <span>Phase</span>
            <input
              type="range"
              min={0}
              max={1}
              step={0.05}
              value={tweaks.posePhase}
              onChange={(e) =>
                onChangeTweaks({
                  ...tweaks,
                  posePhase: Number(e.target.value),
                })
              }
            />
            <span className="mono">{tweaks.posePhase.toFixed(2)}</span>
          </label>
          <label className="tweak-row">
            <span>Light</span>
            <select
              className="select-xs"
              value={tweaks.lightMood}
              onChange={(e) =>
                onChangeTweaks({
                  ...tweaks,
                  lightMood: e.target.value,
                })
              }
            >
              <option value="Portrait">Portrait</option>
              <option value="Arena">Arena</option>
              <option value="Dramatic">Dramatic</option>
            </select>
            <span />
          </label>
        </div>
      </section>
    </aside>
  );
}
