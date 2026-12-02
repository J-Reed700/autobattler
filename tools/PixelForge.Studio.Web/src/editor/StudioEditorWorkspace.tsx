import { useCallback, useEffect, useMemo, useRef, useState } from "react";
import { studioApi } from "../api/client";
import type {
  AssetSummary,
  ChannelId,
  EditorTool,
  PfoDocument,
  ProceduralTweaks,
  RenderResponse,
  SemanticOp,
  TierId,
} from "../types/studio";
import { decodeToneGrid } from "../utils/pixelMath";
import {
  clonePfo,
  compositeRgbaLayers,
  createEmptyPfoDocument,
  getTierData,
  normalizePfoDocument,
  upsertRgbaPixel,
  upsertSemanticOp,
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
  const [pfoDoc, setPfoDoc] = useState<PfoDocument | null>(null);
  const [undoStack, setUndoStack] = useState<PfoDocument[]>([]);
  const [redoStack, setRedoStack] = useState<PfoDocument[]>([]);
  const [dirty, setDirty] = useState(false);
  const [saving, setSaving] = useState(false);

  const [tool, setTool] = useState<EditorTool>("pencil");
  const [brushSize, setBrushSize] = useState(1);
  const [pixelPerfect, setPixelPerfect] = useState(true);
  const [symmetryX, setSymmetryX] = useState(false);
  const [zoom, setZoom] = useState(4);
  const [gridOverride, setGridOverride] = useState<boolean | null>(null);
  const [showFaceBoxes, setShowFaceBoxes] = useState(false);
  const [channel, setChannel] = useState<ChannelId>("final");
  const [activeLayerKind, setActiveLayerKind] = useState<"rgba" | "semantic">("rgba");
  const [fitTrigger, setFitTrigger] = useState(0);

  const [selectedMaterial, setSelectedMaterial] = useState("Armor");
  const [selectedTone, setSelectedTone] = useState(2);
  const [selectedColor, setSelectedColor] = useState("#7fa8d8ff");

  const [tweaks, setTweaks] = useState<ProceduralTweaks>({
    extraYawDeg: 0,
    posePhase: 0.3,
    lightMood: "Portrait",
  });

  const [renderMeta, setRenderMeta] = useState<RenderResponse | null>(null);
  const [rendering, setRendering] = useState(false);
  const [channelBytes, setChannelBytes] = useState<Uint8Array | null>(null);
  const [boardPreview, setBoardPreview] = useState<TierPreviewBuffer | null>(null);
  const [tierPreviews, setTierPreviews] = useState<Partial<Record<TierId, TierPreviewBuffer>>>({});

  const renderSeqRef = useRef(0);
  const semDebounceRef = useRef<number | null>(null);

  const selectedAsset = useMemo(
    () => assets.find((a) => a.unitId === selectedUnitId) ?? assets[0] ?? null,
    [assets, selectedUnitId]
  );

  // Auto-select first asset if none selected
  useEffect(() => {
    if (!selectedUnitId && assets.length > 0) {
      onSelectUnitId(assets[0].unitId);
    }
  }, [assets, selectedUnitId, onSelectUnitId]);

  const showGrid = gridOverride !== null ? gridOverride : zoom >= 4;

  // Build semantic-only draft for server rendering so RGBA layers are composited cleanly in client at 60fps
  const buildServerDraft = useCallback((doc: PfoDocument | null): PfoDocument | undefined => {
    if (!doc) return undefined;
    const copy = clonePfo(doc);
    for (const k of ["standard", "elite", "champion", "board_96"] as const) {
      const t = copy.tiers[k];
      if (t) {
        t.rgbaLayers = [];
      }
    }
    return copy;
  }, []);

  const fetchChannelForFrame = useCallback(
    async (frameId: string, ch: ChannelId, expectedSeq: number) => {
      try {
        const res = await studioApi.fetchChannelBytes(frameId, ch);
        if (renderSeqRef.current !== expectedSeq) return;
        setChannelBytes(res.bytes);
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

        // Initialize palette selection if current material isn't in palette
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

        // Fetch displayed channel & final thumbnail in parallel
        const chPromise = studioApi.fetchChannelBytes(res.frameId, requestedChannel);
        const finalPromise =
          requestedChannel === "final"
            ? chPromise
            : studioApi.fetchChannelBytes(res.frameId, "final");
        const boardPromise = res.boardFrameId
          ? studioApi.fetchChannelBytes(res.boardFrameId, "final")
          : Promise.resolve(null);

        const [chBuf, finalBuf, boardBuf] = await Promise.all([
          chPromise,
          finalPromise,
          boardPromise,
        ]);
        if (renderSeqRef.current !== seq) return;

        setChannelBytes(chBuf.bytes);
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
        if (renderSeqRef.current === seq) {
          setRendering(false);
        }
      }
    },
    [buildServerDraft, onToast, selectedMaterial]
  );

  // Load unit + .pfo.json + all 3 tier thumbnails when selectedUnitId or reloadTrigger changes
  useEffect(() => {
    if (!selectedAsset) return;
    let cancelled = false;

    const loadUnit = async () => {
      setUndoStack([]);
      setRedoStack([]);
      setDirty(false);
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
      };
      setTweaks(nextTweaks);
      setPfoDoc(loadedDoc);
      setFitTrigger((n) => n + 1);

      await renderTier(selectedAsset, selectedTier, loadedDoc, nextTweaks, channel);

      // Populate the other 2 tier thumbnails in the background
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
          // Non-fatal background thumbnail miss
        }
      }
    };

    void loadUnit();
    return () => {
      cancelled = true;
    };
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [selectedAsset?.unitId, reloadTrigger]);

  // Re-render active tier when selectedTier changes
  const prevTierRef = useRef<TierId>(selectedTier);
  useEffect(() => {
    if (prevTierRef.current === selectedTier) return;
    prevTierRef.current = selectedTier;
    if (selectedAsset && pfoDoc) {
      void renderTier(selectedAsset, selectedTier, pfoDoc, tweaks, channel);
    }
  }, [selectedTier, selectedAsset, pfoDoc, tweaks, channel, renderTier]);

  // Fetch new channel bytes without re-rendering if frameId is current
  const handleChannelChange = useCallback(
    (nextCh: ChannelId) => {
      setChannel(nextCh);
      if (renderMeta?.frameId) {
        void fetchChannelForFrame(renderMeta.frameId, nextCh, renderSeqRef.current);
      }
    },
    [renderMeta?.frameId, fetchChannelForFrame]
  );

  // Schedule semantic re-render cleanly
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

  // Keyboard shortcuts when Studio Editor is active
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
      if (meta) return;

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
        case "x":
          setSymmetryX((v) => !v);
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
  }, [active, handleSave, handleUndo, handleRedo]);

  const currentTierData = useMemo(
    () =>
      pfoDoc
        ? getTierData(pfoDoc, selectedTier)
        : createEmptyPfoDocument("unit", "").tiers.standard!,
    [pfoDoc, selectedTier]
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

  const handleCommitRgbaBatch = useCallback(
    (edits: { x: number; y: number; rgba: string | null }[]) => {
      if (edits.length === 0) return;
      mutatePfo((draft) => {
        const tier = getTierData(draft, selectedTier);
        draft.tiers[selectedTier] = tier;
        let pixels = tier.rgbaLayers[0].pixels;
        for (const edit of edits) {
          pixels = upsertRgbaPixel(pixels, edit.x, edit.y, edit.rgba);
        }
        tier.rgbaLayers[0].pixels = pixels;
      }, false);
    },
    [mutatePfo, selectedTier]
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
        let ops = tier.semanticLayers[0].ops;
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
        tier.semanticLayers[0].ops = ops;
      }, true);
    },
    [mutatePfo, selectedTier]
  );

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
          onToggleGrid={() => setGridOverride((prev) => !(prev ?? zoom >= 4))}
          symmetryX={symmetryX}
          onToggleSymmetryX={() => setSymmetryX((v) => !v)}
          showFaceBoxes={showFaceBoxes}
          onToggleFaceBoxes={() => setShowFaceBoxes((v) => !v)}
          channel={channel}
          onChannelChange={handleChannelChange}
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
            pixelPerfect={pixelPerfect}
            onTogglePixelPerfect={() => setPixelPerfect((v) => !v)}
            symmetryX={symmetryX}
            onToggleSymmetryX={() => setSymmetryX((v) => !v)}
            activeLayerKind={activeLayerKind}
          />

          <PixelCanvas
            width={canvasWidth}
            height={canvasHeight}
            baseChannelBytes={channelBytes}
            channel={channel}
            tierData={currentTierData}
            activeLayerKind={activeLayerKind}
            tool={tool}
            brushSize={brushSize}
            pixelPerfect={pixelPerfect}
            symmetryX={symmetryX}
            symmetryColumn={symmetryColumn}
            zoom={zoom}
            onZoomChange={setZoom}
            showGrid={showGrid}
            showFaceBoxes={showFaceBoxes}
            faceCheck={renderMeta?.faceCheck ?? null}
            anchor={renderMeta?.anchor ?? null}
            driftInfo={renderMeta?.driftInfo ?? null}
            palette={renderMeta?.palette ?? []}
            toneGrid={toneGrid}
            selectedColor={selectedColor}
            selectedMaterial={selectedMaterial}
            selectedTone={selectedTone}
            pixelsPerMeter={renderMeta?.pixelScale?.pixelsPerMeter ?? 0}
            lintFlags={renderMeta?.lintFlags ?? []}
            onPickSample={({ hex, material, tone }) => {
              setSelectedColor(`${hex.slice(0, 7)}ff`);
              if (material) setSelectedMaterial(material);
              if (typeof tone === "number") setSelectedTone(tone);
            }}
            onCommitRgbaBatch={handleCommitRgbaBatch}
            onCommitSemanticBatch={handleCommitSemanticBatch}
            fitTrigger={fitTrigger}
          />
        </div>
      </main>

      <RightInspector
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
        activeLayerKind={activeLayerKind}
        onActivateLayer={setActiveLayerKind}
        onToggleLayerVisible={(kind) => {
          mutatePfo((draft) => {
            const tier = getTierData(draft, selectedTier);
            draft.tiers[selectedTier] = tier;
            if (kind === "rgba") {
              tier.rgbaLayers[0].visible = !tier.rgbaLayers[0].visible;
            } else {
              tier.semanticLayers[0].visible = !tier.semanticLayers[0].visible;
            }
          }, kind === "semantic");
        }}
        onChangeRgbaOpacity={(opacity) => {
          mutatePfo((draft) => {
            const tier = getTierData(draft, selectedTier);
            draft.tiers[selectedTier] = tier;
            tier.rgbaLayers[0].opacity = opacity;
          }, false);
        }}
        onChangeRgbaBlendMode={(blendMode) => {
          mutatePfo((draft) => {
            const tier = getTierData(draft, selectedTier);
            draft.tiers[selectedTier] = tier;
            tier.rgbaLayers[0].blendMode = blendMode;
          }, false);
        }}
        onChangeSemanticStage={(stage) => {
          mutatePfo((draft) => {
            const tier = getTierData(draft, selectedTier);
            draft.tiers[selectedTier] = tier;
            tier.semanticLayers[0].stage = stage;
          }, true);
        }}
        onClearLayer={(kind) => {
          mutatePfo((draft) => {
            const tier = getTierData(draft, selectedTier);
            draft.tiers[selectedTier] = tier;
            if (kind === "rgba") tier.rgbaLayers[0].pixels = [];
            else tier.semanticLayers[0].ops = [];
          }, kind === "semantic");
        }}
        tweaks={tweaks}
        onChangeTweaks={(nextTweaks) => {
          setTweaks(nextTweaks);
          if (selectedAsset && pfoDoc) {
            scheduleSemanticRender(pfoDoc, nextTweaks);
          }
        }}
      />
    </div>
  );
}

function isEditableTarget(target: EventTarget | null): boolean {
  if (!(target instanceof HTMLElement)) return false;
  const tag = target.tagName;
  return tag === "INPUT" || tag === "TEXTAREA" || tag === "SELECT" || target.isContentEditable;
}
