import { useCallback, useEffect, useMemo, useRef, useState } from "react";
import {
  ArrowLeft,
  ArrowRight,
  ExternalLink,
  Plus,
  RefreshCw,
  X,
} from "lucide-react";
import { studioApi } from "../api/client";
import type { AssetSummary, TierId } from "../types/studio";
import { putRgbaImageData } from "../utils/pixelMath";

interface LineupEntry {
  unitId: string;
  spec: string;
  name: string;
  faction: string;
  bytes: Uint8Array | null;
  width: number;
  height: number;
  loading: boolean;
}

interface ArenaLineupWorkspaceProps {
  active: boolean;
  assets: AssetSummary[];
  onOpenInEditor: (unitId: string, tier: TierId) => void;
  onToast: (kind: "info" | "success" | "error", text: string) => void;
}

const DEFAULT_SEED_IDS = [
  "forge_sunblade_duelist",
  "aegis_bulwark",
  "chrono_warden",
  "boss_apex_leviathan",
];

function HexPedestalBoardCanvas({
  bytes,
  width,
  height,
  zoom,
}: {
  bytes: Uint8Array | null;
  width: number;
  height: number;
  zoom: number;
}) {
  const ref = useRef<HTMLCanvasElement | null>(null);
  const displayW = 96 * zoom;
  const displayH = 96 * zoom;

  useEffect(() => {
    const canvas = ref.current;
    if (!canvas) return;
    const ctx = canvas.getContext("2d");
    if (!ctx) return;
    ctx.imageSmoothingEnabled = false;
    ctx.clearRect(0, 0, displayW, displayH);

    // Draw dark-space hex tile pedestal scaled crisply
    const cx = displayW / 2;
    const cy = displayH * 0.78;
    const rx = 38 * zoom;
    const ry = 14 * zoom;

    ctx.save();
    ctx.beginPath();
    for (let i = 0; i < 6; i++) {
      const ang = (Math.PI / 3) * i;
      const hx = cx + Math.cos(ang) * rx;
      const hy = cy + Math.sin(ang) * ry;
      if (i === 0) ctx.moveTo(hx, hy);
      else ctx.lineTo(hx, hy);
    }
    ctx.closePath();
    const grad = ctx.createRadialGradient(cx, cy, 4 * zoom, cx, cy, rx);
    grad.addColorStop(0, "#232d42");
    grad.addColorStop(1, "#141a27");
    ctx.fillStyle = grad;
    ctx.fill();
    ctx.strokeStyle = "#3c4c6b";
    ctx.lineWidth = Math.max(1, zoom * 0.9);
    ctx.stroke();
    ctx.restore();

    if (bytes && width > 0 && height > 0 && bytes.length === width * height * 4) {
      const off = document.createElement("canvas");
      off.width = width;
      off.height = height;
      const octx = off.getContext("2d");
      if (octx && putRgbaImageData(octx, bytes, width, height)) {
        ctx.drawImage(off, 0, 0, displayW, displayH);
      }
    }
  }, [bytes, width, height, displayW, displayH, zoom]);

  return (
    <canvas
      ref={ref}
      width={displayW}
      height={displayH}
      style={{
        width: `${displayW}px`,
        height: `${displayH}px`,
        imageRendering: "pixelated",
      }}
    />
  );
}

