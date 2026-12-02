import { useCallback, useEffect, useMemo, useRef, useState } from "react";
import { studioApi } from "./api/client";
import { connectStudioWs, type WsConnectionStatus } from "./api/ws";
import { ShortcutsModal } from "./components/ShortcutsModal";
import { ToastBar, type ToastMessage } from "./components/ToastBar";
import { TopNavBar } from "./components/TopNavBar";
import { StudioEditorWorkspace } from "./editor/StudioEditorWorkspace";
import { ReviewWorkspace } from "./review/ReviewWorkspace";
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
  const [reloadTrigger, setReloadTrigger] = useState(0);
  const [reviewRefreshSignal, setReviewRefreshSignal] = useState(0);

  const [assets, setAssets] = useState<AssetSummary[]>([]);
  const [assetsLoading, setAssetsLoading] = useState(true);
  const [assetsError, setAssetsError] = useState<string | null>(null);
  const [selectedUnitId, setSelectedUnitId] = useState("");
  const [selectedTier, setSelectedTier] = useState<TierId>("standard");

  const [reviews, setReviews] = useState<ReviewBatchSummary[]>([]);
  const [reviewsLoading, setReviewsLoading] = useState(false);
  const [shortcutsOpen, setShortcutsOpen] = useState(false);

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
      // Server may not be started yet during standalone frontend check
    } finally {
      setReviewsLoading(false);
    }
  }, []);

  useEffect(() => {
    void fetchAssets();
    void fetchReviews();
  }, [fetchAssets, fetchReviews]);

  useEffect(() => {
    const onKeyDown = (e: KeyboardEvent) => {
      if (e.target instanceof HTMLElement) {
        const tag = e.target.tagName;
        if (tag === "INPUT" || tag === "TEXTAREA" || tag === "SELECT" || e.target.isContentEditable) {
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
          if (uid) {
            setAssets((prev) =>
              prev.map((a) => (a.unitId === uid ? { ...a, hasOverride: true } : a))
            );
          }
          break;
        }
        case "harness_reloaded":
          pushToast("success", "Harness.dll hot-reloaded");
          setReloadTrigger((n) => n + 1);
          break;
        case "batch_exported":
          pushToast("success", "Review feedback bundle exported");
          break;
      }
    };

    return connectStudioWs(handleEvent, setWsStatus);
  }, [fetchReviews, pushToast]);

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

  const pendingReviewCount = useMemo(
    () => reviews.reduce((sum, b) => sum + (b.pending ?? 0), 0),
    [reviews]
  );

  const handleOpenInEditor = useCallback((unitId: string, tier: TierId) => {
    setSelectedUnitId(unitId);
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
        onRebuildHarness={() => void handleRebuildHarness()}
        onOpenShortcuts={() => setShortcutsOpen(true)}
      />

      <div className="studio-body">
        <div className={mode === "editor" ? "workspace-pane active" : "workspace-pane hidden"}>
          <StudioEditorWorkspace
            active={mode === "editor"}
            assets={assets}
            assetsLoading={assetsLoading}
            assetsError={assetsError}
            onRetryAssets={() => void fetchAssets()}
            selectedUnitId={selectedUnitId}
            selectedTier={selectedTier}
            onSelectUnitId={setSelectedUnitId}
            onSelectTier={setSelectedTier}
            onOverrideSaved={(unitId, hasOverride) => {
              setAssets((prev) =>
                prev.map((a) => (a.unitId === unitId ? { ...a, hasOverride } : a))
              );
            }}
            onToast={pushToast}
            reloadTrigger={reloadTrigger}
          />
        </div>

        <div className={mode === "review" ? "workspace-pane active" : "workspace-pane hidden"}>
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
      </div>

      <ToastBar
        toasts={toasts}
        onDismiss={(id) => setToasts((prev) => prev.filter((t) => t.id !== id))}
      />
      <ShortcutsModal open={shortcutsOpen} onClose={() => setShortcutsOpen(false)} />
    </div>
  );
}
