import { useCallback, useEffect, useMemo, useRef, useState } from "react";
import { Download } from "lucide-react";
import { studioApi } from "../api/client";
import type {
  ExportBundleResponse,
  RenderTier,
  ReviewAnnotation,
  ReviewBatchDetail,
  ReviewBatchSummary,
  ReviewDecision,
  ReviewTool,
  TierId,
  UnitReviewState,
} from "../types/studio";
import { BatchFilmstrip } from "./BatchFilmstrip";
import { ExportModal } from "./ExportModal";
import { MarkupNotesPanel } from "./MarkupNotesPanel";
import { TierComparisonViewer } from "./TierComparisonViewer";

interface ReviewWorkspaceProps {
  active: boolean;
  batches: ReviewBatchSummary[];
  loadingBatches: boolean;
  onRefreshBatches: () => void;
  onOpenInEditor: (unitId: string, tier: TierId) => void;
  onToast: (kind: "info" | "success" | "error", text: string) => void;
  refreshSignal: number;
}

export function ReviewWorkspace({
  active,
  batches,
  loadingBatches,
  onRefreshBatches,
  onOpenInEditor,
  onToast,
  refreshSignal,
}: ReviewWorkspaceProps) {
  const [selectedBatchId, setSelectedBatchId] = useState("");
  const [batchDetail, setBatchDetail] = useState<ReviewBatchDetail | null>(null);
  const [selectedUnitId, setSelectedUnitId] = useState("");
  const [focusedTier, setFocusedTier] = useState<RenderTier | null>(null);
  const [tool, setTool] = useState<ReviewTool>("lasso");
  const [selectedAnnId, setSelectedAnnId] = useState<number | null>(null);
  const [focusNewAnnId, setFocusNewAnnId] = useState<number | null>(null);
  const [swipeEnabled, setSwipeEnabled] = useState(false);
  const [blinkBefore, setBlinkBefore] = useState(false);
  const [savingUnit, setSavingUnit] = useState(false);
  const [exporting, setExporting] = useState(false);
  const [exportResult, setExportResult] = useState<ExportBundleResponse | null>(null);

  const saveTimersRef = useRef<Map<string, number>>(new Map());
  const pendingSavesRef = useRef<
    Map<string, { batchId: string; unitId: string; state: UnitReviewState }>
  >(new Map());

  useEffect(() => {
    const timers = saveTimersRef.current;
    return () => {
      for (const id of timers.values()) {
        window.clearTimeout(id);
      }
      timers.clear();
    };
  }, []);

  // Auto-select first batch
  useEffect(() => {
    if (!selectedBatchId && batches.length > 0) {
      setSelectedBatchId(batches[0].batchId);
    } else if (
      selectedBatchId &&
      batches.length > 0 &&
      !batches.some((b) => b.batchId === selectedBatchId)
    ) {
      setSelectedBatchId(batches[0].batchId);
    }
  }, [batches, selectedBatchId]);

  const loadBatchDetail = useCallback(
    async (batchId: string) => {
      if (!batchId) {
        setBatchDetail(null);
        return;
      }
      try {
        const detail = await studioApi.getReviewBatch(batchId);
        setBatchDetail(detail);
        setSelectedUnitId((prev) => {
          if (prev && detail.items.some((i) => i.unitId === prev)) return prev;
          return detail.items[0]?.unitId ?? "";
        });
      } catch (err) {
        onToast(
          "error",
          err instanceof Error ? err.message : `Failed to load batch ${batchId}`
        );
      }
    },
    [onToast]
  );

  useEffect(() => {
    if (selectedBatchId) {
      void loadBatchDetail(selectedBatchId);
    }
  }, [selectedBatchId, refreshSignal, loadBatchDetail]);

  const currentItem = useMemo(() => {
    if (!batchDetail) return null;
    return (
      batchDetail.items.find((i) => i.unitId === selectedUnitId) ??
      batchDetail.items[0] ??
      null
    );
  }, [batchDetail, selectedUnitId]);

  const persistReviewState = useCallback(
    async (batchId: string, unitId: string, state: UnitReviewState) => {
      pendingSavesRef.current.delete(`${batchId}:${unitId}`);
      setSavingUnit(true);
      try {
        await studioApi.saveUnitReview(batchId, unitId, state);
        onRefreshBatches();
      } catch (err) {
        onToast(
          "error",
          err instanceof Error ? err.message : "Failed to save review update"
        );
      } finally {
        setSavingUnit(false);
      }
    },
    [onRefreshBatches, onToast]
  );

  const flushPendingSaves = useCallback(async () => {
    for (const id of saveTimersRef.current.values()) {
      window.clearTimeout(id);
    }
    saveTimersRef.current.clear();

    const entries = Array.from(pendingSavesRef.current.values());
    if (entries.length === 0) return;
    await Promise.all(
      entries.map((entry) =>
        persistReviewState(entry.batchId, entry.unitId, entry.state)
      )
    );
  }, [persistReviewState]);

  const updateCurrentUnitState = useCallback(
    (mutator: (prev: UnitReviewState) => UnitReviewState, immediate = false) => {
      if (!batchDetail || !currentItem) return;
      const bId = batchDetail.batchId;
      const uId = currentItem.unitId;
      const key = `${bId}:${uId}`;
      const prevState: UnitReviewState = currentItem.reviewState ?? {
        decision: "pending",
        overallNote: "",
        overrideFile: null,
        updatedAt: new Date().toISOString(),
        annotations: [],
      };
      const nextState: UnitReviewState = {
        ...mutator(prevState),
        updatedAt: new Date().toISOString(),
      };

      setBatchDetail((prev) => {
        if (!prev || prev.batchId !== bId) return prev;
        return {
          ...prev,
          items: prev.items.map((it) =>
            it.unitId === uId ? { ...it, reviewState: nextState } : it
          ),
        };
      });

      const existingTimer = saveTimersRef.current.get(key);
      if (existingTimer !== undefined) {
        window.clearTimeout(existingTimer);
        saveTimersRef.current.delete(key);
      }
      if (immediate) {
        void persistReviewState(bId, uId, nextState);
      } else {
        pendingSavesRef.current.set(key, { batchId: bId, unitId: uId, state: nextState });
        const timerId = window.setTimeout(() => {
          saveTimersRef.current.delete(key);
          void persistReviewState(bId, uId, nextState);
        }, 350);
        saveTimersRef.current.set(key, timerId);
      }
    },
    [batchDetail, currentItem, persistReviewState]
  );

  const handleCreateAnnotation = useCallback(
    (draft: Omit<ReviewAnnotation, "id" | "category" | "severity" | "note">) => {
      let createdId = 1;
      updateCurrentUnitState((prev) => {
        const maxId = prev.annotations.reduce((m, a) => Math.max(m, a.id), 0);
        createdId = maxId + 1;
        const newAnn: ReviewAnnotation = {
          ...draft,
          id: createdId,
          category: "Silhouette",
          severity: "Major",
          note: "",
        };
        return {
          ...prev,
          annotations: [...prev.annotations, newAnn],
        };
      }, true);
      setSelectedAnnId(createdId);
      setFocusNewAnnId(createdId);
    },
    [updateCurrentUnitState]
  );

  const handleExport = async () => {
    if (!batchDetail) return;
    setExporting(true);
    try {
      await flushPendingSaves();
      const res = await studioApi.exportReviewBatch(batchDetail.batchId);
      setExportResult(res);
      try {
        await navigator.clipboard.writeText(res.promptMarkdown);
        onToast("success", "Exported feedback bundle & copied agent prompt to clipboard");
      } catch {
        onToast("success", "Exported feedback bundle (click Copy Prompt in modal)");
      }
    } catch (err) {
      onToast(
        "error",
        err instanceof Error ? err.message : "Failed to export feedback bundle"
      );
    } finally {
      setExporting(false);
    }
  };

  // Keyboard shortcuts for Review & Annotate
  useEffect(() => {
    if (!active) return;
    const onKeyDown = (e: KeyboardEvent) => {
      if (isEditableTarget(e.target)) return;
      if (e.metaKey || e.ctrlKey) return;

      const items = batchDetail?.items ?? [];
      const curIdx = items.findIndex((i) => i.unitId === currentItem?.unitId);

      switch (e.key.toLowerCase()) {
        case "v":
          setTool("select");
          break;
        case "c":
          setTool("lasso");
          break;
        case "r":
          setTool("box");
          break;
        case "a":
          setTool("arrow");
          break;
        case "p":
          setTool("pin");
          break;
        case "\\":
          setSwipeEnabled((v) => !v);
          break;
        case " ":
          e.preventDefault();
          setBlinkBefore((v) => !v);
          break;
        case "j":
        case "arrowdown":
          if (curIdx >= 0 && curIdx + 1 < items.length) {
            e.preventDefault();
            setSelectedUnitId(items[curIdx + 1].unitId);
          }
          break;
        case "k":
        case "arrowup":
          if (curIdx > 0) {
            e.preventDefault();
            setSelectedUnitId(items[curIdx - 1].unitId);
          }
          break;
        case "escape":
          if (focusedTier) setFocusedTier(null);
          else setTool("select");
          break;
      }
    };
    window.addEventListener("keydown", onKeyDown);
    return () => window.removeEventListener("keydown", onKeyDown);
  }, [active, batchDetail, currentItem, focusedTier]);

  return (
    <div className="workspace-review">
      <div className="review-main">
        <BatchFilmstrip
          batches={batches}
          selectedBatchId={selectedBatchId}
          onSelectBatch={setSelectedBatchId}
          batchDetail={batchDetail}
          selectedUnitId={currentItem?.unitId ?? ""}
          onSelectUnit={(id) => {
            setSelectedUnitId(id);
            setSelectedAnnId(null);
          }}
          loading={loadingBatches}
          onRefresh={() => {
            onRefreshBatches();
            if (selectedBatchId) void loadBatchDetail(selectedBatchId);
          }}
        />

        {batchDetail && currentItem ? (
          <>
            <TierComparisonViewer
              batchId={batchDetail.batchId}
              item={currentItem}
              tool={tool}
              onToolChange={setTool}
              focusedTier={focusedTier}
              onFocusTier={setFocusedTier}
              selectedAnnotationId={selectedAnnId}
              onSelectAnnotation={setSelectedAnnId}
              onCreateAnnotation={handleCreateAnnotation}
              swipeEnabled={swipeEnabled}
              onToggleSwipe={() => setSwipeEnabled((v) => !v)}
              blinkBefore={blinkBefore}
              onToggleBlink={() => setBlinkBefore((v) => !v)}
            />

            <MarkupNotesPanel
              item={currentItem}
              selectedAnnotationId={selectedAnnId}
              focusNewAnnotationId={focusNewAnnId}
              onSelectAnnotation={setSelectedAnnId}
              onUpdateAnnotation={(annId, patch) =>
                updateCurrentUnitState(
                  (prev) => ({
                    ...prev,
                    annotations: prev.annotations.map((a) =>
                      a.id === annId ? { ...a, ...patch } : a
                    ),
                  }),
                  false
                )
              }
              onDeleteAnnotation={(annId) => {
                updateCurrentUnitState(
                  (prev) => ({
                    ...prev,
                    annotations: prev.annotations.filter((a) => a.id !== annId),
                  }),
                  true
                );
                if (selectedAnnId === annId) setSelectedAnnId(null);
              }}
              onSetDecision={(decision: ReviewDecision) =>
                updateCurrentUnitState((prev) => ({ ...prev, decision }), true)
              }
              onChangeOverallNote={(overallNote) =>
                updateCurrentUnitState(
                  (prev) => ({ ...prev, overallNote }),
                  false
                )
              }
              onOpenInEditor={onOpenInEditor}
              focusedTier={focusedTier}
              savingState={savingUnit}
            />
          </>
        ) : (
          <div className="review-empty-main">
            <p>Select or submit a review batch to inspect renders and draw pixel annotations.</p>
          </div>
        )}
      </div>

      <footer className="export-bar">
        <div className="export-bar-info">
          {batchDetail ? (
            <>
              <span className="mono">{batchDetail.batchId}</span>
              {batchDetail.sourceWorktree && (
                <span className="muted mono truncate">
                  {batchDetail.sourceWorktree}
                </span>
              )}
            </>
          ) : (
            <span className="muted">No active review batch</span>
          )}
        </div>
        <button
          type="button"
          className="btn btn-primary btn-sm"
          disabled={!batchDetail || exporting}
          onClick={() => void handleExport()}
        >
          <Download size={14} />
          <span>
            {exporting
              ? "Exporting Bundle…"
              : "Export Feedback Bundle & Copy Agent Prompt"}
          </span>
        </button>
      </footer>

      <ExportModal result={exportResult} onClose={() => setExportResult(null)} />
    </div>
  );
}

function isEditableTarget(target: EventTarget | null): boolean {
  if (!(target instanceof HTMLElement)) return false;
  const tag = target.tagName;
  return tag === "INPUT" || tag === "TEXTAREA" || tag === "SELECT" || target.isContentEditable;
}
