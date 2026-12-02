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

export function decodeToneGrid(base64: string | null, width: number, height: number): Uint8Array | null {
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

export function bresenhamLine(x0: number, y0: number, x1: number, y1: number): [number, number][] {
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

/**
 * Aseprite-style pixel-perfect filter: removes the middle corner pixel of an L-bend
 * in a continuous 4/8-connected stroke while preserving diagonal intent.
 */
export function filterPixelPerfect(points: [number, number][]): [number, number][] {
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
  const h = (n: number) => Math.max(0, Math.min(255, Math.round(n))).toString(16).padStart(2, "0");
  return `#${h(r)}${h(g)}${h(b)}${h(a)}`;
}

export function toHexRgb(r: number, g: number, b: number): string {
  const h = (n: number) => Math.max(0, Math.min(255, Math.round(n))).toString(16).padStart(2, "0");
  return `#${h(r)}${h(g)}${h(b)}`;
}

export function colorDistanceSq(a: [number, number, number], b: [number, number, number]): number {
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
  const num = Math.abs(dy * pt[0] - dx * pt[1] + lineEnd[0] * lineStart[1] - lineEnd[1] * lineStart[0]);
  return num / Math.hypot(dx, dy);
}

/** Ramer-Douglas-Peucker polygon/path simplification in native pixel space. */
export function simplifyRdp(points: [number, number][], epsilon = 1.25): [number, number][] {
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
