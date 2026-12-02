import { Keyboard, X } from "lucide-react";

interface ShortcutsModalProps {
  open: boolean;
  onClose: () => void;
}

const SECTIONS: { title: string; rows: [string, string][] }[] = [
  {
    title: "Pixel Drawing Tools",
    rows: [
      ["B", "Pencil (Shift+click = line)"],
      ["E", "Eraser (Alt/Right-click reverts semantic)"],
      ["S", "OKLCH Ramp Brush (+1 lighter, Shift/Alt -1 darker)"],
      ["I / Alt", "Smart Eyedropper (RGBA + MaterialSlot + Tone)"],
      ["G", "Flood Fill (Shift+click = global replace)"],
      ["L", "Bresenham Line"],
      ["U / O", "Rectangle / Ellipse (Shift = 1:1)"],
      ["[ / ]", "Decrease / Increase Brush Size (1px–5px)"],
      ["X", "Toggle X-Symmetry Mirror"],
    ],
  },
  {
    title: "Selection & Transform",
    rows: [
      ["M / W / K", "Rect Marquee / Freehand Lasso / Magic Wand"],
      ["V", "Move & Transform Selection (drag or Arrow nudge)"],
      ["Shift + Arrow", "Nudge floating selection 4px"],
      ["Cmd+C / Cmd+X / Cmd+V", "Copy / Cut / Paste selection"],
      ["Cmd+Shift+C", "Copy selection from Procedural Base → RGBA"],
      ["Enter / Esc", "Commit floating selection / Clear selection"],
      ["Delete / Backspace", "Clear pixels inside selection"],
    ],
  },
  {
    title: "Canvas, History & Review",
    rows: [
      ["Space + Drag / Wheel", "Pan viewport / Cursor-anchored zoom (1x–32x)"],
      ["1 / 2 / 4 / 8 / 0", "Set zoom 1x / 2x / 4x / 8x / Fit"],
      ["Cmd+Z / Cmd+Shift+Z", "Undo / Redo (200 steps)"],
      ["Cmd+S", "Save .pfo.json override"],
      ["C / R / A / P", "Review: Lasso / Box / Arrow / Pin"],
      ["\\ / Space / J / K", "Review: Swipe / Blink Before / Next & Prev unit"],
      ["?", "Toggle this shortcuts cheat sheet"],
    ],
  },
];

export function ShortcutsModal({ open, onClose }: ShortcutsModalProps) {
  if (!open) return null;
  return (
    <div className="modal-backdrop" role="dialog" aria-modal="true" onClick={onClose}>
      <div className="modal-card modal-wide" onClick={(e) => e.stopPropagation()}>
        <div className="modal-header">
          <div className="modal-title-wrap">
            <Keyboard size={16} />
            <h3>PixelForge Studio — Keyboard Shortcuts</h3>
          </div>
          <button type="button" className="icon-btn" onClick={onClose} aria-label="Close">
            <X size={15} />
          </button>
        </div>
        <div className="modal-body shortcuts-grid">
          {SECTIONS.map((sec) => (
            <div key={sec.title} className="shortcuts-section">
              <h4>{sec.title}</h4>
              <div className="shortcuts-list">
                {sec.rows.map(([kbd, desc]) => (
                  <div key={kbd} className="shortcut-row">
                    <kbd className="mono">{kbd}</kbd>
                    <span>{desc}</span>
                  </div>
                ))}
              </div>
            </div>
          ))}
        </div>
      </div>
    </div>
  );
}
