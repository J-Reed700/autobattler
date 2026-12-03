import type { LintFlagDto, RgbaPixel, SemanticOp } from "../types/studio";

export const TONE_KIND_NAMES = [
  "Empty",
  "Surface",
  "Glint",
  "Rim",
  "Outline",
  "InnerLine",
  "Glow",
] as const;

export const MATERIAL_SLOT_NAMES = [
  "None",
  "Armor",
  "Plate",
  "Trim",
  "Cloth",
  "Gunmetal",
  "Bone",
  "Hide",
  "Energy",
  "Crystal",
  "Plinth",
  "PlinthTrim",
  "Stone",
  "Gold",
  "Lava",
  "Wood",
  "Skin",
  "Hair",
  "Abyss",
] as const;

export interface ToneCell {
  kindIndex: number;
  kind: string;
  materialIndex: number;
  material: string;
  tone: number;
}

export interface FloatingSelection {
  kind: "rgba" | "semantic";
  width: number;
  height: number;
  offsetX: number;
  offsetY: number;
  rgbaPixels: RgbaPixel[];
  semanticOps: SemanticOp[];
}

export function putRgbaImageData(
  ctx: CanvasRenderingContext2D,
  bytes: Uint8Array | Uint8ClampedArray | null | undefined,
  width: number,
  height: number
): boolean {
  if (!bytes || width <= 0 || height <= 0) return false;
  const expected = width * height * 4;
  if (bytes.length !== expected) return false;
  ctx.putImageData(
    new ImageData(new Uint8ClampedArray(bytes), width, height),
    0,
    0
  );
  return true;
}

export function decodeToneGrid(
  base64: string | null,
  width: number,
  height: number
): Uint8Array | null {
  if (!base64) return null;
  const bin = atob(base64);
  const expected = width * height * 3;
  const out = new Uint8Array(Math.min(bin.length, expected));
  for (let i = 0; i < out.length; i++) {
    out[i] = bin.charCodeAt(i);
  }
  return out;
}

export function readToneCell(
  toneGrid: Uint8Array | null,
  width: number,
  x: number,
  y: number
): ToneCell | null {
  if (!toneGrid || x < 0 || y < 0 || x >= width) return null;
  const idx = (y * width + x) * 3;
  if (idx + 2 >= toneGrid.length) return null;
  const kindIndex = toneGrid[idx];
  const materialIndex = toneGrid[idx + 1];
  const tone = toneGrid[idx + 2];
  return {
    kindIndex,
    kind: TONE_KIND_NAMES[kindIndex] ?? `Kind(${kindIndex})`,
    materialIndex,
    material: MATERIAL_SLOT_NAMES[materialIndex] ?? `Mat(${materialIndex})`,
    tone,
  };
}

export function normalizeLintFlag(raw: LintFlagDto | string): LintFlagDto | null {
  if (typeof raw === "object" && raw !== null) {
    return raw;
  }
  const m = /^(\w+)\s*@\s*\(?\s*(\d+)\s*,\s*(\d+)\s*\)?(.*)$/.exec(String(raw));
  if (!m) return null;
  return {
    kind: m[1].toLowerCase(),
    severity: "warning",
    x: Number(m[2]),
    y: Number(m[3]),
    message: m[4]?.trim() || String(raw),
  };
}

export function bresenhamLine(
  x0: number,
  y0: number,
  x1: number,
  y1: number
): [number, number][] {
  const pts: [number, number][] = [];
  let cx = x0;
  let cy = y0;
  const dx = Math.abs(x1 - x0);
  const dy = Math.abs(y1 - y0);
  const sx = x0 < x1 ? 1 : -1;
  const sy = y0 < y1 ? 1 : -1;
  let err = dx - dy;
  while (true) {
    pts.push([cx, cy]);
    if (cx === x1 && cy === y1) break;
    const e2 = 2 * err;
    if (e2 > -dy) {
      err -= dy;
      cx += sx;
    }
    if (e2 < dx) {
      err += dx;
      cy += sy;
    }
  }
  return pts;
}

export function constrainPointSquare(
  x0: number,
  y0: number,
  x1: number,
  y1: number
): [number, number] {
  const dx = x1 - x0;
  const dy = y1 - y0;
  const size = Math.max(Math.abs(dx), Math.abs(dy));
  return [
    x0 + (dx >= 0 ? size : -size),
    y0 + (dy >= 0 ? size : -size),
  ];
}

