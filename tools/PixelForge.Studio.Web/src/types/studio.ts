export type WorkspaceMode = "editor" | "review" | "arena";

export type AssetKind = "unitforge" | "emblem" | "card" | "backdrop";

export type TierId = "standard" | "elite" | "champion";
export type BackdropTierId = "composite" | "sky" | "far" | "near";
export type RenderTier = TierId | "board" | "default" | BackdropTierId;
export type PfoTierKey = TierId | "board_96" | "default" | BackdropTierId;

export type ChannelId =
  | "final"
  | "base"
  | "composite"
  | "cutout"
  | "tonemap"
  | "material"
  | "group"
  | "normal"
  | "depth"
  | "occlusion"
  | "shadow"
  | "sky"
  | "far"
  | "near";

export type EditorTool =
  | "pencil"
  | "eraser"
  | "ramp"
  | "eyedropper"
  | "fill"
  | "line"
  | "rect"
  | "ellipse"
  | "marquee"
  | "lasso"
  | "wand"
  | "move";

export type ReviewTool = "select" | "lasso" | "box" | "arrow" | "pin";

export type ReviewDecision = "pending" | "approved" | "needs_fix" | "redesign";

export type AnnotationCategory =
  | "Silhouette"
  | "Weapon/Grip"
  | "Anatomy/Limbs"
  | "Helmet/Face"
  | "Palette/Contrast"
  | "Outline/Lint"
  | "Other";

export type AnnotationSeverity = "Critical" | "Major" | "Polish";

export type MaterialFinish = "Matte" | "Satin" | "Metal" | "Glow";

export type OnionSkinSource =
  | "none"
  | "standard"
  | "elite"
  | "champion"
  | "base";

export interface AssetSummary {
  assetKind: AssetKind | string;
  unitId: string;
  name: string;
  spec: string;
  faction: string;
  unitClass: string;
  tags: string[];
  hasOverride: boolean;
  width?: number;
  height?: number;
  layers?: string[];
}

export interface PaletteRampDto {
  material: string;
  materialIndex?: number;
  emissive: boolean;
  specular: number;
  colors: string[];
}

export interface AnchorInfo {
  mode: string;
  pixelWorldSize: number;
  faceCenterPx: [number, number] | null;
  silhouetteBboxPx: [number, number, number, number] | null;
  cameraTarget: [number, number, number] | null;
}

export interface FaceBoxDto {
  x: number;
  y: number;
  w: number;
  h: number;
  landed: number;
  inks: number;
  dropped: [number, number][];
}

export interface FaceCheckDto {
  raw: string;
  landed: number;
  inks: number;
  droppedCount: number;
  tierMismatch: boolean;
  boxes: FaceBoxDto[];
}

export interface LintFlagDto {
  kind: "isolated" | "thin" | "detached" | string;
  severity: string;
  x: number;
  y: number;
  message: string;
}

export interface DriftInfo {
  hasDrift: boolean;
  dx: number;
  dy: number;
  scaleDeltaPct: number;
}

export interface PaletteSlotOverride {
  hex: string;
  finish?: MaterialFinish;
}

export interface ProceduralTweaks {
  extraYawDeg: number;
  posePhase: number | null;
  lightMood: string;
  paletteOverrides?: Record<string, PaletteSlotOverride>;
}

export interface SemanticOp {
  x: number;
  y: number;
  op: "set" | "delta" | "erase";
  kind?: string;
  material?: string;
  tone?: number;
  toneDelta?: number;
}

export interface SemanticLayer {
  id: string;
  name: string;
  stage: "pre_outline" | "post_outline";
  visible: boolean;
  locked: boolean;
  ops: SemanticOp[];
}

export interface RgbaPixel {
  x: number;
  y: number;
  rgba: string;
}

export interface RgbaLayer {
  id: string;
  name: string;
  visible: boolean;
  locked: boolean;
  opacity: number;
  blendMode: "normal" | "multiply" | "add";
  pixels: RgbaPixel[];
}

export interface PfoTierData {
  canvasSize: [number, number];
  anchor?: AnchorInfo;
  semanticLayers: SemanticLayer[];
  rgbaLayers: RgbaLayer[];
}

export interface PfoDocument {
  schemaVersion: number;
  assetKind: string;
  unitId: string;
  spec: string;
  updatedAt: string;
  proceduralTweaks?: ProceduralTweaks;
  tiers: Partial<Record<PfoTierKey, PfoTierData>>;
}

export interface RenderRequest {
  assetKind?: string;
  unitId: string;
  spec?: string;
  tier: RenderTier;
  includeBoard?: boolean;
  proceduralTweaks?: Partial<ProceduralTweaks>;
  overrideDraft?: PfoDocument;
}

