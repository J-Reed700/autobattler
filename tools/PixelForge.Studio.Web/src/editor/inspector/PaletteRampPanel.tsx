import type { PaletteRampDto } from "../../types/studio";
import { parseHexRgba, toHexRgba } from "../../utils/pixelMath";

interface PaletteRampPanelProps {
  open: boolean;
  onToggleOpen: () => void;
  palette: PaletteRampDto[];
  selectedColor: string;
  selectedMaterial: string;
  selectedTone: number;
  onSelectSwatch: (material: string, tone: number, hex: string) => void;
  onSelectCustomColor: (rgbaHex: string) => void;
}

export function PaletteRampPanel({
  open,
  onToggleOpen,
  palette,
  selectedColor,
  selectedMaterial,
  selectedTone,
  onSelectSwatch,
  onSelectCustomColor,
}: PaletteRampPanelProps) {
  const [r, g, b, a] = parseHexRgba(selectedColor);
  const rgbHex = `#${r.toString(16).padStart(2, "0")}${g
    .toString(16)
    .padStart(2, "0")}${b.toString(16).padStart(2, "0")}`;

  const handleRgbChange = (hex6: string) => {
    const clean = hex6.replace("#", "");
    if (clean.length !== 6) return;
    const nr = parseInt(clean.slice(0, 2), 16);
    const ng = parseInt(clean.slice(2, 4), 16);
    const nb = parseInt(clean.slice(4, 6), 16);
    onSelectCustomColor(toHexRgba(nr, ng, nb, a));
  };

  const handleAlphaChange = (nextAlpha: number) => {
    onSelectCustomColor(toHexRgba(r, g, b, nextAlpha));
  };

  return (
    <div className="inspector-section">
      <div className="panel-header clickable" onClick={onToggleOpen}>
        <span>OKLCH Palette ({palette.length})</span>
        <span className="pill-count">{open ? "−" : "+"}</span>
      </div>

      {open && (
        <>
          <div className="palette-grid">
            {palette.length === 0 ? (
              <div className="muted" style={{ fontSize: 11 }}>
                No semantic material palette for this asset.
              </div>
            ) : (
              palette.map((ramp) => {
                const matActive = selectedMaterial === ramp.material;
                return (
                  <div key={ramp.material} className="palette-row">
                    <span
                      className={`palette-slot-name ${matActive ? "active" : ""}`}
                      title={ramp.material}
                    >
                      {ramp.material}
                    </span>
                    <div className="palette-swatches">
                      {ramp.colors.map((hex, toneIdx) => {
                        const isSelected = matActive && selectedTone === toneIdx;
                        return (
                          <button
                            key={toneIdx}
                            type="button"
                            className={`swatch-btn ${isSelected ? "selected" : ""}`}
                            style={{ background: hex }}
                            title={`${ramp.material} · tone ${toneIdx} (${hex})`}
                            onClick={() =>
                              onSelectSwatch(ramp.material, toneIdx, hex)
                            }
                          />
                        );
                      })}
                    </div>
                  </div>
                );
              })
            )}
          </div>

          <div className="custom-rgba-bar">
            <label className="color-picker-wrap" title="Pick custom RGB">
              <input
                type="color"
                value={rgbHex}
                onChange={(e) => handleRgbChange(e.target.value)}
              />
              <span
                className="color-preview"
                style={{ background: selectedColor }}
              />
            </label>
            <label className="alpha-slider">
              <span className="muted" style={{ fontSize: 10 }}>
                α {Math.round((a / 255) * 100)}%
              </span>
              <input
                type="range"
                min={0}
                max={255}
                value={a}
                onChange={(e) => handleAlphaChange(Number(e.target.value))}
              />
            </label>
            <code style={{ fontSize: 10.5 }}>{selectedColor.toUpperCase()}</code>
          </div>
        </>
      )}
    </div>
  );
}