export function rasterizeRect(
  x0: number,
  y0: number,
  x1: number,
  y1: number,
  filled: boolean
): [number, number][] {
  const minX = Math.min(x0, x1);
  const maxX = Math.max(x0, x1);
  const minY = Math.min(y0, y1);
  const maxY = Math.max(y0, y1);
  const pts: [number, number][] = [];
  if (filled) {
    for (let y = minY; y <= maxY; y++) {
      for (let x = minX; x <= maxX; x++) {
        pts.push([x, y]);
      }
    }
    return pts;
  }
  for (let x = minX; x <= maxX; x++) {
    pts.push([x, minY]);
    if (maxY !== minY) pts.push([x, maxY]);
  }
  for (let y = minY + 1; y < maxY; y++) {
    pts.push([minX, y]);
    if (maxX !== minX) pts.push([maxX, y]);
  }
  return pts;
}

export function rasterizeEllipse(
  x0: number,
  y0: number,
  x1: number,
  y1: number,
  filled: boolean
): [number, number][] {
  const minX = Math.min(x0, x1);
  const maxX = Math.max(x0, x1);
  const minY = Math.min(y0, y1);
  const maxY = Math.max(y0, y1);
  const w = maxX - minX + 1;
  const h = maxY - minY + 1;
  if (w <= 2 || h <= 2) return rasterizeRect(minX, minY, maxX, maxY, filled);

  const cx = (minX + maxX) / 2;
  const cy = (minY + maxY) / 2;
  const rx = w / 2;
  const ry = h / 2;
  const seen = new Set<string>();
  const out: [number, number][] = [];
  const add = (x: number, y: number) => {
    const k = `${x},${y}`;
    if (!seen.has(k)) {
      seen.add(k);
      out.push([x, y]);
    }
  };

  if (filled) {
    for (let y = minY; y <= maxY; y++) {
      for (let x = minX; x <= maxX; x++) {
        const nx = (x - cx) / rx;
        const ny = (y - cy) / ry;
        if (nx * nx + ny * ny <= 1.0) {
          add(x, y);
        }
      }
    }
    return out;
  }

  // Crisp pixel-art ellipse perimeter via sampled angles + Bresenham bridges
  const steps = Math.max(32, (w + h) * 4);
  let prev: [number, number] | null = null;
  for (let i = 0; i <= steps; i++) {
    const t = (i / steps) * Math.PI * 2;
    const px = Math.max(minX, Math.min(maxX, Math.round(cx + Math.cos(t) * (rx - 0.5))));
    const py = Math.max(minY, Math.min(maxY, Math.round(cy + Math.sin(t) * (ry - 0.5))));
    if (prev) {
      for (const [lx, ly] of bresenhamLine(prev[0], prev[1], px, py)) {
        add(lx, ly);
      }
    } else {
      add(px, py);
    }
    prev = [px, py];
  }
  return out;
}

export function isBayerDitherPixel(x: number, y: number): boolean {
  return ((x & 1) ^ (y & 1)) === 0;
}

export function pointInPolygon(
  px: number,
  py: number,
  poly: [number, number][]
): boolean {
  let inside = false;
  for (let i = 0, j = poly.length - 1; i < poly.length; j = i++) {
    const [xi, yi] = poly[i];
    const [xj, yj] = poly[j];
    const intersect =
      yi > py !== yj > py &&
      px < ((xj - xi) * (py - yi)) / (yj - yi + 1e-9) + xi;
    if (intersect) inside = !inside;
  }
  return inside;
}

export function createSelectionMaskFromRect(
  width: number,
  height: number,
  x0: number,
  y0: number,
  x1: number,
  y1: number
): Uint8Array {
  const mask = new Uint8Array(width * height);
  const minX = Math.max(0, Math.min(x0, x1));
  const maxX = Math.min(width - 1, Math.max(x0, x1));
  const minY = Math.max(0, Math.min(y0, y1));
  const maxY = Math.min(height - 1, Math.max(y0, y1));
  for (let y = minY; y <= maxY; y++) {
    for (let x = minX; x <= maxX; x++) {
      mask[y * width + x] = 1;
    }
  }
  return mask;
}

export function createSelectionMaskFromPolygon(
  width: number,
  height: number,
  poly: [number, number][]
): Uint8Array {
  const mask = new Uint8Array(width * height);
  if (poly.length < 3) return mask;
  const [bx, by, bw, bh] = computePointsBbox(poly, width, height);
  for (let y = by; y < by + bh; y++) {
    for (let x = bx; x < bx + bw; x++) {
      if (pointInPolygon(x + 0.5, y + 0.5, poly)) {
        mask[y * width + x] = 1;
      }
    }
  }
  return mask;
}

