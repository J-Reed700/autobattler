import { useCallback, useEffect, useMemo, useRef, useState } from "react";
import { studioApi } from "../api/client";
import type {
  AssetSummary,
  ChannelId,
  EditorTool,
  OnionSkinSource,
  PfoDocument,
  ProceduralTweaks,
  RenderResponse,
  RgbaPixel,
  SemanticOp,
  TierId,
  WorkspacePreferences,
} from "../types/studio";
import {
  computeSelectionBounds,
  decodeToneGrid,
  flipFloatingHorizontal,
  flipFloatingVertical,
  rotateFloating90CW,
  selectionMaskHasPixels,
  toHexRgba,
  type FloatingSelection,
} from "../utils/pixelMath";
import {
  clonePfo,
  compositeRgbaLayers,
  createEmptyPfoDocument,
  getTierData,
  mergeRgbaLayers,
  mergeSemanticLayers,
  nextUniqueLayerId,
  normalizePfoDocument,
  resolveActiveLayer,
  upsertRgbaPixel,
  upsertSemanticOp,
  type ActiveLayerRef,
} from "../utils/pfoHelpers";
import { AssetBrowser } from "./AssetBrowser";
import { EditorTopBar, ToolRail } from "./EditorToolbar";
import { PixelCanvas } from "./PixelCanvas";
import { RightInspector, type TierPreviewBuffer } from "./RightInspector";

interface StudioEditorWorkspaceProps {
  active: boolean;
  assets: AssetSummary[];
  assetsLoading: boolean;
  assetsError: string | null;
  onRetryAssets: () => void;
  selectedUnitId: string;
  selectedTier: TierId;
  onSelectUnitId: (unitId: string) => void;
  onSelectTier: (tier: TierId) => void;
  onOverrideSaved: (unitId: string, hasOverride: boolean) => void;
  onToast: (kind: "info" | "success" | "error", text: string) => void;
  reloadTrigger: number;
}

const MAX_HISTORY = 200;
const PREFS_KEY = "pixelforge.studio.prefs.v1";

function loadPreferences(): WorkspacePreferences {
  try {
    const raw = localStorage.getItem(PREFS_KEY);
    if (raw) {
      const parsed = JSON.parse(raw) as Partial<WorkspacePreferences>;
      return {
        gridOverride: parsed.gridOverride ?? null,
        pixelPerfect: parsed.pixelPerfect ?? true,
        symmetryX: parsed.symmetryX ?? false,
        checkerboard: parsed.checkerboard ?? true,
        dither2x2: parsed.dither2x2 ?? false,
        channelOpacity: parsed.channelOpacity ?? 0.85,
      };
    }
  } catch {
    // Ignore storage errors
  }
  return {
    gridOverride: null,
    pixelPerfect: true,
    symmetryX: false,
    checkerboard: true,
    dither2x2: false,
    channelOpacity: 0.85,
  };
}

