import { HelpCircle, RefreshCw, Sparkles, Wifi, WifiOff } from "lucide-react";
import type { WsConnectionStatus } from "../api/ws";
import type { WorkspaceMode } from "../types/studio";

interface TopNavBarProps {
  mode: WorkspaceMode;
  onModeChange: (mode: WorkspaceMode) => void;
  pendingReviewCount: number;
  wsStatus: WsConnectionStatus;
  rebuilding: boolean;
  onRebuildHarness: () => void;
  onOpenShortcuts: () => void;
}

export function TopNavBar({
  mode,
  onModeChange,
  pendingReviewCount,
  wsStatus,
  rebuilding,
  onRebuildHarness,
  onOpenShortcuts,
}: TopNavBarProps) {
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
              <span className="badge-pending" title={`${pendingReviewCount} pending unit reviews`}>
                {pendingReviewCount}
              </span>
            )}
          </button>
        </nav>
      </div>

      <div className="topbar-right">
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
