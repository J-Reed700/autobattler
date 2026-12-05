import { useCallback, useEffect, useMemo, useRef, useState } from "react";
import {
  ArrowUpRight,
  Columns2,
  Eye,
  Lasso,
  LayoutGrid,
  MapPin,
  Maximize2,
  MousePointer2,
  Square,
} from "lucide-react";
import { studioApi } from "../api/client";
import type {
  RenderTier,
  ReviewAnnotation,
  ReviewBatchItem,
  ReviewTool,
  TierId,
} from "../types/studio";
import { computePointsBbox, simplifyRdp } from "../utils/pixelMath";

const TIERS: { id: TierId | "board"; label: string }[] = [
  { id: "standard", label: "Standard" },
  { id: "elite", label: "Elite" },
  { id: "champion", label: "Champion" },
  { id: "board", label: "Board" },
];

const SEVERITY_COLORS: Record<string, string> = {
  Critical: "#ef4444",
  Major: "#f59e0b",
  Polish: "#38bdf8",
};

interface TierComparisonViewerProps {
  batchId: string;
  item: ReviewBatchItem;
  tool: ReviewTool;
  onToolChange: (t: ReviewTool) => void;
  focusedTier: RenderTier | null;
  onFocusTier: (tier: RenderTier | null) => void;
  selectedAnnotationId: number | null;
  onSelectAnnotation: (id: number | null) => void;
  onCreateAnnotation: (
    draft: Omit<ReviewAnnotation, "id" | "category" | "severity" | "note">
  ) => void;
  swipeEnabled: boolean;
  onToggleSwipe: () => void;
  blinkBefore: boolean;
  onToggleBlink: () => void;
}

interface DraftShape {
  tier: RenderTier;
  canvasSize: number;
  points: [number, number][];
  start: [number, number];
  end: [number, number];
}

