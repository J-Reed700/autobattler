import { useEffect, useRef } from "react";
import {
  AlertTriangle,
  Check,
  Paintbrush,
  RotateCcw,
  Trash2,
} from "lucide-react";
import type {
  AnnotationCategory,
  AnnotationSeverity,
  RenderTier,
  ReviewAnnotation,
  ReviewBatchItem,
  ReviewDecision,
  TierId,
} from "../types/studio";

const CATEGORIES: AnnotationCategory[] = [
  "Silhouette",
  "Weapon/Grip",
  "Anatomy/Limbs",
  "Helmet/Face",
  "Palette/Contrast",
  "Outline/Lint",
  "Other",
];

const SEVERITIES: AnnotationSeverity[] = ["Critical", "Major", "Polish"];

interface MarkupNotesPanelProps {
  item: ReviewBatchItem;
  selectedAnnotationId: number | null;
  focusNewAnnotationId: number | null;
  onSelectAnnotation: (id: number | null) => void;
  onUpdateAnnotation: (id: number, patch: Partial<ReviewAnnotation>) => void;
  onDeleteAnnotation: (id: number) => void;
  onSetDecision: (decision: ReviewDecision) => void;
  onChangeOverallNote: (note: string) => void;
  onOpenInEditor: (unitId: string, tier: TierId) => void;
  focusedTier: RenderTier | null;
  savingState: boolean;
}

