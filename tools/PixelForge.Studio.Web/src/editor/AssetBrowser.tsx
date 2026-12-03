import { useMemo, useState } from "react";
import { Search, Star } from "lucide-react";
import type { AssetKind, AssetSummary } from "../types/studio";

type CategoryFilter = "all" | AssetKind;

const CATEGORY_TABS: { id: CategoryFilter; label: string }[] = [
  { id: "all", label: "All" },
  { id: "unitforge", label: "Units" },
  { id: "emblem", label: "Emblems" },
  { id: "card", label: "Cards" },
  { id: "backdrop", label: "Backdrops" },
];

const KIND_BADGE: Record<string, string> = {
  unitforge: "UNIT",
  emblem: "EMBLEM",
  card: "CARD",
  backdrop: "BG",
};

interface AssetBrowserProps {
  assets: AssetSummary[];
  selectedUnitId: string;
  selectedAssetKind: string;
  loading: boolean;
  error: string | null;
  onSelectUnit: (asset: AssetSummary) => void;
  onRetry: () => void;
}

export function AssetBrowser({
  assets,
  selectedUnitId,
  selectedAssetKind,
  loading,
  error,
  onSelectUnit,
  onRetry,
}: AssetBrowserProps) {
  const [query, setQuery] = useState("");
  const [category, setCategory] = useState<CategoryFilter>("all");
  const [factionFilter, setFactionFilter] = useState<string>("All");
  const [onlyOverrides, setOnlyOverrides] = useState(false);

  const categoryCounts = useMemo(() => {
    const counts: Record<CategoryFilter, number> = {
      all: assets.length,
      unitforge: 0,
      emblem: 0,
      card: 0,
      backdrop: 0,
    };
    for (const a of assets) {
      if (a.assetKind === "emblem") counts.emblem++;
      else if (a.assetKind === "card") counts.card++;
      else if (a.assetKind === "backdrop") counts.backdrop++;
      else counts.unitforge++;
    }
    return counts;
  }, [assets]);

  const factions = useMemo(() => {
    const set = new Set<string>();
    for (const a of assets) {
      if (category !== "all" && a.assetKind !== category) continue;
      if (a.faction) set.add(a.faction);
    }
    return ["All", ...Array.from(set).sort()];
  }, [assets, category]);

  const overrideCount = useMemo(
    () => assets.filter((a) => a.hasOverride).length,
    [assets]
  );

  const filtered = useMemo(() => {
    const q = query.trim().toLowerCase();
    return assets.filter((a) => {
      if (category !== "all" && a.assetKind !== category) return false;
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
  }, [assets, category, query, factionFilter, onlyOverrides]);

  return (
    <aside className="panel asset-browser">
      <div className="panel-header">
        <span className="panel-title">Assets</span>
        <span className="panel-meta mono">
          {filtered.length}/{assets.length}
        </span>
      </div>

      <div className="category-tabs" role="tablist" aria-label="Asset category">
        {CATEGORY_TABS.map((tab) => (
          <button
            key={tab.id}
            type="button"
            role="tab"
            aria-selected={category === tab.id}
            className={`category-tab ${category === tab.id ? "active" : ""}`}
            onClick={() => {
              setCategory(tab.id);
              setFactionFilter("All");
            }}
          >
            <span>{tab.label}</span>
            <span className="cat-count mono">{categoryCounts[tab.id]}</span>
          </button>
        ))}
      </div>

      <div className="asset-controls">
        <div className="search-box">
          <Search size={13} className="search-icon" />
          <input
            type="text"
            value={query}
            onChange={(e) => setQuery(e.target.value)}
            placeholder="Filter units, emblems, cards..."
            aria-label="Search assets"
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
            title="Show only assets with saved .pfo.json overrides"
          >
            <Star size={11} />
            <span>{overrideCount}</span>
          </button>
        </div>
      </div>

      <div className="asset-list" role="listbox" aria-label="Asset roster">
        {loading && assets.length === 0 && (
          <div className="empty-state">Loading asset catalog...</div>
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
          <div className="empty-state">No matching assets</div>
        )}

        {filtered.map((asset) => {
          const active =
            asset.unitId === selectedUnitId &&
            (asset.assetKind || "unitforge") === (selectedAssetKind || "unitforge");
          const kind = asset.assetKind || "unitforge";
          return (
            <button
              key={`${kind}:${asset.unitId}`}
              type="button"
              role="option"
              aria-selected={active}
              className={`asset-row ${active ? "active" : ""}`}
              onClick={() => onSelectUnit(asset)}
              title={asset.spec || asset.unitId}
            >
              <div className="asset-row-main">
                <span className="asset-name">{asset.name || asset.unitId}</span>
                <span className="asset-id">
                  {asset.unitId}
                  {kind !== "unitforge" && asset.width && asset.height
                    ? ` · ${asset.width}×${asset.height}`
                    : ""}
                </span>
              </div>
              <div className="asset-row-meta">
                {kind !== "unitforge" ? (
                  <span className={`kind-pill kind-${kind}`}>
                    {KIND_BADGE[kind] ?? kind.toUpperCase()}
                  </span>
                ) : (
                  asset.faction && (
                    <span className="faction-pill">{asset.faction}</span>
                  )
                )}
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