export interface RenderResponse {
  frameId: string;
  boardFrameId: string | null;
  unitId: string;
  tier: RenderTier;
  width: number;
  height: number;
  boardWidth: number;
  boardHeight: number;
  channels: ChannelId[];
  pixelScale: {
    pixelWorldSize: number;
    pixelsPerMeter: number;
  };
  anchor: AnchorInfo;
  palette: PaletteRampDto[];
  toneGridBase64: string | null;
  faceCheck: FaceCheckDto | null;
  lintFlags: (LintFlagDto | string)[];
  driftInfo: DriftInfo | null;
}

export interface AnimRenderRequest {
  unitId: string;
  spec?: string;
  tier?: TierId;
  clip?: string;
  frames?: number;
}

export interface AnimRenderResponse {
  unitId: string;
  tier: TierId;
  clip: string;
  width: number;
  height: number;
  frames?: number;
  frameIds: string[];
  phases: number[];
  availableClips: string[];
  warning?: string | null;
}

export interface ExportSpritesRequest {
  unitId?: string;
  onlyOverridden?: boolean;
}

export interface ExportSpritesResponse {
  exportDir: string;
  manifestPath: string;
  exportedUnits: number;
  files: string[];
}

export interface PartSummary {
  name: string;
  fileName: string;
  summary: string;
  properties: string[];
  usedByUnits: string[];
  snippet: string;
}

export interface GodotExportRequest {
  unitId?: string;
  onlyOverridden?: boolean;
  force?: boolean;
}

export interface GodotExportResponse {
  exportDir: string;
  manifestPath: string;
  exportedUnits: number;
  bakedUnits: number;
  cachedUnits: number;
  elapsedMs: number;
  files: string[];
}

export interface AlignOverrideRequest {
  tier: PfoTierKey;
  dx: number;
  dy: number;
  newAnchor?: AnchorInfo | null;
}

export interface HarnessRebuildResponse {
  ok: boolean;
  elapsedMs: number;
  diagnostics: string[];
}

export interface StudioMetadataResponse {
  toneKinds: string[];
  materialSlots: string[];
}

export interface ReviewBatchSummary {
  batchId: string;
  title: string;
  createdAt: string;
  submittedBy: string;
  total: number;
  pending: number;
  approved: number;
  needsFix: number;
  redesign: number;
}

export interface ReviewAnnotation {
  id: number;
  tier: RenderTier;
  allTiers: boolean;
  canvasSize: [number, number];
  tool: "lasso" | "box" | "arrow" | "pin";
  category: AnnotationCategory | string;
  severity: AnnotationSeverity | string;
  bboxPx: [number, number, number, number];
  polygonPx: [number, number][] | null;
  arrowTailPx: [number, number] | null;
  arrowTipPx: [number, number] | null;
  pinPx: [number, number] | null;
  note: string;
}

export interface UnitReviewState {
  decision: ReviewDecision;
  overallNote: string;
  overrideFile: string | null;
  updatedAt: string;
  annotations: ReviewAnnotation[];
}

export interface ReviewBatchItem {
  unitId: string;
  spec: string;
  designFile?: string;
  agentNotes?: string;
  renders: {
    standard?: string;
    elite?: string;
    champion?: string;
    board?: string;
    cutout?: string;
  };
  before?: {
    standard?: string;
    elite?: string;
    champion?: string;
    board?: string;
  } | null;
  faceCheck?: {
    raw?: string;
    droppedCount?: number;
    tierMismatch?: boolean;
  } | null;
  lint?: {
    flagCount?: number;
    flags?: string[];
    areaPx?: Record<string, number>;
    outlineGrowthPct?: Record<string, number>;
  } | null;
  reviewState: UnitReviewState;
}

export interface ReviewBatchDetail {
  schemaVersion: number;
  batchId: string;
  title: string;
  createdAt: string;
  sourceWorktree?: string;
  commitSha?: string;
  submittedBy?: string;
  items: ReviewBatchItem[];
}

export interface ExportBundleResponse {
  batchId: string;
  bundlePath: string;
  promptPath: string;
  promptMarkdown: string;
  annotatedFiles: string[];
  cropFiles: string[];
}

export interface WsStudioEvent {
  type:
    | "connected"
    | "batch_submitted"
    | "review_updated"
    | "override_saved"
    | "harness_reloaded"
    | "batch_exported"
    | string;
  payload?: Record<string, unknown>;
}

export interface WorkspacePreferences {
  gridOverride: boolean | null;
  pixelPerfect: boolean;
  symmetryX: boolean;
  checkerboard: boolean;
  dither2x2: boolean;
  channelOpacity: number;
}
