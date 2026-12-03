import { useEffect, useRef, useState } from "react";
import {
  ArrowDown,
  ArrowUp,
  ChevronDown,
  ChevronRight,
  Code2,
  Copy,
  Download,
  Eye,
  EyeOff,
  Layers,
  Lock,
  Merge,
  Plus,
  RotateCcw,
  Sliders,
  Trash2,
  Unlock,
} from "lucide-react";
import { studioApi } from "../api/client";
import type {
  BackdropTierId,
  MaterialFinish,
  OnionSkinSource,
  PaletteRampDto,
  PfoTierData,
  PfoTierKey,
  ProceduralTweaks,
  TierId,
} from "../types/studio";
import { parseHexRgba, putRgbaImageData, toHexRgba } from "../utils/pixelMath";
import type { ActiveLayerRef } from "../utils/pfoHelpers";

export interface TierPreviewBuffer {
  bytes: Uint8Array;
  width: number;
  height: number;
}

interface RightInspectorProps {
  unitId: string;
  assetKind: string;
  canvasWidth: number;
  canvasHeight: number;
  frameId: string | null;
  activeTier: TierId;
  activeTierKey: PfoTierKey;
  onSelectTier: (tier: TierId) => void;
  onSelectBackdropLayer: (layer: BackdropTierId) => void;
  tierPreviews: Partial<Record<PfoTierKey, TierPreviewBuffer>>;
  boardPreview: TierPreviewBuffer | null;
  palette: PaletteRampDto[];
  selectedMaterial: string;
  selectedTone: number;
  selectedColor: string;
  onSelectSwatch: (material: string, tone: number, hex: string) => void;
  onSelectCustomColor: (hex: string) => void;
  tierData: PfoTierData;
  activeLayer: ActiveLayerRef;
  onActivateLayer: (ref: ActiveLayerRef) => void;
  onAddLayer: (kind: "rgba" | "semantic", stage?: "pre_outline" | "post_outline") => void;
  onDuplicateLayer: (kind: "rgba" | "semantic", id: string) => void;
  onDeleteLayer: (kind: "rgba" | "semantic", id: string) => void;
  onRenameLayer: (kind: "rgba" | "semantic", id: string, name: string) => void;
  onMoveLayer: (kind: "rgba" | "semantic", id: string, dir: -1 | 1) => void;
  onMergeDownLayer: (kind: "rgba" | "semantic", id: string) => void;
  onToggleLayerVisible: (kind: "rgba" | "semantic", id: string) => void;
  onToggleLayerLock: (kind: "rgba" | "semantic", id: string) => void;
  onChangeRgbaOpacity: (id: string, opacity: number) => void;
  onChangeRgbaBlendMode: (id: string, mode: "normal" | "multiply" | "add") => void;
  onChangeSemanticStage: (id: string, stage: "pre_outline" | "post_outline") => void;
  onClearLayer: (kind: "rgba" | "semantic", id: string) => void;
  onionSource: OnionSkinSource;
  onOnionSourceChange: (src: OnionSkinSource) => void;
  onionOpacity: number;
  onOnionOpacityChange: (op: number) => void;
  tweaks: ProceduralTweaks;
  onChangeTweaks: (next: ProceduralTweaks) => void;
  onCopyCSharpSnippet: () => void;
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

