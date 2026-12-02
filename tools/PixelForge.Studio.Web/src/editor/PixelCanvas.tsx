import { useCallback, useEffect, useMemo, useRef, useState } from "react";
import type {
  AnchorInfo,
  ChannelId,
  DriftInfo,
  EditorTool,
  FaceCheckDto,
  PaletteRampDto,
  PfoTierData,
  SemanticOp,
} from "../types/studio";
import {
  bresenhamLine,
  filterPixelPerfect,
  parseHexRgba,
  readToneCell,
  toHexRgb,
  toHexRgba,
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
  baseChannelBytes: Uint8Array | null;
  channel: ChannelId;
  tierData: PfoTierData;
  activeLayerKind: "rgba" | "semantic";
  tool: EditorTool;
  brushSize: number;
  pixelPerfect: boolean;
  symmetryX: boolean;
  symmetryColumn: number;
  zoom: number;
  onZoomChange: (z: number) => void;
  showGrid: boolean;
  showFaceBoxes: boolean;
  faceCheck: FaceCheckDto | null;
  anchor: AnchorInfo | null;
  driftInfo: DriftInfo | null;
  palette: PaletteRampDto[];
  toneGrid: Uint8Array | null;
  selectedColor: string;
  selectedMaterial: string;
  selectedTone: number;
  pixelsPerMeter: number;
  lintFlags: string[];
  onPickSample: (sample: { hex: string; material?: string; tone?: number }) => void;
  onCommitRgbaBatch: (edits: { x: number; y: number; rgba: string | null }[]) => void;
  onCommitSemanticBatch: (
    edits: { x: number; y: number; op: SemanticOp | null }[],
    mode: "replace" | "delta"
  ) => void;
  onHoverChange?: (info: HoverInfo | null) => void;
  fitTrigger: number;
}

