import {
  AlertTriangle,
  Grid,
  Minus,
  Plus,
  Redo2,
  Save,
  Sparkles,
  Undo2,
  ZoomIn,
  ZoomOut,
} from "lucide-react";
import type { ChannelId, EditorTool } from "../types/studio";
import { DitherIcon, PixelToolIcon, SymmetryIcon } from "./ToolIcons";

export const ZOOM_STEPS = [1, 2, 3, 4, 6, 8, 12, 16, 24, 32] as const;

const CHANNELS: { id: ChannelId; label: string }[] = [
  { id: "final", label: "Final" },
  { id: "base", label: "Base" },
  { id: "cutout", label: "Cutout" },
  { id: "tonemap", label: "ToneMap" },
  { id: "material", label: "Material" },
  { id: "group", label: "GroupId" },
  { id: "normal", label: "Normal" },
  { id: "depth", label: "Depth" },
  { id: "occlusion", label: "Occlusion" },
  { id: "shadow", label: "Shadow" },
  { id: "composite", label: "Composite" },
  { id: "sky", label: "Sky" },
  { id: "far", label: "Far" },
  { id: "near", label: "Near" },
];

interface EditorTopBarProps {
  zoom: number;
  onZoomChange: (z: number) => void;
  onFitZoom: () => void;
  showGrid: boolean;
  onToggleGrid: () => void;
  checkerboard: boolean;
  onToggleCheckerboard: () => void;
  symmetryX: boolean;
  onToggleSymmetryX: () => void;
  showFaceBoxes: boolean;
  onToggleFaceBoxes: () => void;
  showLintOverlay: boolean;
  onToggleLintOverlay: () => void;
  lintCount: number;
  tool: EditorTool;
  shapeFilled: boolean;
  onToggleShapeFilled: () => void;
  channel: ChannelId;
  availableChannels?: string[];
  onChannelChange: (c: ChannelId) => void;
  channelOpacity: number;
  onChannelOpacityChange: (op: number) => void;
  canUndo: boolean;
  canRedo: boolean;
  onUndo: () => void;
  onRedo: () => void;
  dirty: boolean;
  saving: boolean;
  readOnly?: boolean;
  onSave: () => void;
  rendering: boolean;
}

