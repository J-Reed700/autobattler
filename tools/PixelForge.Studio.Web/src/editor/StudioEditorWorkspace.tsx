import { useCallback, useEffect, useState } from "react";
import type {
  AssetKind,
  AssetSummary,
  BackdropTierId,
  ChannelId,
  EditorTool,
  OnionSkinSource,
  PfoDocument,
  ProceduralTweaks,
  TierId,
} from "../types/studio";
import { createDefaultTweaks, shiftRampColor } from "../utils/pfoHelpers";
import { AssetBrowser } from "./AssetBrowser";
import { EditorTopBar, ToolRail } from "./EditorToolbar";
import { PixelCanvas } from "./PixelCanvas";
import { AnimScrubberBar } from "./AnimScrubberBar";
import { RightInspector } from "./RightInspector";
import { useAssetRender } from "./hooks/useAssetRender";
import { usePfoHistory } from "./hooks/usePfoHistory";
import { useAnimationReel } from "./hooks/useAnimationReel";
import { usePixelSelection } from "./hooks/usePixelSelection";
import { useEditorShortcuts } from "./hooks/useEditorShortcuts";

interface StudioEditorWorkspaceProps {
  active: boolean;
  assets: AssetSummary[];
  assetsLoading: boolean;
  assetsError: string | null;
  onRetryAssets: () => void;
  selectedUnitId: string;
  selectedAssetKind: string;
  selectedTier: TierId;
  onSelectAsset: (unitId: string, assetKind: string) => void;
  onSelectTier: (tier: TierId) => void;
  onOverrideSaved: (
    unitId: string,
    assetKind: string,
    hasOverride: boolean
  ) => void;
  onToast: (kind: "success" | "error" | "info", text: string) => void;
  reloadTrigger: number;
}

const PREFS_KEY = "pixelforge.studio.editorPrefs.v1";

interface EditorPrefs {
  zoom: number;
  showGrid: boolean;
  checkerboard: boolean;
  showFaceBoxes: boolean;
  showLintOverlay: boolean;
  pixelPerfect: boolean;
  dither2x2: boolean;
  shapeFilled: boolean;
  symmetryX: boolean;
}

function loadPrefs(): EditorPrefs {
  try {
    const raw = localStorage.getItem(PREFS_KEY);
    if (raw) {
      return {
        zoom: 8,
        showGrid: true,
        checkerboard: true,
        showFaceBoxes: false,
        showLintOverlay: true,
        pixelPerfect: true,
        dither2x2: false,
        shapeFilled: false,
        symmetryX: false,
        ...JSON.parse(raw),
      };
    }
  } catch {
    // ignore storage failures
  }
  return {
    zoom: 8,
    showGrid: true,
    checkerboard: true,
    showFaceBoxes: false,
    showLintOverlay: true,
    pixelPerfect: true,
    dither2x2: false,
    shapeFilled: false,
    symmetryX: false,
  };
}