export function createMagicWandMask(
  bytes: Uint8Array | Uint8ClampedArray,
  width: number,
  height: number,
  startX: number,
  startY: number
): Uint8Array {
  const mask = new Uint8Array(width * height);
  if (startX < 0 || startY < 0 || startX >= width || startY >= height) return mask;
  const si = (startY * width + startX) * 4;
  const sr = bytes[si];
  const sg = bytes[si + 1];
  const sb = bytes[si + 2];
  const sa = bytes[si + 3];
  const queue: [number, number][] = [[startX, startY]];
  mask[startY * width + startX] = 1;
  while (queue.length > 0) {
    const [cx, cy] = queue.shift()!;
    for (const [nx, ny] of [
      [cx + 1, cy],
      [cx - 1, cy],
      [cx, cy + 1],
      [cx, cy - 1],
    ] as [number, number][]) {
      if (nx < 0 || ny < 0 || nx >= width || ny >= height) continue;
      const idx = ny * width + nx;
      if (mask[idx]) continue;
      const bi = idx * 4;
      if (
        bytes[bi] === sr &&
        bytes[bi + 1] === sg &&
        bytes[bi + 2] === sb &&
        bytes[bi + 3] === sa
      ) {
        mask[idx] = 1;
        queue.push([nx, ny]);
      }
    }
  }
  return mask;
}

export function mergeSelectionMasks(
  base: Uint8Array | null,
  next: Uint8Array,
  mode: "replace" | "add" | "subtract"
): Uint8Array {
  if (!base || mode === "replace") return next;
  const out = new Uint8Array(base.length);
  out.set(base);
  for (let i = 0; i < out.length; i++) {
    if (mode === "add" && next[i]) out[i] = 1;
    if (mode === "subtract" && next[i]) out[i] = 0;
  }
  return out;
}

export function selectionMaskHasPixels(mask: Uint8Array | null): boolean {
  if (!mask) return false;
  for (let i = 0; i < mask.length; i++) {
    if (mask[i]) return true;
  }
  return false;
}

export function computeSelectionBounds(
  mask: Uint8Array,
  width: number,
  height: number
): [number, number, number, number] | null {
  let minX = width;
  let minY = height;
  let maxX = -1;
  let maxY = -1;
  for (let y = 0; y < height; y++) {
    for (let x = 0; x < width; x++) {
      if (mask[y * width + x]) {
        if (x < minX) minX = x;
        if (y < minY) minY = y;
        if (x > maxX) maxX = x;
        if (y > maxY) maxY = y;
      }
    }
  }
  if (maxX < minX || maxY < minY) return null;
  return [minX, minY, maxX - minX + 1, maxY - minY + 1];
}

export function flipFloatingHorizontal(sel: FloatingSelection): FloatingSelection {
  return {
    ...sel,
    rgbaPixels: sel.rgbaPixels.map((p) => ({
      ...p,
      x: sel.width - 1 - p.x,
    })),
    semanticOps: sel.semanticOps.map((o) => ({
      ...o,
      x: sel.width - 1 - o.x,
    })),
  };
}

export function flipFloatingVertical(sel: FloatingSelection): FloatingSelection {
  return {
    ...sel,
    rgbaPixels: sel.rgbaPixels.map((p) => ({
      ...p,
      y: sel.height - 1 - p.y,
    })),
    semanticOps: sel.semanticOps.map((o) => ({
      ...o,
      y: sel.height - 1 - o.y,
    })),
  };
}

export function rotateFloating90CW(sel: FloatingSelection): FloatingSelection {
  return {
    ...sel,
    width: sel.height,
    height: sel.width,
    rgbaPixels: sel.rgbaPixels.map((p) => ({
      ...p,
      x: sel.height - 1 - p.y,
      y: p.x,
    })),
    semanticOps: sel.semanticOps.map((o) => ({
      ...o,
      x: sel.height - 1 - o.y,
      y: o.x,
    })),
  };
}

/**
 * Aseprite-style pixel-perfect filter: removes the middle corner pixel of an L-bend
 * in a continuous 4/8-connected stroke while preserving diagonal intent.
 */
