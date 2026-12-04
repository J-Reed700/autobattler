import { useMemo, useState } from "react";
import { RefreshCw } from "lucide-react";
import { studioApi } from "../api/client";
import type {
  ReviewBatchDetail,
  ReviewBatchSummary,
  ReviewDecision,
} from "../types/studio";

interface BatchFilmstripProps {
  batches: ReviewBatchSummary[];
  selectedBatchId: string;
  onSelectBatch: (batchId: string) => void;
  batchDetail: ReviewBatchDetail | null;
  selectedUnitId: string;
  onSelectUnit: (unitId: string) => void;
  loading: boolean;
  onRefresh: () => void;
}

const DECISION_LABELS: Record<ReviewDecision, string> = {
  pending: "Pending",
  approved: "Approved",
  needs_fix: "Needs Fix",
  redesign: "Redesign",
};

export function BatchFilmstrip({
  batches,
  selectedBatchId,
  onSelectBatch,
  batchDetail,
  selectedUnitId,
  onSelectUnit,
  loading,
  onRefresh,
}: BatchFilmstripProps) {
  const [filter, setFilter] = useState<ReviewDecision | "all">("all");

  const items = batchDetail?.items ?? [];

  const counts = useMemo(() => {
    let pending = 0;
    let approved = 0;
    let needs_fix = 0;
    let redesign = 0;
    for (const item of items) {
      const d = item.reviewState?.decision ?? "pending";
      if (d === "approved") approved++;
      else if (d === "needs_fix") needs_fix++;
      else if (d === "redesign") redesign++;
      else pending++;
    }
    return { total: items.length, pending, approved, needs_fix, redesign };
  }, [items]);

  const filteredItems = useMemo(() => {
    if (filter === "all") return items;
    return items.filter(
      (i) => (i.reviewState?.decision ?? "pending") === filter
    );
  }, [items, filter]);

  const reviewedCount = counts.total - counts.pending;

  return (
    <aside className="panel batch-filmstrip">
      <div className="panel-header">
        <span className="panel-title">Review Batches</span>
        <button
          type="button"
          className="icon-btn-xs"
          onClick={onRefresh}
          title="Refresh review queue"
        >
          <RefreshCw size={12} className={loading ? "spin" : ""} />
        </button>
      </div>

      <div className="batch-controls">
        <select
          className="select-sm batch-select"
          value={selectedBatchId}
          onChange={(e) => onSelectBatch(e.target.value)}
          aria-label="Select review batch"
        >
          {batches.length === 0 && <option value="">No batches in inbox</option>}
          {batches.map((b) => (
            <option key={b.batchId} value={b.batchId}>
              {b.title || b.batchId} ({b.total - b.pending}/{b.total})
            </option>
          ))}
        </select>

        {batchDetail && (
          <div className="progress-summary">
            <div className="progress-bar-track">
              <div
                className="progress-bar-fill"
                style={{
                  width:
                    counts.total > 0
                      ? `${Math.round((reviewedCount / counts.total) * 100)}%`
                      : "0%",
                }}
              />
            </div>
            <div className="progress-stats mono">
              <span>
                {reviewedCount}/{counts.total} reviewed
              </span>
              <span className="stat-ok">{counts.approved}✓</span>
              <span className="stat-warn">{counts.needs_fix}!</span>
              <span className="stat-bad">{counts.redesign}↺</span>
            </div>
          </div>
        )}

        <div className="filter-pills">
          {(["all", "pending", "needs_fix", "approved", "redesign"] as const).map(
            (f) => (
              <button
                key={f}
                type="button"
                className={`filter-pill ${filter === f ? "active" : ""}`}
                onClick={() => setFilter(f)}
              >
                {f === "all" ? "All" : DECISION_LABELS[f]}
              </button>
            )
          )}
        </div>
      </div>

      <div className="filmstrip-list" role="listbox" aria-label="Units in batch">
        {batches.length === 0 && !loading && (
          <div className="empty-state">
            No review batches found in <code>art/unitforge/reviews/inbox/</code>.
          </div>
        )}

        {filteredItems.map((item) => {
          const decision = item.reviewState?.decision ?? "pending";
          const annCount = item.reviewState?.annotations?.length ?? 0;
          const lintCount = item.lint?.flagCount ?? 0;
          const thumbRel =
            item.renders.standard ||
            item.renders.champion ||
            item.renders.elite ||
            item.renders.board ||
            "";
          const active = item.unitId === selectedUnitId;

          return (
            <button
              key={item.unitId}
              type="button"
              role="option"
              aria-selected={active}
              className={`filmstrip-card ${active ? "active" : ""}`}
              onClick={() => onSelectUnit(item.unitId)}
            >
              <div className="filmstrip-thumb-wrap">
                {thumbRel && batchDetail ? (
                  <img
                    src={studioApi.reviewFileUrl(batchDetail.batchId, thumbRel)}
                    alt={item.unitId}
                    className="filmstrip-thumb"
                    draggable={false}
                  />
                ) : (
                  <div className="filmstrip-thumb-empty" />
                )}
              </div>
              <div className="filmstrip-info">
                <div className="filmstrip-name">{item.unitId}</div>
                <div className="filmstrip-badges">
                  <span className={`decision-badge decision-${decision}`}>
                    {DECISION_LABELS[decision]}
                  </span>
                  {annCount > 0 && (
                    <span className="count-pill mono" title="Annotations">
                      #{annCount}
                    </span>
                  )}
                  {lintCount > 0 && (
                    <span className="lint-pill mono" title="Lint flags">
                      L{lintCount}
                    </span>
                  )}
                </div>
              </div>
            </button>
          );
        })}
      </div>
    </aside>
  );
}