export function StudioEditorWorkspace({
  active,
  assets,
  assetsLoading,
  assetsError,
  onRetryAssets,
  selectedUnitId,
  selectedAssetKind,
  selectedTier,
  onSelectAsset,
  onSelectTier,
  onOverrideSaved,
  onToast,
  reloadTrigger,
}: StudioEditorWorkspaceProps) {
  const activeKind: AssetKind =
    selectedAssetKind === "emblem" ||
    selectedAssetKind === "card" ||
    selectedAssetKind === "backdrop"
      ? selectedAssetKind
      : "unitforge";

  const currentAsset = assets.find(
    (a) =>
      a.unitId === selectedUnitId &&
      (a.assetKind || "unitforge") === selectedAssetKind
  );
  const spec = currentAsset?.spec ?? "";

  const [prefs, setPrefs] = useState<EditorPrefs>(loadPrefs);
  const updatePrefs = useCallback((patch: Partial<EditorPrefs>) => {
    setPrefs((prev) => {
      const next = { ...prev, ...patch };
      try {
        localStorage.setItem(PREFS_KEY, JSON.stringify(next));
      } catch {
        // ignore
      }
      return next;
    });
  }, []);

  const [backdropLayer, setBackdropLayer] = useState<BackdropTierId>("near");
  const [channel, setChannel] = useState<ChannelId>("final");
  const [channelOpacity, setChannelOpacity] = useState(0.75);
  const [onionSource, setOnionSource] = useState<OnionSkinSource>("none");
  const [onionOpacity, setOnionOpacity] = useState(0.35);

  const [tool, setTool] = useState<EditorTool>("pencil");
  const [brushSize, setBrushSize] = useState(1);
  const [selectedColor, setSelectedColor] = useState("#38bdf8ff");
  const [selectedMaterial, setSelectedMaterial] = useState("Primary");
  const [selectedTone, setSelectedTone] = useState(3);
  const [fitTrigger, setFitTrigger] = useState(0);
  const [tweaks, setTweaks] = useState<ProceduralTweaks>(createDefaultTweaks);

  useEffect(() => {
    setBackdropLayer("near");
    setChannel("final");
    setFitTrigger((n) => n + 1);
  }, [selectedUnitId, activeKind]);

  const handleSaved = useCallback(
    (uid: string, kind: AssetKind, _doc: PfoDocument) => {
      onOverrideSaved(uid, kind, true);
    },
    [onOverrideSaved]
  );

  const history = usePfoHistory({
    unitId: selectedUnitId,
    activeKind,
    spec,
    tier: selectedTier,
    backdropLayer,
    tweaks,
    onHydrateTweaks: setTweaks,
    onSaved: handleSaved,
    onToast,
  });

  const isCompositeReadOnly =
    activeKind === "backdrop" && backdropLayer === "composite";
  const awaitingCanvas = !history.hasTierData && !isCompositeReadOnly;
  const isReadOnly =
    Boolean(history.overrideLoadError) || isCompositeReadOnly || awaitingCanvas;
  const readOnlyMessage = history.overrideLoadError
    ? `Override failed to load (${history.overrideLoadError}). Editing is locked to protect saved work.`
    : isCompositeReadOnly
      ? "Composite backdrop preview is read-only. Select Sky, Far, or Near to paint overrides."
      : awaitingCanvas
        ? "Waiting for the first render: it sets the canvas to paint on."
        : null;

  const render = useAssetRender({
    unitId: selectedUnitId,
    activeKind,
    spec,
    tier: selectedTier,
    backdropLayer,
    channel,
    onionSource,
    pfoDoc: history.pfoDoc,
    tweaks,
    reloadSeq: reloadTrigger,
    overrideLoadError: history.overrideLoadError,
    onPaletteReady: useCallback((mat: string, hex: string) => {
      setSelectedMaterial((prev) => prev || mat);
      setSelectedColor((prev) => prev || hex);
    }, []),
  });

  const { pfoDoc, activeTierKey, ensureTier } = history;
  const rendered = render.renderData;
  useEffect(() => {
    if (!rendered || !pfoDoc || isCompositeReadOnly) return;
    if (rendered.unitId !== selectedUnitId || rendered.tier !== activeTierKey) return;
    if (pfoDoc.unitId !== selectedUnitId) return;
    ensureTier(activeTierKey, rendered.width, rendered.height);
  }, [rendered, pfoDoc, activeTierKey, selectedUnitId, isCompositeReadOnly, ensureTier]);

  const anim = useAnimationReel({
    unitId: selectedUnitId,
    spec,
    tier: selectedTier,
    activeKind,
    onToast,
  });

  const canvasWidth =
    render.renderData?.width ??
    history.currentTierData.canvasSize?.[0] ??
    64;
  const canvasHeight =
    render.renderData?.height ??
    history.currentTierData.canvasSize?.[1] ??
    64;

  const selection = usePixelSelection({
    unitId: selectedUnitId,
    activeTierKey: history.activeTierKey,
    canvasWidth,
    canvasHeight,
    currentTierData: history.currentTierData,
    activeLayerKind: history.activeLayerKind,
    activeLayerId: history.activeLayerId,
    activeLayerLocked: history.activeLayerLocked,
    readOnly: isReadOnly,
    finalBaseBytes: render.finalBaseBytes,
    mutatePfo: history.mutatePfo,
    onToast,
  });

  const handleReadOnlyWarn = useCallback(() => {
    onToast(
      "info",
      readOnlyMessage ?? "Active view is read-only."
    );
  }, [onToast, readOnlyMessage]);

  const handleLockedWarn = useCallback(() => {
    onToast("info", "Active layer is locked.");
  }, [onToast]);

  const handleShiftRampTone = useCallback(
    (delta: number) => {
      if (!render.renderData?.palette.length) return;
      const shifted = shiftRampColor(
        render.renderData.palette,
        selectedMaterial,
        selectedTone,
        delta
      );
      if (shifted) {
        setSelectedTone(shifted.tone);
        setSelectedColor(shifted.hex);
      }
    },
    [render.renderData?.palette, selectedMaterial, selectedTone]
  );

  useEditorShortcuts({
    readOnly: isReadOnly || !active,
    hasFloatingSelection: Boolean(selection.floatingSelection),
    onToolChange: setTool,
    onUndo: history.handleUndo,
    onRedo: history.handleRedo,
    onSave: () => void history.handleSave(),
    onZoomIn: () => updatePrefs({ zoom: Math.min(32, prefs.zoom + 2) }),
    onZoomOut: () => updatePrefs({ zoom: Math.max(1, prefs.zoom - 2) }),
    onFitZoom: () => setFitTrigger((n) => n + 1),
    onToggleGrid: () => updatePrefs({ showGrid: !prefs.showGrid }),
    onToggleSymmetryX: () => updatePrefs({ symmetryX: !prefs.symmetryX }),
    onToggleCheckerboard: () =>
      updatePrefs({ checkerboard: !prefs.checkerboard }),
    onShiftRampTone: handleShiftRampTone,
    onAdjustBrushSize: (delta) =>
      setBrushSize((s) => Math.max(1, Math.min(8, s + delta))),
    onCopySelection: selection.copySelectionToClipboard,
    onPasteSelection: selection.pasteFromClipboard,
    onDeleteSelection: selection.deleteSelectionPixels,
    onCommitFloating: selection.commitFloatingSelection,
    onClearSelection: selection.clearSelectionOrFloating,
    onFlipH: selection.flipFloatingH,
    onFlipV: selection.flipFloatingV,
    onRotateCW: selection.rotateFloatingCW,
  });

  const handleCopySnippet = useCallback(() => {
    const phasePart =
      tweaks.posePhase !== null ? `${tweaks.posePhase.toFixed(2)}f` : "null";
    const snippet = `// ${selectedUnitId}: Yaw=${tweaks.extraYawDeg}, Phase=${phasePart}, Light=${tweaks.lightMood}`;
    void navigator.clipboard?.writeText(snippet);
    onToast("info", "Copied procedural tweak note to clipboard");
  }, [selectedUnitId, tweaks, onToast]);

  const effectiveCanvasBytes = anim.activeAnimBytes ?? render.finalBaseBytes;

  return (
    <div className="workspace-editor">
      <AssetBrowser
        assets={assets}
        selectedUnitId={selectedUnitId}
        selectedAssetKind={selectedAssetKind}
        loading={assetsLoading}
        error={assetsError}
        onSelectUnit={(a) =>
          onSelectAsset(a.unitId, a.assetKind || "unitforge")
        }
        onRetry={onRetryAssets}
      />

      <div className="editor-center">
        <EditorTopBar
          zoom={prefs.zoom}
          onZoomChange={(z) => updatePrefs({ zoom: z })}
          onFitZoom={() => setFitTrigger((n) => n + 1)}
          showGrid={prefs.showGrid}
          onToggleGrid={() => updatePrefs({ showGrid: !prefs.showGrid })}
          checkerboard={prefs.checkerboard}
          onToggleCheckerboard={() =>
            updatePrefs({ checkerboard: !prefs.checkerboard })
          }
          symmetryX={prefs.symmetryX}
          onToggleSymmetryX={() => updatePrefs({ symmetryX: !prefs.symmetryX })}
          showFaceBoxes={prefs.showFaceBoxes}
          onToggleFaceBoxes={() =>
            updatePrefs({ showFaceBoxes: !prefs.showFaceBoxes })
          }
          showLintOverlay={prefs.showLintOverlay}
          onToggleLintOverlay={() =>
            updatePrefs({ showLintOverlay: !prefs.showLintOverlay })
          }
          lintCount={render.renderData?.lintFlags.length ?? 0}
          tool={tool}
          shapeFilled={prefs.shapeFilled}
          onToggleShapeFilled={() =>
            updatePrefs({ shapeFilled: !prefs.shapeFilled })
          }
          channel={channel}
          availableChannels={render.renderData?.channels ?? ["final"]}
          onChannelChange={setChannel}
          channelOpacity={channelOpacity}
          onChannelOpacityChange={setChannelOpacity}
          canUndo={history.canUndo && !isReadOnly}
          canRedo={history.canRedo && !isReadOnly}
          onUndo={history.handleUndo}
          onRedo={history.handleRedo}
          dirty={history.dirty}
          saving={history.saving}
          readOnly={isReadOnly}
          onSave={() => void history.handleSave()}
          rendering={render.rendering}
        />

        {history.overrideLoadError && (
          <div className="drift-banner">
            <span>
              <strong>Override Load Error:</strong> {history.overrideLoadError}
            </span>
            <button
              type="button"
              className="btn-ghost-xs"
              onClick={history.retryLoadOverride}
            >
              Retry Load
            </button>
          </div>
        )}

        {render.renderError && (
          <div className="drift-banner">
            <span>
              <strong>Render Error:</strong> {render.renderError}
            </span>
          </div>
        )}

        <div className="editor-workarea">
          <ToolRail
            tool={tool}
            onToolChange={setTool}
            brushSize={brushSize}
            onBrushSizeChange={setBrushSize}
            pixelPerfect={prefs.pixelPerfect}
            onTogglePixelPerfect={() =>
              updatePrefs({ pixelPerfect: !prefs.pixelPerfect })
            }
            dither2x2={prefs.dither2x2}
            onToggleDither2x2={() =>
              updatePrefs({ dither2x2: !prefs.dither2x2 })
            }
            symmetryX={prefs.symmetryX}
            onToggleSymmetryX={() =>
              updatePrefs({ symmetryX: !prefs.symmetryX })
            }
            activeLayerKind={history.activeLayerKind}
          />

          <div className="canvas-and-anim">
            <PixelCanvas
              width={canvasWidth}
              height={canvasHeight}
              finalBaseBytes={effectiveCanvasBytes}
              overlayChannelBytes={
                anim.activeAnimBytes ? null : render.overlayChannelBytes
              }
              channel={channel}
              channelOpacity={channelOpacity}
              onionBytes={anim.activeAnimBytes ? null : render.onionBytes}
              onionOpacity={onionOpacity}
              tierData={history.currentTierData}
              activeLayerKind={history.activeLayerKind}
              activeLayerLocked={history.activeLayerLocked}
              readOnly={isReadOnly || Boolean(anim.activeAnimBytes)}
              readOnlyMessage={
                anim.activeAnimBytes
                  ? "Animation preview active — stop playback to resume painting."
                  : readOnlyMessage
              }
              onReadOnlyWarn={handleReadOnlyWarn}
              tool={tool}
              brushSize={brushSize}
              pixelPerfect={prefs.pixelPerfect}
              dither2x2={prefs.dither2x2}
              shapeFilled={prefs.shapeFilled}
              checkerboard={prefs.checkerboard}
              symmetryX={prefs.symmetryX}
              symmetryColumn={Math.floor(canvasWidth / 2)}
              zoom={prefs.zoom}
              onZoomChange={(z) => updatePrefs({ zoom: z })}
              showGrid={prefs.showGrid}
              showFaceBoxes={prefs.showFaceBoxes}
              showLintOverlay={prefs.showLintOverlay}
              faceCheck={render.renderData?.faceCheck ?? null}
              anchor={render.renderData?.anchor ?? null}
              driftInfo={render.renderData?.driftInfo ?? null}
              aligning={history.aligning}
              onAutoAlign={() =>
                void history.handleAutoAlign(
                  render.renderData?.driftInfo ?? null,
                  render.renderData?.anchor ?? null
                )
              }
              palette={render.renderData?.palette ?? []}
              toneGrid={render.toneGrid}
              selectedColor={selectedColor}
              selectedMaterial={selectedMaterial}
              selectedTone={selectedTone}
              pixelsPerMeter={
                render.renderData?.pixelScale.pixelsPerMeter ?? 100
              }
              lintFlags={render.renderData?.lintFlags ?? []}
              selectionMask={selection.selectionMask}
              onSelectionMaskChange={selection.setSelectionMask}
              floatingSelection={selection.floatingSelection}
              onBeginDragFloating={selection.liftSelectionFromActiveLayer}
              onMoveFloating={selection.moveFloating}
              onFlipFloatingH={selection.flipFloatingH}
              onFlipFloatingV={selection.flipFloatingV}
              onRotateFloatingCW={selection.rotateFloatingCW}
              onCommitFloating={selection.commitFloatingSelection}
              onClearSelectionOrFloating={selection.clearSelectionOrFloating}
              onCopyFromBaseToRgba={selection.copyFromBaseToRgba}
              onPickSample={(sample) => {
                setSelectedColor(sample.hex);
                if (sample.material) setSelectedMaterial(sample.material);
                if (sample.tone !== undefined) setSelectedTone(sample.tone);
              }}
              onCommitRgbaBatch={history.handleCommitRgbaBatch}
              onCommitSemanticBatch={history.handleCommitSemanticBatch}
              onLockedWarn={handleLockedWarn}
              fitTrigger={fitTrigger}
            />

            {activeKind === "unitforge" && (
              <AnimScrubberBar
                open={anim.animOpen}
                onToggleOpen={() => anim.setAnimOpen((o) => !o)}
                clip={anim.clip}
                availableClips={anim.availableClips}
                onClipChange={anim.setClip}
                frameCount={anim.frameCount}
                onFrameCountChange={anim.setFrameCount}
                fps={anim.fps}
                onFpsChange={anim.setFps}
                playing={anim.playing}
                loading={anim.loading}
                animCache={anim.animCache}
                activeFrameIdx={anim.activeFrameIdx}
                onSelectFrameIdx={(idx) => {
                  anim.setPlaying(false);
                  anim.setActiveFrameIdx(idx);
                }}
                onLoadAndPlay={() => void anim.handleLoadAndPlayAnim()}
                onTogglePlay={() => anim.setPlaying((p) => !p)}
                onStopAnimPreview={anim.stopAnim}
              />
            )}
          </div>
        </div>
      </div>

      <RightInspector
        activeKind={activeKind}
        spec={spec}
        tier={selectedTier}
        onSelectTier={onSelectTier}
        backdropLayer={backdropLayer}
        onSelectBackdropLayer={setBackdropLayer}
        renderData={render.renderData}
        boardBytes={render.boardBytes}
        tierPreviews={render.tierPreviews}
        palette={render.renderData?.palette ?? []}
        selectedColor={selectedColor}
        selectedMaterial={selectedMaterial}
        selectedTone={selectedTone}
        onSelectSwatch={(mat, tone, hex) => {
          setSelectedMaterial(mat);
          setSelectedTone(tone);
          setSelectedColor(hex);
        }}
        onSelectCustomColor={(rgbaHex) => setSelectedColor(rgbaHex)}
        tierData={history.currentTierData}
        activeLayerKind={history.activeLayerKind}
        activeLayerId={history.activeLayerId}
        readOnly={isReadOnly}
        onionSource={onionSource}
        onionOpacity={onionOpacity}
        onOnionSourceChange={setOnionSource}
        onOnionOpacityChange={setOnionOpacity}
        onSelectLayer={history.setActiveLayer}
        onAddRgbaLayer={history.handleAddRgbaLayer}
        onAddSemanticLayer={history.handleAddSemanticLayer}
        onUpdateRgbaLayer={history.handleUpdateRgbaLayer}
        onUpdateSemanticLayer={history.handleUpdateSemanticLayer}
        onDeleteRgbaLayer={history.handleDeleteRgbaLayer}
        onDeleteSemanticLayer={history.handleDeleteSemanticLayer}
        onDuplicateRgbaLayer={history.handleDuplicateRgbaLayer}
        onMoveRgbaLayer={history.handleMoveRgbaLayer}
        tweaks={tweaks}
        onChangeTweaks={(next) => {
          setTweaks(next);
          history.setDirty(true);
        }}
        onResetTweaks={() => {
          setTweaks(createDefaultTweaks());
          history.setDirty(true);
        }}
        onCopySnippet={handleCopySnippet}
      />
    </div>
  );
}
