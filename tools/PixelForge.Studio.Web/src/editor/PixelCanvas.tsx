import { useCallback, useEffect, useMemo, useRef, useState } from "react";
import {
  Check,
  Copy,
  FlipHorizontal,
  FlipVertical,
  RotateCw,
  X,
} from "lucide-react";
import type {
  AnchorInfo,
  ChannelId,
  DriftInfo,
  EditorTool,
  FaceCheckDto,
  LintFlagDto,
  PaletteRampDto,
  PfoTierData,
  SemanticOp,
} from "../types/studio";
import {
  computeSelectionBounds,
  normalizeLintFlag,
  putRgbaImageData,
  selectionMaskHasPixels,
  type FloatingSelection,
} from "../utils/pixelMath";
import { compositeRgbaLayers } from "../utils/pfoHelpers";
import { ensureOffscreenCanvas, renderViewportCanvas } from "./canvas/canvasRenderer";
import { useCanvasPointerTools } from "./canvas/useCanvasPointerTools";

interface PixelCanvasProps {
  width: number;
  height: number;
  finalBaseBytes: Uint8Array | null;
  overlayChannelBytes: Uint8Array | null;
  channel: ChannelId;
  channelOpacity: number;
  onionBytes: Uint8Array | null;
  onionOpacity: number;
  tierData: PfoTierData;
  activeLayerKind: "rgba" | "semantic";
  activeLayerLocked: boolean;
  readOnly?: boolean;
  readOnlyMessage?: string | null;
  onReadOnlyWarn?: () => void;
  tool: EditorTool;
  brushSize: number;
  pixelPerfect: boolean;
  dither2x2: boolean;
  shapeFilled: boolean;
  checkerboard: boolean;
  symmetryX: boolean;
  symmetryColumn: number;
  zoom: number;
  onZoomChange: (z: number) => void;
  showGrid: boolean;
  showFaceBoxes: boolean;
  showLintOverlay: boolean;
  faceCheck: FaceCheckDto | null;
  anchor: AnchorInfo | null;
  driftInfo: DriftInfo | null;
  aligning: boolean;
  onAutoAlign: () => void;
  palette: PaletteRampDto[];
  toneGrid: Uint8Array | null;
  selectedColor: string;
  selectedMaterial: string;
  selectedTone: number;
  pixelsPerMeter: number;
  lintFlags: (LintFlagDto | string)[];
  selectionMask: Uint8Array | null;
  onSelectionMaskChange: (mask: Uint8Array | null) => void;
  floatingSelection: FloatingSelection | null;
  onBeginDragFloating: () => FloatingSelection | null;
  onMoveFloating: (dx: number, dy: number) => void;
  onFlipFloatingH: () => void;
  onFlipFloatingV: () => void;
  onRotateFloatingCW: () => void;
  onCommitFloating: () => void;
  onClearSelectionOrFloating: () => void;
  onCopyFromBaseToRgba: () => void;
  onPickSample: (sample: { hex: string; material?: string; tone?: number }) => void;
  onCommitRgbaBatch: (edits: { x: number; y: number; rgba: string | null }[]) => void;
  onCommitSemanticBatch: (
    edits: { x: number; y: number; op: SemanticOp | null }[],
    mode: "replace" | "delta"
  ) => void;
  onLockedWarn: () => void;
  fitTrigger: number;
}