export function TierComparisonViewer({
  batchId,
  item,
  tool,
  onToolChange,
  focusedTier,
  onFocusTier,
  selectedAnnotationId,
  onSelectAnnotation,
  onCreateAnnotation,
  swipeEnabled,
  onToggleSwipe,
  blinkBefore,
  onToggleBlink,
}: TierComparisonViewerProps) {
  const [swipeRatio, setSwipeRatio] = useState(0.5);
  const [focusZoom, setFocusZoom] = useState(4);
  const [draft, setDraft] = useState<DraftShape | null>(null);
  const draggingDividerRef = useRef(false);
  // A tier image is as large as its render was, so annotations are drawn on the side its after image reports once it
  // loads. Sides are kept by image, so a panel never draws on a side measured from another item's image or a before image.
  const [imageSides, setImageSides] = useState<Partial<Record<string, number>>>(
    {}
  );

  const hasBefore = useMemo(() => {
    if (!item.before) return false;
    return Boolean(
      item.before.standard ||
        item.before.elite ||
        item.before.champion ||
        item.before.board
    );
  }, [item.before]);

  const annotations = item.reviewState?.annotations ?? [];

  const visibleTiers = useMemo(
    () => (focusedTier ? TIERS.filter((t) => t.id === focusedTier) : TIERS),
    [focusedTier]
  );

  // Stop divider drag globally on pointerup
  useEffect(() => {
    const onUp = () => {
      draggingDividerRef.current = false;
    };
    window.addEventListener("pointerup", onUp);
    return () => window.removeEventListener("pointerup", onUp);
  }, []);

  const toNativePixel = useCallback(
    (
      svg: SVGSVGElement,
      clientX: number,
      clientY: number,
      canvasSize: number
    ): [number, number] => {
      const rect = svg.getBoundingClientRect();
      const nx = ((clientX - rect.left) / Math.max(1, rect.width)) * canvasSize;
      const ny = ((clientY - rect.top) / Math.max(1, rect.height)) * canvasSize;
      return [
        Math.max(0, Math.min(canvasSize - 1, Math.round(nx))),
        Math.max(0, Math.min(canvasSize - 1, Math.round(ny))),
      ];
    },
    []
  );

  const handleSvgPointerDown = (
    e: React.PointerEvent<SVGSVGElement>,
    tier: RenderTier,
    canvasSize: number
  ) => {
    if (e.button !== 0 || tool === "select") return;
    e.currentTarget.setPointerCapture(e.pointerId);
    const pt = toNativePixel(e.currentTarget, e.clientX, e.clientY, canvasSize);

    if (tool === "pin") {
      onCreateAnnotation({
        tier,
        allTiers: false,
        canvasSize: [canvasSize, canvasSize],
        tool: "pin",
        bboxPx: [
          Math.max(0, pt[0] - 4),
          Math.max(0, pt[1] - 4),
          9,
          9,
        ],
        polygonPx: null,
        arrowTailPx: null,
        arrowTipPx: null,
        pinPx: pt,
      });
      return;
    }

    setDraft({
      tier,
      canvasSize,
      points: [pt],
      start: pt,
      end: pt,
    });
  };

  const handleSvgPointerMove = (
    e: React.PointerEvent<SVGSVGElement>,
    tier: RenderTier,
    canvasSize: number
  ) => {
    if (!draft || draft.tier !== tier) return;
    const pt = toNativePixel(e.currentTarget, e.clientX, e.clientY, canvasSize);
    setDraft((prev) => {
      if (!prev) return null;
      const last = prev.points[prev.points.length - 1];
      const nextPoints =
        last && last[0] === pt[0] && last[1] === pt[1]
          ? prev.points
          : [...prev.points, pt];
      return {
        ...prev,
        end: pt,
        points: nextPoints,
      };
    });
  };

  const handleSvgPointerUp = (
    e: React.PointerEvent<SVGSVGElement>,
    tier: RenderTier,
    canvasSize: number
  ) => {
    if (!draft || draft.tier !== tier) return;
    const endPt = toNativePixel(e.currentTarget, e.clientX, e.clientY, canvasSize);

    if (tool === "lasso") {
      const simplified = simplifyRdp(
        draft.points.length > 2 ? draft.points : [draft.start, endPt],
        1.25
      );
      const bbox = computePointsBbox(simplified, canvasSize, canvasSize);
      onCreateAnnotation({
        tier,
        allTiers: false,
        canvasSize: [canvasSize, canvasSize],
        tool: "lasso",
        bboxPx: bbox,
        polygonPx: simplified,
        arrowTailPx: null,
        arrowTipPx: null,
        pinPx: null,
      });
    } else if (tool === "box") {
      const bbox = computePointsBbox(
        [draft.start, endPt],
        canvasSize,
        canvasSize
      );
      onCreateAnnotation({
        tier,
        allTiers: false,
        canvasSize: [canvasSize, canvasSize],
        tool: "box",
        bboxPx: bbox,
        polygonPx: null,
        arrowTailPx: null,
        arrowTipPx: null,
        pinPx: null,
      });
    } else if (tool === "arrow") {
      const bbox = computePointsBbox(
        [draft.start, endPt],
        canvasSize,
        canvasSize
      );
      onCreateAnnotation({
        tier,
        allTiers: false,
        canvasSize: [canvasSize, canvasSize],
        tool: "arrow",
        bboxPx: bbox,
        polygonPx: null,
        arrowTailPx: draft.start,
        arrowTipPx: endPt,
        pinPx: null,
      });
    }

    setDraft(null);
  };

  return (
    <div className="review-viewer">
      <div className="review-toolbar">
        <div className="toolbar-group">
          {(
            [
              { id: "select", key: "V", label: "Select", icon: MousePointer2 },
              { id: "lasso", key: "C", label: "Lasso", icon: Lasso },
              { id: "box", key: "R", label: "Box", icon: Square },
              { id: "arrow", key: "A", label: "Arrow", icon: ArrowUpRight },
              { id: "pin", key: "P", label: "Pin", icon: MapPin },
            ] as const
          ).map((t) => {
            const Icon = t.icon;
            return (
              <button
                key={t.id}
                type="button"
                className={`toggle-btn ${tool === t.id ? "active" : ""}`}
                onClick={() => onToolChange(t.id)}
                title={`${t.label} (${t.key})`}
              >
                <Icon size={13} />
                <span>{t.label}</span>
                <kbd>{t.key}</kbd>
              </button>
            );
          })}
        </div>

        <div className="toolbar-spacer" />

        {hasBefore && (
          <div className="toolbar-group">
            <button
              type="button"
              className={`toggle-btn ${swipeEnabled ? "active" : ""}`}
              onClick={onToggleSwipe}
              title="Before/After Swipe Divider (\)"
            >
              <Columns2 size={13} />
              <span>Swipe</span>
            </button>
            <button
              type="button"
              className={`toggle-btn ${blinkBefore ? "active-amber" : ""}`}
              onClick={onToggleBlink}
              title="Blink Before/After (Space)"
            >
              <Eye size={13} />
              <span>{blinkBefore ? "Showing Before" : "Blink"}</span>
            </button>
          </div>
        )}

        {focusedTier ? (
          <div className="toolbar-group">
            <select
              className="select-sm mono"
              value={focusZoom}
              onChange={(e) => setFocusZoom(Number(e.target.value))}
              aria-label="Focused tier zoom"
            >
              {[2, 3, 4, 6, 8, 12, 16].map((z) => (
                <option key={z} value={z}>
                  {z}x
                </option>
              ))}
            </select>
            <button
              type="button"
              className="btn btn-secondary btn-sm"
              onClick={() => onFocusTier(null)}
            >
              <LayoutGrid size={13} />
              <span>4-Panel</span>
            </button>
          </div>
        ) : null}
      </div>

      <div
        className={`tier-grid ${focusedTier ? "focused" : "quad"}`}
      >
        {visibleTiers.map(({ id, label }) => {
          const afterRel = item.renders[id];
          const beforeRel = item.before?.[id];
          const afterUrl = afterRel
            ? studioApi.reviewFileUrl(batchId, afterRel)
            : null;
          const beforeUrl = beforeRel
            ? studioApi.reviewFileUrl(batchId, beforeRel)
            : null;
          const shownUrl =
            afterUrl && (blinkBefore && beforeUrl ? beforeUrl : afterUrl);
          const size = afterUrl ? imageSides[afterUrl] : undefined;

          const tierAnns = annotations.filter(
            (a) => a.tier === id || a.allTiers
          );
          const panelPx =
            focusedTier && size !== undefined ? size * focusZoom : undefined;

          return (
            <div key={id} className="tier-panel">
              <div className="tier-panel-header">
                <span className="tier-panel-title">
                  {label}{" "}
                  {size !== undefined && (
                    <span className="muted mono">{size}×{size}</span>
                  )}
                </span>
                <div className="tier-panel-actions">
                  {beforeUrl && swipeEnabled && (
                    <span className="swipe-tag mono">
                      Before | After ({Math.round(swipeRatio * 100)}%)
                    </span>
                  )}
                  <button
                    type="button"
                    className="icon-btn-xs"
                    onClick={() => onFocusTier(focusedTier === id ? null : id)}
                    title={focusedTier === id ? "Return to 4-panel" : `Focus ${label}`}
                  >
                    <Maximize2 size={12} />
                  </button>
                </div>
              </div>

              <div className="tier-stage-wrap">
                <div
                  className="tier-stage"
                  style={
                    panelPx
                      ? { width: `${panelPx}px`, height: `${panelPx}px` }
                      : { aspectRatio: "1 / 1" }
                  }
                  onPointerMove={(e) => {
                    if (!draggingDividerRef.current) return;
                    const rect = e.currentTarget.getBoundingClientRect();
                    const r = (e.clientX - rect.left) / Math.max(1, rect.width);
                    setSwipeRatio(Math.max(0.05, Math.min(0.95, r)));
                  }}
                >
                  {/* Base image (After, or Before when blinkBefore active) */}
                  {shownUrl && (
                    <img
                      src={shownUrl}
                      alt={`${item.unitId} ${label}`}
                      className="tier-img"
                      draggable={false}
                      onLoad={(e) => {
                        const side = e.currentTarget.naturalWidth;
                        setImageSides((prev) =>
                          prev[shownUrl] === side
                            ? prev
                            : { ...prev, [shownUrl]: side }
                        );
                      }}
                    />
                  )}

                  {/* Before/After Swipe Curtain */}
                  {swipeEnabled && beforeUrl && afterUrl && !blinkBefore && (
                    <>
                      <div
                        className="before-curtain"
                        style={{ width: `${swipeRatio * 100}%` }}
                      >
                        <img
                          src={beforeUrl}
                          alt={`${item.unitId} ${label} before`}
                          className="tier-img"
                          draggable={false}
                        />
                      </div>
                      <div
                        className="swipe-divider"
                        style={{ left: `${swipeRatio * 100}%` }}
                        onPointerDown={(e) => {
                          e.stopPropagation();
                          draggingDividerRef.current = true;
                        }}
                        title="Drag to compare Before / After"
                      >
                        <div className="swipe-handle" />
                      </div>
                    </>
                  )}

                  {/* SVG Annotation Layer snapped to native pixel coords */}
                  {size !== undefined && (
                    <svg
                      className={`annotation-svg tool-${tool}`}
                      viewBox={`0 0 ${size} ${size}`}
                      preserveAspectRatio="none"
                      onPointerDown={(e) => handleSvgPointerDown(e, id, size)}
                      onPointerMove={(e) => handleSvgPointerMove(e, id, size)}
                      onPointerUp={(e) => handleSvgPointerUp(e, id, size)}
                    >
                      <defs>
                        {Object.entries(SEVERITY_COLORS).map(([sev, color]) => (
                          <marker
                            key={sev}
                            id={`arrow-${id}-${sev}`}
                            markerWidth="6"
                            markerHeight="6"
                            refX="5"
                            refY="3"
                            orient="auto"
                          >
                            <path d="M0,0 L6,3 L0,6 Z" fill={color} />
                          </marker>
                        ))}
                      </defs>

                      {tierAnns.map((ann) => {
                        const color =
                          SEVERITY_COLORS[ann.severity] ?? "#38bdf8";
                        const isSelected = ann.id === selectedAnnotationId;
                        const strokeW = isSelected ? 2.5 : 1.75;
                        const [bx, by, bw, bh] = ann.bboxPx;
                        const badgeX =
                          ann.pinPx?.[0] ?? ann.arrowTailPx?.[0] ?? bx;
                        const badgeY =
                          ann.pinPx?.[1] ?? ann.arrowTailPx?.[1] ?? by;

                        return (
                          <g
                            key={ann.id}
                            className={`ann-group ${isSelected ? "selected" : ""}`}
                            onClick={(e) => {
                              e.stopPropagation();
                              onSelectAnnotation(ann.id);
                            }}
                          >
                            {ann.tool === "lasso" && ann.polygonPx && (
                              <polygon
                                points={ann.polygonPx
                                  .map(([px, py]) => `${px},${py}`)
                                  .join(" ")}
                                fill={`${color}1f`}
                                stroke={color}
                                strokeWidth={strokeW}
                                vectorEffect="non-scaling-stroke"
                              />
                            )}

                            {ann.tool === "box" && (
                              <rect
                                x={bx}
                                y={by}
                                width={bw}
                                height={bh}
                                fill={`${color}1f`}
                                stroke={color}
                                strokeWidth={strokeW}
                                vectorEffect="non-scaling-stroke"
                              />
                            )}

                            {ann.tool === "arrow" &&
                              ann.arrowTailPx &&
                              ann.arrowTipPx && (
                                <line
                                  x1={ann.arrowTailPx[0]}
                                  y1={ann.arrowTailPx[1]}
                                  x2={ann.arrowTipPx[0]}
                                  y2={ann.arrowTipPx[1]}
                                  stroke={color}
                                  strokeWidth={strokeW}
                                  vectorEffect="non-scaling-stroke"
                                  markerEnd={`url(#arrow-${id}-${
                                    SEVERITY_COLORS[ann.severity]
                                      ? ann.severity
                                      : "Polish"
                                  })`}
                                />
                              )}

                            {ann.tool === "pin" && ann.pinPx && (
                              <circle
                                cx={ann.pinPx[0]}
                                cy={ann.pinPx[1]}
                                r={3}
                                fill={color}
                                stroke="#0b0e14"
                                strokeWidth={1}
                                vectorEffect="non-scaling-stroke"
                              />
                            )}

                            {/* Numbered callout pill in SVG native coordinates */}
                            <g transform={`translate(${badgeX}, ${Math.max(8, badgeY - 2)})`}>
                              <circle
                                cx={0}
                                cy={0}
                                r={Math.max(4.5, size * 0.036)}
                                fill={color}
                                stroke="#0b0e14"
                                strokeWidth={1}
                                vectorEffect="non-scaling-stroke"
                              />
                              <text
                                x={0}
                                y={Math.max(1.8, size * 0.013)}
                                textAnchor="middle"
                                fontSize={Math.max(5, size * 0.042)}
                                fontWeight="700"
                                fill="#0b0e14"
                              >
                                {ann.id}
                              </text>
                            </g>
                          </g>
                        );
                      })}

                      {/* Live Draft Shape */}
                      {draft && draft.tier === id && (
                        <g className="ann-draft">
                          {tool === "lasso" && (
                            <polyline
                              points={draft.points
                                .map(([px, py]) => `${px},${py}`)
                                .join(" ")}
                              fill="rgba(56, 189, 248, 0.14)"
                              stroke="#38bdf8"
                              strokeWidth={2}
                              vectorEffect="non-scaling-stroke"
                            />
                          )}
                          {tool === "box" && (
                            <rect
                              x={Math.min(draft.start[0], draft.end[0])}
                              y={Math.min(draft.start[1], draft.end[1])}
                              width={Math.max(1, Math.abs(draft.end[0] - draft.start[0]))}
                              height={Math.max(1, Math.abs(draft.end[1] - draft.start[1]))}
                              fill="rgba(56, 189, 248, 0.14)"
                              stroke="#38bdf8"
                              strokeWidth={2}
                              vectorEffect="non-scaling-stroke"
                            />
                          )}
                          {tool === "arrow" && (
                            <line
                              x1={draft.start[0]}
                              y1={draft.start[1]}
                              x2={draft.end[0]}
                              y2={draft.end[1]}
                              stroke="#38bdf8"
                              strokeWidth={2}
                              vectorEffect="non-scaling-stroke"
                            />
                          )}
                        </g>
                      )}
                    </svg>
                  )}
                </div>
              </div>
            </div>
          );
        })}
      </div>
    </div>
  );
}
