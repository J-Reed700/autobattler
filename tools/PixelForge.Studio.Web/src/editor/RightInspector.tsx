import { useState } from "react";
import { Download } from "lucide-react";
import { studioApi } from "../api/client";
import type {
  AssetKind,
  BackdropTierId,
  OnionSkinSource,
  PaletteRampDto,
  PfoTierData,
  ProceduralTweaks,
  RenderResponse,
  RgbaLayer,
  SemanticLayer,
  TierId,
} from "../types/studio";
import { TierPreviewPanel } from "./inspector/TierPreviewPanel";
import type { TierPreviewBuffer } from "./inspector/MiniPixelCanvas";
import { PaletteRampPanel } from "./inspector/PaletteRampPanel";
import { LayerStackPanel } from "./inspector/LayerStackPanel";
import { ProceduralLabPanel } from "./inspector/ProceduralLabPanel";

interface RightInspectorProps {
  activeKind: AssetKind;
  spec: string;
  tier: TierId;
  onSelectTier: (tier: TierId) => void;
  backdropLayer: BackdropTierId;
  onSelectBackdropLayer: (layer: BackdropTierId) => void;
  renderData: RenderResponse | null;
  boardBytes: Uint8Array | null;
  tierPreviews: Partial<Record<TierId, TierPreviewBuffer>>;
  palette: PaletteRampDto[];
  selectedColor: string;
  selectedMaterial: string;
  selectedTone: number;
  onSelectSwatch: (material: string, tone: number, hex: string) => void;
  onSelectCustomColor: (rgbaHex: string) => void;
  tierData: PfoTierData;
  activeLayerKind: "rgba" | "semantic";
  activeLayerId: string;
  readOnly: boolean;
  onionSource: OnionSkinSource;
  onionOpacity: number;
  onOnionSourceChange: (src: OnionSkinSource) => void;
  onOnionOpacityChange: (val: number) => void;
  onSelectLayer: (kind: "rgba" | "semantic", id: string) => void;
  onAddRgbaLayer: () => void;
  onAddSemanticLayer: () => void;
  onUpdateRgbaLayer: (id: string, patch: Partial<RgbaLayer>) => void;
  onUpdateSemanticLayer: (id: string, patch: Partial<SemanticLayer>) => void;
  onDeleteRgbaLayer: (id: string) => void;
  onDeleteSemanticLayer: (id: string) => void;
  onDuplicateRgbaLayer: (id: string) => void;
  onMoveRgbaLayer: (id: string, dir: -1 | 1) => void;
  tweaks: ProceduralTweaks;
  onChangeTweaks: (next: ProceduralTweaks) => void;
  onResetTweaks: () => void;
  onCopySnippet: () => void;
}

export function RightInspector({
  activeKind,
  spec,
  tier,
  onSelectTier,
  backdropLayer,
  onSelectBackdropLayer,
  renderData,
  boardBytes,
  tierPreviews,
  palette,
  selectedColor,
  selectedMaterial,
  selectedTone,
  onSelectSwatch,
  onSelectCustomColor,
  tierData,
  activeLayerKind,
  activeLayerId,
  readOnly,
  onionSource,
  onionOpacity,
  onOnionSourceChange,
  onOnionOpacityChange,
  onSelectLayer,
  onAddRgbaLayer,
  onAddSemanticLayer,
  onUpdateRgbaLayer,
  onUpdateSemanticLayer,
  onDeleteRgbaLayer,
  onDeleteSemanticLayer,
  onDuplicateRgbaLayer,
  onMoveRgbaLayer,
  tweaks,
  onChangeTweaks,
  onResetTweaks,
  onCopySnippet,
}: RightInspectorProps) {
  const [tiersOpen, setTiersOpen] = useState(true);
  const [paletteOpen, setPaletteOpen] = useState(true);
  const [layersOpen, setLayersOpen] = useState(true);
  const [labOpen, setLabOpen] = useState(false);

  return (
    <aside className="right-inspector">
      <TierPreviewPanel
        activeKind={activeKind}
        open={tiersOpen}
        onToggleOpen={() => setTiersOpen((o) => !o)}
        tier={tier}
        onSelectTier={onSelectTier}
        backdropLayer={backdropLayer}
        onSelectBackdropLayer={onSelectBackdropLayer}
        boardBytes={boardBytes}
        boardWidth={renderData?.boardWidth ?? 96}
        boardHeight={renderData?.boardHeight ?? 96}
        tierPreviews={tierPreviews}
        renderData={renderData}
      />

      {activeKind === "unitforge" && (
        <PaletteRampPanel
          open={paletteOpen}
          onToggleOpen={() => setPaletteOpen((o) => !o)}
          palette={palette}
          selectedColor={selectedColor}
          selectedMaterial={selectedMaterial}
          selectedTone={selectedTone}
          onSelectSwatch={onSelectSwatch}
          onSelectCustomColor={onSelectCustomColor}
        />
      )}

      {activeKind !== "unitforge" && (
        <PaletteRampPanel
          open={paletteOpen}
          onToggleOpen={() => setPaletteOpen((o) => !o)}
          palette={[]}
          selectedColor={selectedColor}
          selectedMaterial={selectedMaterial}
          selectedTone={selectedTone}
          onSelectSwatch={onSelectSwatch}
          onSelectCustomColor={onSelectCustomColor}
        />
      )}

      <LayerStackPanel
        open={layersOpen}
        onToggleOpen={() => setLayersOpen((o) => !o)}
        activeKind={activeKind}
        tierData={tierData}
        activeLayerKind={activeLayerKind}
        activeLayerId={activeLayerId}
        readOnly={readOnly}
        onionSource={onionSource}
        onionOpacity={onionOpacity}
        onOnionSourceChange={onOnionSourceChange}
        onOnionOpacityChange={onOnionOpacityChange}
        onSelectLayer={onSelectLayer}
        onAddRgbaLayer={onAddRgbaLayer}
        onAddSemanticLayer={onAddSemanticLayer}
        onUpdateRgbaLayer={onUpdateRgbaLayer}
        onUpdateSemanticLayer={onUpdateSemanticLayer}
        onDeleteRgbaLayer={onDeleteRgbaLayer}
        onDeleteSemanticLayer={onDeleteSemanticLayer}
        onDuplicateRgbaLayer={onDuplicateRgbaLayer}
        onMoveRgbaLayer={onMoveRgbaLayer}
      />

      {activeKind === "unitforge" && (
        <ProceduralLabPanel
          open={labOpen}
          onToggleOpen={() => setLabOpen((o) => !o)}
          spec={spec}
          tweaks={tweaks}
          palette={palette}
          readOnly={readOnly}
          onChangeTweaks={onChangeTweaks}
          onResetTweaks={onResetTweaks}
          onCopySnippet={onCopySnippet}
        />
      )}

      {renderData && (
        <div className="inspector-section" style={{ padding: "8px 10px" }}>
          <div style={{ display: "flex", gap: 6, flexWrap: "wrap" }}>
            <a
              className="btn-ghost-xs"
              href={studioApi.pngExportUrl(renderData.frameId, 1, "final", true)}
              download
            >
              <Download size={11} /> PNG 1×
            </a>
            <a
              className="btn-ghost-xs"
              href={studioApi.pngExportUrl(renderData.frameId, 4, "final", true)}
              download
            >
              <Download size={11} /> PNG 4×
            </a>
          </div>
        </div>
      )}
    </aside>
  );
}