export function StudioEditorWorkspace({
  active,
  assets,
  assetsLoading,
  assetsError,
  onRetryAssets,
  selectedUnitId,
  selectedTier,
  onSelectUnitId,
  onSelectTier,
  onOverrideSaved,
  onToast,
  reloadTrigger,
}: StudioEditorWorkspaceProps) {
  const [prefs, setPrefs] = useState<WorkspacePreferences>(loadPreferences);
  const [pfoDoc, setPfoDoc] = useState<PfoDocument | null>(null);
  const [undoStack, setUndoStack] = useState<PfoDocument[]>([]);
  const [redoStack, setRedoStack] = useState<PfoDocument[]>([]);
  const [dirty, setDirty] = useState(false);
  const [saving, setSaving] = useState(false);
  const [aligning, setAligning] = useState(false);

  const [tool, setTool] = useState<EditorTool>("pencil");
  const [brushSize, setBrushSize] = useState(1);
  const [shapeFilled, setShapeFilled] = useState(false);
  const [zoom, setZoom] = useState(4);
  const [showFaceBoxes, setShowFaceBoxes] = useState(false);
  const [showLintOverlay, setShowLintOverlay] = useState(false);
  const [channel, setChannel] = useState<ChannelId>("final");
  const [activeLayerRef, setActiveLayerRef] = useState<ActiveLayerRef>({
    kind: "rgba",
    id: "rgba-1",
  });
  const [fitTrigger, setFitTrigger] = useState(0);

  const [onionSource, setOnionSource] = useState<OnionSkinSource>("none");
  const [onionOpacity, setOnionOpacity] = useState(0.35);

  const [selectedMaterial, setSelectedMaterial] = useState("Armor");
  const [selectedTone, setSelectedTone] = useState(2);
  const [selectedColor, setSelectedColor] = useState("#7fa8d8ff");

  const [tweaks, setTweaks] = useState<ProceduralTweaks>({
    extraYawDeg: 0,
    posePhase: 0.3,
    lightMood: "Portrait",
    paletteOverrides: {},
  });

  const [renderMeta, setRenderMeta] = useState<RenderResponse | null>(null);
  const [rendering, setRendering] = useState(false);
  const [finalBaseBytes, setFinalBaseBytes] = useState<Uint8Array | null>(null);
  const [pureBaseBytes, setPureBaseBytes] = useState<Uint8Array | null>(null);
  const [overlayChannelBytes, setOverlayChannelBytes] = useState<Uint8Array | null>(null);
  const [boardPreview, setBoardPreview] = useState<TierPreviewBuffer | null>(null);
  const [tierPreviews, setTierPreviews] = useState<Partial<Record<TierId, TierPreviewBuffer>>>({});

  const [selectionMask, setSelectionMask] = useState<Uint8Array | null>(null);
  const [floatingSelection, setFloatingSelection] = useState<FloatingSelection | null>(null);
  const clipboardRef = useRef<FloatingSelection | null>(null);

  const renderSeqRef = useRef(0);
  const semDebounceRef = useRef<number | null>(null);

  // Persist workspace preferences
  useEffect(() => {
    try {
      localStorage.setItem(PREFS_KEY, JSON.stringify(prefs));
    } catch {
      // Ignore storage errors
    }
  }, [prefs]);

  const selectedAsset = useMemo(
    () => assets.find((a) => a.unitId === selectedUnitId) ?? assets[0] ?? null,
    [assets, selectedUnitId]
  );

  useEffect(() => {
    if (!selectedUnitId && assets.length > 0) {
      onSelectUnitId(assets[0].unitId);
    }
  }, [assets, selectedUnitId, onSelectUnitId]);

  const showGrid = prefs.gridOverride !== null ? prefs.gridOverride : zoom >= 4;

  const buildServerDraft = useCallback((doc: PfoDocument | null): PfoDocument | undefined => {
    if (!doc) return undefined;
    const copy = clonePfo(doc);
    for (const k of ["standard", "elite", "champion", "board_96"] as const) {
      const t = copy.tiers[k];
      if (t) t.rgbaLayers = [];
    }
    return copy;
  }, []);

  const fetchOverlayChannel = useCallback(
    async (frameId: string, ch: ChannelId, expectedSeq: number) => {
      if (ch === "final") {
        setOverlayChannelBytes(null);
        return;
      }
      try {
        const res = await studioApi.fetchChannelBytes(frameId, ch);
        if (renderSeqRef.current !== expectedSeq) return;
        setOverlayChannelBytes(res.bytes);
      } catch (err) {
        if (renderSeqRef.current === expectedSeq) {
          onToast("error", err instanceof Error ? err.message : "Channel fetch failed");
        }
      }
    },
    [onToast]
  );

  const renderTier = useCallback(
    async (
      asset: AssetSummary,
      tier: TierId,
      doc: PfoDocument | null,
      procTweaks: ProceduralTweaks,
      requestedChannel: ChannelId
    ) => {
      const seq = ++renderSeqRef.current;
      setRendering(true);
      try {
        const res = await studioApi.renderFrame({
          assetKind: asset.assetKind || "unitforge",
          unitId: asset.unitId,
          spec: asset.spec,
          tier,
          size: 150,
          includeBoard: true,
          proceduralTweaks: procTweaks,
          overrideDraft: buildServerDraft(doc),
        });
        if (renderSeqRef.current !== seq) return;

        setRenderMeta(res);

        if (res.palette.length > 0) {
          const hasMat = res.palette.some((p) => p.material === selectedMaterial);
          if (!hasMat) {
            const first = res.palette[0];
            const mid = Math.min(2, first.colors.length - 1);
            setSelectedMaterial(first.material);
            setSelectedTone(mid);
            if (first.colors[mid]) {
              setSelectedColor(`${first.colors[mid].replace(/^#/, "#")}ff`.slice(0, 9));
            }
          }
        }

        const finalPromise = studioApi.fetchChannelBytes(res.frameId, "final");
        const basePromise = studioApi.fetchChannelBytes(res.frameId, "base");
        const overlayPromise =
          requestedChannel === "final"
            ? Promise.resolve(null)
            : studioApi.fetchChannelBytes(res.frameId, requestedChannel);
        const boardPromise = res.boardFrameId
          ? studioApi.fetchChannelBytes(res.boardFrameId, "final")
          : Promise.resolve(null);

        const [finalBuf, baseBuf, overlayBuf, boardBuf] = await Promise.all([
          finalPromise,
          basePromise,
          overlayPromise,
          boardPromise,
        ]);
        if (renderSeqRef.current !== seq) return;

        setFinalBaseBytes(finalBuf.bytes);
        setPureBaseBytes(baseBuf.bytes);
        setOverlayChannelBytes(overlayBuf ? overlayBuf.bytes : null);
        setTierPreviews((prev) => ({
          ...prev,
          [tier]: {
            bytes: finalBuf.bytes,
            width: finalBuf.width || res.width,
            height: finalBuf.height || res.height,
          },
        }));
        if (boardBuf) {
          setBoardPreview({
            bytes: boardBuf.bytes,
            width: boardBuf.width || res.boardWidth || 96,
            height: boardBuf.height || res.boardHeight || 96,
          });
        }
      } catch (err) {
        if (renderSeqRef.current === seq) {
          onToast(
            "error",
            err instanceof Error ? err.message : `Render failed for ${asset.unitId}`
          );
        }
      } finally {
        if (renderSeqRef.current === seq) setRendering(false);
      }
    },
    [buildServerDraft, onToast, selectedMaterial]
  );

  // Load unit on selection or reload
  useEffect(() => {
    if (!selectedAsset) return;
    let cancelled = false;

    const loadUnit = async () => {
      setUndoStack([]);
      setRedoStack([]);
      setDirty(false);
      setSelectionMask(null);
      setFloatingSelection(null);
      setTierPreviews({});
      setBoardPreview(null);

      let loadedDoc: PfoDocument;
      try {
        const raw = await studioApi.getOverride(selectedAsset.unitId);
        loadedDoc = normalizePfoDocument(
          raw,
          selectedAsset.unitId,
          selectedAsset.spec,
          selectedAsset.assetKind
        );
      } catch {
        loadedDoc = createEmptyPfoDocument(
          selectedAsset.unitId,
          selectedAsset.spec,
          selectedAsset.assetKind
        );
      }
      if (cancelled) return;

      const nextTweaks: ProceduralTweaks = {
        extraYawDeg: loadedDoc.proceduralTweaks?.extraYawDeg ?? 0,
        posePhase: loadedDoc.proceduralTweaks?.posePhase ?? 0.3,
        lightMood: loadedDoc.proceduralTweaks?.lightMood ?? "Portrait",
        paletteOverrides: loadedDoc.proceduralTweaks?.paletteOverrides ?? {},
      };
      setTweaks(nextTweaks);
      setPfoDoc(loadedDoc);
      const tData = getTierData(loadedDoc, selectedTier);
      setActiveLayerRef({
        kind: "rgba",
        id: tData.rgbaLayers[0]?.id ?? "rgba-1",
      });
      setFitTrigger((n) => n + 1);

      await renderTier(selectedAsset, selectedTier, loadedDoc, nextTweaks, channel);

      const otherTiers = (["standard", "elite", "champion"] as TierId[]).filter(
        (t) => t !== selectedTier
      );
      for (const t of otherTiers) {
        if (cancelled) return;
        try {
          const r = await studioApi.renderFrame({
            assetKind: selectedAsset.assetKind || "unitforge",
            unitId: selectedAsset.unitId,
            spec: selectedAsset.spec,
            tier: t,
            size: 150,
            includeBoard: false,
            proceduralTweaks: nextTweaks,
            overrideDraft: buildServerDraft(loadedDoc),
          });
          if (cancelled) return;
          const buf = await studioApi.fetchChannelBytes(r.frameId, "final");
          if (cancelled) return;
          setTierPreviews((prev) => ({
            ...prev,
            [t]: { bytes: buf.bytes, width: buf.width || r.width, height: buf.height || r.height },
          }));
        } catch {
          // Ignore non-fatal background thumbnail miss
        }
      }
    };

    void loadUnit();
    return () => {
      cancelled = true;
    };
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [selectedAsset?.unitId, reloadTrigger]);

  // Re-render on tier switch
  const prevTierRef = useRef<TierId>(selectedTier);
  useEffect(() => {
    if (prevTierRef.current === selectedTier) return;
    prevTierRef.current = selectedTier;
    setSelectionMask(null);
    setFloatingSelection(null);
    if (selectedAsset && pfoDoc) {
      const tData = getTierData(pfoDoc, selectedTier);
      setActiveLayerRef({
        kind: "rgba",
        id: tData.rgbaLayers[0]?.id ?? "rgba-1",
      });
      void renderTier(selectedAsset, selectedTier, pfoDoc, tweaks, channel);
    }
  }, [selectedTier, selectedAsset, pfoDoc, tweaks, channel, renderTier]);

  const handleChannelChange = useCallback(
    (nextCh: ChannelId) => {
      setChannel(nextCh);
      if (renderMeta?.frameId) {
        void fetchOverlayChannel(renderMeta.frameId, nextCh, renderSeqRef.current);
      }
    },
    [renderMeta?.frameId, fetchOverlayChannel]
  );

  const scheduleSemanticRender = useCallback(
    (nextDoc: PfoDocument, nextTweaks: ProceduralTweaks) => {
      if (!selectedAsset) return;
      if (semDebounceRef.current !== null) {
        window.clearTimeout(semDebounceRef.current);
      }
      semDebounceRef.current = window.setTimeout(() => {
        semDebounceRef.current = null;
        void renderTier(selectedAsset, selectedTier, nextDoc, nextTweaks, channel);
      }, 110);
    },
    [selectedAsset, selectedTier, channel, renderTier]
  );

  const mutatePfo = useCallback(
    (mutator: (draft: PfoDocument) => void, triggerSemanticRender = false) => {
      setPfoDoc((prev) => {
        if (!prev) return prev;
        setUndoStack((u) => [...u.slice(-(MAX_HISTORY - 1)), clonePfo(prev)]);
        setRedoStack([]);
        const next = clonePfo(prev);
        mutator(next);
        next.updatedAt = new Date().toISOString();
        setDirty(true);
        if (triggerSemanticRender) {
          scheduleSemanticRender(next, tweaks);
        }
        return next;
      });
    },
    [scheduleSemanticRender, tweaks]
  );

  const handleUndo = useCallback(() => {
    if (undoStack.length === 0 || !pfoDoc) return;
    const prevDoc = undoStack[undoStack.length - 1];
    setUndoStack((u) => u.slice(0, -1));
    setRedoStack((r) => [...r, clonePfo(pfoDoc)]);
    setPfoDoc(prevDoc);
    setDirty(true);
    scheduleSemanticRender(prevDoc, tweaks);
  }, [undoStack, pfoDoc, scheduleSemanticRender, tweaks]);

  const handleRedo = useCallback(() => {
    if (redoStack.length === 0 || !pfoDoc) return;
    const nextDoc = redoStack[redoStack.length - 1];
    setRedoStack((r) => r.slice(0, -1));
    setUndoStack((u) => [...u, clonePfo(pfoDoc)]);
    setPfoDoc(nextDoc);
    setDirty(true);
    scheduleSemanticRender(nextDoc, tweaks);
  }, [redoStack, pfoDoc, scheduleSemanticRender, tweaks]);

  const handleSave = useCallback(async () => {
    if (!pfoDoc || !selectedAsset) return;
    setSaving(true);
    try {
      const toSave = clonePfo(pfoDoc);
      toSave.updatedAt = new Date().toISOString();
      toSave.proceduralTweaks = tweaks;
      if (renderMeta?.anchor && toSave.tiers[selectedTier]) {
        toSave.tiers[selectedTier]!.anchor = renderMeta.anchor;
      }
      const saved = await studioApi.saveOverride(selectedAsset.unitId, toSave);
      setPfoDoc(
        normalizePfoDocument(
          saved,
          selectedAsset.unitId,
          selectedAsset.spec,
          selectedAsset.assetKind
        )
      );
      setDirty(false);
      onOverrideSaved(selectedAsset.unitId, true);
      onToast("success", `Saved art/unitforge/overrides/${selectedAsset.unitId}.pfo.json`);
    } catch (err) {
      onToast("error", err instanceof Error ? err.message : "Failed to save .pfo.json");
    } finally {
      setSaving(false);
    }
  }, [pfoDoc, selectedAsset, tweaks, renderMeta, selectedTier, onOverrideSaved, onToast]);

  const handleAutoAlign = useCallback(async () => {
    if (!selectedAsset || !renderMeta?.driftInfo?.hasDrift) return;
    setAligning(true);
    try {
      const aligned = await studioApi.alignOverride(selectedAsset.unitId, {
        tier: selectedTier,
        dx: renderMeta.driftInfo.dx,
        dy: renderMeta.driftInfo.dy,
        newAnchor: renderMeta.anchor,
      });
      const norm = normalizePfoDocument(
        aligned,
        selectedAsset.unitId,
        selectedAsset.spec,
        selectedAsset.assetKind
      );
      setPfoDoc(norm);
      setDirty(false);
      onToast(
        "success",
        `Aligned ${selectedTier} overrides (${renderMeta.driftInfo.dx}, ${renderMeta.driftInfo.dy})`
      );
      await renderTier(selectedAsset, selectedTier, norm, tweaks, channel);
    } catch (err) {
      onToast("error", err instanceof Error ? err.message : "Auto-align failed");
    } finally {
      setAligning(false);
    }
  }, [selectedAsset, renderMeta, selectedTier, onToast, renderTier, tweaks, channel]);

  const currentTierData = useMemo(
    () =>
      pfoDoc
        ? getTierData(pfoDoc, selectedTier)
        : createEmptyPfoDocument("unit", "").tiers.standard!,
    [pfoDoc, selectedTier]
  );

  const resolvedLayer = useMemo(
    () => resolveActiveLayer(currentTierData, activeLayerRef),
    [currentTierData, activeLayerRef]
  );

  const canvasWidth = renderMeta?.width || 150;
  const canvasHeight = renderMeta?.height || 150;

  const toneGrid = useMemo(
    () =>
      decodeToneGrid(
        renderMeta?.toneGridBase64 ?? null,
        canvasWidth,
        canvasHeight
      ),
    [renderMeta?.toneGridBase64, canvasWidth, canvasHeight]
  );

  const symmetryColumn = useMemo(() => {
    const fc = renderMeta?.anchor?.faceCenterPx;
    if (fc && fc.length >= 1) return Math.round(fc[0]);
    return Math.floor(canvasWidth / 2);
  }, [renderMeta?.anchor?.faceCenterPx, canvasWidth]);

  const onionBytes = useMemo(() => {
    if (onionSource === "none") return null;
    if (onionSource === "base") return pureBaseBytes;
    return tierPreviews[onionSource]?.bytes ?? null;
  }, [onionSource, pureBaseBytes, tierPreviews]);

  // Selection & Floating Helpers
  const liftSelectionFromActiveLayer = useCallback((): FloatingSelection | null => {
    if (!selectionMask || !selectionMaskHasPixels(selectionMask)) return null;
    if (resolvedLayer.layer.locked) {
      onToast("error", "Active layer is locked");
      return null;
    }
    const bounds = computeSelectionBounds(selectionMask, canvasWidth, canvasHeight);
    if (!bounds) return null;
    const [bx, by, bw, bh] = bounds;

    if (resolvedLayer.kind === "rgba") {
      const lifted: RgbaPixel[] = [];
      const remain: RgbaPixel[] = [];
      for (const p of resolvedLayer.layer.pixels) {
        if (
          p.x >= 0 &&
          p.y >= 0 &&
          p.x < canvasWidth &&
          p.y < canvasHeight &&
          selectionMask[p.y * canvasWidth + p.x]
        ) {
          lifted.push({ x: p.x - bx, y: p.y - by, rgba: p.rgba });
        } else {
          remain.push(p);
        }
      }
      if (lifted.length === 0) return null;
      mutatePfo((draft) => {
        const tier = getTierData(draft, selectedTier);
        draft.tiers[selectedTier] = tier;
        const target = tier.rgbaLayers.find((l) => l.id === resolvedLayer.layer.id);
        if (target) target.pixels = remain;
      }, false);
      const floatSel: FloatingSelection = {
        kind: "rgba",
        width: bw,
        height: bh,
        offsetX: bx,
        offsetY: by,
        rgbaPixels: lifted,
        semanticOps: [],
      };
      setFloatingSelection(floatSel);
      return floatSel;
    } else {
      const lifted: SemanticOp[] = [];
      const remain: SemanticOp[] = [];
      for (const o of resolvedLayer.layer.ops) {
        if (
          o.x >= 0 &&
          o.y >= 0 &&
          o.x < canvasWidth &&
          o.y < canvasHeight &&
          selectionMask[o.y * canvasWidth + o.x]
        ) {
          lifted.push({ ...o, x: o.x - bx, y: o.y - by });
        } else {
          remain.push(o);
        }
      }
      if (lifted.length === 0) return null;
      mutatePfo((draft) => {
        const tier = getTierData(draft, selectedTier);
        draft.tiers[selectedTier] = tier;
        const target = tier.semanticLayers.find((l) => l.id === resolvedLayer.layer.id);
        if (target) target.ops = remain;
      }, true);
      const floatSel: FloatingSelection = {
        kind: "semantic",
        width: bw,
        height: bh,
        offsetX: bx,
        offsetY: by,
        rgbaPixels: [],
        semanticOps: lifted,
      };
      setFloatingSelection(floatSel);
      return floatSel;
    }
  }, [
    selectionMask,
    resolvedLayer,
    canvasWidth,
    canvasHeight,
    mutatePfo,
    selectedTier,
    onToast,
  ]);

  const commitFloatingSelection = useCallback(() => {
    if (!floatingSelection) return;
    if (floatingSelection.kind === "rgba") {
      mutatePfo((draft) => {
        const tier = getTierData(draft, selectedTier);
        draft.tiers[selectedTier] = tier;
        const target =
          tier.rgbaLayers.find((l) => l.id === activeLayerRef.id) ??
          tier.rgbaLayers[0];
        if (!target) return;
        let pixels = target.pixels;
        for (const px of floatingSelection.rgbaPixels) {
          const x = px.x + floatingSelection.offsetX;
          const y = px.y + floatingSelection.offsetY;
          if (x < 0 || y < 0 || x >= canvasWidth || y >= canvasHeight) continue;
          pixels = upsertRgbaPixel(pixels, x, y, px.rgba);
        }
        target.pixels = pixels;
      }, false);
    } else {
      mutatePfo((draft) => {
        const tier = getTierData(draft, selectedTier);
        draft.tiers[selectedTier] = tier;
        const target =
          tier.semanticLayers.find((l) => l.id === activeLayerRef.id) ??
          tier.semanticLayers[0];
        if (!target) return;
        let ops = target.ops;
        for (const op of floatingSelection.semanticOps) {
          const x = op.x + floatingSelection.offsetX;
          const y = op.y + floatingSelection.offsetY;
          if (x < 0 || y < 0 || x >= canvasWidth || y >= canvasHeight) continue;
          ops = upsertSemanticOp(ops, { ...op, x, y }, x, y);
        }
        target.ops = ops;
      }, true);
    }
    setFloatingSelection(null);
  }, [
    floatingSelection,
    mutatePfo,
    selectedTier,
    activeLayerRef.id,
    canvasWidth,
    canvasHeight,
  ]);

  const copyFromBaseToRgba = useCallback(() => {
    if (!pureBaseBytes) return;
    if (!selectionMask || !selectionMaskHasPixels(selectionMask)) {
      onToast("info", "Select a region with Marquee (M), Lasso (W), or Wand (K) first");
      return;
    }
    const bounds = computeSelectionBounds(selectionMask, canvasWidth, canvasHeight);
    if (!bounds) return;
    const [bx, by, bw, bh] = bounds;
    const copied: RgbaPixel[] = [];
    for (let y = by; y < by + bh; y++) {
      for (let x = bx; x < bx + bw; x++) {
        if (!selectionMask[y * canvasWidth + x]) continue;
        const idx = (y * canvasWidth + x) * 4;
        const a = pureBaseBytes[idx + 3];
        if (a === 0) continue;
        copied.push({
          x: x - bx,
          y: y - by,
          rgba: toHexRgba(
            pureBaseBytes[idx],
            pureBaseBytes[idx + 1],
            pureBaseBytes[idx + 2],
            a
          ),
        });
      }
    }
    if (copied.length === 0) {
      onToast("info", "Selected region has no opaque procedural base pixels");
      return;
    }
    // Switch to first RGBA layer so floating pixels land on RGBA layer
    const targetRgba = currentTierData.rgbaLayers[0];
    if (targetRgba) {
      setActiveLayerRef({ kind: "rgba", id: targetRgba.id });
    }
    setFloatingSelection({
      kind: "rgba",
      width: bw,
      height: bh,
      offsetX: bx,
      offsetY: by,
      rgbaPixels: copied,
      semanticOps: [],
    });
    setTool("move");
    onToast("success", `Copied ${copied.length} base pixels into floating RGBA selection`);
  }, [
    pureBaseBytes,
    selectionMask,
    canvasWidth,
    canvasHeight,
    currentTierData.rgbaLayers,
    onToast,
  ]);

  const copySelectionToClipboard = useCallback(() => {
    if (floatingSelection) {
      clipboardRef.current = JSON.parse(JSON.stringify(floatingSelection)) as FloatingSelection;
      onToast("info", "Copied floating selection");
      return;
    }
    if (!selectionMask || !selectionMaskHasPixels(selectionMask)) return;
    const bounds = computeSelectionBounds(selectionMask, canvasWidth, canvasHeight);
    if (!bounds) return;
    const [bx, by, bw, bh] = bounds;
    if (resolvedLayer.kind === "rgba") {
      const pixels = resolvedLayer.layer.pixels
        .filter((p) => p.x >= 0 && p.y >= 0 && p.x < canvasWidth && p.y < canvasHeight && selectionMask[p.y * canvasWidth + p.x])
        .map((p) => ({ x: p.x - bx, y: p.y - by, rgba: p.rgba }));
      clipboardRef.current = {
        kind: "rgba",
        width: bw,
        height: bh,
        offsetX: bx,
        offsetY: by,
        rgbaPixels: pixels,
        semanticOps: [],
      };
      onToast("info", `Copied ${pixels.length} RGBA pixels`);
    } else {
      const ops = resolvedLayer.layer.ops
        .filter((o) => o.x >= 0 && o.y >= 0 && o.x < canvasWidth && o.y < canvasHeight && selectionMask[o.y * canvasWidth + o.x])
        .map((o) => ({ ...o, x: o.x - bx, y: o.y - by }));
      clipboardRef.current = {
        kind: "semantic",
        width: bw,
        height: bh,
        offsetX: bx,
        offsetY: by,
        rgbaPixels: [],
        semanticOps: ops,
      };
      onToast("info", `Copied ${ops.length} semantic ops`);
    }
  }, [floatingSelection, selectionMask, canvasWidth, canvasHeight, resolvedLayer, onToast]);

  const deleteSelectionPixels = useCallback(() => {
    if (floatingSelection) {
      setFloatingSelection(null);
      return;
    }
    if (!selectionMask || !selectionMaskHasPixels(selectionMask)) return;
    if (resolvedLayer.layer.locked) {
      onToast("error", "Active layer is locked");
      return;
    }
    if (resolvedLayer.kind === "rgba") {
      mutatePfo((draft) => {
        const tier = getTierData(draft, selectedTier);
        draft.tiers[selectedTier] = tier;
        const target = tier.rgbaLayers.find((l) => l.id === resolvedLayer.layer.id);
        if (target) {
          target.pixels = target.pixels.filter(
            (p) => !(p.x >= 0 && p.y >= 0 && p.x < canvasWidth && p.y < canvasHeight && selectionMask[p.y * canvasWidth + p.x])
          );
        }
      }, false);
    } else {
      mutatePfo((draft) => {
        const tier = getTierData(draft, selectedTier);
        draft.tiers[selectedTier] = tier;
        const target = tier.semanticLayers.find((l) => l.id === resolvedLayer.layer.id);
        if (target) {
          target.ops = target.ops.filter(
            (o) => !(o.x >= 0 && o.y >= 0 && o.x < canvasWidth && o.y < canvasHeight && selectionMask[o.y * canvasWidth + o.x])
          );
        }
      }, true);
    }
  }, [
    floatingSelection,
    selectionMask,
    resolvedLayer,
    onToast,
    mutatePfo,
    selectedTier,
    canvasWidth,
    canvasHeight,
  ]);

  // Keyboard shortcuts
  useEffect(() => {
    if (!active) return;
    const onKeyDown = (e: KeyboardEvent) => {
      if (isEditableTarget(e.target)) return;
      const meta = e.metaKey || e.ctrlKey;

      if (meta && e.key.toLowerCase() === "s") {
        e.preventDefault();
        void handleSave();
        return;
      }
      if (meta && e.key.toLowerCase() === "z") {
        e.preventDefault();
        if (e.shiftKey) handleRedo();
        else handleUndo();
        return;
      }
      if (meta && e.shiftKey && e.key.toLowerCase() === "c") {
        e.preventDefault();
        copyFromBaseToRgba();
        return;
      }
      if (meta && e.key.toLowerCase() === "c") {
        e.preventDefault();
        copySelectionToClipboard();
        return;
      }
      if (meta && e.key.toLowerCase() === "x") {
        e.preventDefault();
        copySelectionToClipboard();
        deleteSelectionPixels();
        return;
      }
      if (meta && e.key.toLowerCase() === "v") {
        e.preventDefault();
        if (clipboardRef.current) {
          if (floatingSelection) commitFloatingSelection();
          setFloatingSelection(JSON.parse(JSON.stringify(clipboardRef.current)) as FloatingSelection);
          setTool("move");
        }
        return;
      }
      if (meta && e.key.toLowerCase() === "d") {
        e.preventDefault();
        commitFloatingSelection();
        setSelectionMask(null);
        return;
      }
      if (meta) return;

      if (e.key === "Enter" && floatingSelection) {
        e.preventDefault();
        commitFloatingSelection();
        return;
      }
      if (e.key === "Escape") {
        if (floatingSelection) setFloatingSelection(null);
        else setSelectionMask(null);
        return;
      }
      if (e.key === "Backspace" || e.key === "Delete") {
        if (floatingSelection || selectionMaskHasPixels(selectionMask)) {
          e.preventDefault();
          deleteSelectionPixels();
        }
        return;
      }

      if (
        (e.key === "ArrowLeft" ||
          e.key === "ArrowRight" ||
          e.key === "ArrowUp" ||
          e.key === "ArrowDown") &&
        (floatingSelection || selectionMaskHasPixels(selectionMask))
      ) {
        e.preventDefault();
        const step = e.shiftKey ? 4 : 1;
        const dx = e.key === "ArrowLeft" ? -step : e.key === "ArrowRight" ? step : 0;
        const dy = e.key === "ArrowUp" ? -step : e.key === "ArrowDown" ? step : 0;
        if (!floatingSelection) {
          const lifted = liftSelectionFromActiveLayer();
          if (!lifted) return;
        }
        setFloatingSelection((prev) =>
          prev ? { ...prev, offsetX: prev.offsetX + dx, offsetY: prev.offsetY + dy } : null
        );
        return;
      }

      switch (e.key.toLowerCase()) {
        case "b":
          setTool("pencil");
          break;
        case "e":
          setTool("eraser");
          break;
        case "s":
          setTool("ramp");
          break;
        case "i":
          setTool("eyedropper");
          break;
        case "g":
          setTool("fill");
          break;
        case "l":
          setTool("line");
          break;
        case "u":
          setTool("rect");
          break;
        case "o":
          setTool("ellipse");
          break;
        case "m":
          setTool("marquee");
          break;
        case "w":
          setTool("lasso");
          break;
        case "k":
          setTool("wand");
          break;
        case "v":
          setTool("move");
          break;
        case "x":
          setPrefs((p) => ({ ...p, symmetryX: !p.symmetryX }));
          break;
        case "[":
          setBrushSize((s) => Math.max(1, s - 1));
          break;
        case "]":
          setBrushSize((s) => Math.min(5, s + 1));
          break;
        case "1":
          setZoom(1);
          break;
        case "2":
          setZoom(2);
          break;
        case "4":
          setZoom(4);
          break;
        case "8":
          setZoom(8);
          break;
        case "0":
          setZoom(4);
          setFitTrigger((n) => n + 1);
          break;
      }
    };
    window.addEventListener("keydown", onKeyDown);
    return () => window.removeEventListener("keydown", onKeyDown);
  }, [
    active,
    handleSave,
    handleUndo,
    handleRedo,
    copyFromBaseToRgba,
    copySelectionToClipboard,
    deleteSelectionPixels,
    floatingSelection,
    commitFloatingSelection,
    selectionMask,
    liftSelectionFromActiveLayer,
  ]);

  const handleCommitRgbaBatch = useCallback(
    (edits: { x: number; y: number; rgba: string | null }[]) => {
      if (edits.length === 0) return;
      mutatePfo((draft) => {
        const tier = getTierData(draft, selectedTier);
        draft.tiers[selectedTier] = tier;
        const target =
          tier.rgbaLayers.find((l) => l.id === resolvedLayer.layer.id) ??
          tier.rgbaLayers[0];
        if (!target || target.locked) return;
        let pixels = target.pixels;
        for (const edit of edits) {
          pixels = upsertRgbaPixel(pixels, edit.x, edit.y, edit.rgba);
        }
        target.pixels = pixels;
      }, false);
    },
    [mutatePfo, selectedTier, resolvedLayer.layer.id]
  );

  const handleCommitSemanticBatch = useCallback(
    (
      edits: { x: number; y: number; op: SemanticOp | null }[],
      mode: "replace" | "delta"
    ) => {
      if (edits.length === 0) return;
      mutatePfo((draft) => {
        const tier = getTierData(draft, selectedTier);
        draft.tiers[selectedTier] = tier;
        const target =
          tier.semanticLayers.find((l) => l.id === resolvedLayer.layer.id) ??
          tier.semanticLayers[0];
        if (!target || target.locked) return;
        let ops = target.ops;
        for (const edit of edits) {
          if (mode === "delta" && edit.op?.op === "delta") {
            const existing = ops.find((o) => o.x === edit.x && o.y === edit.y);
            const step = edit.op.toneDelta ?? 1;
            if (existing?.op === "set") {
              ops = upsertSemanticOp(
                ops,
                {
                  ...existing,
                  tone: Math.max(0, Math.min(7, (existing.tone ?? 2) + step)),
                },
                edit.x,
                edit.y
              );
            } else if (existing?.op === "delta") {
              const nextDelta = (existing.toneDelta ?? 0) + step;
              ops = upsertSemanticOp(
                ops,
                nextDelta === 0
                  ? null
                  : { x: edit.x, y: edit.y, op: "delta", toneDelta: nextDelta },
                edit.x,
                edit.y
              );
            } else {
              ops = upsertSemanticOp(ops, edit.op, edit.x, edit.y);
            }
          } else {
            ops = upsertSemanticOp(ops, edit.op, edit.x, edit.y);
          }
        }
        target.ops = ops;
      }, true);
    },
    [mutatePfo, selectedTier, resolvedLayer.layer.id]
  );

  const compositedTierPreviews = useMemo(() => {
    const activePreview = tierPreviews[selectedTier];
    if (!activePreview) return tierPreviews;
    const composited = compositeRgbaLayers(
      activePreview.bytes,
      activePreview.width,
      activePreview.height,
      currentTierData.rgbaLayers
    );
    return {
      ...tierPreviews,
      [selectedTier]: {
        width: activePreview.width,
        height: activePreview.height,
        bytes: new Uint8Array(composited),
      },
    };
  }, [tierPreviews, selectedTier, currentTierData.rgbaLayers]);

  const handleCopyCSharpSnippet = useCallback(async () => {
    const lines: string[] = [
      `// Procedural tweaks for ${selectedAsset?.unitId ?? selectedUnitId}`,
    ];
    if (tweaks.extraYawDeg !== 0 || Math.abs(tweaks.posePhase - 0.3) > 0.001) {
      lines.push(
        `// Unit spec: u:${selectedUnitId}:Clip:${tweaks.posePhase.toFixed(2)}${
          tweaks.extraYawDeg !== 0 ? `:${tweaks.extraYawDeg}` : ""
        }`
      );
    }
    const overrides = tweaks.paletteOverrides ?? {};
    for (const [slot, ov] of Object.entries(overrides)) {
      lines.push(
        `.Style(MaterialSlot.${slot}, Rgb.FromHex("${ov.hex}"), SurfaceFinish.${
          ov.finish ?? "Satin"
        })`
      );
    }
    if (lines.length === 1) {
      lines.push(`// No palette overrides modified yet — adjust a MaterialSlot in Procedural Lab.`);
    }
    const snippet = lines.join("\n");
    try {
      await navigator.clipboard.writeText(snippet);
      onToast("success", "Copied C# snippet to clipboard");
    } catch {
      onToast("info", snippet);
    }
  }, [selectedAsset?.unitId, selectedUnitId, tweaks, onToast]);

  return (
    <div className="workspace-editor">
      <AssetBrowser
        assets={assets}
        selectedUnitId={selectedAsset?.unitId ?? ""}
        loading={assetsLoading}
        error={assetsError}
        onSelectUnit={(a) => onSelectUnitId(a.unitId)}
        onRetry={onRetryAssets}
      />

      <main className="editor-center">
        <EditorTopBar
          zoom={zoom}
          onZoomChange={setZoom}
          onFitZoom={() => {
            setZoom(4);
            setFitTrigger((n) => n + 1);
          }}
          showGrid={showGrid}
          onToggleGrid={() =>
            setPrefs((p) => ({
              ...p,
              gridOverride: !(p.gridOverride ?? zoom >= 4),
            }))
          }
          checkerboard={prefs.checkerboard}
          onToggleCheckerboard={() =>
            setPrefs((p) => ({ ...p, checkerboard: !p.checkerboard }))
          }
          symmetryX={prefs.symmetryX}
          onToggleSymmetryX={() =>
            setPrefs((p) => ({ ...p, symmetryX: !p.symmetryX }))
          }
          showFaceBoxes={showFaceBoxes}
          onToggleFaceBoxes={() => setShowFaceBoxes((v) => !v)}
          showLintOverlay={showLintOverlay}
          onToggleLintOverlay={() => setShowLintOverlay((v) => !v)}
          lintCount={renderMeta?.lintFlags?.length ?? 0}
          tool={tool}
          shapeFilled={shapeFilled}
          onToggleShapeFilled={() => setShapeFilled((v) => !v)}
          channel={channel}
          onChannelChange={handleChannelChange}
          channelOpacity={prefs.channelOpacity}
          onChannelOpacityChange={(channelOpacity) =>
            setPrefs((p) => ({ ...p, channelOpacity }))
          }
          canUndo={undoStack.length > 0}
          canRedo={redoStack.length > 0}
          onUndo={handleUndo}
          onRedo={handleRedo}
          dirty={dirty}
          saving={saving}
          onSave={() => void handleSave()}
          rendering={rendering}
        />

        <div className="editor-workarea">
          <ToolRail
            tool={tool}
            onToolChange={setTool}
            brushSize={brushSize}
            onBrushSizeChange={setBrushSize}
            pixelPerfect={prefs.pixelPerfect}
            onTogglePixelPerfect={() =>
              setPrefs((p) => ({ ...p, pixelPerfect: !p.pixelPerfect }))
            }
            dither2x2={prefs.dither2x2}
            onToggleDither2x2={() =>
              setPrefs((p) => ({ ...p, dither2x2: !p.dither2x2 }))
            }
            symmetryX={prefs.symmetryX}
            onToggleSymmetryX={() =>
              setPrefs((p) => ({ ...p, symmetryX: !p.symmetryX }))
            }
            activeLayerKind={resolvedLayer.kind}
          />

          <PixelCanvas
            width={canvasWidth}
            height={canvasHeight}
            finalBaseBytes={finalBaseBytes}
            overlayChannelBytes={overlayChannelBytes}
            channel={channel}
            channelOpacity={prefs.channelOpacity}
            onionBytes={onionBytes}
            onionOpacity={onionOpacity}
            tierData={currentTierData}
            activeLayerKind={resolvedLayer.kind}
            activeLayerLocked={resolvedLayer.layer.locked}
            tool={tool}
            brushSize={brushSize}
            pixelPerfect={prefs.pixelPerfect}
            dither2x2={prefs.dither2x2}
            shapeFilled={shapeFilled}
            checkerboard={prefs.checkerboard}
            symmetryX={prefs.symmetryX}
            symmetryColumn={symmetryColumn}
            zoom={zoom}
            onZoomChange={setZoom}
            showGrid={showGrid}
            showFaceBoxes={showFaceBoxes}
            showLintOverlay={showLintOverlay}
            faceCheck={renderMeta?.faceCheck ?? null}
            anchor={renderMeta?.anchor ?? null}
            driftInfo={renderMeta?.driftInfo ?? null}
            aligning={aligning}
            onAutoAlign={() => void handleAutoAlign()}
            palette={renderMeta?.palette ?? []}
            toneGrid={toneGrid}
            selectedColor={selectedColor}
            selectedMaterial={selectedMaterial}
            selectedTone={selectedTone}
            pixelsPerMeter={renderMeta?.pixelScale?.pixelsPerMeter ?? 0}
            lintFlags={renderMeta?.lintFlags ?? []}
            selectionMask={selectionMask}
            onSelectionMaskChange={setSelectionMask}
            floatingSelection={floatingSelection}
            onBeginDragFloating={liftSelectionFromActiveLayer}
            onMoveFloating={(dx, dy) =>
              setFloatingSelection((prev) =>
                prev
                  ? { ...prev, offsetX: prev.offsetX + dx, offsetY: prev.offsetY + dy }
                  : null
              )
            }
            onFlipFloatingH={() => {
              const target = floatingSelection ?? liftSelectionFromActiveLayer();
              if (target) setFloatingSelection(flipFloatingHorizontal(target));
            }}
            onFlipFloatingV={() => {
              const target = floatingSelection ?? liftSelectionFromActiveLayer();
              if (target) setFloatingSelection(flipFloatingVertical(target));
            }}
            onRotateFloatingCW={() => {
              const target = floatingSelection ?? liftSelectionFromActiveLayer();
              if (target) setFloatingSelection(rotateFloating90CW(target));
            }}
            onCommitFloating={commitFloatingSelection}
            onClearSelectionOrFloating={() => {
              setFloatingSelection(null);
              setSelectionMask(null);
            }}
            onCopyFromBaseToRgba={copyFromBaseToRgba}
            onPickSample={({ hex, material, tone }) => {
              setSelectedColor(`${hex.slice(0, 7)}ff`);
              if (material) setSelectedMaterial(material);
              if (typeof tone === "number") setSelectedTone(tone);
            }}
            onCommitRgbaBatch={handleCommitRgbaBatch}
            onCommitSemanticBatch={handleCommitSemanticBatch}
            onLockedWarn={() => onToast("info", "Unlock the active layer before painting")}
            fitTrigger={fitTrigger}
          />
        </div>
      </main>

      <RightInspector
        unitId={selectedAsset?.unitId ?? ""}
        frameId={renderMeta?.frameId ?? null}
        activeTier={selectedTier}
        onSelectTier={onSelectTier}
        tierPreviews={compositedTierPreviews}
        boardPreview={boardPreview}
        palette={renderMeta?.palette ?? []}
        selectedMaterial={selectedMaterial}
        selectedTone={selectedTone}
        selectedColor={selectedColor}
        onSelectSwatch={(mat, tone, hex) => {
          setSelectedMaterial(mat);
          setSelectedTone(tone);
          setSelectedColor(hex.length === 7 ? `${hex}ff` : hex);
        }}
        onSelectCustomColor={(hex) => setSelectedColor(hex)}
        tierData={currentTierData}
        activeLayer={{ kind: resolvedLayer.kind, id: resolvedLayer.layer.id }}
        onActivateLayer={setActiveLayerRef}
        onAddLayer={(kind, stage) => {
          let newId = "";
          mutatePfo((draft) => {
            const tier = getTierData(draft, selectedTier);
            draft.tiers[selectedTier] = tier;
            if (kind === "rgba") {
              newId = nextUniqueLayerId(
                "rgba",
                tier.rgbaLayers.map((l) => l.id)
              );
              tier.rgbaLayers.unshift({
                id: newId,
                name: `RGBA Polish ${tier.rgbaLayers.length + 1}`,
                visible: true,
                locked: false,
                opacity: 1,
                blendMode: "normal",
                pixels: [],
              });
            } else {
              newId = nextUniqueLayerId(
                "sem",
                tier.semanticLayers.map((l) => l.id)
              );
              tier.semanticLayers.unshift({
                id: newId,
                name: `Semantic ${tier.semanticLayers.length + 1}`,
                stage: stage ?? "pre_outline",
                visible: true,
                locked: false,
                ops: [],
              });
            }
          }, false);
          if (newId) setActiveLayerRef({ kind, id: newId });
        }}
        onDuplicateLayer={(kind, id) => {
          let newId = "";
          mutatePfo((draft) => {
            const tier = getTierData(draft, selectedTier);
            draft.tiers[selectedTier] = tier;
            if (kind === "rgba") {
              const idx = tier.rgbaLayers.findIndex((l) => l.id === id);
              if (idx < 0) return;
              newId = nextUniqueLayerId("rgba", tier.rgbaLayers.map((l) => l.id));
              const copy = JSON.parse(JSON.stringify(tier.rgbaLayers[idx]));
              copy.id = newId;
              copy.name = `${copy.name} Copy`;
              tier.rgbaLayers.splice(idx, 0, copy);
            } else {
              const idx = tier.semanticLayers.findIndex((l) => l.id === id);
              if (idx < 0) return;
              newId = nextUniqueLayerId("sem", tier.semanticLayers.map((l) => l.id));
              const copy = JSON.parse(JSON.stringify(tier.semanticLayers[idx]));
              copy.id = newId;
              copy.name = `${copy.name} Copy`;
              tier.semanticLayers.splice(idx, 0, copy);
            }
          }, kind === "semantic");
          if (newId) setActiveLayerRef({ kind, id: newId });
        }}
        onDeleteLayer={(kind, id) => {
          mutatePfo((draft) => {
            const tier = getTierData(draft, selectedTier);
            draft.tiers[selectedTier] = tier;
            if (kind === "rgba" && tier.rgbaLayers.length > 1) {
              tier.rgbaLayers = tier.rgbaLayers.filter((l) => l.id !== id);
              if (activeLayerRef.id === id) {
                setActiveLayerRef({ kind: "rgba", id: tier.rgbaLayers[0].id });
              }
            } else if (kind === "semantic" && tier.semanticLayers.length > 1) {
              tier.semanticLayers = tier.semanticLayers.filter((l) => l.id !== id);
              if (activeLayerRef.id === id) {
                setActiveLayerRef({ kind: "semantic", id: tier.semanticLayers[0].id });
              }
            }
          }, kind === "semantic");
        }}
        onRenameLayer={(kind, id, name) => {
          mutatePfo((draft) => {
            const tier = getTierData(draft, selectedTier);
            draft.tiers[selectedTier] = tier;
            const list = kind === "rgba" ? tier.rgbaLayers : tier.semanticLayers;
            const target = list.find((l) => l.id === id);
            if (target) target.name = name;
          }, false);
        }}
        onMoveLayer={(kind, id, dir) => {
          mutatePfo((draft) => {
            const tier = getTierData(draft, selectedTier);
            draft.tiers[selectedTier] = tier;
            if (kind === "rgba") {
              moveLayerInPlace(tier.rgbaLayers, id, dir);
            } else {
              moveLayerInPlace(tier.semanticLayers, id, dir);
            }
          }, kind === "semantic");
        }}
        onMergeDownLayer={(kind, id) => {
          mutatePfo((draft) => {
            const tier = getTierData(draft, selectedTier);
            draft.tiers[selectedTier] = tier;
            if (kind === "rgba") {
              const idx = tier.rgbaLayers.findIndex((l) => l.id === id);
              if (idx < 0 || idx + 1 >= tier.rgbaLayers.length) return;
              const merged = mergeRgbaLayers(
                tier.rgbaLayers[idx],
                tier.rgbaLayers[idx + 1]
              );
              tier.rgbaLayers.splice(idx, 2, merged);
              setActiveLayerRef({ kind: "rgba", id: merged.id });
            } else {
              const idx = tier.semanticLayers.findIndex((l) => l.id === id);
              if (idx < 0 || idx + 1 >= tier.semanticLayers.length) return;
              const merged = mergeSemanticLayers(
                tier.semanticLayers[idx],
                tier.semanticLayers[idx + 1]
              );
              tier.semanticLayers.splice(idx, 2, merged);
              setActiveLayerRef({ kind: "semantic", id: merged.id });
            }
          }, kind === "semantic");
        }}
        onToggleLayerVisible={(kind, id) => {
          mutatePfo((draft) => {
            const tier = getTierData(draft, selectedTier);
            draft.tiers[selectedTier] = tier;
            const list = kind === "rgba" ? tier.rgbaLayers : tier.semanticLayers;
            const target = list.find((l) => l.id === id);
            if (target) target.visible = !target.visible;
          }, kind === "semantic");
        }}
        onToggleLayerLock={(kind, id) => {
          mutatePfo((draft) => {
            const tier = getTierData(draft, selectedTier);
            draft.tiers[selectedTier] = tier;
            const list = kind === "rgba" ? tier.rgbaLayers : tier.semanticLayers;
            const target = list.find((l) => l.id === id);
            if (target) target.locked = !target.locked;
          }, false);
        }}
        onChangeRgbaOpacity={(id, opacity) => {
          mutatePfo((draft) => {
            const tier = getTierData(draft, selectedTier);
            draft.tiers[selectedTier] = tier;
            const target = tier.rgbaLayers.find((l) => l.id === id);
            if (target) target.opacity = opacity;
          }, false);
        }}
        onChangeRgbaBlendMode={(id, blendMode) => {
          mutatePfo((draft) => {
            const tier = getTierData(draft, selectedTier);
            draft.tiers[selectedTier] = tier;
            const target = tier.rgbaLayers.find((l) => l.id === id);
            if (target) target.blendMode = blendMode;
          }, false);
        }}
        onChangeSemanticStage={(id, stage) => {
          mutatePfo((draft) => {
            const tier = getTierData(draft, selectedTier);
            draft.tiers[selectedTier] = tier;
            const target = tier.semanticLayers.find((l) => l.id === id);
            if (target) target.stage = stage;
          }, true);
        }}
        onClearLayer={(kind, id) => {
          mutatePfo((draft) => {
            const tier = getTierData(draft, selectedTier);
            draft.tiers[selectedTier] = tier;
            if (kind === "rgba") {
              const target = tier.rgbaLayers.find((l) => l.id === id);
              if (target) target.pixels = [];
            } else {
              const target = tier.semanticLayers.find((l) => l.id === id);
              if (target) target.ops = [];
            }
          }, kind === "semantic");
        }}
        onionSource={onionSource}
        onOnionSourceChange={setOnionSource}
        onionOpacity={onionOpacity}
        onOnionOpacityChange={setOnionOpacity}
        tweaks={tweaks}
        onChangeTweaks={(nextTweaks) => {
          setTweaks(nextTweaks);
          if (selectedAsset && pfoDoc) {
            scheduleSemanticRender(pfoDoc, nextTweaks);
          }
        }}
        onCopyCSharpSnippet={() => void handleCopyCSharpSnippet()}
      />
    </div>
  );
}

function moveLayerInPlace<T extends { id: string }>(
  list: T[],
  id: string,
  dir: -1 | 1
): void {
  const idx = list.findIndex((l) => l.id === id);
  const nextIdx = idx + dir;
  if (idx < 0 || nextIdx < 0 || nextIdx >= list.length) return;
  const [item] = list.splice(idx, 1);
  list.splice(nextIdx, 0, item);
}

function isEditableTarget(target: EventTarget | null): boolean {
  if (!(target instanceof HTMLElement)) return false;
  const tag = target.tagName;
  return (
    tag === "INPUT" ||
    tag === "TEXTAREA" ||
    tag === "SELECT" ||
    target.isContentEditable
  );
}