export function PixelCanvas({
  width,
  height,
  finalBaseBytes,
  overlayChannelBytes,
  channel,
  channelOpacity,
  onionBytes,
  onionOpacity,
  tierData,
  activeLayerKind,
  activeLayerLocked,
  readOnly = false,
  readOnlyMessage = null,
  onReadOnlyWarn,
  tool,
  brushSize,
  pixelPerfect,
  dither2x2,
  shapeFilled,
  checkerboard,
  symmetryX,
  symmetryColumn,
  zoom,
  onZoomChange,
  showGrid,
  showFaceBoxes,
  showLintOverlay,
  faceCheck,
  driftInfo,
  aligning,
  onAutoAlign,
  palette,
  toneGrid,
  selectedColor,
  selectedMaterial,
  selectedTone,
  pixelsPerMeter,
  lintFlags,
  selectionMask,
  onSelectionMaskChange,
  floatingSelection,
  onBeginDragFloating,
  onMoveFloating,
  onFlipFloatingH,
  onFlipFloatingV,
  onRotateFloatingCW,
  onCommitFloating,
  onClearSelectionOrFloating,
  onCopyFromBaseToRgba,
  onPickSample,
  onCommitRgbaBatch,
  onCommitSemanticBatch,
  onLockedWarn,
  fitTrigger,
}: PixelCanvasProps) {
  const containerRef = useRef<HTMLDivElement | null>(null);
  const canvasRef = useRef<HTMLCanvasElement | null>(null);
  const finalOffscreenRef = useRef<HTMLCanvasElement | null>(null);
  const overlayOffscreenRef = useRef<HTMLCanvasElement | null>(null);
  const onionOffscreenRef = useRef<HTMLCanvasElement | null>(null);

  const [pan, setPan] = useState<{ x: number; y: number }>({ x: 0, y: 0 });
  const [spaceDown, setSpaceDown] = useState(false);
  const [dashOffset, setDashOffset] = useState(0);

  const normalizedLint = useMemo(() => {
    const out: LintFlagDto[] = [];
    for (const raw of lintFlags) {
      const parsed = normalizeLintFlag(raw);
      if (parsed) out.push(parsed);
    }
    return out;
  }, [lintFlags]);

  useEffect(() => {
    const el = containerRef.current;
    if (!el) return;
    const rect = el.getBoundingClientRect();
    setPan({
      x: Math.round((rect.width - width * zoom) / 2),
      y: Math.round((rect.height - height * zoom) / 2),
    });
  }, [fitTrigger, width, height]);

  const hasSelection = useMemo(
    () => Boolean(floatingSelection) || selectionMaskHasPixels(selectionMask),
    [floatingSelection, selectionMask]
  );

  useEffect(() => {
    if (!hasSelection) return;
    const id = window.setInterval(() => setDashOffset((d) => (d + 1) % 16), 110);
    return () => window.clearInterval(id);
  }, [hasSelection]);

  useEffect(() => {
    const onKeyDown = (e: KeyboardEvent) => {
      if (e.code === "Space" && !isTextInput(e.target)) {
        e.preventDefault();
        setSpaceDown(true);
      }
    };
    const onKeyUp = (e: KeyboardEvent) => {
      if (e.code === "Space") setSpaceDown(false);
    };
    window.addEventListener("keydown", onKeyDown);
    window.addEventListener("keyup", onKeyUp);
    return () => {
      window.removeEventListener("keydown", onKeyDown);
      window.removeEventListener("keyup", onKeyUp);
    };
  }, []);

  const compositeBytes = useMemo(() => {
    const expected = width * height * 4;
    if (!finalBaseBytes || expected <= 0 || finalBaseBytes.length !== expected) {
      return null;
    }
    return compositeRgbaLayers(finalBaseBytes, width, height, tierData.rgbaLayers);
  }, [finalBaseBytes, width, height, tierData.rgbaLayers]);

  useEffect(() => {
    const off = ensureOffscreenCanvas(finalOffscreenRef, width, height);
    const ctx = off.getContext("2d");
    if (ctx && !putRgbaImageData(ctx, compositeBytes, width, height)) {
      ctx.clearRect(0, 0, width, height);
    }
  }, [compositeBytes, width, height]);

  useEffect(() => {
    const off = ensureOffscreenCanvas(overlayOffscreenRef, width, height);
    const ctx = off.getContext("2d");
    if (ctx && !putRgbaImageData(ctx, overlayChannelBytes, width, height)) {
      ctx.clearRect(0, 0, width, height);
    }
  }, [overlayChannelBytes, width, height]);

  useEffect(() => {
    const off = ensureOffscreenCanvas(onionOffscreenRef, width, height);
    const ctx = off.getContext("2d");
    if (ctx && !putRgbaImageData(ctx, onionBytes, width, height)) {
      ctx.clearRect(0, 0, width, height);
    }
  }, [onionBytes, width, height]);

  const pointer = useCanvasPointerTools({
    containerRef,
    canvasRef,
    width,
    height,
    zoom,
    onZoomChange,
    pan,
    setPan,
    spaceDown,
    readOnly,
    onReadOnlyWarn: onReadOnlyWarn ?? onLockedWarn,
    tool,
    brushSize,
    pixelPerfect,
    dither2x2,
    shapeFilled,
    symmetryX,
    symmetryColumn,
    activeLayerKind,
    activeLayerLocked,
    compositeBytes,
    toneGrid,
    palette,
    selectedColor,
    selectedMaterial,
    selectedTone,
    selectionMask,
    onSelectionMaskChange,
    floatingSelection,
    onBeginDragFloating,
    onMoveFloating,
    onPickSample,
    onCommitRgbaBatch,
    onCommitSemanticBatch,
    onLockedWarn,
  });

  const drawViewport = useCallback(() => {
    const canvas = canvasRef.current;
    const container = containerRef.current;
    if (!canvas || !container) return;
    renderViewportCanvas({
      canvas,
      container,
      finalOffscreen: finalOffscreenRef.current,
      overlayOffscreen: overlayOffscreenRef.current,
      onionOffscreen: onionOffscreenRef.current,
      width,
      height,
      zoom,
      pan,
      checkerboard,
      hasOnion: Boolean(onionBytes),
      onionOpacity,
      hasComposite: Boolean(compositeBytes),
      channel,
      hasOverlay: Boolean(overlayChannelBytes),
      channelOpacity,
      previewPixels: pointer.previewPixels,
      showGrid,
      selectionMask,
      floatingSelection,
      marqueePreview: pointer.marqueePreview,
      lassoPreview: pointer.lassoPreview,
      dashOffset,
      showFaceBoxes,
      faceCheck,
      showLintOverlay,
      normalizedLint,
      symmetryX,
      symmetryColumn,
      hover: pointer.hover,
      spaceDown,
      tool,
      brushSize,
    });
  }, [
    width,
    height,
    zoom,
    pan,
    checkerboard,
    onionBytes,
    onionOpacity,
    compositeBytes,
    channel,
    overlayChannelBytes,
    channelOpacity,
    pointer.previewPixels,
    pointer.marqueePreview,
    pointer.lassoPreview,
    pointer.hover,
    showGrid,
    selectionMask,
    floatingSelection,
    dashOffset,
    showFaceBoxes,
    faceCheck,
    showLintOverlay,
    normalizedLint,
    symmetryX,
    symmetryColumn,
    spaceDown,
    tool,
    brushSize,
  ]);

  useEffect(() => {
    const id = requestAnimationFrame(drawViewport);
    return () => cancelAnimationFrame(id);
  }, [drawViewport]);

  useEffect(() => {
    const el = containerRef.current;
    if (!el) return;
    const ro = new ResizeObserver(() => drawViewport());
    ro.observe(el);
    return () => ro.disconnect();
  }, [drawViewport]);

  const focusDefectAt = (x: number, y: number) => {
    const el = containerRef.current;
    if (!el) return;
    const rect = el.getBoundingClientRect();
    const targetZoom = Math.max(zoom, 8);
    onZoomChange(targetZoom);
    setPan({
      x: Math.round(rect.width / 2 - (x + 0.5) * targetZoom),
      y: Math.round(rect.height / 2 - (y + 0.5) * targetZoom),
    });
  };

  const layerCounts = useMemo(() => {
    const sem = tierData.semanticLayers.reduce((n, l) => n + l.ops.length, 0);
    const rgba = tierData.rgbaLayers.reduce((n, l) => n + l.pixels.length, 0);
    return { sem, rgba };
  }, [tierData]);

  const selBounds = useMemo(
    () => (selectionMask ? computeSelectionBounds(selectionMask, width, height) : null),
    [selectionMask, width, height]
  );

  return (
    <div className="canvas-stage">
      {readOnly && readOnlyMessage && (
        <div className="drift-banner">
          <span>{readOnlyMessage}</span>
        </div>
      )}

      {driftInfo?.hasDrift && (
        <div className="drift-banner">
          <span>
            Anchor drift detected ({driftInfo.dx >= 0 ? `+${driftInfo.dx}` : driftInfo.dx}px,{" "}
            {driftInfo.dy >= 0 ? `+${driftInfo.dy}` : driftInfo.dy}px,{" "}
            {driftInfo.scaleDeltaPct.toFixed(1)}% scale)
          </span>
          <button
            type="button"
            className="btn btn-primary btn-xs"
            disabled={aligning}
            onClick={onAutoAlign}
          >
            {aligning
              ? "Aligning…"
              : `Auto-Align Overrides (${driftInfo.dx >= 0 ? `+${driftInfo.dx}` : driftInfo.dx}, ${driftInfo.dy >= 0 ? `+${driftInfo.dy}` : driftInfo.dy})`}
          </button>
        </div>
      )}

      {showLintOverlay && normalizedLint.length > 0 && (
        <div className="lint-strip">
          <span className="muted">Defects:</span>
          {normalizedLint.slice(0, 12).map((f, i) => (
            <button
              key={`${f.kind}-${f.x}-${f.y}-${i}`}
              type="button"
              className={`lint-chip kind-${f.kind}`}
              onClick={() => focusDefectAt(f.x, f.y)}
              title={f.message}
            >
              {f.kind} ({f.x},{f.y})
            </button>
          ))}
        </div>
      )}

      <div ref={containerRef} className="canvas-viewport">
        {hasSelection && (
          <div className="selection-float-bar">
            {selBounds && !floatingSelection && (
              <span className="mono muted">
                Sel {selBounds[2]}×{selBounds[3]}
              </span>
            )}
            {floatingSelection && (
              <span className="mono" style={{ color: "var(--accent-cyan)" }}>
                Float {floatingSelection.width}×{floatingSelection.height}
              </span>
            )}
            <button type="button" className="btn-ghost-xs" onClick={onCopyFromBaseToRgba}>
              <Copy size={11} /> Base→RGBA
            </button>
            <button type="button" className="btn-ghost-xs" onClick={onFlipFloatingH}>
              <FlipHorizontal size={11} /> Flip H
            </button>
            <button type="button" className="btn-ghost-xs" onClick={onFlipFloatingV}>
              <FlipVertical size={11} /> Flip V
            </button>
            <button type="button" className="btn-ghost-xs" onClick={onRotateFloatingCW}>
              <RotateCw size={11} /> 90°
            </button>
            {floatingSelection && (
              <button
                type="button"
                className="btn-ghost-xs"
                style={{ color: "var(--accent-emerald)" }}
                onClick={onCommitFloating}
              >
                <Check size={11} /> Commit
              </button>
            )}
            <button type="button" className="btn-ghost-xs" onClick={onClearSelectionOrFloating}>
              <X size={11} />
            </button>
          </div>
        )}

        <canvas
          ref={canvasRef}
          className={`pixel-canvas ${
            spaceDown ? "cursor-grab" : tool === "move" ? "cursor-move" : `cursor-${tool}`
          }`}
          onPointerDown={pointer.handlePointerDown}
          onPointerMove={pointer.handlePointerMove}
          onPointerUp={pointer.handlePointerUp}
          onPointerLeave={() => {
            pointer.setHover(null);
            if (pointer.isDraggingIdle()) pointer.setPreviewPixels([]);
          }}
          onContextMenu={(e) => e.preventDefault()}
          onWheel={pointer.handleWheel}
        />
      </div>

      <div className="canvas-hud">
        <div className="hud-left">
          {pointer.hover ? (
            <>
              <span className="hud-coord mono">
                x:{pointer.hover.x} y:{pointer.hover.y}
              </span>
              <span className="hud-swatch" style={{ backgroundColor: pointer.hover.hex }} />
              <span className="hud-hex mono">{pointer.hover.hex}</span>
              <span className="hud-mat">
                {pointer.hover.material} T{pointer.hover.tone} · {pointer.hover.kind}
              </span>
            </>
          ) : (
            <span className="hud-muted">
              Hover canvas for telemetry · Space+drag pan · Wheel zoom · ? shortcuts
            </span>
          )}
        </div>

        <div className="hud-right mono">
          <span>
            {width}×{height}
          </span>
          {pixelsPerMeter > 0 && <span>{pixelsPerMeter.toFixed(1)} px/m</span>}
          {faceCheck && (
            <span className={faceCheck.droppedCount > 0 ? "hud-warn" : "hud-ok"}>
              Faces {faceCheck.landed}/{faceCheck.inks}
            </span>
          )}
          <span className={normalizedLint.length > 0 ? "hud-warn" : "hud-ok"}>
            Lint {normalizedLint.length}
          </span>
          <span>
            Sem:{layerCounts.sem} RGBA:{layerCounts.rgba}
          </span>
        </div>
      </div>
    </div>
  );
}

function isTextInput(target: EventTarget | null): boolean {
  if (!(target instanceof HTMLElement)) return false;
  const tag = target.tagName;
  return (
    tag === "INPUT" ||
    tag === "TEXTAREA" ||
    tag === "SELECT" ||
    target.isContentEditable
  );
}