export function filterPixelPerfect(
  points: [number, number][]
): [number, number][] {
  if (points.length < 3) return points;
  const out: [number, number][] = [points[0]];
  let i = 1;
  while (i < points.length - 1) {
    const prev = out[out.length - 1];
    const curr = points[i];
    const next = points[i + 1];
    const isLCorner =
      (prev[0] === curr[0] || prev[1] === curr[1]) &&
      (curr[0] === next[0] || curr[1] === next[1]) &&
      Math.abs(prev[0] - next[0]) === 1 &&
      Math.abs(prev[1] - next[1]) === 1;
    if (isLCorner) {
      i++;
      continue;
    }
    out.push(curr);
    i++;
  }
  out.push(points[points.length - 1]);
  return out;
}

export function parseHexRgba(hex: string): [number, number, number, number] {
  const clean = hex.trim().replace(/^#/, "");
  if (clean.length === 6) {
    const r = parseInt(clean.slice(0, 2), 16) || 0;
    const g = parseInt(clean.slice(2, 4), 16) || 0;
    const b = parseInt(clean.slice(4, 6), 16) || 0;
    return [r, g, b, 255];
  }
  if (clean.length === 8) {
    const r = parseInt(clean.slice(0, 2), 16) || 0;
    const g = parseInt(clean.slice(2, 4), 16) || 0;
    const b = parseInt(clean.slice(4, 6), 16) || 0;
    const a = parseInt(clean.slice(6, 8), 16) || 0;
    return [r, g, b, a];
  }
  return [255, 255, 255, 255];
}

export function toHexRgba(r: number, g: number, b: number, a = 255): string {
  const h = (n: number) =>
    Math.max(0, Math.min(255, Math.round(n)))
      .toString(16)
      .padStart(2, "0");
  return `#${h(r)}${h(g)}${h(b)}${h(a)}`;
}

export function toHexRgb(r: number, g: number, b: number): string {
  const h = (n: number) =>
    Math.max(0, Math.min(255, Math.round(n)))
      .toString(16)
      .padStart(2, "0");
  return `#${h(r)}${h(g)}${h(b)}`;
}

export function colorDistanceSq(
  a: [number, number, number],
  b: [number, number, number]
): number {
  const dr = a[0] - b[0];
  const dg = a[1] - b[1];
  const db = a[2] - b[2];
  return dr * dr + dg * dg + db * db;
}

function perpendicularDistance(
  pt: [number, number],
  lineStart: [number, number],
  lineEnd: [number, number]
): number {
  const dx = lineEnd[0] - lineStart[0];
  const dy = lineEnd[1] - lineStart[1];
  if (dx === 0 && dy === 0) {
    return Math.hypot(pt[0] - lineStart[0], pt[1] - lineStart[1]);
  }
  const num = Math.abs(
    dy * pt[0] -
      dx * pt[1] +
      lineEnd[0] * lineStart[1] -
      lineEnd[1] * lineStart[0]
  );
  return num / Math.hypot(dx, dy);
}

/** Ramer-Douglas-Peucker polygon/path simplification in native pixel space. */
export function simplifyRdp(
  points: [number, number][],
  epsilon = 1.25
): [number, number][] {
  if (points.length <= 2) return points;
  let maxDist = 0;
  let index = 0;
  const end = points.length - 1;
  for (let i = 1; i < end; i++) {
    const d = perpendicularDistance(points[i], points[0], points[end]);
    if (d > maxDist) {
      maxDist = d;
      index = i;
    }
  }
  if (maxDist > epsilon) {
    const left = simplifyRdp(points.slice(0, index + 1), epsilon);
    const right = simplifyRdp(points.slice(index), epsilon);
    return [...left.slice(0, -1), ...right];
  }
  return [points[0], points[end]];
}

export function computePointsBbox(
  points: [number, number][],
  maxW: number,
  maxH: number
): [number, number, number, number] {
  if (points.length === 0) return [0, 0, 1, 1];
  let minX = maxW;
  let minY = maxH;
  let maxX = 0;
  let maxY = 0;
  for (const [px, py] of points) {
    if (px < minX) minX = px;
    if (py < minY) minY = py;
    if (px > maxX) maxX = px;
    if (py > maxY) maxY = py;
  }
  minX = Math.max(0, Math.min(maxW - 1, Math.round(minX)));
  minY = Math.max(0, Math.min(maxH - 1, Math.round(minY)));
  maxX = Math.max(minX, Math.min(maxW - 1, Math.round(maxX)));
  maxY = Math.max(minY, Math.min(maxH - 1, Math.round(maxY)));
  return [minX, minY, Math.max(1, maxX - minX + 1), Math.max(1, maxY - minY + 1)];
}
