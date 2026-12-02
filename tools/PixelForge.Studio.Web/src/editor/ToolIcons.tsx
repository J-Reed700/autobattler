import type { EditorTool } from "../types/studio";

interface IconProps {
  size?: number;
}

export function PixelToolIcon({ tool, size = 16 }: { tool: EditorTool; size?: number }) {
  switch (tool) {
    case "pencil":
      return (
        <svg width={size} height={size} viewBox="0 0 16 16" fill="none">
          <path d="M11 2L14 5L6 13H3V10L11 2Z" stroke="currentColor" strokeWidth="1.4" strokeLinejoin="round" />
          <path d="M9.5 3.5L12.5 6.5" stroke="currentColor" strokeWidth="1.4" />
        </svg>
      );
    case "eraser":
      return (
        <svg width={size} height={size} viewBox="0 0 16 16" fill="none">
          <path d="M7 3L13 9L9 13H4L2 11L7 3Z" stroke="currentColor" strokeWidth="1.4" strokeLinejoin="round" />
          <path d="M4.5 7.5L9.5 12.5" stroke="currentColor" strokeWidth="1.4" />
        </svg>
      );
    case "ramp":
      return (
        <svg width={size} height={size} viewBox="0 0 16 16" fill="none">
          <rect x="2" y="10" width="3" height="4" fill="currentColor" fillOpacity="0.3" stroke="currentColor" strokeWidth="1" />
          <rect x="6.5" y="6" width="3" height="8" fill="currentColor" fillOpacity="0.6" stroke="currentColor" strokeWidth="1" />
          <rect x="11" y="2" width="3" height="12" fill="currentColor" stroke="currentColor" strokeWidth="1" />
        </svg>
      );
    case "eyedropper":
      return (
        <svg width={size} height={size} viewBox="0 0 16 16" fill="none">
          <path d="M10.5 2.5L13.5 5.5L11.5 7.5L8.5 4.5L10.5 2.5Z" fill="currentColor" fillOpacity="0.35" stroke="currentColor" strokeWidth="1.3" />
          <path d="M9 5L3.5 10.5V12.5H5.5L11 7" stroke="currentColor" strokeWidth="1.4" strokeLinejoin="round" />
        </svg>
      );
    case "fill":
      return (
        <svg width={size} height={size} viewBox="0 0 16 16" fill="none">
          <path d="M4 7L8 3L12 7L8 11L4 7Z" stroke="currentColor" strokeWidth="1.4" strokeLinejoin="round" />
          <path d="M13 10C13 10 14.5 11.8 14.5 12.8C14.5 13.6 13.8 14.3 13 14.3C12.2 14.3 11.5 13.6 11.5 12.8C11.5 11.8 13 10 13 10Z" fill="currentColor" />
        </svg>
      );
    case "line":
      return (
        <svg width={size} height={size} viewBox="0 0 16 16" fill="none">
          <rect x="2" y="11" width="3" height="3" fill="currentColor" />
          <rect x="11" y="2" width="3" height="3" fill="currentColor" />
          <path d="M4.5 11.5L11.5 4.5" stroke="currentColor" strokeWidth="1.5" />
        </svg>
      );
    case "rect":
      return (
        <svg width={size} height={size} viewBox="0 0 16 16" fill="none">
          <rect x="2.5" y="3.5" width="11" height="9" stroke="currentColor" strokeWidth="1.5" />
        </svg>
      );
    case "ellipse":
      return (
        <svg width={size} height={size} viewBox="0 0 16 16" fill="none">
          <ellipse cx="8" cy="8" rx="5.5" ry="4.5" stroke="currentColor" strokeWidth="1.5" />
        </svg>
      );
    case "marquee":
      return (
        <svg width={size} height={size} viewBox="0 0 16 16" fill="none">
          <rect x="2.5" y="2.5" width="11" height="11" stroke="currentColor" strokeWidth="1.4" strokeDasharray="2.5 2" />
        </svg>
      );
    case "lasso":
      return (
        <svg width={size} height={size} viewBox="0 0 16 16" fill="none">
          <path d="M8 2.5C11.5 2.5 13.5 4.6 13.5 7.2C13.5 9.8 11 11.5 7.8 11.5C4.6 11.5 2.5 9.8 2.5 7.2C2.5 4.6 4.8 2.5 8 2.5Z" stroke="currentColor" strokeWidth="1.4" strokeDasharray="2.5 1.8" />
          <path d="M6.5 11.5C6.5 13 5.2 14 4 14" stroke="currentColor" strokeWidth="1.4" strokeLinecap="round" />
        </svg>
      );
    case "wand":
      return (
        <svg width={size} height={size} viewBox="0 0 16 16" fill="none">
          <path d="M3 13L10 6" stroke="currentColor" strokeWidth="1.6" strokeLinecap="round" />
          <path d="M11 2V4.5M11 7.5V9M8 5.5H9.5M12.5 5.5H14" stroke="currentColor" strokeWidth="1.3" strokeLinecap="round" />
          <circle cx="11" cy="5.5" r="1.2" fill="currentColor" />
        </svg>
      );
    case "move":
      return (
        <svg width={size} height={size} viewBox="0 0 16 16" fill="none">
          <path d="M8 2V14M2 8H14" stroke="currentColor" strokeWidth="1.4" />
          <path d="M6 4L8 2L10 4M6 12L8 14L10 12M4 6L2 8L4 10M12 6L14 8L12 10" stroke="currentColor" strokeWidth="1.3" strokeLinecap="round" strokeLinejoin="round" />
        </svg>
      );
  }
}

export function SymmetryIcon({ size = 16 }: IconProps) {
  return (
    <svg width={size} height={size} viewBox="0 0 16 16" fill="none">
      <path d="M8 1.5V14.5" stroke="currentColor" strokeWidth="1.3" strokeDasharray="2 1.5" />
      <path d="M6 4L2.5 8L6 12V4Z" stroke="currentColor" strokeWidth="1.3" strokeLinejoin="round" />
      <path d="M10 4L13.5 8L10 12V4Z" fill="currentColor" fillOpacity="0.35" stroke="currentColor" strokeWidth="1.3" strokeLinejoin="round" />
    </svg>
  );
}

export function DitherIcon({ size = 14 }: IconProps) {
  return (
    <svg width={size} height={size} viewBox="0 0 14 14" fill="none">
      <rect x="1" y="1" width="3" height="3" fill="currentColor" />
      <rect x="7" y="1" width="3" height="3" fill="currentColor" />
      <rect x="4" y="4" width="3" height="3" fill="currentColor" />
      <rect x="10" y="4" width="3" height="3" fill="currentColor" />
      <rect x="1" y="7" width="3" height="3" fill="currentColor" />
      <rect x="7" y="7" width="3" height="3" fill="currentColor" />
      <rect x="4" y="10" width="3" height="3" fill="currentColor" />
      <rect x="10" y="10" width="3" height="3" fill="currentColor" />
    </svg>
  );
}
