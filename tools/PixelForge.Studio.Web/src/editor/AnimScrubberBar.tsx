import { ChevronDown, ChevronRight, Film, Pause, Play, RefreshCw } from "lucide-react";

export interface AnimFrameCache {
  clip: string;
  phases: number[];
  bytesList: Uint8Array[];
  width: number;
  height: number;
}

interface AnimScrubberBarProps {
  open: boolean;
  onToggleOpen: () => void;
  clip: string;
  availableClips: string[];
  onClipChange: (clip: string) => void;
  frameCount: number;
  onFrameCountChange: (count: number) => void;
  fps: number;
  onFpsChange: (fps: number) => void;
  playing: boolean;
  loading: boolean;
  animCache: AnimFrameCache | null;
  activeFrameIdx: number;
  onSelectFrameIdx: (idx: number) => void;
  onLoadAndPlay: () => void;
  onTogglePlay: () => void;
  onStopAnimPreview: () => void;
}

export function AnimScrubberBar({
  open,
  onToggleOpen,
  clip,
  availableClips,
  onClipChange,
  frameCount,
  onFrameCountChange,
  fps,
  onFpsChange,
  playing,
  loading,
  animCache,
  activeFrameIdx,
  onSelectFrameIdx,
  onLoadAndPlay,
  onTogglePlay,
  onStopAnimPreview,
}: AnimScrubberBarProps) {
  const loaded = Boolean(animCache && animCache.bytesList.length > 0);
  const totalFrames = animCache?.bytesList.length ?? 0;
  const currentPhase =
    animCache?.phases[activeFrameIdx] ?? 0;

  return (
    <div className="anim-bar">
      <div className="anim-bar-header">
        <button
          type="button"
          className="btn-ghost-xs anim-toggle-btn"
          onClick={onToggleOpen}
        >
          {open ? <ChevronDown size={12} /> : <ChevronRight size={12} />}
          <Film size={12} />
          <span>Animation Reel</span>
          {loaded && (
            <span className="anim-status-pill mono">
              {animCache!.clip} · {activeFrameIdx + 1}/{totalFrames} ({currentPhase.toFixed(2)})
            </span>
          )}
        </button>

        {loaded && (
          <div className="anim-quick-actions">
            <button
              type="button"
              className="btn-ghost-xs"
              onClick={onTogglePlay}
              title={playing ? "Pause animation" : "Play animation"}
            >
              {playing ? <Pause size={11} /> : <Play size={11} />}
              <span>{playing ? "Pause" : "Play"}</span>
            </button>
            <button
              type="button"
              className="btn-ghost-xs"
              onClick={onStopAnimPreview}
              title="Exit animation preview and return to editable frame"
            >
              Return to Edit
            </button>
          </div>
        )}
      </div>

      {open && (
        <div className="anim-bar-body">
          <div className="anim-controls-row">
            <select
              className="select-xs"
              value={clip}
              onChange={(e) => onClipChange(e.target.value)}
              aria-label="Animation clip"
            >
              {availableClips.map((c) => (
                <option key={c} value={c}>
                  {c}
                </option>
              ))}
            </select>

            <label className="anim-select-label">
              <span className="muted">Frames</span>
              <select
                className="select-xs mono"
                value={frameCount}
                onChange={(e) => onFrameCountChange(Number(e.target.value))}
              >
                <option value={6}>6</option>
                <option value={8}>8</option>
                <option value={12}>12</option>
              </select>
            </label>

            <label className="anim-select-label">
              <span className="muted">FPS</span>
              <select
                className="select-xs mono"
                value={fps}
                onChange={(e) => onFpsChange(Number(e.target.value))}
              >
                <option value={4}>4</option>
                <option value={8}>8</option>
                <option value={12}>12</option>
              </select>
            </label>

            <button
              type="button"
              className="btn btn-secondary btn-xs"
              disabled={loading}
              onClick={onLoadAndPlay}
              title="Render animation frames and play"
            >
              {loading ? (
                <RefreshCw size={11} className="spin" />
              ) : (
                <Play size={11} />
              )}
              <span>{loading ? "Rendering…" : loaded ? "Reload Reel" : "Load & Play"}</span>
            </button>

            {loaded && (
              <button
                type="button"
                className={`btn btn-xs ${playing ? "btn-primary" : "btn-secondary"}`}
                onClick={onTogglePlay}
              >
                {playing ? <Pause size={11} /> : <Play size={11} />}
                <span>{playing ? "Pause" : "Play"}</span>
              </button>
            )}
          </div>

          {loaded && (
            <div className="anim-timeline-row">
              <input
                type="range"
                min={0}
                max={Math.max(0, totalFrames - 1)}
                value={activeFrameIdx}
                onChange={(e) => onSelectFrameIdx(Number(e.target.value))}
                className="anim-slider"
                aria-label="Animation frame scrubber"
              />
              <div className="anim-dots">
                {animCache!.phases.map((ph, idx) => (
                  <button
                    key={idx}
                    type="button"
                    className={`anim-dot mono ${idx === activeFrameIdx ? "active" : ""}`}
                    onClick={() => onSelectFrameIdx(idx)}
                    title={`Frame ${idx + 1} · phase ${ph.toFixed(2)}`}
                  >
                    {idx + 1}
                  </button>
                ))}
              </div>
            </div>
          )}
        </div>
      )}
    </div>
  );
}
