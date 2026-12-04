import { useState } from "react";
import {
  ArrowDown,
  ArrowUp,
  Copy,
  Eye,
  EyeOff,
  Lock,
  Plus,
  Trash2,
  Unlock,
} from "lucide-react";
import type {
  AssetKind,
  OnionSkinSource,
  PfoTierData,
  RgbaLayer,
  SemanticLayer,
} from "../../types/studio";

interface LayerStackPanelProps {
  open: boolean;
  onToggleOpen: () => void;
  activeKind: AssetKind;
  tierData: PfoTierData;
  activeLayerKind: "rgba" | "semantic";
  activeLayerId: string;
  readOnly: boolean;
  onionSource: OnionSkinSource;
  onionOpacity: number;
  onOnionSourceChange: (src: OnionSkinSource) => void;
  onOnionOpacityChange: (val: number) => void;
  onSelectLayer: (kind: "rgba" | "semantic", id: string) => void;
  onAddRgbaLayer: () => void;
  onAddSemanticLayer: () => void;
  onUpdateRgbaLayer: (id: string, patch: Partial<RgbaLayer>) => void;
  onUpdateSemanticLayer: (id: string, patch: Partial<SemanticLayer>) => void;
  onDeleteRgbaLayer: (id: string) => void;
  onDeleteSemanticLayer: (id: string) => void;
  onDuplicateRgbaLayer: (id: string) => void;
  onMoveRgbaLayer: (id: string, dir: -1 | 1) => void;
}

