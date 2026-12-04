import type { FaceCheckDto, LintFlagDto } from "../../types/studio";
import { parseHexRgba, type FloatingSelection } from "../../utils/pixelMath";

export interface HoverInfo {
  x: number;
  y: number;
  hex: string;
  material: string;
  tone: number;
  kind: string;
}

export interface OverlayDrawArgs {
  ctx: CanvasRenderingContext2D;
  width: number;
  height: number;
  ox: number;
  oy: number;
  zoom: number;
  dashOffset: number;
  selectionMask: Uint8Array | null;
  floatingSelection: FloatingSelection | null;
  marqueePreview: [number, number, number, number] | null;
  lassoPreview: [number, number][] | null;
  showFaceBoxes: boolean;
  faceCheck: FaceCheckDto | null;
  showLintOverlay: boolean;
  normalizedLint: LintFlagDto[];
  symmetryX: boolean;
  symmetryColumn: number;
  hover: HoverInfo | null;
  spaceDown: boolean;
  tool: string;
  brushSize: number;
}

export function drawSelectionMaskOverlay(
  ctx: CanvasRenderingContext2D,
  selectionMask: Uint8Array | null,
  width: number,
  height: number,
  ox: number,
  oy: number,
  zoom: number,
  dashOffset: number
): void {
  if (!selectionMask) return;
  ctx.save();
  ctx.fillStyle = "rgba(56, 189, 248, 0.14)";
  for (let y = 0; y < height; y++) {
    for (let x = 0; x < width; x++) {
      if (selectionMask[y * width + x]) {
        ctx.fillRect(ox + x * zoom, oy + y * zoom, zoom, zoom);
      }
    }
  }
  ctx.strokeStyle = "#f8fafc";
  ctx.lineWidth = 1;
  ctx.setLineDash([4, 4]);
  ctx.lineDashOffset = -dashOffset;
  ctx.beginPath();
  for (let y = 0; y < height; y++) {
    for (let x = 0; x < width; x++) {
      if (!selectionMask[y * width + x]) continue;
      const px = ox + x * zoom;
      const py = oy + y * zoom;
      if (y === 0 || !selectionMask[(y - 1) * width + x]) {
        ctx.moveTo(px, py);
        ctx.lineTo(px + zoom, py);
      }
      if (y === height - 1 || !selectionMask[(y + 1) * width + x]) {
        ctx.moveTo(px, py + zoom);
        ctx.lineTo(px + zoom, py + zoom);
      }
      if (x === 0 || !selectionMask[y * width + (x - 1)]) {
        ctx.moveTo(px, py);
        ctx.lineTo(px, py + zoom);
      }
      if (x === width - 1 || !selectionMask[y * width + (x + 1)]) {
        ctx.moveTo(px + zoom, py);
        ctx.lineTo(px + zoom, py + zoom);
      }
    }
  }
  ctx.stroke();
  ctx.restore();
}

export function drawFloatingSelectionOverlay(
  ctx: CanvasRenderingContext2D,
  floatingSelection: FloatingSelection | null,
  ox: number,
  oy: number,
  zoom: number,
  dashOffset: number
): void {
  if (!floatingSelection) return;
  ctx.save();
  if (floatingSelection.kind === "rgba") {
    for (const p of floatingSelection.rgbaPixels) {
      const [r, g, b, a] = parseHexRgba(p.rgba);
      ctx.fillStyle = `rgba(${r},${g},${b},${a / 255})`;
      ctx.fillRect(
        ox + (floatingSelection.offsetX + p.x) * zoom,
        oy + (floatingSelection.offsetY + p.y) * zoom,
        zoom,
        zoom
      );
    }
  } else {
    ctx.fillStyle = "rgba(56, 189, 248, 0.45)";
    for (const op of floatingSelection.semanticOps) {
      ctx.fillRect(
        ox + (floatingSelection.offsetX + op.x) * zoom,
        oy + (floatingSelection.offsetY + op.y) * zoom,
        zoom,
        zoom
      );
    }
  }
  ctx.strokeStyle = "#38bdf8";
  ctx.lineWidth = 1.5;
  ctx.setLineDash([4, 3]);
  ctx.lineDashOffset = -dashOffset;
  ctx.strokeRect(
    ox + floatingSelection.offsetX * zoom + 0.5,
    oy + floatingSelection.offsetY * zoom + 0.5,
    floatingSelection.width * zoom,
    floatingSelection.height * zoom
  );
  ctx.restore();
}

