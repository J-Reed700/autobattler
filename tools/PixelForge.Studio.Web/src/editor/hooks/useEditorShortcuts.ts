import { useEffect } from "react";
import type { EditorTool } from "../../types/studio";

interface UseEditorShortcutsArgs {
  readOnly: boolean;
  hasFloatingSelection: boolean;
  onToolChange: (tool: EditorTool) => void;
  onUndo: () => void;
  onRedo: () => void;
  onSave: () => void;
  onZoomIn: () => void;
  onZoomOut: () => void;
  onFitZoom: () => void;
  onToggleGrid: () => void;
  onToggleSymmetryX: () => void;
  onToggleCheckerboard: () => void;
  onShiftRampTone: (delta: number) => void;
  onAdjustBrushSize: (delta: number) => void;
  onCopySelection: () => void;
  onPasteSelection: () => void;
  onDeleteSelection: () => void;
  onCommitFloating: () => void;
  onClearSelection: () => void;
  onFlipH: () => void;
  onFlipV: () => void;
  onRotateCW: () => void;
}

const TOOL_HOTKEYS: Record<string, EditorTool> = {
  b: "pencil",
  p: "pencil",
  e: "eraser",
  r: "ramp",
  i: "eyedropper",
  g: "fill",
  l: "line",
  u: "rect",
  o: "ellipse",
  m: "marquee",
  w: "wand",
  v: "move",
};

export function useEditorShortcuts({
  readOnly,
  hasFloatingSelection,
  onToolChange,
  onUndo,
  onRedo,
  onSave,
  onZoomIn,
  onZoomOut,
  onFitZoom,
  onToggleGrid,
  onToggleSymmetryX,
  onToggleCheckerboard,
  onShiftRampTone,
  onAdjustBrushSize,
  onCopySelection,
  onPasteSelection,
  onDeleteSelection,
  onCommitFloating,
  onClearSelection,
  onFlipH,
  onFlipV,
  onRotateCW,
}: UseEditorShortcutsArgs) {
  useEffect(() => {
    const onKeyDown = (e: KeyboardEvent) => {
      const target = e.target as HTMLElement | null;
      if (
        target &&
        (target.tagName === "INPUT" ||
          target.tagName === "TEXTAREA" ||
          target.tagName === "SELECT" ||
          target.isContentEditable)
      ) {
        return;
      }

      const mod = e.metaKey || e.ctrlKey;
      const lower = e.key.toLowerCase();

      if (mod && lower === "s") {
        e.preventDefault();
        if (!readOnly) onSave();
        return;
      }
      if (mod && lower === "z") {
        e.preventDefault();
        if (readOnly) return;
        if (e.shiftKey) onRedo();
        else onUndo();
        return;
      }
      if (mod && lower === "y") {
        e.preventDefault();
        if (!readOnly) onRedo();
        return;
      }
      if (mod && lower === "c") {
        e.preventDefault();
        onCopySelection();
        return;
      }
      if (mod && lower === "v") {
        e.preventDefault();
        if (!readOnly) onPasteSelection();
        return;
      }
      if (mod || e.altKey) return;

      if (e.key === "Enter" && hasFloatingSelection) {
        e.preventDefault();
        onCommitFloating();
        return;
      }
      if (e.key === "Escape") {
        e.preventDefault();
        onClearSelection();
        return;
      }
      if (e.key === "Backspace" || e.key === "Delete") {
        e.preventDefault();
        onDeleteSelection();
        return;
      }
      if (e.key === "[" || e.key === "]") {
        onAdjustBrushSize(e.key === "]" ? 1 : -1);
        return;
      }
      if (e.key === "," || e.key === ".") {
        onShiftRampTone(e.key === "." ? 1 : -1);
        return;
      }
      if (e.key === "+" || e.key === "=") {
        onZoomIn();
        return;
      }
      if (e.key === "-") {
        onZoomOut();
        return;
      }
      if (lower === "0") {
        onFitZoom();
        return;
      }
      if (lower === "h") {
        onToggleGrid();
        return;
      }
      if (lower === "s" && !e.shiftKey) {
        onToggleSymmetryX();
        return;
      }
      if (lower === "c" && e.shiftKey) {
        onToggleCheckerboard();
        return;
      }
      if (hasFloatingSelection) {
        if (lower === "f" && !e.shiftKey) {
          onFlipH();
          return;
        }
        if (lower === "f" && e.shiftKey) {
          onFlipV();
          return;
        }
        if (lower === "r" && e.shiftKey) {
          onRotateCW();
          return;
        }
      }

      const mappedTool = TOOL_HOTKEYS[lower];
      if (mappedTool) {
        onToolChange(mappedTool);
      }
    };

    window.addEventListener("keydown", onKeyDown);
    return () => window.removeEventListener("keydown", onKeyDown);
  }, [
    readOnly,
    hasFloatingSelection,
    onToolChange,
    onUndo,
    onRedo,
    onSave,
    onZoomIn,
    onZoomOut,
    onFitZoom,
    onToggleGrid,
    onToggleSymmetryX,
    onToggleCheckerboard,
    onShiftRampTone,
    onAdjustBrushSize,
    onCopySelection,
    onPasteSelection,
    onDeleteSelection,
    onCommitFloating,
    onClearSelection,
    onFlipH,
    onFlipV,
    onRotateCW,
  ]);
}