export function EditorTopBar({
  zoom,
  onZoomChange,
  onFitZoom,
  showGrid,
  onToggleGrid,
  checkerboard,
  onToggleCheckerboard,
  symmetryX,
  onToggleSymmetryX,
  showFaceBoxes,
  onToggleFaceBoxes,
  showLintOverlay,
  onToggleLintOverlay,
  lintCount,
  tool,
  shapeFilled,
  onToggleShapeFilled,
  channel,
  availableChannels,
  onChannelChange,
  channelOpacity,
  onChannelOpacityChange,
  canUndo,
  canRedo,
  onUndo,
  onRedo,
  dirty,
  saving,
  readOnly,
  onSave,
  rendering,
}: EditorTopBarProps) {
  const stepZoom = (dir: -1 | 1) => {
    const idx = ZOOM_STEPS.findIndex((z) => z >= zoom);
    if (idx === -1) {
      onZoomChange(ZOOM_STEPS[ZOOM_STEPS.length - 1]);
      return;
    }
    const nextIdx = Math.max(0, Math.min(ZOOM_STEPS.length - 1, idx + dir));
    onZoomChange(ZOOM_STEPS[nextIdx]);
  };

  return (
    <div className="editor-topbar">
      <div className="toolbar-group">
        <button
          type="button"
          className="icon-btn"
          onClick={() => stepZoom(-1)}
          title="Zoom out"
        >
          <ZoomOut size={14} />
        </button>
        <select
          className="select-sm mono"
          value={zoom}
          onChange={(e) => onZoomChange(Number(e.target.value))}
          aria-label="Zoom level"
        >
          {ZOOM_STEPS.map((z) => (
            <option key={z} value={z}>
              {z}x
            </option>
          ))}
        </select>
        <button
          type="button"
          className="icon-btn"
          onClick={() => stepZoom(1)}
          title="Zoom in"
        >
          <ZoomIn size={14} />
        </button>
        <button
          type="button"
          className="btn-ghost-xs"
          onClick={onFitZoom}
          title="Fit canvas (0)"
        >
          Fit
        </button>
      </div>

      <div className="toolbar-sep" />

      <div className="toolbar-group">
        <button
          type="button"
          className={`toggle-btn ${showGrid ? "active" : ""}`}
          onClick={onToggleGrid}
          title="Toggle 1px pixel grid (auto >= 4x)"
        >
          <Grid size={13} />
          <span>Grid</span>
        </button>
        <button
          type="button"
          className={`toggle-btn ${checkerboard ? "active" : ""}`}
          onClick={onToggleCheckerboard}
          title="Toggle transparency checkerboard"
        >
          <span>Check</span>
        </button>
        <button
          type="button"
          className={`toggle-btn ${symmetryX ? "active" : ""}`}
          onClick={onToggleSymmetryX}
          title="X-Symmetry Mirror (X)"
        >
          <SymmetryIcon size={13} />
          <span>Sym</span>
        </button>
        <button
          type="button"
          className={`toggle-btn ${showFaceBoxes ? "active" : ""}`}
          onClick={onToggleFaceBoxes}
          title="Show FaceCheck stamp boxes & dropped-ink markers"
        >
          <Sparkles size={13} />
          <span>FaceCheck</span>
        </button>
        <button
          type="button"
          className={`toggle-btn ${showLintOverlay ? "active-amber" : ""}`}
          onClick={onToggleLintOverlay}
          title="Highlight pixel lint defects (isolated / thin / detached)"
        >
          <AlertTriangle size={13} />
          <span>Lint</span>
          {lintCount > 0 && <span className="pill-count mono">{lintCount}</span>}
        </button>
      </div>

      {(tool === "rect" || tool === "ellipse") && (
        <>
          <div className="toolbar-sep" />
          <div className="toolbar-group">
            <button
              type="button"
              className={`toggle-btn ${shapeFilled ? "active" : ""}`}
              onClick={onToggleShapeFilled}
              title="Toggle Fill vs Stroke for Rect/Ellipse"
            >
              <span>{shapeFilled ? "Fill" : "Stroke"}</span>
            </button>
          </div>
        </>
      )}

      <div className="toolbar-sep" />

      <div className="toolbar-group">
        <span className="muted" style={{ fontSize: 10.5 }}>Ch:</span>
        <select
          className="select-sm"
          value={channel}
          onChange={(e) => onChannelChange(e.target.value as ChannelId)}
          aria-label="Diagnostic channel"
        >
          {CHANNELS.filter(
            (c) =>
              !availableChannels ||
              availableChannels.length === 0 ||
              availableChannels.includes(c.id)
          ).map((c) => (
            <option key={c.id} value={c.id}>
              {c.label}
            </option>
          ))}
        </select>

        {channel !== "final" && (
          <label className="channel-opacity-wrap" title="Channel overlay opacity over Final">
            <input
              type="range"
              min={15}
              max={100}
              value={Math.round(channelOpacity * 100)}
              onChange={(e) => onChannelOpacityChange(Number(e.target.value) / 100)}
            />
            <span className="mono muted">{Math.round(channelOpacity * 100)}%</span>
          </label>
        )}
      </div>

      <div className="toolbar-spacer" />

      {rendering && <span className="render-badge">Rendering…</span>}

      <div className="toolbar-group">
        <button
          type="button"
          className="icon-btn"
          onClick={onUndo}
          disabled={!canUndo}
          title="Undo (Cmd+Z)"
        >
          <Undo2 size={14} />
        </button>
        <button
          type="button"
          className="icon-btn"
          onClick={onRedo}
          disabled={!canRedo}
          title="Redo (Cmd+Shift+Z)"
        >
          <Redo2 size={14} />
        </button>
      </div>

      <button
        type="button"
        className={`btn btn-sm ${dirty ? "btn-primary" : "btn-secondary"}`}
        onClick={onSave}
        disabled={saving || Boolean(readOnly)}
        title={readOnly ? "Read-only view" : "Save .pfo.json (Cmd+S)"}
      >
        <Save size={13} />
        <span>{saving ? "Saving…" : dirty ? "Save .pfo*" : "Saved"}</span>
      </button>
    </div>
  );
}

interface ToolRailProps {
  tool: EditorTool;
  onToolChange: (t: EditorTool) => void;
  brushSize: number;
  onBrushSizeChange: (s: number) => void;
  pixelPerfect: boolean;
  onTogglePixelPerfect: () => void;
  dither2x2: boolean;
  onToggleDither2x2: () => void;
  symmetryX: boolean;
  onToggleSymmetryX: () => void;
  activeLayerKind: "rgba" | "semantic";
}

