import type { ChannelId, FaceCheckDto, LintFlagDto } from "../../types/studio";
import { parseHexRgba, type FloatingSelection } from "../../utils/pixelMath";
import {
  drawFaceAndLintOverlays,
  drawFloatingSelectionOverlay,
  drawMarqueeAndLasso,
  drawSelectionMaskOverlay,
  type HoverInfo,
} from "./canvasOverlays";

export interface ViewportRenderParams {
  canvas: HTMLCanvasElement;
  container: HTMLDivElement;
  finalOffscreen: HTMLCanvasElement | null;
  overlayOffscreen: HTMLCanvasElement | null;
  onionOffscreen: HTMLCanvasElement | null;
  width: number;
  height: number;
  zoom: number;
  pan: { x: number; y: number };
  checkerboard: boolean;
  hasOnion: boolean;
  onionOpacity: number;
  hasComposite: boolean;
  channel: ChannelId;
  hasOverlay: boolean;
  channelOpacity: number;
  previewPixels: { x: number; y: number; rgba: string }[];
  showGrid: boolean;
  selectionMask: Uint8Array | null;
  floatingSelection: FloatingSelection | null;
  marqueePreview: [number, number, number, number] | null;
  lassoPreview: [number, number][] | null;
  dashOffset: number;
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

export function ensureOffscreenCanvas(
  ref: React.MutableRefObject<HTMLCanvasElement | null>,
  width: number,
  height: number
): HTMLCanvasElement {
  let off = ref.current;
  if (!off) {
    off = document.createElement("canvas");
    ref.current = off;
  }
  if (off.width !== width || off.height !== height) {
    off.width = width;
    off.height = height;
  }
  return off;
}

export function renderViewportCanvas(params: ViewportRenderParams): void {
  const { canvas, container, width, height, zoom, pan, checkerboard } = params;
  const rect = container.getBoundingClientRect();
  const dpr = window.devicePixelRatio || 1;
  const targetW = Math.max(1, Math.floor(rect.width * dpr));
  const targetH = Math.max(1, Math.floor(rect.height * dpr));
  if (canvas.width !== targetW || canvas.height !== targetH) {
    canvas.width = targetW;
    canvas.height = targetH;
  }
  const ctx = canvas.getContext("2d");
  if (!ctx) return;

  ctx.setTransform(dpr, 0, 0, dpr, 0, 0);
  ctx.clearRect(0, 0, rect.width, rect.height);
  ctx.imageSmoothingEnabled = false;

  const artW = width * zoom;
  const artH = height * zoom;
  const ox = Math.round(pan.x);
  const oy = Math.round(pan.y);

  drawBackdrop(ctx, ox, oy, artW, artH, zoom, checkerboard);

  if (params.hasOnion && params.onionOffscreen) {
    ctx.save();
    ctx.globalAlpha = params.onionOpacity;
    ctx.drawImage(params.onionOffscreen, ox, oy, artW, artH);
    ctx.restore();
  }

  if (params.hasComposite && params.finalOffscreen) {
    ctx.drawImage(params.finalOffscreen, ox, oy, artW, artH);
  }

  if (params.channel !== "final" && params.hasOverlay && params.overlayOffscreen) {
    ctx.save();
    ctx.globalAlpha = params.channelOpacity;
    ctx.drawImage(params.overlayOffscreen, ox, oy, artW, artH);
    ctx.restore();
  }

  drawFloatingSelectionOverlay(
    ctx,
    params.floatingSelection,
    ox,
    oy,
    zoom,
    params.dashOffset
  );

  for (const p of params.previewPixels) {
    const [r, g, b, a] = parseHexRgba(p.rgba);
    ctx.fillStyle = `rgba(${r},${g},${b},${Math.max(0.25, a / 255)})`;
    ctx.fillRect(ox + p.x * zoom, oy + p.y * zoom, zoom, zoom);
  }

  if (params.showGrid && zoom >= 3) {
    drawPixelGrid(ctx, ox, oy, artW, artH, width, height, zoom);
  }

  drawSelectionMaskOverlay(
    ctx,
    params.selectionMask,
    width,
    height,
    ox,
    oy,
    zoom,
    params.dashOffset
  );
  drawMarqueeAndLasso(
    ctx,
    params.marqueePreview,
    params.lassoPreview,
    ox,
    oy,
    zoom
  );

  drawFaceAndLintOverlays({
    ctx,
    width,
    height,
    ox,
    oy,
    zoom,
    dashOffset: params.dashOffset,
    selectionMask: params.selectionMask,
    floatingSelection: params.floatingSelection,
    marqueePreview: params.marqueePreview,
    lassoPreview: params.lassoPreview,
    showFaceBoxes: params.showFaceBoxes,
    faceCheck: params.faceCheck,
    showLintOverlay: params.showLintOverlay,
    normalizedLint: params.normalizedLint,
    symmetryX: params.symmetryX,
    symmetryColumn: params.symmetryColumn,
    hover: params.hover,
    spaceDown: params.spaceDown,
    tool: params.tool,
    brushSize: params.brushSize,
  });

  ctx.strokeStyle = "rgba(148, 163, 184, 0.35)";
  ctx.lineWidth = 1;
  ctx.strokeRect(ox - 0.5, oy - 0.5, artW + 1, artH + 1);
}

function drawBackdrop(
  ctx: CanvasRenderingContext2D,
  ox: number,
  oy: number,
  artW: number,
  artH: number,
  zoom: number,
  checkerboard: boolean
): void {
  ctx.fillStyle = "#10141d";
  ctx.fillRect(ox, oy, artW, artH);
  if (!checkerboard) return;
  const checkStep = Math.max(6, zoom >= 4 ? zoom : 8);
  ctx.fillStyle = "#192030";
  for (let cy = 0; cy < artH; cy += checkStep) {
    for (let cx = 0; cx < artW; cx += checkStep) {
      if (((Math.floor(cx / checkStep) + Math.floor(cy / checkStep)) & 1) === 0) {
        ctx.fillRect(
          ox + cx,
          oy + cy,
          Math.min(checkStep, artW - cx),
          Math.min(checkStep, artH - cy)
        );
      }
    }
  }
}

function drawPixelGrid(
  ctx: CanvasRenderingContext2D,
  ox: number,
  oy: number,
  artW: number,
  artH: number,
  width: number,
  height: number,
  zoom: number
): void {
  ctx.strokeStyle = "rgba(255, 255, 255, 0.065)";
  ctx.lineWidth = 1;
  ctx.beginPath();
  for (let x = 1; x < width; x++) {
    const gx = ox + x * zoom + 0.5;
    ctx.moveTo(gx, oy);
    ctx.lineTo(gx, oy + artH);
  }
  for (let y = 1; y < height; y++) {
    const gy = oy + y * zoom + 0.5;
    ctx.moveTo(ox, gy);
    ctx.lineTo(ox + artW, gy);
  }
  ctx.stroke();
}
