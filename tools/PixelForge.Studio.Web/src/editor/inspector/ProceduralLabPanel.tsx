import { useState } from "react";
import { Copy, RotateCcw, Trash2 } from "lucide-react";
import type {
  MaterialFinish,
  PaletteRampDto,
  ProceduralTweaks,
} from "../../types/studio";
import { parsePhaseFromSpec } from "../../utils/pfoHelpers";

const LIGHT_MOODS = [
  "Portrait",
  "Dramatic",
  "Flat",
  "ForgeUnderlight",
  "ZenithHero",
] as const;

const FINISH_OPTIONS: MaterialFinish[] = ["Matte", "Satin", "Metal", "Glow"];

interface ProceduralLabPanelProps {
  open: boolean;
  onToggleOpen: () => void;
  spec: string;
  tweaks: ProceduralTweaks;
  palette: PaletteRampDto[];
  readOnly: boolean;
  onChangeTweaks: (next: ProceduralTweaks) => void;
  onResetTweaks: () => void;
  onCopySnippet: () => void;
}

export function ProceduralLabPanel({
  open,
  onToggleOpen,
  spec,
  tweaks,
  palette,
  readOnly,
  onChangeTweaks,
  onResetTweaks,
  onCopySnippet,
}: ProceduralLabPanelProps) {
  const specPhase = parsePhaseFromSpec(spec);
  const displayedPhase = tweaks.posePhase ?? specPhase;
  const phaseIsDefault = tweaks.posePhase === null;

  const [slotPick, setSlotPick] = useState<string>("");
  const [slotHex, setSlotHex] = useState<string>("#38bdf8");
  const [slotFinish, setSlotFinish] = useState<MaterialFinish | "">("");

  const activeSlot = slotPick || palette[0]?.material || "Primary";
  const slotOverrides = tweaks.paletteOverrides ?? {};

  const addOrUpdateSlotOverride = () => {
    if (!activeSlot) return;
    onChangeTweaks({
      ...tweaks,
      paletteOverrides: {
        ...slotOverrides,
        [activeSlot]: {
          hex: slotHex,
          ...(slotFinish ? { finish: slotFinish } : {}),
        },
      },
    });
  };

  const removeSlotOverride = (slotName: string) => {
    const next = { ...slotOverrides };
    delete next[slotName];
    onChangeTweaks({ ...tweaks, paletteOverrides: next });
  };

  return (
    <div className="inspector-section">
      <div className="panel-header clickable" onClick={onToggleOpen}>
        <span>Procedural Lab</span>
        <span className="pill-count">{open ? "−" : "+"}</span>
      </div>

      {open && (
        <div className="tweaks-grid">
          <div className="tweak-row">
            <span>Yaw</span>
            <input
              type="range"
              min={-180}
              max={180}
              step={5}
              disabled={readOnly}
              value={tweaks.extraYawDeg}
              onChange={(e) =>
                onChangeTweaks({
                  ...tweaks,
                  extraYawDeg: Number(e.target.value),
                })
              }
            />
            <span>{tweaks.extraYawDeg}°</span>
          </div>

          <div className="tweak-row">
            <span>Phase</span>
            <input
              type="range"
              min={0}
              max={1}
              step={0.02}
              disabled={readOnly}
              value={displayedPhase}
              onChange={(e) =>
                onChangeTweaks({
                  ...tweaks,
                  posePhase: Number(e.target.value),
                })
              }
            />
            <span
              title={
                phaseIsDefault
                  ? `Using spec default (${specPhase.toFixed(2)})`
                  : "Overriding pose phase — click to reset"
              }
            >
              {phaseIsDefault ? (
                <span className="muted">spec</span>
              ) : (
                <button
                  type="button"
                  className="btn-ghost-xs"
                  disabled={readOnly}
                  onClick={() =>
                    onChangeTweaks({ ...tweaks, posePhase: null })
                  }
                >
                  {displayedPhase.toFixed(2)} ×
                </button>
              )}
            </span>
          </div>

          <div className="tweak-row">
            <span>Light</span>
            <select
              disabled={readOnly}
              value={tweaks.lightMood}
              onChange={(e) =>
                onChangeTweaks({
                  ...tweaks,
                  lightMood: e.target.value,
                })
              }
            >
              {LIGHT_MOODS.map((m) => (
                <option key={m} value={m}>
                  {m}
                </option>
              ))}
            </select>
            <span />
          </div>

          <div className="slot-lab-box">
            <div className="slot-lab-header">
              <select
                disabled={readOnly || palette.length === 0}
                value={activeSlot}
                onChange={(e) => setSlotPick(e.target.value)}
              >
                {palette.map((r) => (
                  <option key={r.material} value={r.material}>
                    {r.material}
                  </option>
                ))}
              </select>
              <input
                type="color"
                disabled={readOnly}
                value={slotHex}
                onChange={(e) => setSlotHex(e.target.value)}
              />
              <select
                disabled={readOnly}
                value={slotFinish}
                onChange={(e) =>
                  setSlotFinish(e.target.value as MaterialFinish | "")
                }
              >
                <option value="">Auto</option>
                {FINISH_OPTIONS.map((f) => (
                  <option key={f} value={f}>
                    {f}
                  </option>
                ))}
              </select>
              <button
                type="button"
                className="btn-ghost-xs"
                disabled={readOnly || palette.length === 0}
                onClick={addOrUpdateSlotOverride}
              >
                Set
              </button>
            </div>

            {Object.entries(slotOverrides).map(([slot, entry]) => (
              <div
                key={slot}
                style={{
                  display: "flex",
                  alignItems: "center",
                  gap: 6,
                  marginTop: 4,
                  fontSize: 10.5,
                }}
              >
                <span
                  style={{
                    width: 12,
                    height: 12,
                    borderRadius: 3,
                    background: entry.hex,
                    border: "1px solid rgba(255,255,255,0.25)",
                  }}
                />
                <span style={{ flex: 1 }}>
                  {slot}
                  {entry.finish ? ` (${entry.finish})` : ""}
                </span>
                <code>{entry.hex}</code>
                <button
                  type="button"
                  className="btn-icon-xs"
                  disabled={readOnly}
                  onClick={() => removeSlotOverride(slot)}
                >
                  <Trash2 size={11} />
                </button>
              </div>
            ))}
          </div>

          <div style={{ display: "flex", gap: 6, marginTop: 4 }}>
            <button
              type="button"
              className="btn-ghost-xs"
              disabled={readOnly}
              onClick={onResetTweaks}
            >
              <RotateCcw size={11} /> Reset
            </button>
            <button
              type="button"
              className="btn-ghost-xs"
              onClick={onCopySnippet}
            >
              <Copy size={11} /> Copy C# Tweaks
            </button>
          </div>
        </div>
      )}
    </div>
  );
}
