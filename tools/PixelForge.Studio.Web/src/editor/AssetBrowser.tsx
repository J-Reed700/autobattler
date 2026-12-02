import { useMemo, useState } from "react";
import { Search, Star } from "lucide-react";
import type { AssetSummary } from "../types/studio";

interface AssetBrowserProps {
  assets: AssetSummary[];
  selectedUnitId: string;
  loading: boolean;
  error: string | null;
  onSelectUnit: (asset: AssetSummary) => void;
  onRetry: () => void;
}

export function AssetBrowser({
  assets,
  selectedUnitId,
  loading,
  error,
  onSelectUnit,
  onRetry,
}: AssetBrowserProps) {
  const [query, setQuery] = useState("");
  const [factionFilter, setFactionFilter] = useState<string>("All");
  const [onlyOverrides, setOnlyOverrides] = useState(false);

  const factions = useMemo(() => {
    const set = new Set<string>();
    for (const a of assets) {
      if (a.faction) set.add(a.faction);
    }
    return ["All", ...Array.from(set).sort()];
  }, [assets]);

  const overrideCount = useMemo(
    () => assets.filter((a) => a.hasOverride).length,
    [assets]
  );

  const filtered = useMemo(() => {
    const q = query.trim().toLowerCase();
    return assets.filter((a) => {
      if (onlyOverrides && !a.hasOverride) return false;
      if (factionFilter !== "All" && a.faction !== factionFilter) return false;
      if (!q) return true;
      return (
        a.unitId.toLowerCase().includes(q) ||
        a.name.toLowerCase().includes(q) ||
        a.faction.toLowerCase().includes(q) ||
        a.unitClass.toLowerCase().includes(q)
      );
    });
  }, [assets, query, factionFilter, onlyOverrides]);

  return (
    <aside className="panel asset-browser">
      <div className="panel-header">
        <span className="panel-title">Roster</span>
        <span className="panel-meta">
          {filtered.length}/{assets.length}
        </span>
      </div>

      <div className="asset-controls">
        <div className="search-box">
          <Search size={13} className="search-icon" />
          <input
            type="text"
            value={query}
            onChange={(e) => setQuery(e.target.value)}
            placeholder="Filter 127+ units..."
            aria-label="Search units"
          />
        </div>

        <div className="filter-row">
          <select
            className="select-sm"
            value={factionFilter}
            onChange={(e) => setFactionFilter(e.target.value)}
            aria-label="Filter by faction"
          >
            {factions.map((f) => (
              <option key={f} value={f}>
                {f === "All" ? "All Factions" : f}
              </option>
            ))}
          </select>

          <button
            type="button"
            className={`chip-toggle ${onlyOverrides ? "active" : ""}`}
            onClick={() => setOnlyOverrides((v) => !v)}
            title="Show only units with .pfo.json overrides"
          >
            <Star size={11} />
            <span>{overrideCount}</span>
          </button>
        </div>
      </div>

      <div className="asset-list" role="listbox" aria-label="Unit roster">
        {loading && assets.length === 0 && (
          <div className="empty-state">Loading unit roster...</div>
        )}
        {error && assets.length === 0 && (
          <div className="empty-state error">
            <p>{error}</p>
            <button type="button" className="btn btn-secondary btn-sm" onClick={onRetry}>
              Retry
            </button>
          </div>
        )}
        {!loading && !error && filtered.length === 0 && (
          <div className="empty-state">No matching units</div>
        )}

        {filtered.map((asset) => {
          const active = asset.unitId === selectedUnitId;
          return (
            <button
              key={asset.unitId}
              type="button"
              role="option"
              aria-selected={active}
              className={`asset-row ${active ? "active" : ""}`}
              onClick={() => onSelectUnit(asset)}
              title={asset.spec}
            >
              <div className="asset-row-main">
                <span className="asset-name">{asset.name || asset.unitId}</span>
                <span className="asset-id">{asset.unitId}</span>
              </div>
              <div className="asset-row-meta">
                {asset.faction && <span className="faction-pill">{asset.faction}</span>}
                {asset.hasOverride && (
                  <span className="override-star" title="Has .pfo.json override">
                    <Star size={12} fill="currentColor" />
                  </span>
                )}
              </div>
            </button>
          );
        })}
      </div>
    </aside>
  );
}