    if (
      buffer &&
      buffer.width > 0 &&
      buffer.height > 0 &&
      buffer.bytes.length === buffer.width * buffer.height * 4
    ) {
      const off = document.createElement("canvas");
      off.width = buffer.width;
      off.height = buffer.height;
      const octx = off.getContext("2d");
      if (octx && putRgbaImageData(octx, buffer.bytes, buffer.width, buffer.height)) {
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
  unitId,
  assetKind,
  canvasWidth,
  canvasHeight,
  frameId,
  activeTier,
  activeTierKey,
  onSelectTier,
  onSelectBackdropLayer,
  tierPreviews,
  boardPreview,
  palette,
  selectedMaterial,
  selectedTone,
  selectedColor,
  onSelectSwatch,
  onSelectCustomColor,
  tierData,
  activeLayer,
  onActivateLayer,
  onAddLayer,
  onDuplicateLayer,
  onDeleteLayer,
  onRenameLayer,
  onMoveLayer,
  onMergeDownLayer,
  onToggleLayerVisible,
  onToggleLayerLock,
  onChangeRgbaOpacity,
  onChangeRgbaBlendMode,
  onChangeSemanticStage,
  onClearLayer,
  onionSource,
  onOnionSourceChange,
  onionOpacity,
  onOnionOpacityChange,
  tweaks,
  onChangeTweaks,
  onCopyCSharpSnippet,
}: RightInspectorProps) {
  const [editingLayerId, setEditingLayerId] = useState<string | null>(null);
  const [editingName, setEditingName] = useState("");
  const [labOpen, setLabOpen] = useState(true);
  const [editingSlot, setEditingSlot] = useState<string>("Armor");

  const [cr, cg, cb, ca] = parseHexRgba(selectedColor);
  const rgbInputVal = `#${cr.toString(16).padStart(2, "0")}${cg
    .toString(16)
    .padStart(2, "0")}${cb.toString(16).padStart(2, "0")}`;

  const paletteOverrides = tweaks.paletteOverrides ?? {};
  const activeSlotRamp =
    palette.find((p) => p.material === editingSlot) ?? palette[0] ?? null;
  const currentSlotHex =
    paletteOverrides[editingSlot]?.hex ??
    activeSlotRamp?.colors[Math.min(2, (activeSlotRamp?.colors.length ?? 1) - 1)] ??
    "#7fa8d8";
  const currentSlotFinish: MaterialFinish =
    paletteOverrides[editingSlot]?.finish ?? "Satin";

  const commitRename = (kind: "rgba" | "semantic", id: string) => {
    const trimmed = editingName.trim();
    if (trimmed) onRenameLayer(kind, id, trimmed);
    setEditingLayerId(null);
  };

  const isUnitForge = !assetKind || assetKind === "unitforge";
  const isBackdrop = assetKind === "backdrop";

  const triggerPngDownload = (scale: number) => {
    if (!frameId) return;
    const url = studioApi.pngExportUrl(frameId, scale, "final", true);
    const a = document.createElement("a");
    a.href = url;
    a.download = `${unitId}_${activeTierKey}_${scale}x.png`;
    document.body.appendChild(a);
    a.click();
    a.remove();
  };

  return (
    <aside className="panel right-inspector">
      {/* Live Preview & Tiers / Backdrop Layers */}
      <section className="inspector-section">
        <div className="panel-header">
          <span className="panel-title">
            {isUnitForge
              ? "Live Board & Tiers"
              : isBackdrop
                ? "Backdrop Layers"
                : "SDF Asset Preview"}
          </span>
          <div className="header-actions">
            {frameId && (
              <>
                <button
                  type="button"
                  className="btn-ghost-xs mono"
                  onClick={() => triggerPngDownload(1)}
                  title="Download 1x PNG"
                >
                  <Download size={10} /> 1×
                </button>
                <button
                  type="button"
                  className="btn-ghost-xs mono"
                  onClick={() => triggerPngDownload(4)}
                  title="Download 4x nearest-neighbor PNG"
                >
                  4×
                </button>
              </>
            )}
          </div>
        </div>

        {isUnitForge ? (
          <>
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
          </>
        ) : isBackdrop ? (
          <div className="backdrop-layer-pills" role="group" aria-label="Backdrop parallax layers">
            {(["composite", "sky", "far", "near"] as BackdropTierId[]).map((layerId) => (
              <button
                key={layerId}
                type="button"
                className={`toggle-btn ${activeTierKey === layerId ? "active" : ""}`}
                onClick={() => onSelectBackdropLayer(layerId)}
              >
                <span>{layerId.charAt(0).toUpperCase() + layerId.slice(1)}</span>
              </button>
            ))}
          </div>
        ) : (
          <div className="sdf-summary-box">
            <span className={`kind-pill kind-${assetKind}`}>
              {assetKind.toUpperCase()}
            </span>
            <span className="mono muted">
              {canvasWidth}×{canvasHeight} native px · RGBA Override
            </span>
          </div>
        )}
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
                title={`${ramp.material}${ramp.emissive ? " (Emissive)" : ""}`}
                onClick={() => setEditingSlot(ramp.material)}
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
                      onClick={() => {
                        setEditingSlot(ramp.material);
                        onSelectSwatch(ramp.material, idx, hex);
                      }}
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

      {/* True Multi-Layer Stack + Onion Skin */}
      <section className="inspector-section">
        <div className="panel-header">
          <span className="panel-title">
            <Layers size={12} /> Layers
          </span>
          <div className="header-actions">
            <button
              type="button"
              className="btn-ghost-xs"
              onClick={() => onAddLayer("rgba")}
              title="Add RGBA Polish layer"
            >
              <Plus size={10} /> RGBA
            </button>
            {isUnitForge && (
              <button
                type="button"
                className="btn-ghost-xs"
                onClick={() => onAddLayer("semantic", "pre_outline")}
                title="Add Semantic Override layer"
              >
                <Plus size={10} /> Sem
              </button>
            )}
          </div>
        </div>

        {/* Onion-Skin / Reference Selector */}
        <div className="onion-bar">
          <span className="muted">Onion</span>
          <select
            className="select-xs"
            value={onionSource}
            onChange={(e) => onOnionSourceChange(e.target.value as OnionSkinSource)}
            aria-label="Onion skin reference"
          >
            <option value="none">None</option>
            <option value="base">Procedural Base</option>
            <option value="standard">Standard Tier</option>
            <option value="elite">Elite Tier</option>
            <option value="champion">Champion Tier</option>
          </select>
          {onionSource !== "none" && (
            <>
              <input
                type="range"
                min={10}
                max={90}
                value={Math.round(onionOpacity * 100)}
                onChange={(e) => onOnionOpacityChange(Number(e.target.value) / 100)}
              />
              <span className="mono muted">{Math.round(onionOpacity * 100)}%</span>
            </>
          )}
        </div>

        <div className="layer-stack">
          {/* RGBA Polish Layers */}
          {tierData.rgbaLayers.map((layer, idx) => {
            const isActive =
              activeLayer.kind === "rgba" && activeLayer.id === layer.id;
            return (
              <div
                key={layer.id}
                className={`layer-card ${isActive ? "active" : ""}`}
                onClick={() => onActivateLayer({ kind: "rgba", id: layer.id })}
              >
                <div className="layer-row-top">
                  <button
                    type="button"
                    className="icon-btn-xs"
                    onClick={(e) => {
                      e.stopPropagation();
                      onToggleLayerVisible("rgba", layer.id);
                    }}
                    title="Toggle visibility"
                  >
                    {layer.visible ? <Eye size={12} /> : <EyeOff size={12} />}
                  </button>
                  <button
                    type="button"
                    className="icon-btn-xs"
                    onClick={(e) => {
                      e.stopPropagation();
                      onToggleLayerLock("rgba", layer.id);
                    }}
                    title={layer.locked ? "Unlock layer" : "Lock layer"}
                  >
                    {layer.locked ? <Lock size={11} /> : <Unlock size={11} className="muted" />}
                  </button>

                  {editingLayerId === layer.id ? (
                    <input
                      type="text"
                      className="input-xs layer-rename-input"
                      value={editingName}
                      autoFocus
                      onClick={(e) => e.stopPropagation()}
                      onChange={(e) => setEditingName(e.target.value)}
                      onBlur={() => commitRename("rgba", layer.id)}
                      onKeyDown={(e) => {
                        if (e.key === "Enter") commitRename("rgba", layer.id);
                        if (e.key === "Escape") setEditingLayerId(null);
                      }}
                    />
                  ) : (
                    <span
                      className="layer-name"
                      onDoubleClick={(e) => {
                        e.stopPropagation();
                        setEditingLayerId(layer.id);
                        setEditingName(layer.name);
                      }}
                      title="Double-click to rename"
                    >
                      {layer.name}
                    </span>
                  )}

                  <span className="layer-count mono">{layer.pixels.length}px</span>
                </div>

                {isActive && (
                  <div className="layer-actions-row" onClick={(e) => e.stopPropagation()}>
                    <button
                      type="button"
                      className="icon-btn-xs"
                      disabled={idx === 0}
                      onClick={() => onMoveLayer("rgba", layer.id, -1)}
                      title="Move up"
                    >
                      <ArrowUp size={11} />
                    </button>
                    <button
                      type="button"
                      className="icon-btn-xs"
                      disabled={idx === tierData.rgbaLayers.length - 1}
                      onClick={() => onMoveLayer("rgba", layer.id, 1)}
                      title="Move down"
                    >
                      <ArrowDown size={11} />
                    </button>
                    <button
                      type="button"
                      className="icon-btn-xs"
                      onClick={() => onDuplicateLayer("rgba", layer.id)}
                      title="Duplicate layer"
                    >
                      <Copy size={11} />
                    </button>
                    <button
                      type="button"
                      className="icon-btn-xs"
                      disabled={idx >= tierData.rgbaLayers.length - 1}
                      onClick={() => onMergeDownLayer("rgba", layer.id)}
                      title="Merge down"
                    >
                      <Merge size={11} />
                    </button>
                    <button
                      type="button"
                      className="icon-btn-xs"
                      onClick={() => onClearLayer("rgba", layer.id)}
                      title="Clear layer pixels"
                    >
                      <RotateCcw size={11} />
                    </button>
                    <button
                      type="button"
                      className="icon-btn-xs danger"
                      disabled={tierData.rgbaLayers.length <= 1}
                      onClick={() => onDeleteLayer("rgba", layer.id)}
                      title="Delete layer"
                    >
                      <Trash2 size={11} />
                    </button>
                  </div>
                )}

                <div className="layer-row-sub" onClick={(e) => e.stopPropagation()}>
                  <select
                    className="select-xs"
                    value={layer.blendMode}
                    onChange={(e) =>
                      onChangeRgbaBlendMode(
                        layer.id,
                        e.target.value as "normal" | "multiply" | "add"
                      )
                    }
                    aria-label="Blend mode"
                  >
                    <option value="normal">Normal</option>
                    <option value="multiply">Multiply</option>
                    <option value="add">Add</option>
                  </select>
                  <input
                    type="range"
                    min={0}
                    max={100}
                    value={Math.round(layer.opacity * 100)}
                    onChange={(e) =>
                      onChangeRgbaOpacity(layer.id, Number(e.target.value) / 100)
                    }
                    aria-label="Opacity"
                  />
                  <span className="mono muted">{Math.round(layer.opacity * 100)}%</span>
                </div>
              </div>
            );
          })}

          {/* Semantic Override Layers (UnitForge only) */}
          {isUnitForge && tierData.semanticLayers.map((layer, idx) => {
            const isActive =
              activeLayer.kind === "semantic" && activeLayer.id === layer.id;
            return (
              <div
                key={layer.id}
                className={`layer-card ${isActive ? "active" : ""}`}
                onClick={() => onActivateLayer({ kind: "semantic", id: layer.id })}
              >
                <div className="layer-row-top">
                  <button
                    type="button"
                    className="icon-btn-xs"
                    onClick={(e) => {
                      e.stopPropagation();
                      onToggleLayerVisible("semantic", layer.id);
                    }}
                    title="Toggle visibility"
                  >
                    {layer.visible ? <Eye size={12} /> : <EyeOff size={12} />}
                  </button>
                  <button
                    type="button"
                    className="icon-btn-xs"
                    onClick={(e) => {
                      e.stopPropagation();
                      onToggleLayerLock("semantic", layer.id);
                    }}
                    title={layer.locked ? "Unlock layer" : "Lock layer"}
                  >
                    {layer.locked ? <Lock size={11} /> : <Unlock size={11} className="muted" />}
                  </button>

                  {editingLayerId === layer.id ? (
                    <input
                      type="text"
                      className="input-xs layer-rename-input"
                      value={editingName}
                      autoFocus
                      onClick={(e) => e.stopPropagation()}
                      onChange={(e) => setEditingName(e.target.value)}
                      onBlur={() => commitRename("semantic", layer.id)}
                      onKeyDown={(e) => {
                        if (e.key === "Enter") commitRename("semantic", layer.id);
                        if (e.key === "Escape") setEditingLayerId(null);
                      }}
                    />
                  ) : (
                    <span
                      className="layer-name"
                      onDoubleClick={(e) => {
                        e.stopPropagation();
                        setEditingLayerId(layer.id);
                        setEditingName(layer.name);
                      }}
                      title="Double-click to rename"
                    >
                      {layer.name}
                    </span>
                  )}

                  <span className="layer-count mono">{layer.ops.length}op</span>
                </div>

                {isActive && (
                  <div className="layer-actions-row" onClick={(e) => e.stopPropagation()}>
                    <button
                      type="button"
                      className="icon-btn-xs"
                      disabled={idx === 0}
                      onClick={() => onMoveLayer("semantic", layer.id, -1)}
                      title="Move up"
                    >
                      <ArrowUp size={11} />
                    </button>
                    <button
                      type="button"
                      className="icon-btn-xs"
                      disabled={idx === tierData.semanticLayers.length - 1}
                      onClick={() => onMoveLayer("semantic", layer.id, 1)}
                      title="Move down"
                    >
                      <ArrowDown size={11} />
                    </button>
                    <button
                      type="button"
                      className="icon-btn-xs"
                      onClick={() => onDuplicateLayer("semantic", layer.id)}
                      title="Duplicate layer"
                    >
                      <Copy size={11} />
                    </button>
                    <button
                      type="button"
                      className="icon-btn-xs"
                      disabled={idx >= tierData.semanticLayers.length - 1}
                      onClick={() => onMergeDownLayer("semantic", layer.id)}
                      title="Merge down"
                    >
                      <Merge size={11} />
                    </button>
                    <button
                      type="button"
                      className="icon-btn-xs"
                      onClick={() => onClearLayer("semantic", layer.id)}
                      title="Clear ops"
                    >
                      <RotateCcw size={11} />
                    </button>
                    <button
                      type="button"
                      className="icon-btn-xs danger"
                      disabled={tierData.semanticLayers.length <= 1}
                      onClick={() => onDeleteLayer("semantic", layer.id)}
                      title="Delete layer"
                    >
                      <Trash2 size={11} />
                    </button>
                  </div>
                )}

                <div className="layer-row-sub" onClick={(e) => e.stopPropagation()}>
                  <span className="muted">Hook:</span>
                  <button
                    type="button"
                    className={`stage-pill ${
                      layer.stage === "pre_outline" ? "active" : ""
                    }`}
                    onClick={() => onChangeSemanticStage(layer.id, "pre_outline")}
                  >
                    pre_outline
                  </button>
                  <button
                    type="button"
                    className={`stage-pill ${
                      layer.stage === "post_outline" ? "active" : ""
                    }`}
                    onClick={() => onChangeSemanticStage(layer.id, "post_outline")}
                  >
                    post_outline
                  </button>
                </div>
              </div>
            );
          })}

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

      {/* Collapsible Procedural Lab (UnitForge only) */}
      {isUnitForge && (
      <section className="inspector-section">
        <div
          className="panel-header clickable"
          onClick={() => setLabOpen((v) => !v)}
          role="button"
          tabIndex={0}
          onKeyDown={(e) => e.key === "Enter" && setLabOpen((v) => !v)}
        >
          <span className="panel-title">
            {labOpen ? <ChevronDown size={12} /> : <ChevronRight size={12} />}
            <Sliders size={12} /> Procedural Lab
          </span>
          <div className="header-actions" onClick={(e) => e.stopPropagation()}>
            <button
              type="button"
              className="btn-ghost-xs"
              onClick={onCopyCSharpSnippet}
              title="Copy C# .Style() / pose snippet for Designs*.cs"
            >
              <Code2 size={11} /> C#
            </button>
            <button
              type="button"
              className="btn-ghost-xs"
              onClick={() =>
                onChangeTweaks({
                  extraYawDeg: 0,
                  posePhase: 0.3,
                  lightMood: "Portrait",
                  paletteOverrides: {},
                })
              }
              title="Reset procedural tweaks"
            >
              <RotateCcw size={11} />
            </button>
          </div>
        </div>

        {labOpen && (
          <div className="tweaks-grid">
            <label className="tweak-row">
              <span>Yaw</span>
              <input
                type="range"
                min={-180}
                max={180}
                step={2}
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
                step={0.02}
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
                <option value="Dramatic">Dramatic</option>
                <option value="Flat">Flat</option>
              </select>
              <span />
            </label>

            {/* Live Per-MaterialSlot OKLCH Color + Finish Override */}
            {palette.length > 0 && (
              <div className="slot-lab-box">
                <div className="slot-lab-header">
                  <select
                    className="select-xs"
                    value={editingSlot}
                    onChange={(e) => setEditingSlot(e.target.value)}
                    aria-label="Material slot override"
                  >
                    {palette.map((p) => (
                      <option key={p.material} value={p.material}>
                        {p.material}
                        {paletteOverrides[p.material] ? " *" : ""}
                      </option>
                    ))}
                  </select>
                  <input
                    type="color"
                    value={currentSlotHex.slice(0, 7)}
                    onChange={(e) =>
                      onChangeTweaks({
                        ...tweaks,
                        paletteOverrides: {
                          ...paletteOverrides,
                          [editingSlot]: {
                            hex: e.target.value,
                            finish: currentSlotFinish,
                          },
                        },
                      })
                    }
                    title={`Override ${editingSlot} base color`}
                  />
                  <select
                    className="select-xs"
                    value={currentSlotFinish}
                    onChange={(e) =>
                      onChangeTweaks({
                        ...tweaks,
                        paletteOverrides: {
                          ...paletteOverrides,
                          [editingSlot]: {
                            hex: currentSlotHex.slice(0, 7),
                            finish: e.target.value as MaterialFinish,
                          },
                        },
                      })
                    }
                    aria-label="Material finish"
                  >
                    <option value="Matte">Matte</option>
                    <option value="Satin">Satin</option>
                    <option value="Metal">Metal</option>
                    <option value="Glow">Glow</option>
                  </select>
                </div>
              </div>
            )}
          </div>
        )}
      </section>
      )}
    </aside>
  );
}