export function LayerStackPanel({
  open,
  onToggleOpen,
  activeKind,
  tierData,
  activeLayerKind,
  activeLayerId,
  readOnly,
  onionSource,
  onionOpacity,
  onOnionSourceChange,
  onOnionOpacityChange,
  onSelectLayer,
  onAddRgbaLayer,
  onAddSemanticLayer,
  onUpdateRgbaLayer,
  onUpdateSemanticLayer,
  onDeleteRgbaLayer,
  onDeleteSemanticLayer,
  onDuplicateRgbaLayer,
  onMoveRgbaLayer,
}: LayerStackPanelProps) {
  const [renamingId, setRenamingId] = useState<string | null>(null);
  const [renameDraft, setRenameDraft] = useState("");

  const totalCount =
    tierData.rgbaLayers.length + tierData.semanticLayers.length;

  const commitRename = (kind: "rgba" | "semantic", id: string) => {
    const trimmed = renameDraft.trim();
    if (trimmed) {
      if (kind === "rgba") onUpdateRgbaLayer(id, { name: trimmed });
      else onUpdateSemanticLayer(id, { name: trimmed });
    }
    setRenamingId(null);
  };

  return (
    <div className="inspector-section">
      <div className="panel-header clickable" onClick={onToggleOpen}>
        <span>Layers ({totalCount})</span>
        <span className="pill-count">{open ? "−" : "+"}</span>
      </div>

      {open && (
        <>
          {activeKind === "unitforge" && (
            <div className="onion-bar">
              <span className="muted" style={{ fontSize: 10 }}>
                Onion
              </span>
              <select
                value={onionSource}
                onChange={(e) =>
                  onOnionSourceChange(e.target.value as OnionSkinSource)
                }
              >
                <option value="none">Off</option>
                <option value="base">Procedural Base</option>
                <option value="standard">Standard</option>
                <option value="elite">Elite</option>
                <option value="champion">Champion</option>
              </select>
              {onionSource !== "none" && (
                <input
                  type="range"
                  min={0.05}
                  max={0.8}
                  step={0.05}
                  value={onionOpacity}
                  onChange={(e) =>
                    onOnionOpacityChange(Number(e.target.value))
                  }
                />
              )}
            </div>
          )}

          <div className="layer-stack">
            <div className="layer-actions-row">
              <button
                type="button"
                className="btn-ghost-xs"
                disabled={readOnly}
                onClick={onAddRgbaLayer}
              >
                <Plus size={11} /> RGBA
              </button>
              {activeKind === "unitforge" && (
                <button
                  type="button"
                  className="btn-ghost-xs"
                  disabled={readOnly}
                  onClick={onAddSemanticLayer}
                >
                  <Plus size={11} /> Semantic
                </button>
              )}
            </div>

            {tierData.rgbaLayers.map((layer, idx) => {
              const isActive =
                activeLayerKind === "rgba" && activeLayerId === layer.id;
              return (
                <div
                  key={layer.id}
                  className={`layer-card ${isActive ? "active" : ""}`}
                  onClick={() => onSelectLayer("rgba", layer.id)}
                >
                  <div className="layer-row-top">
                    <button
                      type="button"
                      className="btn-icon-xs"
                      disabled={readOnly}
                      title={layer.visible ? "Hide layer" : "Show layer"}
                      onClick={(e) => {
                        e.stopPropagation();
                        onUpdateRgbaLayer(layer.id, {
                          visible: !layer.visible,
                        });
                      }}
                    >
                      {layer.visible ? <Eye size={12} /> : <EyeOff size={12} />}
                    </button>
                    {renamingId === layer.id ? (
                      <input
                        className="layer-rename-input"
                        value={renameDraft}
                        autoFocus
                        onClick={(e) => e.stopPropagation()}
                        onChange={(e) => setRenameDraft(e.target.value)}
                        onBlur={() => commitRename("rgba", layer.id)}
                        onKeyDown={(e) => {
                          if (e.key === "Enter") commitRename("rgba", layer.id);
                          if (e.key === "Escape") setRenamingId(null);
                        }}
                      />
                    ) : (
                      <span
                        className="layer-name"
                        onDoubleClick={(e) => {
                          if (readOnly) return;
                          e.stopPropagation();
                          setRenamingId(layer.id);
                          setRenameDraft(layer.name);
                        }}
                      >
                        {layer.name}
                      </span>
                    )}
                    <span className="layer-count">{layer.pixels.length}px</span>
                    <button
                      type="button"
                      className="btn-icon-xs"
                      disabled={readOnly}
                      title={layer.locked ? "Unlock" : "Lock"}
                      onClick={(e) => {
                        e.stopPropagation();
                        onUpdateRgbaLayer(layer.id, { locked: !layer.locked });
                      }}
                    >
                      {layer.locked ? <Lock size={11} /> : <Unlock size={11} />}
                    </button>
                  </div>

                  <div
                    className="layer-row-sub"
                    onClick={(e) => e.stopPropagation()}
                  >
                    <input
                      type="range"
                      min={0}
                      max={1}
                      step={0.05}
                      disabled={readOnly}
                      value={layer.opacity}
                      onChange={(e) =>
                        onUpdateRgbaLayer(layer.id, {
                          opacity: Number(e.target.value),
                        })
                      }
                    />
                    <select
                      disabled={readOnly}
                      value={layer.blendMode}
                      onChange={(e) =>
                        onUpdateRgbaLayer(layer.id, {
                          blendMode: e.target.value as RgbaLayer["blendMode"],
                        })
                      }
                    >
                      <option value="normal">Normal</option>
                      <option value="multiply">Multiply</option>
                      <option value="add">Add</option>
                    </select>
                    <button
                      type="button"
                      className="btn-icon-xs"
                      disabled={readOnly || idx === 0}
                      title="Move up"
                      onClick={() => onMoveRgbaLayer(layer.id, -1)}
                    >
                      <ArrowUp size={11} />
                    </button>
                    <button
                      type="button"
                      className="btn-icon-xs"
                      disabled={
                        readOnly || idx === tierData.rgbaLayers.length - 1
                      }
                      title="Move down"
                      onClick={() => onMoveRgbaLayer(layer.id, 1)}
                    >
                      <ArrowDown size={11} />
                    </button>
                    <button
                      type="button"
                      className="btn-icon-xs"
                      disabled={readOnly}
                      title="Duplicate layer"
                      onClick={() => onDuplicateRgbaLayer(layer.id)}
                    >
                      <Copy size={11} />
                    </button>
                    <button
                      type="button"
                      className="btn-icon-xs"
                      disabled={readOnly}
                      title="Delete layer"
                      onClick={() => onDeleteRgbaLayer(layer.id)}
                    >
                      <Trash2 size={11} />
                    </button>
                  </div>
                </div>
              );
            })}

            {activeKind === "unitforge" &&
              tierData.semanticLayers.map((layer) => {
                const isActive =
                  activeLayerKind === "semantic" && activeLayerId === layer.id;
                return (
                  <div
                    key={layer.id}
                    className={`layer-card ${isActive ? "active" : ""}`}
                    onClick={() => onSelectLayer("semantic", layer.id)}
                  >
                    <div className="layer-row-top">
                      <button
                        type="button"
                        className="btn-icon-xs"
                        disabled={readOnly}
                        onClick={(e) => {
                          e.stopPropagation();
                          onUpdateSemanticLayer(layer.id, {
                            visible: !layer.visible,
                          });
                        }}
                      >
                        {layer.visible ? (
                          <Eye size={12} />
                        ) : (
                          <EyeOff size={12} />
                        )}
                      </button>
                      <span className="layer-name">{layer.name}</span>
                      <span className="layer-count">{layer.ops.length}ops</span>
                      <button
                        type="button"
                        className="btn-icon-xs"
                        disabled={readOnly}
                        onClick={(e) => {
                          e.stopPropagation();
                          onUpdateSemanticLayer(layer.id, {
                            locked: !layer.locked,
                          });
                        }}
                      >
                        {layer.locked ? (
                          <Lock size={11} />
                        ) : (
                          <Unlock size={11} />
                        )}
                      </button>
                    </div>
                    <div
                      className="layer-row-sub"
                      onClick={(e) => e.stopPropagation()}
                    >
                      <button
                        type="button"
                        className={`stage-pill ${
                          layer.stage === "pre_outline" ? "active" : ""
                        }`}
                        disabled={readOnly}
                        onClick={() =>
                          onUpdateSemanticLayer(layer.id, {
                            stage:
                              layer.stage === "pre_outline"
                                ? "post_outline"
                                : "pre_outline",
                          })
                        }
                      >
                        {layer.stage}
                      </button>
                      <span style={{ flex: 1 }} />
                      <button
                        type="button"
                        className="btn-icon-xs"
                        disabled={readOnly}
                        title="Delete semantic layer"
                        onClick={() => onDeleteSemanticLayer(layer.id)}
                      >
                        <Trash2 size={11} />
                      </button>
                    </div>
                  </div>
                );
              })}

            <div className="layer-card locked">
              <div className="layer-row-top">
                <Lock size={11} />
                <span className="layer-name">Procedural Base</span>
                <span className="live-pill">LIVE</span>
              </div>
            </div>
          </div>
        </>
      )}
    </div>
  );
}
