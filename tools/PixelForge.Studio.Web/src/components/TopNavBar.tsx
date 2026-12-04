import { useState } from "react";
import {
  Blocks,
  ChevronDown,
  Gamepad2,
  HelpCircle,
  PackageCheck,
  RefreshCw,
  Sparkles,
  Wifi,
  WifiOff,
} from "lucide-react";
import type { WsConnectionStatus } from "../api/ws";
import type { WorkspaceMode } from "../types/studio";

interface TopNavBarProps {
  mode: WorkspaceMode;
  onModeChange: (mode: WorkspaceMode) => void;
  pendingReviewCount: number;
  wsStatus: WsConnectionStatus;
  rebuilding: boolean;
  exportingSprites: boolean;
  syncingGodot: boolean;
  currentUnitId: string;
  currentAssetKind: string;
  onRebuildHarness: () => void;
  onExportSprites: (scope: "current" | "overridden" | "all") => void;
  onSyncGodot: (scope: "current" | "overridden" | "all") => void;
  onOpenPartsKit: () => void;
  onOpenShortcuts: () => void;
}

export function TopNavBar({
  mode,
  onModeChange,
  pendingReviewCount,
  wsStatus,
  rebuilding,
  exportingSprites,
  syncingGodot,
  currentUnitId,
  currentAssetKind,
  onRebuildHarness,
  onExportSprites,
  onSyncGodot,
  onOpenPartsKit,
  onOpenShortcuts,
}: TopNavBarProps) {
  const [exportMenuOpen, setExportMenuOpen] = useState(false);
  const [godotMenuOpen, setGodotMenuOpen] = useState(false);

  return (
    <header className="topbar">
      <div className="topbar-left">
        <div className="brand">
          <span className="brand-icon">
            <Sparkles size={14} />
          </span>
          <span className="brand-title">PixelForge Studio</span>
          <span className="brand-tag">PRO</span>
        </div>

        <nav className="mode-tabs" role="tablist" aria-label="Workspace mode">
          <button
            type="button"
            role="tab"
            aria-selected={mode === "editor"}
            className={`mode-tab ${mode === "editor" ? "active" : ""}`}
            onClick={() => onModeChange("editor")}
          >
            Studio Editor
          </button>
          <button
            type="button"
            role="tab"
            aria-selected={mode === "review"}
            className={`mode-tab ${mode === "review" ? "active" : ""}`}
            onClick={() => onModeChange("review")}
          >
            <span>Review &amp; Annotate</span>
            {pendingReviewCount > 0 && (
              <span
                className="badge-pending"
                title={`${pendingReviewCount} pending unit reviews`}
              >
                {pendingReviewCount}
              </span>
            )}
          </button>
          <button
            type="button"
            role="tab"
            aria-selected={mode === "arena"}
            className={`mode-tab ${mode === "arena" ? "active" : ""}`}
            onClick={() => onModeChange("arena")}
          >
            Arena Lineup
          </button>
        </nav>
      </div>

      <div className="topbar-right">
        <div className="dropdown-wrap">
          <button
            type="button"
            className={`btn btn-secondary btn-sm ${exportingSprites ? "is-busy" : ""}`}
            disabled={exportingSprites}
            onClick={() => setExportMenuOpen((v) => !v)}
            title="Bake transparent game sprite cutouts with .pfo.json overrides"
          >
            <PackageCheck size={13} />
            <span>{exportingSprites ? "Exporting…" : "Export Sprites"}</span>
            <ChevronDown size={11} />
          </button>

          {exportMenuOpen && (
            <div
              className="dropdown-menu"
              onMouseLeave={() => setExportMenuOpen(false)}
            >
              {currentUnitId && currentAssetKind === "unitforge" && (
                <button
                  type="button"
                  className="dropdown-item"
                  onClick={() => {
                    setExportMenuOpen(false);
                    onExportSprites("current");
                  }}
                >
                  Current Unit ({currentUnitId})
                </button>
              )}
              <button
                type="button"
                className="dropdown-item"
                onClick={() => {
                  setExportMenuOpen(false);
                  onExportSprites("overridden");
                }}
              >
                Overridden Units (.pfo.json)
              </button>
              <button
                type="button"
                className="dropdown-item"
                onClick={() => {
                  setExportMenuOpen(false);
                  onExportSprites("all");
                }}
              >
                All 141 Roster Units
              </button>
            </div>
          )}
        </div>

        <div className="dropdown-wrap">
          <button
            type="button"
            className={`btn btn-secondary btn-sm ${syncingGodot ? "is-busy" : ""}`}
            disabled={syncingGodot}
            onClick={() => setGodotMenuOpen((v) => !v)}
            title="Bake UnitForge portraits + strips into src/AstralBreach.Client/Assets/Units"
          >
            <Gamepad2 size={13} />
            <span>{syncingGodot ? "Syncing…" : "Sync Godot"}</span>
            <ChevronDown size={11} />
          </button>

          {godotMenuOpen && (
            <div
              className="dropdown-menu"
              onMouseLeave={() => setGodotMenuOpen(false)}
            >
              {currentUnitId && currentAssetKind === "unitforge" && (
                <button
                  type="button"
                  className="dropdown-item"
                  onClick={() => {
                    setGodotMenuOpen(false);
                    onSyncGodot("current");
                  }}
                >
                  Sync Current ({currentUnitId})
                </button>
              )}
              <button
                type="button"
                className="dropdown-item"
                onClick={() => {
                  setGodotMenuOpen(false);
                  onSyncGodot("overridden");
                }}
              >
                Sync Overridden (.pfo.json)
              </button>
              <button
                type="button"
                className="dropdown-item"
                onClick={() => {
                  setGodotMenuOpen(false);
                  onSyncGodot("all");
                }}
              >
                Sync All 141 Units
              </button>
            </div>
          )}
        </div>

        <button
          type="button"
          className="btn btn-secondary btn-sm"
          onClick={onOpenPartsKit}
          title="Browse UnitForge reusable Parts/*.cs kit"
        >
          <Blocks size={13} />
          <span>Parts Kit</span>
        </button>

        <button
          type="button"
          className="icon-btn"
          onClick={onOpenShortcuts}
          title="Keyboard Shortcuts (?)"
          aria-label="Keyboard Shortcuts"
        >
          <HelpCircle size={15} />
        </button>

        <button
          type="button"
          className={`btn btn-secondary btn-sm ${rebuilding ? "is-busy" : ""}`}
          onClick={onRebuildHarness}
          disabled={rebuilding}
          title="Run scripts/build.sh and hot-reload Harness.dll"
        >
          <RefreshCw size={13} className={rebuilding ? "spin" : ""} />
          <span>{rebuilding ? "Rebuilding..." : "Rebuild Harness"}</span>
        </button>

        <div
          className={`ws-pill ws-${wsStatus}`}
          title={`WebSocket status: ${wsStatus}`}
        >
          {wsStatus === "connected" ? <Wifi size={12} /> : <WifiOff size={12} />}
          <span>
            {wsStatus === "connected"
              ? "Live"
              : wsStatus === "connecting"
                ? "Connecting"
                : "Offline"}
          </span>
        </div>
      </div>
    </header>
  );
}
