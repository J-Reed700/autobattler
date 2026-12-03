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
  bresenhamLine,
  computeSelectionBounds,
  constrainPointSquare,
  createMagicWandMask,
  createSelectionMaskFromPolygon,
  createSelectionMaskFromRect,
  filterPixelPerfect,
  isBayerDitherPixel,
  mergeSelectionMasks,
  normalizeLintFlag,
  parseHexRgba,
  putRgbaImageData,
  rasterizeEllipse,
  rasterizeRect,
  readToneCell,
  selectionMaskHasPixels,
  toHexRgb,
  toHexRgba,
  type FloatingSelection,
} from "../utils/pixelMath";
import {
  compositeRgbaLayers,
  findNearestPaletteMatch,
  shiftRampColor,
} from "../utils/pfoHelpers";

interface HoverInfo {
  x: number;
  y: number;
  hex: string;
  material: string;
  tone: number;
  kind: string;
}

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
  const [hover, setHover] = useState<HoverInfo | null>(null);
  const [previewPixels, setPreviewPixels] = useState<
    { x: number; y: number; rgba: string }[]
  >([]);
  const [marqueePreview, setMarqueePreview] = useState<
    [number, number, number, number] | null
  >(null);
  const [lassoPreview, setLassoPreview] = useState<[number, number][] | null>(null);
  const [dashOffset, setDashOffset] = useState(0);

  const dragStateRef = useRef<{
    kind: "none" | "pan" | "paint" | "shape" | "marquee" | "lasso" | "move";
    startClientX: number;
    startClientY: number;
    startPanX: number;
    startPanY: number;
    strokePoints: [number, number][];
    shapeStart: [number, number] | null;
    lastMovePx: [number, number] | null;
    button: number;
    shiftKey: boolean;
    altKey: boolean;
  }>({
    kind: "none",
    startClientX: 0,
    startClientY: 0,
    startPanX: 0,
    startPanY: 0,
    strokePoints: [],
    shapeStart: null,
    lastMovePx: null,
    button: 0,
    shiftKey: false,
    altKey: false,
  });

  const lastPointRef = useRef<[number, number] | null>(null);

  const normalizedLint = useMemo(() => {
    const out: LintFlagDto[] = [];
    for (const raw of lintFlags) {
      const parsed = normalizeLintFlag(raw);
      if (parsed) out.push(parsed);
    }
    return out;
  }, [lintFlags]);

  // Center canvas on unit/fitTrigger change
  useEffect(() => {
    const el = containerRef.current;
    if (!el) return;
    const rect = el.getBoundingClientRect();
    const cw = width * zoom;
    const ch = height * zoom;
    setPan({
      x: Math.round((rect.width - cw) / 2),
      y: Math.round((rect.height - ch) / 2),
    });
  }, [fitTrigger, width, height]);

  // Animate marching ants when selection or floating buffer exists
  const hasSelection = useMemo(
    () => Boolean(floatingSelection) || selectionMaskHasPixels(selectionMask),
    [floatingSelection, selectionMask]
  );

  useEffect(() => {
    if (!hasSelection) return;
    const id = window.setInterval(() => {
      setDashOffset((d) => (d + 1) % 16);
    }, 110);
    return () => window.clearInterval(id);
  }, [hasSelection]);

  // Track Spacebar for panning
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

  // Upload final composite into offscreen canvas
  useEffect(() => {
    const off = ensureOffscreen(finalOffscreenRef, width, height);
    const ctx = off.getContext("2d");
    if (!ctx) return;
    if (!putRgbaImageData(ctx, compositeBytes, width, height)) {
      ctx.clearRect(0, 0, width, height);
    }
  }, [compositeBytes, width, height]);

  // Upload overlay diagnostic channel into offscreen canvas
  useEffect(() => {
    const off = ensureOffscreen(overlayOffscreenRef, width, height);
    const ctx = off.getContext("2d");
    if (!ctx) return;
    if (!putRgbaImageData(ctx, overlayChannelBytes, width, height)) {
      ctx.clearRect(0, 0, width, height);
    }
  }, [overlayChannelBytes, width, height]);

  // Upload onion skin buffer into offscreen canvas
  useEffect(() => {
    const off = ensureOffscreen(onionOffscreenRef, width, height);
    const ctx = off.getContext("2d");
    if (!ctx) return;
    if (!putRgbaImageData(ctx, onionBytes, width, height)) {
      ctx.clearRect(0, 0, width, height);
    }
  }, [onionBytes, width, height]);

  const drawViewport = useCallback(() => {
    const canvas = canvasRef.current;
    const container = containerRef.current;
    if (!canvas || !container) return;
    const rect = container.getBoundingClientRect();
    const dpr = window.devicePixelRatio || 1;
    const targetW = Math.max(1, Math.floor(rect.width * dpr));
    const targetH = Math.max(1, Math.floor(rect.height * dpr));
    if (canvas.width !== targetW || canvas.height !== targetH) {
      canvas.width = targetW;
      canvas.height = targetH;
    }
    const ctx = canvas.getContext("2d");
    if (!ctx) return;

    ctx.setTransform(dpr, 0, 0, dpr, 0, 0);
    ctx.clearRect(0, 0, rect.width, rect.height);
    ctx.imageSmoothingEnabled = false;

    const artW = width * zoom;
    const artH = height * zoom;
    const ox = Math.round(pan.x);
    const oy = Math.round(pan.y);

    // Checkerboard or solid dark backdrop
    ctx.fillStyle = "#10141d";
    ctx.fillRect(ox, oy, artW, artH);
    if (checkerboard) {
      const checkStep = Math.max(6, zoom >= 4 ? zoom : 8);
      ctx.fillStyle = "#192030";
      for (let cy = 0; cy < artH; cy += checkStep) {
        for (let cx = 0; cx < artW; cx += checkStep) {
          if (((Math.floor(cx / checkStep) + Math.floor(cy / checkStep)) & 1) === 0) {
            ctx.fillRect(
              ox + cx,
              oy + cy,
              Math.min(checkStep, artW - cx),
              Math.min(checkStep, artH - cy)
            );
          }
        }
      }
    }

    const expectedBytes = width * height * 4;

    // Onion-skin reference under active sprite
    if (
      onionBytes &&
      onionBytes.length === expectedBytes &&
      onionOffscreenRef.current &&
      onionOffscreenRef.current.width === width &&
      onionOffscreenRef.current.height === height &&
      onionOpacity > 0
    ) {
      ctx.save();
      ctx.globalAlpha = onionOpacity;
      ctx.drawImage(onionOffscreenRef.current, ox, oy, artW, artH);
      ctx.restore();
    }

    // Final sprite
    if (
      finalOffscreenRef.current &&
      finalOffscreenRef.current.width === width &&
      finalOffscreenRef.current.height === height &&
      compositeBytes &&
      compositeBytes.length === expectedBytes
    ) {
      ctx.drawImage(finalOffscreenRef.current, ox, oy, artW, artH);
    }

    // Diagnostic channel overlay blended over Final
    if (
      channel !== "final" &&
      overlayChannelBytes &&
      overlayChannelBytes.length === expectedBytes &&
      overlayOffscreenRef.current &&
      overlayOffscreenRef.current.width === width &&
      overlayOffscreenRef.current.height === height &&
      channelOpacity > 0
    ) {
      ctx.save();
      ctx.globalAlpha = channelOpacity;
      ctx.drawImage(overlayOffscreenRef.current, ox, oy, artW, artH);
      ctx.restore();
    }

    // Floating selection pixels
    if (floatingSelection) {
      for (const px of floatingSelection.rgbaPixels) {
        const dx = px.x + floatingSelection.offsetX;
        const dy = px.y + floatingSelection.offsetY;
        if (dx < 0 || dy < 0 || dx >= width || dy >= height) continue;
        ctx.fillStyle = px.rgba;
        ctx.fillRect(ox + dx * zoom, oy + dy * zoom, zoom, zoom);
      }
      for (const op of floatingSelection.semanticOps) {
        const dx = op.x + floatingSelection.offsetX;
        const dy = op.y + floatingSelection.offsetY;
        if (dx < 0 || dy < 0 || dx >= width || dy >= height) continue;
        ctx.fillStyle = "rgba(56, 189, 248, 0.72)";
        ctx.fillRect(ox + dx * zoom, oy + dy * zoom, zoom, zoom);
      }
      // Floating selection bounding box
      ctx.save();
      ctx.strokeStyle = "#38bdf8";
      ctx.lineWidth = 1.5;
      ctx.setLineDash([4, 3]);
      ctx.lineDashOffset = -dashOffset;
      ctx.strokeRect(
        ox + floatingSelection.offsetX * zoom + 0.5,
        oy + floatingSelection.offsetY * zoom + 0.5,
        floatingSelection.width * zoom - 1,
        floatingSelection.height * zoom - 1
      );
      ctx.restore();
    }

    // Live stroke/shape preview pixels
    for (const p of previewPixels) {
      if (p.x < 0 || p.y < 0 || p.x >= width || p.y >= height) continue;
      ctx.fillStyle = p.rgba;
      ctx.fillRect(ox + p.x * zoom, oy + p.y * zoom, zoom, zoom);
    }

    // Canvas border
    ctx.strokeStyle = "#2d374c";
    ctx.lineWidth = 1;
    ctx.strokeRect(ox - 0.5, oy - 0.5, artW + 1, artH + 1);

    // 1px Pixel Grid
    if (showGrid && zoom >= 3) {
      ctx.beginPath();
      ctx.strokeStyle = "rgba(255, 255, 255, 0.07)";
      ctx.lineWidth = 1;
      for (let gx = 1; gx < width; gx++) {
        const px = ox + gx * zoom + 0.5;
        ctx.moveTo(px, oy);
        ctx.lineTo(px, oy + artH);
      }
      for (let gy = 1; gy < height; gy++) {
        const py = oy + gy * zoom + 0.5;
        ctx.moveTo(ox, py);
        ctx.lineTo(ox + artW, py);
      }
      ctx.stroke();

      if (zoom >= 6) {
        ctx.beginPath();
        ctx.strokeStyle = "rgba(255, 255, 255, 0.13)";
        for (let gx = 10; gx < width; gx += 10) {
          const px = ox + gx * zoom + 0.5;
          ctx.moveTo(px, oy);
          ctx.lineTo(px, oy + artH);
        }
        for (let gy = 10; gy < height; gy += 10) {
          const py = oy + gy * zoom + 0.5;
          ctx.moveTo(ox, py);
          ctx.lineTo(ox + artW, py);
        }
        ctx.stroke();
      }
    }

    // Marching-ants selection boundary
    if (selectionMask && !floatingSelection) {
      ctx.save();
      ctx.beginPath();
      for (let y = 0; y < height; y++) {
        for (let x = 0; x < width; x++) {
          if (!selectionMask[y * width + x]) continue;
          const px = ox + x * zoom;
          const py = oy + y * zoom;
          if (y === 0 || !selectionMask[(y - 1) * width + x]) {
            ctx.moveTo(px, py + 0.5);
            ctx.lineTo(px + zoom, py + 0.5);
          }
          if (y === height - 1 || !selectionMask[(y + 1) * width + x]) {
            ctx.moveTo(px, py + zoom - 0.5);
            ctx.lineTo(px + zoom, py + zoom - 0.5);
          }
          if (x === 0 || !selectionMask[y * width + (x - 1)]) {
            ctx.moveTo(px + 0.5, py);
            ctx.lineTo(px + 0.5, py + zoom);
          }
          if (x === width - 1 || !selectionMask[y * width + (x + 1)]) {
            ctx.moveTo(px + zoom - 0.5, py);
            ctx.lineTo(px + zoom - 0.5, py + zoom);
          }
        }
      }
      ctx.strokeStyle = "#0b0e14";
      ctx.lineWidth = 1.5;
      ctx.stroke();
      ctx.strokeStyle = "#ffffff";
      ctx.lineWidth = 1.25;
      ctx.setLineDash([4, 4]);
      ctx.lineDashOffset = -dashOffset;
      ctx.stroke();
      ctx.restore();
    }

    // Marquee / Lasso drag preview
    if (marqueePreview) {
      const [mx, my, mw, mh] = marqueePreview;
      ctx.save();
      ctx.strokeStyle = "#38bdf8";
      ctx.lineWidth = 1.5;
      ctx.setLineDash([4, 3]);
      ctx.strokeRect(
        ox + mx * zoom + 0.5,
        oy + my * zoom + 0.5,
        mw * zoom,
        mh * zoom
      );
      ctx.restore();
    }
    if (lassoPreview && lassoPreview.length > 1) {
      ctx.save();
      ctx.strokeStyle = "#38bdf8";
      ctx.lineWidth = 1.5;
      ctx.setLineDash([4, 3]);
      ctx.beginPath();
      lassoPreview.forEach(([lx, ly], i) => {
        const px = ox + (lx + 0.5) * zoom;
        const py = oy + (ly + 0.5) * zoom;
        if (i === 0) ctx.moveTo(px, py);
        else ctx.lineTo(px, py);
      });
      ctx.stroke();
      ctx.restore();
    }

    // FaceCheck stamp boxes & dropped-ink markers
    if (showFaceBoxes && faceCheck?.boxes) {
      ctx.save();
      for (const box of faceCheck.boxes) {
        const hasDrop = box.dropped > 0;
        ctx.strokeStyle = hasDrop ? "#ef4444" : "#f472b6";
        ctx.lineWidth = 1.5;
        ctx.strokeRect(
          ox + box.x * zoom + 0.5,
          oy + box.y * zoom + 0.5,
          box.w * zoom - 1,
          box.h * zoom - 1
        );
        if (box.droppedCoords && box.droppedCoords.length > 0) {
          ctx.strokeStyle = "#ef4444";
          ctx.lineWidth = 1.5;
          for (const [dx, dy] of box.droppedCoords) {
            const cx = ox + dx * zoom;
            const cy = oy + dy * zoom;
            ctx.beginPath();
            ctx.moveTo(cx + 1, cy + 1);
            ctx.lineTo(cx + zoom - 1, cy + zoom - 1);
            ctx.moveTo(cx + zoom - 1, cy + 1);
            ctx.lineTo(cx + 1, cy + zoom - 1);
            ctx.stroke();
          }
        }
      }
      ctx.restore();
    }

    // Lint Defects Overlay
    if (showLintOverlay && normalizedLint.length > 0) {
      ctx.save();
      for (const flag of normalizedLint) {
        const color =
          flag.kind === "isolated"
            ? "#facc15"
            : flag.kind === "thin"
              ? "#ef4444"
              : "#fb923c";
        ctx.strokeStyle = color;
        ctx.lineWidth = 1.75;
        ctx.strokeRect(
          ox + flag.x * zoom - 1,
          oy + flag.y * zoom - 1,
          zoom + 2,
          zoom + 2
        );
      }
      ctx.restore();
    }

    // X-Symmetry midline guide
    if (symmetryX) {
      ctx.save();
      ctx.setLineDash([5, 4]);
      ctx.strokeStyle = "rgba(56, 189, 248, 0.85)";
      ctx.lineWidth = 1.5;
      const sx = ox + (symmetryColumn + 0.5) * zoom;
      ctx.beginPath();
      ctx.moveTo(sx, oy - 8);
      ctx.lineTo(sx, oy + artH + 8);
      ctx.stroke();
      ctx.restore();
    }

    // Hover reticle (+ mirror reticle when X-Symmetry active)
    if (hover && !spaceDown && tool !== "move" && tool !== "marquee" && tool !== "lasso") {
      ctx.save();
      const drawCursorBox = (cx: number, cy: number, color: string) => {
        const bSize = tool === "pencil" || tool === "eraser" ? brushSize : 1;
        const half = Math.floor(bSize / 2);
        ctx.strokeStyle = color;
        ctx.lineWidth = 1.5;
        ctx.strokeRect(
          ox + (cx - half) * zoom + 0.5,
          oy + (cy - half) * zoom + 0.5,
          bSize * zoom - 1,
          bSize * zoom - 1
        );
      };
      drawCursorBox(hover.x, hover.y, "#38bdf8");
      if (symmetryX) {
        const mx = 2 * symmetryColumn - hover.x;
        if (mx !== hover.x && mx >= 0 && mx < width) {
          drawCursorBox(mx, hover.y, "rgba(56, 189, 248, 0.55)");
        }
      }
      ctx.restore();
    }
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
    floatingSelection,
    dashOffset,
    previewPixels,
    showGrid,
    selectionMask,
    marqueePreview,
    lassoPreview,
    showFaceBoxes,
    faceCheck,
    showLintOverlay,
    normalizedLint,
    symmetryX,
    symmetryColumn,
    hover,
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

  const clientToPixel = useCallback(
    (clientX: number, clientY: number): [number, number] | null => {
      const container = containerRef.current;
      if (!container) return null;
      const rect = container.getBoundingClientRect();
      const lx = clientX - rect.left - pan.x;
      const ly = clientY - rect.top - pan.y;
      const px = Math.floor(lx / zoom);
      const py = Math.floor(ly / zoom);
      if (px < 0 || py < 0 || px >= width || py >= height) return null;
      return [px, py];
    },
    [pan, zoom, width, height]
  );

  const clientToPixelClamped = useCallback(
    (clientX: number, clientY: number): [number, number] => {
      const container = containerRef.current;
      if (!container) return [0, 0];
      const rect = container.getBoundingClientRect();
      const px = Math.floor((clientX - rect.left - pan.x) / zoom);
      const py = Math.floor((clientY - rect.top - pan.y) / zoom);
      return [
        Math.max(0, Math.min(width - 1, px)),
        Math.max(0, Math.min(height - 1, py)),
      ];
    },
    [pan, zoom, width, height]
  );

  const readPixelInfo = useCallback(
    (px: number, py: number): HoverInfo => {
      let hex = "#00000000";
      if (compositeBytes) {
        const idx = (py * width + px) * 4;
        hex = toHexRgb(
          compositeBytes[idx],
          compositeBytes[idx + 1],
          compositeBytes[idx + 2]
        );
      }
      const cell = readToneCell(toneGrid, width, px, py);
      return {
        x: px,
        y: py,
        hex,
        material: cell?.material ?? "None",
        tone: cell?.tone ?? 0,
        kind: cell?.kind ?? "Empty",
      };
    },
    [compositeBytes, toneGrid, width]
  );

  const expandPoints = useCallback(
    (pts: [number, number][], applyBrush: boolean, applyDither: boolean): [number, number][] => {
      const seen = new Set<string>();
      const out: [number, number][] = [];
      const bSize = applyBrush ? brushSize : 1;
      const half = Math.floor(bSize / 2);
      const add = (x: number, y: number) => {
        if (x < 0 || y < 0 || x >= width || y >= height) return;
        if (applyDither && !isBayerDitherPixel(x, y)) return;
        if (selectionMask && !selectionMask[y * width + x]) return;
        const k = `${x},${y}`;
        if (!seen.has(k)) {
          seen.add(k);
          out.push([x, y]);
        }
      };

      for (const [bx, by] of pts) {
        for (let dy = 0; dy < bSize; dy++) {
          for (let dx = 0; dx < bSize; dx++) {
            const x = bx - half + dx;
            const y = by - half + dy;
            add(x, y);
            if (symmetryX) {
              add(2 * symmetryColumn - x, y);
            }
          }
        }
      }
      return out;
    },
    [brushSize, symmetryX, symmetryColumn, width, height, selectionMask]
  );

  const commitPoints = useCallback(
    (
      rawPts: [number, number][],
      effectiveTool: EditorTool,
      isSecondary: boolean,
      shiftOrAlt: boolean,
      applyBrush: boolean
    ) => {
      if (rawPts.length === 0) return;
      if (activeLayerLocked) {
        onLockedWarn();
        return;
      }
      const pts =
        pixelPerfect && effectiveTool === "pencil" && brushSize === 1
          ? filterPixelPerfect(rawPts)
          : rawPts;
      const applyDither =
        dither2x2 && effectiveTool !== "eraser" && effectiveTool !== "ramp";
      const expanded = expandPoints(pts, applyBrush, applyDither);

      if (effectiveTool === "ramp") {
        const delta = isSecondary || shiftOrAlt ? -1 : 1;
        if (activeLayerKind === "semantic") {
          onCommitSemanticBatch(
            expanded.map(([x, y]) => ({
              x,
              y,
              op: { x, y, op: "delta", toneDelta: delta },
            })),
            "delta"
          );
        } else {
          const edits: { x: number; y: number; rgba: string | null }[] = [];
          for (const [x, y] of expanded) {
            const cell = readToneCell(toneGrid, width, x, y);
            if (cell && cell.material !== "None" && cell.kind !== "Empty") {
              const shifted = shiftRampColor(palette, cell.material, cell.tone, delta);
              if (shifted) {
                edits.push({ x, y, rgba: shifted.hex });
                continue;
              }
            }
            if (compositeBytes) {
              const idx = (y * width + x) * 4;
              if (compositeBytes[idx + 3] > 0) {
                const nearest = findNearestPaletteMatch(
                  compositeBytes[idx],
                  compositeBytes[idx + 1],
                  compositeBytes[idx + 2],
                  palette
                );
                if (nearest) {
                  const shifted = shiftRampColor(palette, nearest.material, nearest.tone, delta);
                  if (shifted) edits.push({ x, y, rgba: shifted.hex });
                }
              }
            }
          }
          if (edits.length > 0) onCommitRgbaBatch(edits);
        }
        return;
      }

      if (effectiveTool === "eraser") {
        if (activeLayerKind === "semantic") {
          onCommitSemanticBatch(
            expanded.map(([x, y]) => ({
              x,
              y,
              op: isSecondary || shiftOrAlt ? null : { x, y, op: "erase" },
            })),
            "replace"
          );
        } else {
          onCommitRgbaBatch(expanded.map(([x, y]) => ({ x, y, rgba: null })));
        }
        return;
      }

      if (activeLayerKind === "semantic") {
        onCommitSemanticBatch(
          expanded.map(([x, y]) => ({
            x,
            y,
            op: {
              x,
              y,
              op: "set",
              kind: "Surface",
              material: selectedMaterial,
              tone: selectedTone,
            },
          })),
          "replace"
        );
      } else {
        const [r, g, b, a] = parseHexRgba(selectedColor);
        const hex = toHexRgba(r, g, b, a);
        onCommitRgbaBatch(expanded.map(([x, y]) => ({ x, y, rgba: hex })));
      }
    },
    [
      activeLayerLocked,
      onLockedWarn,
      pixelPerfect,
      brushSize,
      dither2x2,
      expandPoints,
      activeLayerKind,
      onCommitSemanticBatch,
      toneGrid,
      width,
      palette,
      compositeBytes,
      onCommitRgbaBatch,
      selectedMaterial,
      selectedTone,
      selectedColor,
    ]
  );

  const applyFloodFill = useCallback(
    (startX: number, startY: number, globalReplace: boolean) => {
      if (activeLayerLocked) {
        onLockedWarn();
        return;
      }
      if (activeLayerKind === "semantic") {
        const startCell = readToneCell(toneGrid, width, startX, startY);
        if (!startCell) return;
        const targetPts: [number, number][] = [];
        if (globalReplace) {
          for (let y = 0; y < height; y++) {
            for (let x = 0; x < width; x++) {
              const c = readToneCell(toneGrid, width, x, y);
              if (
                c &&
                c.materialIndex === startCell.materialIndex &&
                c.tone === startCell.tone &&
                c.kindIndex === startCell.kindIndex
              ) {
                targetPts.push([x, y]);
              }
            }
          }
        } else {
          const visited = new Uint8Array(width * height);
          const queue: [number, number][] = [[startX, startY]];
          visited[startY * width + startX] = 1;
          while (queue.length > 0 && targetPts.length < 10000) {
            const [cx, cy] = queue.shift()!;
            targetPts.push([cx, cy]);
            for (const [nx, ny] of [
              [cx + 1, cy],
              [cx - 1, cy],
              [cx, cy + 1],
              [cx, cy - 1],
            ] as [number, number][]) {
              if (nx < 0 || ny < 0 || nx >= width || ny >= height) continue;
              const vIdx = ny * width + nx;
              if (visited[vIdx]) continue;
              const c = readToneCell(toneGrid, width, nx, ny);
              if (
                c &&
                c.materialIndex === startCell.materialIndex &&
                c.tone === startCell.tone &&
                c.kindIndex === startCell.kindIndex
              ) {
                visited[vIdx] = 1;
                queue.push([nx, ny]);
              }
            }
          }
        }

        const finalPts = expandPoints(targetPts, false, dither2x2);
        onCommitSemanticBatch(
          finalPts.map(([x, y]) => ({
            x,
            y,
            op: {
              x,
              y,
              op: "set",
              kind: "Surface",
              material: selectedMaterial,
              tone: selectedTone,
            },
          })),
          "replace"
        );
        return;
      }

      if (!compositeBytes) return;
      const startIdx = (startY * width + startX) * 4;
      const sr = compositeBytes[startIdx];
      const sg = compositeBytes[startIdx + 1];
      const sb = compositeBytes[startIdx + 2];
      const sa = compositeBytes[startIdx + 3];
      const match = (x: number, y: number) => {
        const i = (y * width + x) * 4;
        return (
          compositeBytes[i] === sr &&
          compositeBytes[i + 1] === sg &&
          compositeBytes[i + 2] === sb &&
          compositeBytes[i + 3] === sa
        );
      };

      const targetPts: [number, number][] = [];
      if (globalReplace) {
        for (let y = 0; y < height; y++) {
          for (let x = 0; x < width; x++) {
            if (match(x, y)) targetPts.push([x, y]);
          }
        }
      } else {
        const visited = new Uint8Array(width * height);
        const queue: [number, number][] = [[startX, startY]];
        visited[startY * width + startX] = 1;
        while (queue.length > 0 && targetPts.length < 15000) {
          const [cx, cy] = queue.shift()!;
          targetPts.push([cx, cy]);
          for (const [nx, ny] of [
            [cx + 1, cy],
            [cx - 1, cy],
            [cx, cy + 1],
            [cx, cy - 1],
          ] as [number, number][]) {
            if (nx < 0 || ny < 0 || nx >= width || ny >= height) continue;
            const vIdx = ny * width + nx;
            if (visited[vIdx]) continue;
            if (match(nx, ny)) {
              visited[vIdx] = 1;
              queue.push([nx, ny]);
            }
          }
        }
      }

      const [r, g, b, a] = parseHexRgba(selectedColor);
      const fillHex = toHexRgba(r, g, b, a);
      const pts = expandPoints(targetPts, false, dither2x2);
      onCommitRgbaBatch(pts.map(([x, y]) => ({ x, y, rgba: fillHex })));
    },
    [
      activeLayerLocked,
      onLockedWarn,
      activeLayerKind,
      toneGrid,
      width,
      height,
      expandPoints,
      dither2x2,
      onCommitSemanticBatch,
      selectedMaterial,
      selectedTone,
      compositeBytes,
      selectedColor,
      onCommitRgbaBatch,
    ]
  );

  const computeShapePts = useCallback(
    (
      shapeTool: "line" | "rect" | "ellipse",
      start: [number, number],
      end: [number, number],
      shiftKey: boolean
    ): [number, number][] => {
      if (shapeTool === "line") {
        return bresenhamLine(start[0], start[1], end[0], end[1]);
      }
      const [ex, ey] = shiftKey
        ? constrainPointSquare(start[0], start[1], end[0], end[1])
        : end;
      if (shapeTool === "rect") {
        return rasterizeRect(start[0], start[1], ex, ey, shapeFilled);
      }
      return rasterizeEllipse(start[0], start[1], ex, ey, shapeFilled);
    },
    [shapeFilled]
  );

  const handlePointerDown = (e: React.PointerEvent<HTMLCanvasElement>) => {
    const canvas = canvasRef.current;
    if (!canvas) return;
    canvas.setPointerCapture(e.pointerId);

    if (spaceDown || e.button === 1) {
      dragStateRef.current = {
        kind: "pan",
        startClientX: e.clientX,
        startClientY: e.clientY,
        startPanX: pan.x,
        startPanY: pan.y,
        strokePoints: [],
        shapeStart: null,
        lastMovePx: null,
        button: e.button,
        shiftKey: e.shiftKey,
        altKey: e.altKey,
      };
      return;
    }

    const pt = clientToPixel(e.clientX, e.clientY);
    if (!pt) return;
    const [px, py] = pt;

    // Eyedropper
    if (
      tool === "eyedropper" ||
      (e.altKey && (tool === "pencil" || tool === "fill" || tool === "line" || tool === "rect" || tool === "ellipse"))
    ) {
      const info = readPixelInfo(px, py);
      onPickSample({
        hex: info.hex,
        material: info.material !== "None" ? info.material : undefined,
        tone: info.material !== "None" ? info.tone : undefined,
      });
      return;
    }

    // Magic Wand
    if (tool === "wand") {
      if (!compositeBytes) return;
      const nextMask = createMagicWandMask(compositeBytes, width, height, px, py);
      const mode = e.shiftKey ? "add" : e.altKey ? "subtract" : "replace";
      onSelectionMaskChange(mergeSelectionMasks(selectionMask, nextMask, mode));
      return;
    }

    // Marquee
    if (tool === "marquee") {
      dragStateRef.current = {
        kind: "marquee",
        startClientX: e.clientX,
        startClientY: e.clientY,
        startPanX: pan.x,
        startPanY: pan.y,
        strokePoints: [],
        shapeStart: pt,
        lastMovePx: null,
        button: e.button,
        shiftKey: e.shiftKey,
        altKey: e.altKey,
      };
      setMarqueePreview([px, py, 1, 1]);
      return;
    }

    // Freehand Lasso
    if (tool === "lasso") {
      dragStateRef.current = {
        kind: "lasso",
        startClientX: e.clientX,
        startClientY: e.clientY,
        startPanX: pan.x,
        startPanY: pan.y,
        strokePoints: [pt],
        shapeStart: pt,
        lastMovePx: null,
        button: e.button,
        shiftKey: e.shiftKey,
        altKey: e.altKey,
      };
      setLassoPreview([pt]);
      return;
    }

    // Move / Transform Selection
    if (tool === "move") {
      if (!floatingSelection) {
        const lifted = onBeginDragFloating();
        if (!lifted) return;
      }
      dragStateRef.current = {
        kind: "move",
        startClientX: e.clientX,
        startClientY: e.clientY,
        startPanX: pan.x,
        startPanY: pan.y,
        strokePoints: [],
        shapeStart: null,
        lastMovePx: pt,
        button: e.button,
        shiftKey: e.shiftKey,
        altKey: e.altKey,
      };
      return;
    }

    // Flood Fill
    if (tool === "fill") {
      applyFloodFill(px, py, e.shiftKey);
      lastPointRef.current = pt;
      return;
    }

    // Shape tools: Line / Rect / Ellipse
    if (tool === "line" || tool === "rect" || tool === "ellipse") {
      dragStateRef.current = {
        kind: "shape",
        startClientX: e.clientX,
        startClientY: e.clientY,
        startPanX: pan.x,
        startPanY: pan.y,
        strokePoints: [pt],
        shapeStart: pt,
        lastMovePx: null,
        button: e.button,
        shiftKey: e.shiftKey,
        altKey: e.altKey,
      };
      const pts = expandPoints([pt], false, dither2x2);
      setPreviewPixels(
        pts.map(([x, y]) => ({
          x,
          y,
          rgba: activeLayerKind === "rgba" ? selectedColor : "rgba(56, 189, 248, 0.75)",
        }))
      );
      return;
    }

    // Pencil / Eraser / Ramp
    const strokeStartPts: [number, number][] =
      e.shiftKey && tool === "pencil" && lastPointRef.current
        ? bresenhamLine(lastPointRef.current[0], lastPointRef.current[1], px, py)
        : [pt];

    dragStateRef.current = {
      kind: "paint",
      startClientX: e.clientX,
      startClientY: e.clientY,
      startPanX: pan.x,
      startPanY: pan.y,
      strokePoints: [...strokeStartPts],
      shapeStart: pt,
      lastMovePx: null,
      button: e.button,
      shiftKey: e.shiftKey,
      altKey: e.altKey,
    };

    if (tool === "ramp") {
      commitPoints(strokeStartPts, "ramp", e.button === 2, e.shiftKey || e.altKey, false);
      lastPointRef.current = pt;
      return;
    }

    const previewColor =
      tool === "eraser"
        ? "rgba(239, 68, 68, 0.45)"
        : activeLayerKind === "rgba"
          ? selectedColor
          : "rgba(56, 189, 248, 0.7)";
    setPreviewPixels(
      expandPoints(strokeStartPts, true, dither2x2 && tool !== "eraser").map(([x, y]) => ({
        x,
        y,
        rgba: previewColor,
      }))
    );
  };

  const handlePointerMove = (e: React.PointerEvent<HTMLCanvasElement>) => {
    const drag = dragStateRef.current;
    if (drag.kind === "pan") {
      setPan({
        x: drag.startPanX + (e.clientX - drag.startClientX),
        y: drag.startPanY + (e.clientY - drag.startClientY),
      });
      return;
    }

    const pt = clientToPixel(e.clientX, e.clientY);
    setHover(pt ? readPixelInfo(pt[0], pt[1]) : null);
    const clampedPt = clientToPixelClamped(e.clientX, e.clientY);

    if (drag.kind === "marquee" && drag.shapeStart) {
      const minX = Math.min(drag.shapeStart[0], clampedPt[0]);
      const minY = Math.min(drag.shapeStart[1], clampedPt[1]);
      const maxX = Math.max(drag.shapeStart[0], clampedPt[0]);
      const maxY = Math.max(drag.shapeStart[1], clampedPt[1]);
      setMarqueePreview([minX, minY, maxX - minX + 1, maxY - minY + 1]);
      return;
    }

    if (drag.kind === "lasso") {
      const prev = drag.strokePoints[drag.strokePoints.length - 1];
      if (!prev || prev[0] !== clampedPt[0] || prev[1] !== clampedPt[1]) {
        drag.strokePoints.push(clampedPt);
        setLassoPreview([...drag.strokePoints]);
      }
      return;
    }

    if (drag.kind === "move" && drag.lastMovePx) {
      const dx = clampedPt[0] - drag.lastMovePx[0];
      const dy = clampedPt[1] - drag.lastMovePx[1];
      if (dx !== 0 || dy !== 0) {
        onMoveFloating(dx, dy);
        drag.lastMovePx = clampedPt;
      }
      return;
    }

    if (drag.kind === "shape" && drag.shapeStart) {
      const sTool = tool === "rect" || tool === "ellipse" ? tool : "line";
      const pts = computeShapePts(sTool, drag.shapeStart, clampedPt, e.shiftKey);
      setPreviewPixels(
        expandPoints(pts, false, dither2x2).map(([x, y]) => ({
          x,
          y,
          rgba: activeLayerKind === "rgba" ? selectedColor : "rgba(56, 189, 248, 0.75)",
        }))
      );
      return;
    }

    if (drag.kind === "paint" && pt) {
      if (tool === "ramp") return;
      const prev = drag.strokePoints[drag.strokePoints.length - 1];
      if (!prev || prev[0] !== pt[0] || prev[1] !== pt[1]) {
        const segment = prev
          ? bresenhamLine(prev[0], prev[1], pt[0], pt[1])
          : [pt];
        for (const s of segment) {
          const last = drag.strokePoints[drag.strokePoints.length - 1];
          if (!last || last[0] !== s[0] || last[1] !== s[1]) {
            drag.strokePoints.push(s);
          }
        }
        const previewColor =
          tool === "eraser"
            ? "rgba(239, 68, 68, 0.45)"
            : activeLayerKind === "rgba"
              ? selectedColor
              : "rgba(56, 189, 248, 0.7)";
        setPreviewPixels(
          expandPoints(drag.strokePoints, true, dither2x2 && tool !== "eraser").map(
            ([x, y]) => ({ x, y, rgba: previewColor })
          )
        );
      }
    }
  };

  const handlePointerUp = (e: React.PointerEvent<HTMLCanvasElement>) => {
    const drag = dragStateRef.current;
    const endPt = clientToPixelClamped(e.clientX, e.clientY);

    if (drag.kind === "marquee" && drag.shapeStart) {
      const nextMask = createSelectionMaskFromRect(
        width,
        height,
        drag.shapeStart[0],
        drag.shapeStart[1],
        endPt[0],
        endPt[1]
      );
      const mode = drag.shiftKey ? "add" : drag.altKey ? "subtract" : "replace";
      onSelectionMaskChange(mergeSelectionMasks(selectionMask, nextMask, mode));
      setMarqueePreview(null);
    } else if (drag.kind === "lasso") {
      if (drag.strokePoints.length >= 3) {
        const nextMask = createSelectionMaskFromPolygon(
          width,
          height,
          drag.strokePoints
        );
        const mode = drag.shiftKey ? "add" : drag.altKey ? "subtract" : "replace";
        onSelectionMaskChange(mergeSelectionMasks(selectionMask, nextMask, mode));
      } else {
        onSelectionMaskChange(null);
      }
      setLassoPreview(null);
    } else if (drag.kind === "shape" && drag.shapeStart) {
      const sTool = tool === "rect" || tool === "ellipse" ? tool : "line";
      const pts = computeShapePts(sTool, drag.shapeStart, endPt, e.shiftKey);
      commitPoints(pts, sTool, drag.button === 2, drag.shiftKey || drag.altKey, false);
      lastPointRef.current = endPt;
    } else if (drag.kind === "paint" && tool !== "ramp") {
      commitPoints(
        drag.strokePoints,
        tool,
        drag.button === 2,
        drag.shiftKey || drag.altKey,
        true
      );
      lastPointRef.current = drag.strokePoints[drag.strokePoints.length - 1] ?? null;
    }

    dragStateRef.current.kind = "none";
    setPreviewPixels([]);
  };

  const handleWheel = (e: React.WheelEvent<HTMLCanvasElement>) => {
    e.preventDefault();
    const container = containerRef.current;
    if (!container) return;
    const rect = container.getBoundingClientRect();
    const mx = e.clientX - rect.left;
    const my = e.clientY - rect.top;

    const dir = e.deltaY < 0 ? 1 : -1;
    const steps = [1, 2, 3, 4, 6, 8, 12, 16, 24, 32];
    const curIdx = steps.findIndex((s) => s >= zoom);
    const baseIdx = curIdx === -1 ? steps.length - 1 : curIdx;
    const nextIdx = Math.max(0, Math.min(steps.length - 1, baseIdx + dir));
    const nextZoom = steps[nextIdx];
    if (nextZoom === zoom) return;

    const artX = (mx - pan.x) / zoom;
    const artY = (my - pan.y) / zoom;
    setPan({
      x: Math.round(mx - artX * nextZoom),
      y: Math.round(my - artY * nextZoom),
    });
    onZoomChange(nextZoom);
  };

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
    () =>
      selectionMask ? computeSelectionBounds(selectionMask, width, height) : null,
    [selectionMask, width, height]
  );

  return (
    <div className="canvas-stage">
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
            <button
              type="button"
              className="btn-ghost-xs"
              onClick={onCopyFromBaseToRgba}
              title="Copy Selection from Procedural Base → Active RGBA Layer (Cmd+Shift+C)"
            >
              <Copy size={11} /> Base→RGBA
            </button>
            <button
              type="button"
              className="btn-ghost-xs"
              onClick={onFlipFloatingH}
              title="Flip Horizontal"
            >
              <FlipHorizontal size={11} /> Flip H
            </button>
            <button
              type="button"
              className="btn-ghost-xs"
              onClick={onFlipFloatingV}
              title="Flip Vertical"
            >
              <FlipVertical size={11} /> Flip V
            </button>
            <button
              type="button"
              className="btn-ghost-xs"
              onClick={onRotateFloatingCW}
              title="Rotate 90° CW"
            >
              <RotateCw size={11} /> 90°
            </button>
            {floatingSelection && (
              <button
                type="button"
                className="btn-ghost-xs"
                style={{ color: "var(--accent-emerald)" }}
                onClick={onCommitFloating}
                title="Commit selection (Enter)"
              >
                <Check size={11} /> Commit
              </button>
            )}
            <button
              type="button"
              className="btn-ghost-xs"
              onClick={onClearSelectionOrFloating}
              title="Clear selection (Esc)"
            >
              <X size={11} />
            </button>
          </div>
        )}

        <canvas
          ref={canvasRef}
          className={`pixel-canvas ${
            spaceDown ? "cursor-grab" : tool === "move" ? "cursor-move" : `cursor-${tool}`
          }`}
          onPointerDown={handlePointerDown}
          onPointerMove={handlePointerMove}
          onPointerUp={handlePointerUp}
          onPointerLeave={() => {
            setHover(null);
            if (dragStateRef.current.kind === "none") setPreviewPixels([]);
          }}
          onContextMenu={(e) => e.preventDefault()}
          onWheel={handleWheel}
        />
      </div>

      <div className="canvas-hud">
        <div className="hud-left">
          {hover ? (
            <>
              <span className="hud-coord mono">
                x:{hover.x} y:{hover.y}
              </span>
              <span className="hud-swatch" style={{ backgroundColor: hover.hex }} />
              <span className="hud-hex mono">{hover.hex}</span>
              <span className="hud-mat">
                {hover.material} T{hover.tone} · {hover.kind}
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

function ensureOffscreen(
  ref: React.MutableRefObject<HTMLCanvasElement | null>,
  width: number,
  height: number
): HTMLCanvasElement {
  let off = ref.current;
  if (!off) {
    off = document.createElement("canvas");
    ref.current = off;
  }
  if (off.width !== width || off.height !== height) {
    off.width = width;
    off.height = height;
  }
  return off;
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