export function PixelCanvas({
  width,
  height,
  baseChannelBytes,
  channel,
  tierData,
  activeLayerKind,
  tool,
  brushSize,
  pixelPerfect,
  symmetryX,
  symmetryColumn,
  zoom,
  onZoomChange,
  showGrid,
  showFaceBoxes,
  faceCheck,
  driftInfo,
  palette,
  toneGrid,
  selectedColor,
  selectedMaterial,
  selectedTone,
  pixelsPerMeter,
  lintFlags,
  onPickSample,
  onCommitRgbaBatch,
  onCommitSemanticBatch,
  fitTrigger,
}: PixelCanvasProps) {
  const containerRef = useRef<HTMLDivElement | null>(null);
  const canvasRef = useRef<HTMLCanvasElement | null>(null);
  const offscreenRef = useRef<HTMLCanvasElement | null>(null);

  const [pan, setPan] = useState<{ x: number; y: number }>({ x: 0, y: 0 });
  const [spaceDown, setSpaceDown] = useState(false);
  const [hover, setHover] = useState<HoverInfo | null>(null);
  const [previewPixels, setPreviewPixels] = useState<{ x: number; y: number; rgba: string }[]>([]);

  const dragStateRef = useRef<{
    kind: "none" | "pan" | "paint" | "line";
    startClientX: number;
    startClientY: number;
    startPanX: number;
    startPanY: number;
    strokePoints: [number, number][];
    lineStart: [number, number] | null;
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
    lineStart: null,
    button: 0,
    shiftKey: false,
    altKey: false,
  });

  const lastPointRef = useRef<[number, number] | null>(null);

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

  // Track Spacebar for panning
  useEffect(() => {
    const onKeyDown = (e: KeyboardEvent) => {
      if (e.code === "Space" && !isTextInput(e.target)) {
        e.preventDefault();
        setSpaceDown(true);
      }
    };
    const onKeyUp = (e: KeyboardEvent) => {
      if (e.code === "Space") {
        setSpaceDown(false);
      }
    };
    window.addEventListener("keydown", onKeyDown);
    window.addEventListener("keyup", onKeyUp);
    return () => {
      window.removeEventListener("keydown", onKeyDown);
      window.removeEventListener("keyup", onKeyUp);
    };
  }, []);

  // Build composite pixel buffer for display
  const compositeBytes = useMemo(() => {
    if (!baseChannelBytes || baseChannelBytes.length < width * height * 4) {
      return null;
    }
    if (channel === "final") {
      return compositeRgbaLayers(baseChannelBytes, width, height, tierData.rgbaLayers);
    }
    const copy = new Uint8ClampedArray(baseChannelBytes.length);
    copy.set(baseChannelBytes);
    return copy;
  }, [baseChannelBytes, width, height, channel, tierData.rgbaLayers]);

  // Upload compositeBytes into offscreen native-res canvas
  useEffect(() => {
    if (!compositeBytes) return;
    let off = offscreenRef.current;
    if (!off) {
      off = document.createElement("canvas");
      offscreenRef.current = off;
    }
    if (off.width !== width || off.height !== height) {
      off.width = width;
      off.height = height;
    }
    const ctx = off.getContext("2d");
    if (!ctx) return;
    const imgData = new ImageData(
      new Uint8ClampedArray(compositeBytes),
      width,
      height
    );
    ctx.putImageData(imgData, 0, 0);
  }, [compositeBytes, width, height]);

  // Draw crisp scaled viewport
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

    // Subtle transparency checkerboard behind sprite
    ctx.fillStyle = "#121620";
    ctx.fillRect(ox, oy, artW, artH);
    const checkStep = Math.max(8, zoom * 2);
    ctx.fillStyle = "#171c28";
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

    // Crisp sprite draw
    if (offscreenRef.current && compositeBytes) {
      ctx.drawImage(offscreenRef.current, ox, oy, artW, artH);
    }

    // Live stroke/line preview pixels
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

    // FaceCheck stamp boxes overlay
    if (showFaceBoxes && faceCheck?.boxes) {
      ctx.save();
      ctx.strokeStyle = "#f472b6";
      ctx.lineWidth = 1.5;
      for (const box of faceCheck.boxes) {
        ctx.strokeRect(
          ox + box.x * zoom + 0.5,
          oy + box.y * zoom + 0.5,
          box.w * zoom - 1,
          box.h * zoom - 1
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

    // Hover pixel reticle (+ mirror reticle when Symmetry X active)
    if (hover && !spaceDown) {
      ctx.save();
      const drawCursorBox = (cx: number, cy: number, color: string) => {
        const half = Math.floor(brushSize / 2);
        const startX = cx - half;
        const startY = cy - half;
        ctx.strokeStyle = color;
        ctx.lineWidth = 1.5;
        ctx.strokeRect(
          ox + startX * zoom + 0.5,
          oy + startY * zoom + 0.5,
          brushSize * zoom - 1,
          brushSize * zoom - 1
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
    compositeBytes,
    previewPixels,
    showGrid,
    showFaceBoxes,
    faceCheck,
    symmetryX,
    symmetryColumn,
    hover,
    spaceDown,
    brushSize,
  ]);

  useEffect(() => {
    const id = requestAnimationFrame(drawViewport);
    return () => cancelAnimationFrame(id);
  }, [drawViewport]);

  // Resize observer so canvas stays crisp on layout changes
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

  const expandBrushAndSymmetry = useCallback(
    (pts: [number, number][]): [number, number][] => {
      const seen = new Set<string>();
      const out: [number, number][] = [];
      const half = Math.floor(brushSize / 2);
      const add = (x: number, y: number) => {
        if (x < 0 || y < 0 || x >= width || y >= height) return;
        const k = `${x},${y}`;
        if (!seen.has(k)) {
          seen.add(k);
          out.push([x, y]);
        }
      };

      for (const [bx, by] of pts) {
        for (let dy = 0; dy < brushSize; dy++) {
          for (let dx = 0; dx < brushSize; dx++) {
            const x = bx - half + dx;
            const y = by - half + dy;
            add(x, y);
            if (symmetryX) {
              const mx = 2 * symmetryColumn - x;
              add(mx, y);
            }
          }
        }
      }
      return out;
    },
    [brushSize, symmetryX, symmetryColumn, width, height]
  );

  const applySampleAt = useCallback(
    (px: number, py: number) => {
      const info = readPixelInfo(px, py);
      onPickSample({
        hex: info.hex,
        material: info.material !== "None" ? info.material : undefined,
        tone: info.material !== "None" ? info.tone : undefined,
      });
    },
    [readPixelInfo, onPickSample]
  );

  const applyFloodFill = useCallback(
    (startX: number, startY: number, globalReplace: boolean) => {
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
            const neighbors: [number, number][] = [
              [cx + 1, cy],
              [cx - 1, cy],
              [cx, cy + 1],
              [cx, cy - 1],
            ];
            for (const [nx, ny] of neighbors) {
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

        const finalPts = symmetryX
          ? expandBrushAndSymmetry(targetPts.map(([x, y]) => [x, y]))
          : targetPts;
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

      // RGBA layer flood fill against current composite buffer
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
      const pts = symmetryX ? expandBrushAndSymmetry(targetPts) : targetPts;
      onCommitRgbaBatch(pts.map(([x, y]) => ({ x, y, rgba: fillHex })));
    },
    [
      activeLayerKind,
      toneGrid,
      width,
      height,
      symmetryX,
      expandBrushAndSymmetry,
      onCommitSemanticBatch,
      selectedMaterial,
      selectedTone,
      compositeBytes,
      selectedColor,
      onCommitRgbaBatch,
    ]
  );

  const commitPoints = useCallback(
    (
      rawPts: [number, number][],
      effectiveTool: EditorTool,
      isSecondary: boolean,
      shiftOrAlt: boolean
    ) => {
      if (rawPts.length === 0) return;
      const pts =
        pixelPerfect && effectiveTool === "pencil" && brushSize === 1
          ? filterPixelPerfect(rawPts)
          : rawPts;
      const expanded = expandBrushAndSymmetry(pts);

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
          // Shift along MaterialSlot OKLCH ramp using toneGrid or nearest ramp match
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

      // Pencil / Line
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
      pixelPerfect,
      brushSize,
      expandBrushAndSymmetry,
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

  const handlePointerDown = (e: React.PointerEvent<HTMLCanvasElement>) => {
    const canvas = canvasRef.current;
    if (!canvas) return;
    canvas.setPointerCapture(e.pointerId);

    // Spacebar or Middle Mouse -> Pan
    if (spaceDown || e.button === 1) {
      dragStateRef.current = {
        kind: "pan",
        startClientX: e.clientX,
        startClientY: e.clientY,
        startPanX: pan.x,
        startPanY: pan.y,
        strokePoints: [],
        lineStart: null,
        button: e.button,
        shiftKey: e.shiftKey,
        altKey: e.altKey,
      };
      return;
    }

    const pt = clientToPixel(e.clientX, e.clientY);
    if (!pt) return;
    const [px, py] = pt;

    // Eyedropper or Alt+Click with Pencil/Fill/Line
    if (
      tool === "eyedropper" ||
      (e.altKey && (tool === "pencil" || tool === "fill" || tool === "line"))
    ) {
      applySampleAt(px, py);
      return;
    }

    if (tool === "fill") {
      applyFloodFill(px, py, e.shiftKey);
      lastPointRef.current = pt;
      return;
    }

    if (tool === "line") {
      dragStateRef.current = {
        kind: "line",
        startClientX: e.clientX,
        startClientY: e.clientY,
        startPanX: pan.x,
        startPanY: pan.y,
        strokePoints: [pt],
        lineStart: pt,
        button: e.button,
        shiftKey: e.shiftKey,
        altKey: e.altKey,
      };
      const previewPts = expandBrushAndSymmetry([pt]);
      setPreviewPixels(
        previewPts.map(([x, y]) => ({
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
      lineStart: pt,
      button: e.button,
      shiftKey: e.shiftKey,
      altKey: e.altKey,
    };

    if (tool === "ramp") {
      // Ramp applies per discrete stroke pass; show preview on drag, commit on pointer up or single click
      commitPoints(strokeStartPts, "ramp", e.button === 2, e.shiftKey || e.altKey);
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
      expandBrushAndSymmetry(strokeStartPts).map(([x, y]) => ({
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
    if (!pt) return;

    if (drag.kind === "line" && drag.lineStart) {
      const linePts = bresenhamLine(drag.lineStart[0], drag.lineStart[1], pt[0], pt[1]);
      setPreviewPixels(
        expandBrushAndSymmetry(linePts).map(([x, y]) => ({
          x,
          y,
          rgba: activeLayerKind === "rgba" ? selectedColor : "rgba(56, 189, 248, 0.75)",
        }))
      );
      return;
    }

    if (drag.kind === "paint") {
      if (tool === "ramp") return; // ramp shifts once per click so holding doesn't blow out to white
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
          expandBrushAndSymmetry(drag.strokePoints).map(([x, y]) => ({
            x,
            y,
            rgba: previewColor,
          }))
        );
      }
    }
  };

  const handlePointerUp = (e: React.PointerEvent<HTMLCanvasElement>) => {
    const drag = dragStateRef.current;
    if (drag.kind === "line" && drag.lineStart) {
      const endPt = clientToPixel(e.clientX, e.clientY) ?? drag.lineStart;
      const linePts = bresenhamLine(drag.lineStart[0], drag.lineStart[1], endPt[0], endPt[1]);
      commitPoints(linePts, "line", drag.button === 2, drag.shiftKey || drag.altKey);
      lastPointRef.current = endPt;
    } else if (drag.kind === "paint" && tool !== "ramp") {
      commitPoints(
        drag.strokePoints,
        tool,
        drag.button === 2,
        drag.shiftKey || drag.altKey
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

    // Trackpad pinch or standard wheel zooms cleanly in integer steps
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

  const layerCounts = useMemo(() => {
    const sem = tierData.semanticLayers.reduce((n, l) => n + l.ops.length, 0);
    const rgba = tierData.rgbaLayers.reduce((n, l) => n + l.pixels.length, 0);
    return { sem, rgba };
  }, [tierData]);

  return (
    <div className="canvas-stage">
      {driftInfo?.hasDrift && (
        <div className="drift-banner">
          <span>
            Anchor drift detected ({driftInfo.dx >= 0 ? `+${driftInfo.dx}` : driftInfo.dx}px,{" "}
            {driftInfo.dy >= 0 ? `+${driftInfo.dy}` : driftInfo.dy}px,{" "}
            {driftInfo.scaleDeltaPct.toFixed(1)}% scale)
          </span>
        </div>
      )}

      <div ref={containerRef} className="canvas-viewport">
        <canvas
          ref={canvasRef}
          className={`pixel-canvas ${spaceDown ? "cursor-grab" : `cursor-${tool}`}`}
          onPointerDown={handlePointerDown}
          onPointerMove={handlePointerMove}
          onPointerUp={handlePointerUp}
          onPointerLeave={() => {
            setHover(null);
            if (dragStateRef.current.kind === "none") {
              setPreviewPixels([]);
            }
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
              Hover canvas for pixel telemetry · Space+drag to pan · Wheel to zoom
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
          <span className={lintFlags.length > 0 ? "hud-warn" : "hud-ok"}>
            Lint {lintFlags.length}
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
  return tag === "INPUT" || tag === "TEXTAREA" || tag === "SELECT" || target.isContentEditable;
}
