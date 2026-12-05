import { useCallback, useEffect, useRef, useState } from "react";
import type {
  PfoDocument,
  PfoTierData,
  PfoTierKey,
  RgbaPixel,
  SemanticOp,
} from "../../types/studio";
import {
  computeSelectionBounds,
  flipFloatingHorizontal,
  flipFloatingVertical,
  rotateFloating90CW,
  selectionMaskHasPixels,
  toHexRgba,
  type FloatingSelection,
} from "../../utils/pixelMath";
import {
  requireTierData,
  resolveActiveLayer,
  upsertRgbaPixel,
  upsertSemanticOp,
} from "../../utils/pfoHelpers";

interface UsePixelSelectionArgs {
  unitId: string;
  activeTierKey: PfoTierKey;
  canvasWidth: number;
  canvasHeight: number;
  currentTierData: PfoTierData;
  activeLayerKind: "rgba" | "semantic";
  activeLayerId: string;
  activeLayerLocked: boolean;
  readOnly: boolean;
  finalBaseBytes: Uint8Array | null;
  mutatePfo: (updater: (doc: PfoDocument) => PfoDocument) => void;
  onToast: (kind: "success" | "error" | "info", text: string) => void;
}

export function usePixelSelection({
  unitId,
  activeTierKey,
  canvasWidth,
  canvasHeight,
  currentTierData,
  activeLayerKind,
  activeLayerId,
  activeLayerLocked,
  readOnly,
  finalBaseBytes,
  mutatePfo,
  onToast,
}: UsePixelSelectionArgs) {
  const [selectionMask, setSelectionMask] = useState<Uint8Array | null>(null);
  const [floatingSelection, setFloatingSelection] =
    useState<FloatingSelection | null>(null);
  const clipboardRef = useRef<FloatingSelection | null>(null);

  useEffect(() => {
    setSelectionMask(null);
    setFloatingSelection(null);
  }, [unitId, activeTierKey]);

  const liftSelectionFromActiveLayer =
    useCallback((): FloatingSelection | null => {
      if (readOnly || activeLayerLocked) return null;
      if (floatingSelection) return floatingSelection;
      if (!selectionMask || !selectionMaskHasPixels(selectionMask)) return null;
      const bounds = computeSelectionBounds(
        selectionMask,
        canvasWidth,
        canvasHeight
      );
      if (!bounds) return null;
      const [bx, by, bw, bh] = bounds;

      const resolved = resolveActiveLayer(currentTierData, {
        kind: activeLayerKind,
        id: activeLayerId,
      });

      const rgbaPixels: RgbaPixel[] = [];
      const semanticOps: SemanticOp[] = [];
      const clearedCoords = new Set<string>();

      if (resolved.kind === "rgba") {
        for (const p of resolved.layer.pixels) {
          if (
            p.x >= 0 &&
            p.x < canvasWidth &&
            p.y >= 0 &&
            p.y < canvasHeight &&
            selectionMask[p.y * canvasWidth + p.x]
          ) {
            rgbaPixels.push({ x: p.x - bx, y: p.y - by, rgba: p.rgba });
            clearedCoords.add(`${p.x},${p.y}`);
          }
        }
      } else {
        for (const o of resolved.layer.ops) {
          if (
            o.x >= 0 &&
            o.x < canvasWidth &&
            o.y >= 0 &&
            o.y < canvasHeight &&
            selectionMask[o.y * canvasWidth + o.x]
          ) {
            semanticOps.push({ ...o, x: o.x - bx, y: o.y - by });
            clearedCoords.add(`${o.x},${o.y}`);
          }
        }
      }

      if (rgbaPixels.length === 0 && semanticOps.length === 0) return null;

      const nextFloat: FloatingSelection = {
        kind: resolved.kind,
        width: bw,
        height: bh,
        offsetX: bx,
        offsetY: by,
        rgbaPixels,
        semanticOps,
      };

      mutatePfo((doc) => {
        const td = requireTierData(doc, activeTierKey);
        const r = resolveActiveLayer(td, {
          kind: activeLayerKind,
          id: activeLayerId,
        });
        if (r.kind === "rgba") {
          td.rgbaLayers[r.index] = {
            ...r.layer,
            pixels: r.layer.pixels.filter(
              (p) => !clearedCoords.has(`${p.x},${p.y}`)
            ),
          };
        } else {
          td.semanticLayers[r.index] = {
            ...r.layer,
            ops: r.layer.ops.filter((o) => !clearedCoords.has(`${o.x},${o.y}`)),
          };
        }
        return doc;
      });

      setFloatingSelection(nextFloat);
      setSelectionMask(null);
      return nextFloat;
    }, [
      readOnly,
      activeLayerLocked,
      floatingSelection,
      selectionMask,
      canvasWidth,
      canvasHeight,
      currentTierData,
      activeLayerKind,
      activeLayerId,
      mutatePfo,
      activeTierKey,
    ]);

  const commitFloatingSelection = useCallback(() => {
    if (!floatingSelection || readOnly) return;
    const sel = floatingSelection;
    mutatePfo((doc) => {
      const td = requireTierData(doc, activeTierKey);
      const resolved = resolveActiveLayer(td, {
        kind: activeLayerKind,
        id: activeLayerId,
      });
      if (resolved.layer.locked) return doc;
      if (resolved.kind === "rgba" && sel.kind === "rgba") {
        let pixels = resolved.layer.pixels;
        for (const p of sel.rgbaPixels) {
          const tx = p.x + sel.offsetX;
          const ty = p.y + sel.offsetY;
          if (tx >= 0 && tx < canvasWidth && ty >= 0 && ty < canvasHeight) {
            pixels = upsertRgbaPixel(pixels, tx, ty, p.rgba);
          }
        }
        td.rgbaLayers[resolved.index] = { ...resolved.layer, pixels };
      } else if (resolved.kind === "semantic" && sel.kind === "semantic") {
        let ops = resolved.layer.ops;
        for (const o of sel.semanticOps) {
          const tx = o.x + sel.offsetX;
          const ty = o.y + sel.offsetY;
          if (tx >= 0 && tx < canvasWidth && ty >= 0 && ty < canvasHeight) {
            ops = upsertSemanticOp(ops, { ...o, x: tx, y: ty }, tx, ty);
          }
        }
        td.semanticLayers[resolved.index] = { ...resolved.layer, ops };
      }
      return doc;
    });
    setFloatingSelection(null);
  }, [
    floatingSelection,
    readOnly,
    mutatePfo,
    activeTierKey,
    activeLayerKind,
    activeLayerId,
    canvasWidth,
    canvasHeight,
  ]);

  const copyFromBaseToRgba = useCallback(() => {
    if (readOnly || !finalBaseBytes || !selectionMask) return;
    if (!selectionMaskHasPixels(selectionMask)) return;
    const bounds = computeSelectionBounds(
      selectionMask,
      canvasWidth,
      canvasHeight
    );
    if (!bounds) return;
    const [bx, by, bw, bh] = bounds;
    const pixels: RgbaPixel[] = [];
    for (let y = by; y < by + bh; y++) {
      for (let x = bx; x < bx + bw; x++) {
        if (!selectionMask[y * canvasWidth + x]) continue;
        const idx = (y * canvasWidth + x) * 4;
        const a = finalBaseBytes[idx + 3];
        if (a === 0) continue;
        pixels.push({
          x: x - bx,
          y: y - by,
          rgba: toHexRgba(
            finalBaseBytes[idx],
            finalBaseBytes[idx + 1],
            finalBaseBytes[idx + 2],
            a
          ),
        });
      }
    }
    if (pixels.length === 0) {
      onToast("info", "Selection on procedural base is empty");
      return;
    }
    setFloatingSelection({
      kind: "rgba",
      width: bw,
      height: bh,
      offsetX: bx,
      offsetY: by,
      rgbaPixels: pixels,
      semanticOps: [],
    });
    setSelectionMask(null);
  }, [readOnly, finalBaseBytes, selectionMask, canvasWidth, canvasHeight, onToast]);

  const copySelectionToClipboard = useCallback(() => {
    if (floatingSelection) {
      clipboardRef.current = {
        ...floatingSelection,
        rgbaPixels: floatingSelection.rgbaPixels.map((p) => ({ ...p })),
        semanticOps: floatingSelection.semanticOps.map((o) => ({ ...o })),
      };
      onToast("info", "Copied floating selection");
      return;
    }
    if (!selectionMask || !selectionMaskHasPixels(selectionMask)) return;
    const bounds = computeSelectionBounds(
      selectionMask,
      canvasWidth,
      canvasHeight
    );
    if (!bounds) return;
    const [bx, by, bw, bh] = bounds;
    const resolved = resolveActiveLayer(currentTierData, {
      kind: activeLayerKind,
      id: activeLayerId,
    });
    const rgbaPixels: RgbaPixel[] = [];
    const semanticOps: SemanticOp[] = [];
    if (resolved.kind === "rgba") {
      for (const p of resolved.layer.pixels) {
        if (
          p.x >= 0 &&
          p.x < canvasWidth &&
          p.y >= 0 &&
          p.y < canvasHeight &&
          selectionMask[p.y * canvasWidth + p.x]
        ) {
          rgbaPixels.push({ x: p.x - bx, y: p.y - by, rgba: p.rgba });
        }
      }
    } else {
      for (const o of resolved.layer.ops) {
        if (
          o.x >= 0 &&
          o.x < canvasWidth &&
          o.y >= 0 &&
          o.y < canvasHeight &&
          selectionMask[o.y * canvasWidth + o.x]
        ) {
          semanticOps.push({ ...o, x: o.x - bx, y: o.y - by });
        }
      }
    }
    clipboardRef.current = {
      kind: resolved.kind,
      width: bw,
      height: bh,
      offsetX: bx,
      offsetY: by,
      rgbaPixels,
      semanticOps,
    };
    onToast("info", "Copied selection");
  }, [
    floatingSelection,
    selectionMask,
    canvasWidth,
    canvasHeight,
    currentTierData,
    activeLayerKind,
    activeLayerId,
    onToast,
  ]);

  const pasteFromClipboard = useCallback(() => {
    if (readOnly) return;
    const clip = clipboardRef.current;
    if (!clip) return;
    setFloatingSelection({
      ...clip,
      rgbaPixels: clip.rgbaPixels.map((p) => ({ ...p })),
      semanticOps: clip.semanticOps.map((o) => ({ ...o })),
    });
    setSelectionMask(null);
  }, [readOnly]);

  const deleteSelectionPixels = useCallback(() => {
    if (readOnly || activeLayerLocked) return;
    if (floatingSelection) {
      setFloatingSelection(null);
      return;
    }
    if (!selectionMask || !selectionMaskHasPixels(selectionMask)) return;
    mutatePfo((doc) => {
      const td = requireTierData(doc, activeTierKey);
      const r = resolveActiveLayer(td, {
        kind: activeLayerKind,
        id: activeLayerId,
      });
      if (r.kind === "rgba") {
        td.rgbaLayers[r.index] = {
          ...r.layer,
          pixels: r.layer.pixels.filter(
            (p) =>
              !(
                p.x >= 0 &&
                p.x < canvasWidth &&
                p.y >= 0 &&
                p.y < canvasHeight &&
                selectionMask[p.y * canvasWidth + p.x]
              )
          ),
        };
      } else {
        td.semanticLayers[r.index] = {
          ...r.layer,
          ops: r.layer.ops.filter(
            (o) =>
              !(
                o.x >= 0 &&
                o.x < canvasWidth &&
                o.y >= 0 &&
                o.y < canvasHeight &&
                selectionMask[o.y * canvasWidth + o.x]
              )
          ),
        };
      }
      return doc;
    });
  }, [
    readOnly,
    activeLayerLocked,
    floatingSelection,
    selectionMask,
    mutatePfo,
    activeTierKey,
    activeLayerKind,
    activeLayerId,
    canvasWidth,
    canvasHeight,
  ]);

  return {
    selectionMask,
    setSelectionMask,
    floatingSelection,
    liftSelectionFromActiveLayer,
    commitFloatingSelection,
    moveFloating: (dx: number, dy: number) =>
      setFloatingSelection((f) =>
        f ? { ...f, offsetX: f.offsetX + dx, offsetY: f.offsetY + dy } : f
      ),
    flipFloatingH: () =>
      setFloatingSelection((f) => (f ? flipFloatingHorizontal(f) : f)),
    flipFloatingV: () =>
      setFloatingSelection((f) => (f ? flipFloatingVertical(f) : f)),
    rotateFloatingCW: () =>
      setFloatingSelection((f) => (f ? rotateFloating90CW(f) : f)),
    clearSelectionOrFloating: () => {
      setSelectionMask(null);
      setFloatingSelection(null);
    },
    copyFromBaseToRgba,
    copySelectionToClipboard,
    pasteFromClipboard,
    deleteSelectionPixels,
  };
}
