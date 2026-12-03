import { useEffect, useMemo, useState } from "react";
import { Blocks, Copy, Search, X } from "lucide-react";
import { studioApi } from "../api/client";
import type { PartSummary } from "../types/studio";

interface PartsKitModalProps {
  open: boolean;
  onClose: () => void;
  onOpenUnit: (unitId: string) => void;
  onToast: (kind: "info" | "success" | "error", text: string) => void;
}

export function PartsKitModal({
  open,
  onClose,
  onOpenUnit,
  onToast,
}: PartsKitModalProps) {
  const [parts, setParts] = useState<PartSummary[]>([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [query, setQuery] = useState("");

  useEffect(() => {
    if (!open || parts.length > 0) return;
    let cancelled = false;
    setLoading(true);
    setError(null);
    void studioApi
      .listParts()
      .then((res) => {
        if (!cancelled) setParts(res);
      })
      .catch((err) => {
        if (!cancelled) {
          setError(err instanceof Error ? err.message : "Failed to load /api/parts");
        }
      })
      .finally(() => {
        if (!cancelled) setLoading(false);
      });
    return () => {
      cancelled = true;
    };
  }, [open, parts.length]);

  const filtered = useMemo(() => {
    const q = query.trim().toLowerCase();
    if (!q) return parts;
    return parts.filter(
      (p) =>
        p.name.toLowerCase().includes(q) ||
        p.summary.toLowerCase().includes(q) ||
        p.properties.some((prop) => prop.toLowerCase().includes(q)) ||
        p.usedByUnits.some((u) => u.toLowerCase().includes(q))
    );
  }, [parts, query]);

  if (!open) return null;

  const handleCopySnippet = async (part: PartSummary) => {
    try {
      await navigator.clipboard.writeText(part.snippet);
      onToast("success", `Copied snippet: ${part.snippet}`);
    } catch {
      onToast("info", part.snippet);
    }
  };

  return (
    <div className="modal-backdrop" role="dialog" aria-modal="true" onClick={onClose}>
      <div className="modal-card modal-wide parts-kit-modal" onClick={(e) => e.stopPropagation()}>
        <div className="modal-header">
          <div className="modal-title-wrap">
            <Blocks size={16} />
            <h3>UnitForge Parts Kit ({parts.length})</h3>
          </div>
          <div className="parts-kit-search-wrap">
            <Search size={13} />
            <input
              type="text"
              className="parts-kit-search"
              placeholder="Search part, property, or unit…"
              value={query}
              onChange={(e) => setQuery(e.target.value)}
              autoFocus
            />
          </div>
          <button type="button" className="icon-btn" onClick={onClose} aria-label="Close">
            <X size={15} />
          </button>
        </div>

        <div className="modal-body parts-kit-body">
          {loading && <div className="parts-kit-empty">Scanning Parts/*.cs…</div>}
          {error && <div className="parts-kit-empty">{error}</div>}
          {!loading && !error && filtered.length === 0 && (
            <div className="parts-kit-empty">No matching parts found.</div>
          )}

          <div className="parts-kit-grid">
            {filtered.map((part) => (
              <article key={part.name} className="part-card">
                <div className="part-card-head">
                  <div>
                    <div className="part-card-name mono">{part.name}</div>
                    <div className="part-card-file mono">{part.fileName}</div>
                  </div>
                  <button
                    type="button"
                    className="btn btn-secondary btn-xs"
                    onClick={() => void handleCopySnippet(part)}
                    title={`Copy ${part.snippet}`}
                  >
                    <Copy size={11} />
                    <span>Copy</span>
                  </button>
                </div>

                {part.summary && <p className="part-card-summary">{part.summary}</p>}

                {part.properties.length > 0 && (
                  <div className="part-prop-row">
                    {part.properties.map((prop) => (
                      <span key={prop} className="part-prop-chip mono">
                        {prop}
                      </span>
                    ))}
                  </div>
                )}

                <div className="part-units-section">
                  <span className="part-units-label">
                    Used on {part.usedByUnits.length} unit(s):
                  </span>
                  <div className="part-units-list">
                    {part.usedByUnits.slice(0, 12).map((unitId) => (
                      <button
                        key={unitId}
                        type="button"
                        className="part-unit-pill mono"
                        onClick={() => {
                          onOpenUnit(unitId);
                          onClose();
                        }}
                      >
                        {unitId}
                      </button>
                    ))}
                    {part.usedByUnits.length > 12 && (
                      <span className="part-unit-more">
                        +{part.usedByUnits.length - 12} more
                      </span>
                    )}
                  </div>
                </div>
              </article>
            ))}
          </div>
        </div>
      </div>
    </div>
  );
}