const TOOLS: {
  id: EditorTool;
  key: string;
  label: string;
  hint: string;
}[] = [
  { id: "pencil", key: "B", label: "Pencil", hint: "Pencil (B) — Shift+click for line" },
  { id: "eraser", key: "E", label: "Eraser", hint: "Eraser (E) — Alt/Right-click reverts semantic" },
  { id: "ramp", key: "S", label: "OKLCH Ramp", hint: "OKLCH Ramp Brush (S) — Click +1, Shift/Alt -1" },
  { id: "eyedropper", key: "I", label: "Eyedropper", hint: "Eyedropper (I / Alt)" },
  { id: "fill", key: "G", label: "Flood Fill", hint: "Flood Fill (G) — Shift+click global replace" },
  { id: "line", key: "L", label: "Line", hint: "Bresenham Line (L)" },
  { id: "rect", key: "U", label: "Rectangle", hint: "Rectangle (U) — Shift = 1:1 square" },
  { id: "ellipse", key: "O", label: "Ellipse", hint: "Ellipse (O) — Shift = circle" },
  { id: "marquee", key: "M", label: "Marquee", hint: "Rect Marquee (M) — Shift add, Alt subtract" },
  { id: "lasso", key: "W", label: "Lasso", hint: "Freehand Lasso (W)" },
  { id: "wand", key: "K", label: "Magic Wand", hint: "Magic Wand (K)" },
  { id: "move", key: "V", label: "Move / Transform", hint: "Move / Transform Selection (V)" },
];

export function ToolRail({
  tool,
  onToolChange,
  brushSize,
  onBrushSizeChange,
  pixelPerfect,
  onTogglePixelPerfect,
  dither2x2,
  onToggleDither2x2,
  symmetryX,
  onToggleSymmetryX,
  activeLayerKind,
}: ToolRailProps) {
  return (
    <div className="tool-rail">
      <div className="tool-rail-scroll">
        {TOOLS.map((t) => (
          <button
            key={t.id}
            type="button"
            className={`rail-btn ${tool === t.id ? "active" : ""}`}
            onClick={() => onToolChange(t.id)}
            title={t.hint}
            aria-label={t.label}
          >
            <PixelToolIcon tool={t.id} size={15} />
            <span className="rail-kbd">{t.key}</span>
          </button>
        ))}

        <div className="rail-divider" />

        <button
          type="button"
          className={`rail-btn ${symmetryX ? "active-accent" : ""}`}
          onClick={onToggleSymmetryX}
          title="X-Symmetry Mirror (X)"
          aria-label="X-Symmetry Mirror"
        >
          <SymmetryIcon size={15} />
          <span className="rail-kbd">X</span>
        </button>

        <div className="rail-divider" />

        <div className="rail-size" title="Brush Size ([ / ])">
          <button
            type="button"
            className="rail-mini-btn"
            onClick={() => onBrushSizeChange(Math.max(1, brushSize - 1))}
            aria-label="Decrease brush size"
          >
            <Minus size={10} />
          </button>
          <span className="mono rail-size-val">{brushSize}px</span>
          <button
            type="button"
            className="rail-mini-btn"
            onClick={() => onBrushSizeChange(Math.min(5, brushSize + 1))}
            aria-label="Increase brush size"
          >
            <Plus size={10} />
          </button>
        </div>

        <button
          type="button"
          className={`rail-pill ${pixelPerfect ? "active" : ""}`}
          onClick={onTogglePixelPerfect}
          title="Pixel-Perfect stabilization (drops L-corner doubles)"
        >
          PP
        </button>

        <button
          type="button"
          className={`rail-pill ${dither2x2 ? "active" : ""}`}
          onClick={onToggleDither2x2}
          title="2x2 Bayer Dither pattern"
        >
          <DitherIcon size={12} />
        </button>
      </div>

      <div
        className={`rail-mode-badge ${activeLayerKind}`}
        title={
          activeLayerKind === "semantic"
            ? "Painting on Semantic ToneMap Override layer"
            : "Painting on RGBA Polish Layer"
        }
      >
        {activeLayerKind === "semantic" ? "SEM" : "RGBA"}
      </div>
    </div>
  );
}
