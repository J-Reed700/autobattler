import { useCallback, useRef, useState } from "react";
import type { EditorTool, PaletteRampDto, SemanticOp } from "../../types/studio";
import {
  bresenhamLine,
  constrainPointSquare,
  createMagicWandMask,
  createSelectionMaskFromPolygon,
  createSelectionMaskFromRect,
  filterPixelPerfect,
  isBayerDitherPixel,
  mergeSelectionMasks,
  parseHexRgba,
  rasterizeEllipse,
  rasterizeRect,
  readToneCell,
  toHexRgb,
  toHexRgba,
  type FloatingSelection,
} from "../../utils/pixelMath";
import { findNearestPaletteMatch, shiftRampColor } from "../../utils/pfoHelpers";
import type { HoverInfo } from "./canvasOverlays";

interface UseCanvasPointerToolsArgs {
  containerRef: React.RefObject<HTMLDivElement | null>;
  canvasRef: React.RefObject<HTMLCanvasElement | null>;
  width: number;
  height: number;
  zoom: number;
  onZoomChange: (z: number) => void;
  pan: { x: number; y: number };
  setPan: React.Dispatch<React.SetStateAction<{ x: number; y: number }>>;
  spaceDown: boolean;
  readOnly: boolean;
  onReadOnlyWarn: () => void;
  tool: EditorTool;
  brushSize: number;
  pixelPerfect: boolean;
  dither2x2: boolean;
  shapeFilled: boolean;
  symmetryX: boolean;
  symmetryColumn: number;
  activeLayerKind: "rgba" | "semantic";
  activeLayerLocked: boolean;
  compositeBytes: Uint8ClampedArray | null;
  toneGrid: Uint8Array | null;
  palette: PaletteRampDto[];
  selectedColor: string;
  selectedMaterial: string;
  selectedTone: number;
  selectionMask: Uint8Array | null;
  onSelectionMaskChange: (mask: Uint8Array | null) => void;
  floatingSelection: FloatingSelection | null;
  onBeginDragFloating: () => FloatingSelection | null;
  onMoveFloating: (dx: number, dy: number) => void;
  onPickSample: (sample: { hex: string; material?: string; tone?: number }) => void;
  onCommitRgbaBatch: (edits: { x: number; y: number; rgba: string | null }[]) => void;
  onCommitSemanticBatch: (
    edits: { x: number; y: number; op: SemanticOp | null }[],
    mode: "replace" | "delta"
  ) => void;
  onLockedWarn: () => void;
}

export function useCanvasPointerTools(args: UseCanvasPointerToolsArgs) {
  const {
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
    onReadOnlyWarn,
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
  } = args;

  const [hover, setHover] = useState<HoverInfo | null>(null);
  const [previewPixels, setPreviewPixels] = useState<
    { x: number; y: number; rgba: string }[]
  >([]);
  const [marqueePreview, setMarqueePreview] = useState<
    [number, number, number, number] | null
  >(null);
  const [lassoPreview, setLassoPreview] = useState<[number, number][] | null>(null);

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

  const clientToPixel = useCallback(
    (clientX: number, clientY: number): [number, number] | null => {
      const container = containerRef.current;
      if (!container) return null;
      const rect = container.getBoundingClientRect();
      const px = Math.floor((clientX - rect.left - pan.x) / zoom);
      const py = Math.floor((clientY - rect.top - pan.y) / zoom);
      if (px < 0 || py < 0 || px >= width || py >= height) return null;
      return [px, py];
    },
    [containerRef, pan, zoom, width, height]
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
    [containerRef, pan, zoom, width, height]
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
      if (readOnly) {
        onReadOnlyWarn();
        return;
      }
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
      readOnly,
      onReadOnlyWarn,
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
      if (readOnly) {
        onReadOnlyWarn();
        return;
      }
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
      readOnly,
      onReadOnlyWarn,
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

    if (readOnly) {
      onReadOnlyWarn();
      return;
    }

    if (tool === "wand") {
      if (!compositeBytes) return;
      const nextMask = createMagicWandMask(compositeBytes, width, height, px, py);
      const mode = e.shiftKey ? "add" : e.altKey ? "subtract" : "replace";
      onSelectionMaskChange(mergeSelectionMasks(selectionMask, nextMask, mode));
      return;
    }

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

    if (tool === "fill") {
      applyFloodFill(px, py, e.shiftKey);
      lastPointRef.current = pt;
      return;
    }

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
        const segment = prev ? bresenhamLine(prev[0], prev[1], pt[0], pt[1]) : [pt];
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
        const nextMask = createSelectionMaskFromPolygon(width, height, drag.strokePoints);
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

  return {
    hover,
    setHover,
    previewPixels,
    setPreviewPixels,
    marqueePreview,
    lassoPreview,
    isDraggingIdle: () => dragStateRef.current.kind === "none",
    handlePointerDown,
    handlePointerMove,
    handlePointerUp,
    handleWheel,
  };
}
