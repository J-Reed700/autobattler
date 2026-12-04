import { useCallback, useEffect, useMemo, useRef, useState } from "react";
import { studioApi } from "./api/client";
import { connectStudioWs, type WsConnectionStatus } from "./api/ws";
import { ArenaLineupWorkspace } from "./arena/ArenaLineupWorkspace";
import { PartsKitModal } from "./components/PartsKitModal";
import { ShortcutsModal } from "./components/ShortcutsModal";
import { ToastBar, type ToastMessage } from "./components/ToastBar";
import { TopNavBar } from "./components/TopNavBar";
import { StudioEditorWorkspace } from "./editor/StudioEditorWorkspace";
import { ReviewWorkspace } from "./review/ReviewWorkspace";
import { setEnumMetadata } from "./utils/pixelMath";
import type {
  AssetSummary,
  ReviewBatchSummary,
  TierId,
  WorkspaceMode,
  WsStudioEvent,
} from "./types/studio";

export function App() {
  const [mode, setMode] = useState<WorkspaceMode>("editor");
  const [wsStatus, setWsStatus] = useState<WsConnectionStatus>("connecting");
  const [rebuilding, setRebuilding] = useState(false);
  const [exportingSprites, setExportingSprites] = useState(false);
  const [syncingGodot, setSyncingGodot] = useState(false);
  const [reloadTrigger, setReloadTrigger] = useState(0);
  const [reviewRefreshSignal, setReviewRefreshSignal] = useState(0);

  const [assets, setAssets] = useState<AssetSummary[]>([]);
  const [assetsLoading, setAssetsLoading] = useState(true);
  const [assetsError, setAssetsError] = useState<string | null>(null);
  const [selectedUnitId, setSelectedUnitId] = useState("");
  const [selectedAssetKind, setSelectedAssetKind] = useState("unitforge");
  const [selectedTier, setSelectedTier] = useState<TierId>("standard");

  const [reviews, setReviews] = useState<ReviewBatchSummary[]>([]);
  const [reviewsLoading, setReviewsLoading] = useState(false);
  const [shortcutsOpen, setShortcutsOpen] = useState(false);
  const [partsKitOpen, setPartsKitOpen] = useState(false);

  const [toasts, setToasts] = useState<ToastMessage[]>([]);
  const toastIdRef = useRef(0);

  const pushToast = useCallback(
    (kind: "info" | "success" | "error", text: string) => {
      const id = ++toastIdRef.current;
      setToasts((prev) => [...prev.slice(-3), { id, kind, text }]);
      window.setTimeout(() => {
        setToasts((prev) => prev.filter((t) => t.id !== id));
      }, 4500);
    },
    []
  );

  const fetchAssets = useCallback(async () => {
    setAssetsLoading(true);
    setAssetsError(null);
    try {
      const list = await studioApi.listAssets();
      setAssets(list);
      setSelectedUnitId((prev) => prev || list[0]?.unitId || "");
      setSelectedAssetKind((prev) => prev || list[0]?.assetKind || "unitforge");
    } catch (err) {
      setAssetsError(
        err instanceof Error ? err.message : "Failed to load /api/assets"
      );
    } finally {
      setAssetsLoading(false);
    }
  }, []);

  const fetchReviews = useCallback(async () => {
    setReviewsLoading(true);
    try {
      const list = await studioApi.listReviews();
      setReviews(list);
    } catch {
      // Server may not be running during standalone build checks
    } finally {
      setReviewsLoading(false);
    }
  }, []);

  const fetchMetadata = useCallback(async () => {
    try {
      const meta = await studioApi.getMetadata();
      setEnumMetadata(meta.toneKinds ?? [], meta.materialSlots ?? []);
    } catch {
      // Server may not be running during standalone build checks
    }
  }, []);

  useEffect(() => {
    void fetchAssets();
    void fetchReviews();
    void fetchMetadata();
  }, [fetchAssets, fetchReviews, fetchMetadata]);

  useEffect(() => {
    const onKeyDown = (e: KeyboardEvent) => {
      if (e.target instanceof HTMLElement) {
        const tag = e.target.tagName;
        if (
          tag === "INPUT" ||
          tag === "TEXTAREA" ||
          tag === "SELECT" ||
          e.target.isContentEditable
        ) {
          return;
        }
      }
      if (e.key === "?") {
        e.preventDefault();
        setShortcutsOpen((v) => !v);
      } else if (e.key === "Escape" && shortcutsOpen) {
        setShortcutsOpen(false);
      }
    };
    window.addEventListener("keydown", onKeyDown);
    return () => window.removeEventListener("keydown", onKeyDown);
  }, [shortcutsOpen]);

  useEffect(() => {
    const handleEvent = (ev: WsStudioEvent) => {
      switch (ev.type) {
        case "batch_submitted": {
          const batchId = String(ev.payload?.batchId ?? "new batch");
          pushToast("info", `New review batch submitted: ${batchId}`);
          void fetchReviews();
          setReviewRefreshSignal((n) => n + 1);
          break;
        }
        case "review_updated":
          void fetchReviews();
          break;
        case "override_saved": {
          const uid = String(ev.payload?.unitId ?? "");
          const kind = String(ev.payload?.assetKind ?? "unitforge");
          if (uid) {
            setAssets((prev) =>
              prev.map((a) =>
                a.unitId === uid && (a.assetKind || "unitforge") === kind
                  ? { ...a, hasOverride: true }
                  : a
              )
            );
          }
          break;
        }
        case "harness_reloaded":
          pushToast("success", "Harness.dll hot-reloaded");
          void fetchMetadata();
          setReloadTrigger((n) => n + 1);
          break;
        case "batch_exported":
          pushToast("success", "Review feedback bundle exported");
          break;
      }
    };

    return connectStudioWs(handleEvent, setWsStatus);
  }, [fetchReviews, fetchMetadata, pushToast]);

  const handleRebuildHarness = async () => {
    setRebuilding(true);
    try {
      const res = await studioApi.rebuildHarness();
      if (res.ok) {
        pushToast("success", `Harness rebuilt in ${res.elapsedMs}ms`);
        setReloadTrigger((n) => n + 1);
      } else {
        const firstDiag = res.diagnostics?.[0] || "Build reported errors";
        pushToast("error", `Harness rebuild failed: ${firstDiag}`);
      }
    } catch (err) {
      pushToast(
        "error",
        err instanceof Error ? err.message : "Harness rebuild failed"
      );
    } finally {
      setRebuilding(false);
    }
  };

  const handleExportSprites = async (scope: "current" | "overridden" | "all") => {
    setExportingSprites(true);
    try {
      const req =
        scope === "current"
          ? { unitId: selectedUnitId }
          : scope === "overridden"
            ? { onlyOverridden: true }
            : {};
      const res = await studioApi.exportSprites(req);
      pushToast(
        "success",
        `Exported ${res.exportedUnits} unit(s) (${res.files.length} PNGs) → ${res.exportDir}`
      );
    } catch (err) {
      pushToast(
        "error",
        err instanceof Error ? err.message : "Sprite export failed"
      );
    } finally {
      setExportingSprites(false);
    }
  };

  const handleSyncGodot = async (scope: "current" | "overridden" | "all") => {
    setSyncingGodot(true);
    try {
      const req =
        scope === "current"
          ? { unitId: selectedUnitId }
          : scope === "overridden"
            ? { onlyOverridden: true }
            : {};
      const res = await studioApi.exportGodot(req);
      pushToast(
        "success",
        `Synced ${res.exportedUnits} unit(s) (${res.files.length} PNGs) → ${res.exportDir}`
      );
    } catch (err) {
      pushToast(
        "error",
        err instanceof Error ? err.message : "Godot asset sync failed"
      );
    } finally {
      setSyncingGodot(false);
    }
  };

  const pendingReviewCount = useMemo(
    () => reviews.reduce((sum, b) => sum + (b.pending ?? 0), 0),
    [reviews]
  );

  const handleOpenInEditor = useCallback((unitId: string, tier: TierId) => {
    setSelectedUnitId(unitId);
    setSelectedAssetKind("unitforge");
    setSelectedTier(tier);
    setMode("editor");
  }, []);

  return (
    <div className="studio-shell">
      <TopNavBar
        mode={mode}
        onModeChange={setMode}
        pendingReviewCount={pendingReviewCount}
        wsStatus={wsStatus}
        rebuilding={rebuilding}
        exportingSprites={exportingSprites}
        syncingGodot={syncingGodot}
        currentUnitId={selectedUnitId}
        currentAssetKind={selectedAssetKind}
        onRebuildHarness={() => void handleRebuildHarness()}
        onExportSprites={(scope) => void handleExportSprites(scope)}
        onSyncGodot={(scope) => void handleSyncGodot(scope)}
        onOpenPartsKit={() => setPartsKitOpen(true)}
        onOpenShortcuts={() => setShortcutsOpen(true)}
      />

      <div className="studio-body">
        <div
          className={
            mode === "editor" ? "workspace-pane active" : "workspace-pane hidden"
          }
        >
          <StudioEditorWorkspace
            active={mode === "editor"}
            assets={assets}
            assetsLoading={assetsLoading}
            assetsError={assetsError}
            onRetryAssets={() => void fetchAssets()}
            selectedUnitId={selectedUnitId}
            selectedAssetKind={selectedAssetKind}
            selectedTier={selectedTier}
            onSelectAsset={(unitId, assetKind) => {
              setSelectedUnitId(unitId);
              setSelectedAssetKind(assetKind);
            }}
            onSelectTier={setSelectedTier}
            onOverrideSaved={(unitId, assetKind, hasOverride) => {
              setAssets((prev) =>
                prev.map((a) =>
                  a.unitId === unitId && (a.assetKind || "unitforge") === assetKind
                    ? { ...a, hasOverride }
                    : a
                )
              );
            }}
            onToast={pushToast}
            reloadTrigger={reloadTrigger}
          />
        </div>

        <div
          className={
            mode === "review" ? "workspace-pane active" : "workspace-pane hidden"
          }
        >
          <ReviewWorkspace
            active={mode === "review"}
            batches={reviews}
            loadingBatches={reviewsLoading}
            onRefreshBatches={() => void fetchReviews()}
            onOpenInEditor={handleOpenInEditor}
            onToast={pushToast}
            refreshSignal={reviewRefreshSignal}
          />
        </div>

        <div
          className={
            mode === "arena" ? "workspace-pane active" : "workspace-pane hidden"
          }
        >
          <ArenaLineupWorkspace
            active={mode === "arena"}
            assets={assets}
            onOpenInEditor={handleOpenInEditor}
            onToast={pushToast}
          />
        </div>
      </div>

      <ToastBar
        toasts={toasts}
        onDismiss={(id) => setToasts((prev) => prev.filter((t) => t.id !== id))}
      />
      <ShortcutsModal open={shortcutsOpen} onClose={() => setShortcutsOpen(false)} />
      <PartsKitModal
        open={partsKitOpen}
        onClose={() => setPartsKitOpen(false)}
        onOpenUnit={(unitId) => handleOpenInEditor(unitId, "standard")}
        onToast={pushToast}
      />
    </div>
  );
}
