import { useEffect, useRef } from "react";
import { putRgbaImageData } from "../../utils/pixelMath";

export interface TierPreviewBuffer {
  bytes: Uint8Array;
  width: number;
  height: number;
}

interface MiniPixelCanvasProps {
  bytes: Uint8Array | null;
  width: number;
  height: number;
  className?: string;
  displaySize?: number;
}

export function MiniPixelCanvas({
  bytes,
  width,
  height,
  className,
  displaySize,
}: MiniPixelCanvasProps) {
  const canvasRef = useRef<HTMLCanvasElement | null>(null);

  useEffect(() => {
    const canvas = canvasRef.current;
    if (!canvas) return;
    const ctx = canvas.getContext("2d");
    if (!ctx) return;

    const targetW = displaySize ?? width;
    const targetH = displaySize ?? height;
    if (canvas.width !== targetW) canvas.width = targetW;
    if (canvas.height !== targetH) canvas.height = targetH;

    ctx.clearRect(0, 0, targetW, targetH);
    if (!bytes || width <= 0 || height <= 0) return;

    const off = document.createElement("canvas");
    off.width = width;
    off.height = height;
    const offCtx = off.getContext("2d");
    if (!offCtx) return;

    putRgbaImageData(offCtx, bytes, width, height);
    ctx.imageSmoothingEnabled = false;
    ctx.drawImage(off, 0, 0, targetW, targetH);
  }, [bytes, width, height, displaySize]);

  return (
    <canvas
      ref={canvasRef}
      width={displaySize ?? width}
      height={displaySize ?? height}
      className={className}
    />
  );
}