export function ArenaLineupWorkspace({
  active,
  assets,
  onOpenInEditor,
  onToast,
}: ArenaLineupWorkspaceProps) {
  const unitAssets = useMemo(
    () => assets.filter((a) => (a.assetKind || "unitforge") === "unitforge"),
    [assets]
  );

  const [tier, setTier] = useState<TierId>("standard");
  const [zoom, setZoom] = useState<1 | 2 | 3>(2);
  const [lineupIds, setLineupIds] = useState<string[]>([]);
  const [addCandidate, setAddCandidate] = useState("");
  const [entries, setEntries] = useState<Record<string, LineupEntry>>({});

  // Seed initial 4-unit lineup once assets load
  useEffect(() => {
    if (lineupIds.length > 0 || unitAssets.length === 0) return;
    const byId = new Set(unitAssets.map((a) => a.unitId));
    const seeded = DEFAULT_SEED_IDS.filter((id) => byId.has(id));
    if (seeded.length < 4) {
      for (const a of unitAssets) {
        if (!seeded.includes(a.unitId)) seeded.push(a.unitId);
        if (seeded.length >= 4) break;
      }
    }
    setLineupIds(seeded);
    const firstRemaining = unitAssets.find((a) => !seeded.includes(a.unitId));
    if (firstRemaining) setAddCandidate(firstRemaining.unitId);
  }, [unitAssets, lineupIds.length]);

  const fetchBoardSprite = useCallback(
    async (asset: AssetSummary, targetTier: TierId) => {
      setEntries((prev) => ({
        ...prev,
        [asset.unitId]: {
          unitId: asset.unitId,
          spec: asset.spec,
          name: asset.name || asset.unitId,
          faction: asset.faction,
          bytes: prev[asset.unitId]?.bytes ?? null,
          width: 96,
          height: 96,
          loading: true,
        },
      }));
      try {
        const res = await studioApi.renderFrame({
          assetKind: "unitforge",
          unitId: asset.unitId,
          spec: asset.spec,
          tier: targetTier,
          size: 150,
          includeBoard: true,
        });
        const targetId = res.boardFrameId || res.frameId;
        const ch = await studioApi.fetchChannelBytes(targetId, "final");
        setEntries((prev) => ({
          ...prev,
          [asset.unitId]: {
            unitId: asset.unitId,
            spec: asset.spec,
            name: asset.name || asset.unitId,
            faction: asset.faction,
            bytes: ch.bytes,
            width: ch.width || 96,
            height: ch.height || 96,
            loading: false,
          },
        }));
      } catch (err) {
        setEntries((prev) => ({
          ...prev,
          [asset.unitId]: {
            ...(prev[asset.unitId] ?? {
              unitId: asset.unitId,
              spec: asset.spec,
              name: asset.name || asset.unitId,
              faction: asset.faction,
              bytes: null,
              width: 96,
              height: 96,
            }),
            loading: false,
          },
        }));
        onToast(
          "error",
          err instanceof Error
            ? err.message
            : `Arena render failed for ${asset.unitId}`
        );
      }
    },
    [onToast]
  );

  // Render lineup units whenever active, tier, or lineupIds change
  useEffect(() => {
    if (!active || lineupIds.length === 0 || unitAssets.length === 0) return;
    const map = new Map(unitAssets.map((a) => [a.unitId, a]));
    for (const id of lineupIds) {
      const asset = map.get(id);
      if (asset) void fetchBoardSprite(asset, tier);
    }
  }, [active, tier, lineupIds, unitAssets, fetchBoardSprite]);

  const handleAddUnit = () => {
    if (!addCandidate) return;
    if (lineupIds.includes(addCandidate)) {
      onToast("info", `${addCandidate} is already in the lineup`);
      return;
    }
    if (lineupIds.length >= 6) {
      onToast("info", "Lineup supports up to 6 units side-by-side");
      return;
    }
    setLineupIds((prev) => [...prev, addCandidate]);
  };

  const moveUnit = (idx: number, dir: -1 | 1) => {
    const nextIdx = idx + dir;
    if (nextIdx < 0 || nextIdx >= lineupIds.length) return;
    setLineupIds((prev) => {
      const copy = [...prev];
      const [item] = copy.splice(idx, 1);
      copy.splice(nextIdx, 0, item);
      return copy;
    });
  };

  return (
    <div className="workspace-arena">
      <div className="arena-toolbar">
        <div className="toolbar-group">
          <span className="panel-title">Arena Lineup ({lineupIds.length}/6)</span>
        </div>

        <div className="toolbar-sep" />

        <div className="toolbar-group">
          <span className="muted">Tier:</span>
          {(["standard", "elite", "champion"] as TierId[]).map((t) => (
            <button
              key={t}
              type="button"
              className={`toggle-btn ${tier === t ? "active" : ""}`}
              onClick={() => setTier(t)}
            >
              {t === "standard" ? "Std" : t === "elite" ? "Elite" : "Champ"}
            </button>
          ))}
        </div>

        <div className="toolbar-sep" />

        <div className="toolbar-group">
          <span className="muted">Scale:</span>
          {([1, 2, 3] as const).map((z) => (
            <button
              key={z}
              type="button"
              className={`toggle-btn mono ${zoom === z ? "active" : ""}`}
              onClick={() => setZoom(z)}
            >
              {z}×
            </button>
          ))}
        </div>

        <div className="toolbar-spacer" />

        <div className="toolbar-group">
          <select
            className="select-sm"
            value={addCandidate}
            onChange={(e) => setAddCandidate(e.target.value)}
            aria-label="Choose unit to add to arena lineup"
          >
            {unitAssets.map((a) => (
              <option key={a.unitId} value={a.unitId}>
                {a.name || a.unitId} ({a.faction})
              </option>
            ))}
          </select>
          <button
            type="button"
            className="btn btn-primary btn-sm"
            disabled={lineupIds.length >= 6 || !addCandidate}
            onClick={handleAddUnit}
          >
            <Plus size={13} />
            <span>Add Unit</span>
          </button>
          <button
            type="button"
            className="btn btn-secondary btn-sm"
            onClick={() => {
              const map = new Map(unitAssets.map((a) => [a.unitId, a]));
              for (const id of lineupIds) {
                const a = map.get(id);
                if (a) void fetchBoardSprite(a, tier);
              }
            }}
            title="Refresh all lineup renders"
          >
            <RefreshCw size={13} />
          </button>
        </div>
      </div>

      <div className="arena-stage">
        <div className="arena-floor">
          {lineupIds.map((id, idx) => {
            const entry = entries[id];
            const asset = unitAssets.find((a) => a.unitId === id);
            return (
              <div key={id} className="arena-slot">
                <div className="arena-slot-actions">
                  <button
                    type="button"
                    className="icon-btn-xs"
                    disabled={idx === 0}
                    onClick={() => moveUnit(idx, -1)}
                    title="Move Left"
                  >
                    <ArrowLeft size={12} />
                  </button>
                  <button
                    type="button"
                    className="icon-btn-xs"
                    disabled={idx === lineupIds.length - 1}
                    onClick={() => moveUnit(idx, 1)}
                    title="Move Right"
                  >
                    <ArrowRight size={12} />
                  </button>
                  <button
                    type="button"
                    className="icon-btn-xs"
                    onClick={() => onOpenInEditor(id, tier)}
                    title="Open in Studio Editor"
                  >
                    <ExternalLink size={12} />
                  </button>
                  <button
                    type="button"
                    className="icon-btn-xs danger"
                    disabled={lineupIds.length <= 2}
                    onClick={() =>
                      setLineupIds((prev) => prev.filter((x) => x !== id))
                    }
                    title="Remove from lineup"
                  >
                    <X size={12} />
                  </button>
                </div>

                <div
                  className="arena-pedestal-click"
                  onClick={() => onOpenInEditor(id, tier)}
                  title={`Click to edit ${id} in Studio Editor`}
                >
                  <HexPedestalBoardCanvas
                    bytes={entry?.bytes ?? null}
                    width={entry?.width ?? 96}
                    height={entry?.height ?? 96}
                    zoom={zoom}
                  />
                </div>

                <div className="arena-slot-meta">
                  <div className="arena-slot-name">
                    {entry?.name ?? asset?.name ?? id}
                  </div>
                  <div className="arena-slot-sub mono">
                    <span>{entry?.faction ?? asset?.faction ?? ""}</span>
                    {entry?.loading && <span className="hud-coord">…</span>}
                  </div>
                </div>
              </div>
            );
          })}
        </div>
      </div>
    </div>
  );
}