export function MarkupNotesPanel({
  item,
  selectedAnnotationId,
  focusNewAnnotationId,
  onSelectAnnotation,
  onUpdateAnnotation,
  onDeleteAnnotation,
  onSetDecision,
  onChangeOverallNote,
  onOpenInEditor,
  focusedTier,
  savingState,
}: MarkupNotesPanelProps) {
  const noteRefs = useRef<Record<number, HTMLTextAreaElement | null>>({});

  useEffect(() => {
    if (focusNewAnnotationId !== null) {
      const el = noteRefs.current[focusNewAnnotationId];
      if (el) {
        el.focus();
      }
    }
  }, [focusNewAnnotationId]);

  const state = item.reviewState;
  const targetEditorTier: TierId =
    focusedTier === "standard" ||
    focusedTier === "elite" ||
    focusedTier === "champion"
      ? focusedTier
      : "champion";

  return (
    <aside className="panel markup-panel">
      <div className="panel-header">
        <div className="markup-header-info">
          <div className="panel-title truncate">{item.unitId}</div>
          {item.designFile && (
            <div className="panel-subtitle mono truncate" title={item.designFile}>
              {item.designFile}
            </div>
          )}
        </div>
        <span className="panel-meta nowrap">
          {savingState ? "Saving…" : "Auto-saved"}
        </span>
      </div>

      {/* Unit Metadata & Agent Notes */}
      {(item.agentNotes || item.faceCheck?.raw || (item.lint?.flagCount ?? 0) > 0) && (
        <div className="review-meta-box">
          {item.agentNotes && (
            <p className="agent-notes">{item.agentNotes}</p>
          )}
          <div className="meta-pills">
            {item.faceCheck?.raw && (
              <span
                className={`meta-chip mono ${
                  (item.faceCheck.droppedCount ?? 0) > 0 ? "warn" : "ok"
                }`}
              >
                Faces: {item.faceCheck.droppedCount ?? 0} dropped
              </span>
            )}
            {item.lint && (
              <span
                className={`meta-chip mono ${
                  (item.lint.flagCount ?? 0) > 0 ? "warn" : "ok"
                }`}
              >
                Lint: {item.lint.flagCount ?? 0}
              </span>
            )}
            {state.overrideFile && (
              <span className="meta-chip ok mono">.pfo linked</span>
            )}
          </div>
        </div>
      )}

      {/* Decision Action Bar */}
      <div className="decision-bar">
        <button
          type="button"
          className={`decision-btn approve ${
            state.decision === "approved" ? "active" : ""
          }`}
          onClick={() => onSetDecision("approved")}
        >
          <Check size={13} />
          <span>Approve</span>
        </button>
        <button
          type="button"
          className={`decision-btn needs-fix ${
            state.decision === "needs_fix" ? "active" : ""
          }`}
          onClick={() => onSetDecision("needs_fix")}
        >
          <AlertTriangle size={13} />
          <span>Needs Fix</span>
        </button>
        <button
          type="button"
          className={`decision-btn redesign ${
            state.decision === "redesign" ? "active" : ""
          }`}
          onClick={() => onSetDecision("redesign")}
        >
          <RotateCcw size={13} />
          <span>Redesign</span>
        </button>
      </div>

      <button
        type="button"
        className="btn btn-secondary btn-full open-editor-btn"
        onClick={() => onOpenInEditor(item.unitId, targetEditorTier)}
      >
        <Paintbrush size={13} />
        <span>Open in Pixel Editor ({targetEditorTier})</span>
      </button>

      {/* Overall Note */}
      <div className="overall-note-box">
        <label className="field-label" htmlFor="overall-note-input">
          Unit Summary Note
        </label>
        <textarea
          id="overall-note-input"
          rows={2}
          value={state.overallNote ?? ""}
          onChange={(e) => onChangeOverallNote(e.target.value)}
          placeholder="Overall silhouette, proportions, or tier progression notes..."
        />
      </div>

      {/* Numbered Annotation Cards */}
      <div className="panel-header subheader">
        <span className="panel-title">Markup Callouts</span>
        <span className="panel-meta mono">{state.annotations.length}</span>
      </div>

      <div className="annotation-list">
        {state.annotations.length === 0 && (
          <div className="empty-state">
            Draw on any tier with <b>Lasso (C)</b>, <b>Box (R)</b>,{" "}
            <b>Arrow (A)</b>, or <b>Pin (P)</b> to create pixel-exact markup.
          </div>
        )}

        {state.annotations.map((ann) => {
          const isSelected = ann.id === selectedAnnotationId;
          return (
            <div
              key={ann.id}
              className={`ann-card ${isSelected ? "selected" : ""}`}
              onClick={() => onSelectAnnotation(ann.id)}
            >
              <div className="ann-card-header">
                <span className={`ann-num sev-${ann.severity.toLowerCase()}`}>
                  #{ann.id}
                </span>
                <span className="ann-tier-badge">{ann.tier}</span>
                <span className="ann-coords mono">
                  [{ann.bboxPx[0]},{ann.bboxPx[1]} {ann.bboxPx[2]}×{ann.bboxPx[3]}]
                </span>
                <label
                  className="all-tiers-check"
                  onClick={(e) => e.stopPropagation()}
                  title="Show across all tiers"
                >
                  <input
                    type="checkbox"
                    checked={ann.allTiers}
                    onChange={(e) =>
                      onUpdateAnnotation(ann.id, { allTiers: e.target.checked })
                    }
                  />
                  <span>All</span>
                </label>
                <button
                  type="button"
                  className="icon-btn-xs danger"
                  onClick={(e) => {
                    e.stopPropagation();
                    onDeleteAnnotation(ann.id);
                  }}
                  title="Delete annotation"
                >
                  <Trash2 size={12} />
                </button>
              </div>

              <div
                className="ann-card-meta"
                onClick={(e) => e.stopPropagation()}
              >
                <select
                  className="select-xs"
                  value={ann.category}
                  onChange={(e) =>
                    onUpdateAnnotation(ann.id, { category: e.target.value })
                  }
                  aria-label="Annotation category"
                >
                  {CATEGORIES.map((cat) => (
                    <option key={cat} value={cat}>
                      {cat}
                    </option>
                  ))}
                </select>

                <div className="severity-pills">
                  {SEVERITIES.map((sev) => (
                    <button
                      key={sev}
                      type="button"
                      className={`sev-pill sev-${sev.toLowerCase()} ${
                        ann.severity === sev ? "active" : ""
                      }`}
                      onClick={() =>
                        onUpdateAnnotation(ann.id, { severity: sev })
                      }
                    >
                      {sev}
                    </button>
                  ))}
                </div>
              </div>

              <textarea
                ref={(el) => {
                  noteRefs.current[ann.id] = el;
                }}
                rows={2}
                value={ann.note}
                onChange={(e) =>
                  onUpdateAnnotation(ann.id, { note: e.target.value })
                }
                placeholder="Describe exact fix for this region..."
              />
            </div>
          );
        })}
      </div>
    </aside>
  );
}
