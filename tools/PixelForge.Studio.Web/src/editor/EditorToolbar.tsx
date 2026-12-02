import {
  Eraser,
  FlipHorizontal2,
  Grid,
  Minus,
  PaintBucket,
  Pencil,
  Pipette,
  Plus,
  Redo2,
  Save,
  Sparkles,
  SunMedium,
  Undo2,
  ZoomIn,
  ZoomOut,
} from "lucide-react";
import type { ChannelId, EditorTool } from "../types/studio";

export const ZOOM_STEPS = [1, 2, 3, 4, 6, 8, 12, 16, 24, 32] as const;

const CHANNELS: { id: ChannelId; label: string }[] = [
  { id: "final", label: "Final" },
  { id: "base", label: "Base" },
  { id: "tonemap", label: "ToneMap" },
  { id: "material", label: "Material" },
  { id: "normal", label: "Normal" },
  { id: "depth", label: "Depth" },
];

interface EditorTopBarProps {
  zoom: number;
  onZoomChange: (z: number) => void;
  onFitZoom: () => void;
  showGrid: boolean;
  onToggleGrid: () => void;
  symmetryX: boolean;
  onToggleSymmetryX: () => void;
  showFaceBoxes: boolean;
  onToggleFaceBoxes: () => void;
  channel: ChannelId;
  onChannelChange: (c: ChannelId) => void;
  canUndo: boolean;
  canRedo: boolean;
  onUndo: () => void;
  onRedo: () => void;
  dirty: boolean;
  saving: boolean;
  onSave: () => void;
  rendering: boolean;
}

export function EditorTopBar({
  zoom,
  onZoomChange,
  onFitZoom,
  showGrid,
  onToggleGrid,
  symmetryX,
  onToggleSymmetryX,
  showFaceBoxes,
  onToggleFaceBoxes,
  channel,
  onChannelChange,
  canUndo,
  canRedo,
  onUndo,
  onRedo,
  dirty,
  saving,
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
          className={`toggle-btn ${symmetryX ? "active" : ""}`}
          onClick={onToggleSymmetryX}
          title="X-Symmetry Mirror (X)"
        >
          <FlipHorizontal2 size={13} />
          <span>Sym X</span>
        </button>
        <button
          type="button"
          className={`toggle-btn ${showFaceBoxes ? "active" : ""}`}
          onClick={onToggleFaceBoxes}
          title="Show FaceCheck stamp boxes"
        >
          <Sparkles size={13} />
          <span>Faces</span>
        </button>
      </div>

      <div className="toolbar-sep" />

      <div className="channel-pills" role="group" aria-label="Render channel">
        {CHANNELS.map((c) => (
          <button
            key={c.id}
            type="button"
            className={`channel-pill ${channel === c.id ? "active" : ""}`}
            onClick={() => onChannelChange(c.id)}
          >
            {c.label}
          </button>
        ))}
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
        disabled={saving}
        title="Save .pfo.json (Cmd+S)"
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
  symmetryX: boolean;
  onToggleSymmetryX: () => void;
  activeLayerKind: "rgba" | "semantic";
}

const TOOLS: {
  id: EditorTool;
  key: string;
  label: string;
  hint: string;
  icon: typeof Pencil;
}[] = [
  { id: "pencil", key: "B", label: "Pencil", hint: "Pencil (B) — Shift+click for line", icon: Pencil },
  { id: "eraser", key: "E", label: "Eraser", hint: "Eraser (E) — Alt/Right-click reverts semantic", icon: Eraser },
  { id: "ramp", key: "S", label: "OKLCH Ramp", hint: "OKLCH Ramp Brush (S) — Click lighter, Shift/Alt darker", icon: SunMedium },
  { id: "eyedropper", key: "I", label: "Eyedropper", hint: "Eyedropper (I / Alt)", icon: Pipette },
  { id: "fill", key: "G", label: "Flood Fill", hint: "Flood Fill (G)", icon: PaintBucket },
  { id: "line", key: "L", label: "Line", hint: "Bresenham Line (L)", icon: Minus },
];

export function ToolRail({
  tool,
  onToolChange,
  brushSize,
  onBrushSizeChange,
  pixelPerfect,
  onTogglePixelPerfect,
  symmetryX,
  onToggleSymmetryX,
  activeLayerKind,
}: ToolRailProps) {
  return (
    <div className="tool-rail">
      {TOOLS.map((t) => {
        const Icon = t.icon;
        return (
          <button
            key={t.id}
            type="button"
            className={`rail-btn ${tool === t.id ? "active" : ""}`}
            onClick={() => onToolChange(t.id)}
            title={t.hint}
          >
            <Icon size={16} />
            <span className="rail-kbd">{t.key}</span>
          </button>
        );
      })}

      <div className="rail-divider" />

      <button
        type="button"
        className={`rail-btn ${symmetryX ? "active-accent" : ""}`}
        onClick={onToggleSymmetryX}
        title="X-Symmetry Mirror (X)"
      >
        <FlipHorizontal2 size={16} />
        <span className="rail-kbd">X</span>
      </button>

      <div className="rail-divider" />

      <div className="rail-size" title="Brush Size">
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
          onClick={() => onBrushSizeChange(Math.min(4, brushSize + 1))}
          aria-label="Increase brush size"
        >
          <Plus size={10} />
        </button>
      </div>

      <button
        type="button"
        className={`rail-pill ${pixelPerfect ? "active" : ""}`}
        onClick={onTogglePixelPerfect}
        title="Pixel-Perfect 1px L-corner cleanup"
      >
        PP
      </button>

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