export function drawMarqueeAndLasso(
  ctx: CanvasRenderingContext2D,
  marqueePreview: [number, number, number, number] | null,
  lassoPreview: [number, number][] | null,
  ox: number,
  oy: number,
  zoom: number
): void {
  if (marqueePreview) {
    const [mx, my, mw, mh] = marqueePreview;
    ctx.save();
    ctx.fillStyle = "rgba(56, 189, 248, 0.16)";
    ctx.fillRect(ox + mx * zoom, oy + my * zoom, mw * zoom, mh * zoom);
    ctx.strokeStyle = "#38bdf8";
    ctx.lineWidth = 1.5;
    ctx.setLineDash([4, 3]);
    ctx.strokeRect(
      ox + mx * zoom + 0.5,
      oy + my * zoom + 0.5,
      mw * zoom,
      mh * zoom
    );
    ctx.restore();
  }
  if (lassoPreview && lassoPreview.length > 1) {
    ctx.save();
    ctx.strokeStyle = "#38bdf8";
    ctx.lineWidth = 1.5;
    ctx.setLineDash([4, 3]);
    ctx.beginPath();
    lassoPreview.forEach(([lx, ly], i) => {
      const px = ox + (lx + 0.5) * zoom;
      const py = oy + (ly + 0.5) * zoom;
      if (i === 0) ctx.moveTo(px, py);
      else ctx.lineTo(px, py);
    });
    ctx.stroke();
    ctx.restore();
  }
}

export function drawFaceAndLintOverlays(args: OverlayDrawArgs): void {
  const {
    ctx,
    width,
    height,
    ox,
    oy,
    zoom,
    showFaceBoxes,
    faceCheck,
    showLintOverlay,
    normalizedLint,
    symmetryX,
    symmetryColumn,
    hover,
    spaceDown,
    tool,
    brushSize,
  } = args;

  if (showFaceBoxes && faceCheck?.boxes) {
    ctx.save();
    for (const box of faceCheck.boxes) {
      const dropped = box.dropped ?? [];
      const hasDrop = dropped.length > 0;
      ctx.strokeStyle = hasDrop ? "#ef4444" : "#f472b6";
      ctx.lineWidth = 1.5;
      ctx.strokeRect(
        ox + box.x * zoom + 0.5,
        oy + box.y * zoom + 0.5,
        box.w * zoom - 1,
        box.h * zoom - 1
      );
      if (hasDrop) {
        ctx.strokeStyle = "#ef4444";
        ctx.lineWidth = 1.5;
        for (const [dx, dy] of dropped) {
          const cx = ox + dx * zoom;
          const cy = oy + dy * zoom;
          ctx.beginPath();
          ctx.moveTo(cx + 1, cy + 1);
          ctx.lineTo(cx + zoom - 1, cy + zoom - 1);
          ctx.moveTo(cx + zoom - 1, cy + 1);
          ctx.lineTo(cx + 1, cy + zoom - 1);
          ctx.stroke();
        }
      }
    }
    ctx.restore();
  }

  if (showLintOverlay && normalizedLint.length > 0) {
    ctx.save();
    for (const flag of normalizedLint) {
      ctx.strokeStyle =
        flag.kind === "isolated"
          ? "#facc15"
          : flag.kind === "thin"
            ? "#ef4444"
            : "#fb923c";
      ctx.lineWidth = 1.75;
      ctx.strokeRect(
        ox + flag.x * zoom - 1,
        oy + flag.y * zoom - 1,
        zoom + 2,
        zoom + 2
      );
    }
    ctx.restore();
  }

  if (symmetryX) {
    ctx.save();
    ctx.setLineDash([5, 4]);
    ctx.strokeStyle = "rgba(56, 189, 248, 0.85)";
    ctx.lineWidth = 1.5;
    const sx = ox + (symmetryColumn + 0.5) * zoom;
    ctx.beginPath();
    ctx.moveTo(sx, oy - 8);
    ctx.lineTo(sx, oy + height * zoom + 8);
    ctx.stroke();
    ctx.restore();
  }

  if (hover && !spaceDown && tool !== "move" && tool !== "marquee" && tool !== "lasso") {
    ctx.save();
    const drawCursorBox = (cx: number, cy: number, color: string) => {
      const bSize = tool === "pencil" || tool === "eraser" ? brushSize : 1;
      const half = Math.floor(bSize / 2);
      ctx.strokeStyle = color;
      ctx.lineWidth = 1.5;
      ctx.strokeRect(
        ox + (cx - half) * zoom + 0.5,
        oy + (cy - half) * zoom + 0.5,
        bSize * zoom - 1,
        bSize * zoom - 1
      );
    };
    drawCursorBox(hover.x, hover.y, "#38bdf8");
    if (symmetryX) {
      const mx = 2 * symmetryColumn - hover.x;
      if (mx !== hover.x && mx >= 0 && mx < width) {
        drawCursorBox(mx, hover.y, "rgba(56, 189, 248, 0.55)");
      }
    }
    ctx.restore();
  }
}
