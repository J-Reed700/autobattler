import { useCallback, useEffect, useRef, useState } from "react";
import { studioApi } from "../../api/client";
import type {
  AnchorInfo,
  AssetKind,
  BackdropTierId,
  DriftInfo,
  PfoDocument,
  PfoTierData,
  PfoTierKey,
  ProceduralTweaks,
  RgbaLayer,
  SemanticLayer,
  SemanticOp,
  TierId,
} from "../../types/studio";
import {
  clonePfo,
  createDefaultTweaks,
  createEmptyPfoDocument,
  findTierData,
  hasModifiedTweaks,
  nextUniqueLayerId,
  normalizePfoDocument,
  requireTierData,
  resolveActiveLayer,
  upsertRgbaPixel,
  upsertSemanticOp,
  withTierData,
} from "../../utils/pfoHelpers";

interface UsePfoHistoryArgs {
  unitId: string;
  activeKind: AssetKind;
  spec: string;
  tier: TierId;
  backdropLayer: BackdropTierId;
  tweaks: ProceduralTweaks;
  onHydrateTweaks: (next: ProceduralTweaks) => void;
  onSaved: (unitId: string, activeKind: AssetKind, doc: PfoDocument) => void;
  onToast: (kind: "success" | "error" | "info", text: string) => void;
}

export function getActivePfoTierKey(
  activeKind: AssetKind,
  tier: TierId,
  backdropLayer: BackdropTierId
): PfoTierKey {
  if (activeKind === "unitforge") return tier;
  if (activeKind === "backdrop") return backdropLayer;
  return "default";
}

export function usePfoHistory({
  unitId,
  activeKind,
  spec,
  tier,
  backdropLayer,
  tweaks,
  onHydrateTweaks,
  onSaved,
  onToast,
}: UsePfoHistoryArgs) {
  const [pfoDoc, setPfoDoc] = useState<PfoDocument | null>(null);
  const [past, setPast] = useState<PfoDocument[]>([]);
  const [future, setFuture] = useState<PfoDocument[]>([]);
  const [dirty, setDirty] = useState(false);
  const [saving, setSaving] = useState(false);
  const [aligning, setAligning] = useState(false);
  const [overrideLoadError, setOverrideLoadError] = useState<string | null>(
    null
  );
  const [loadSeq, setLoadSeq] = useState(0);
  const [activeLayerKind, setActiveLayerKind] = useState<"rgba" | "semantic">(
    "rgba"
  );
  const [activeLayerId, setActiveLayerId] = useState<string>("rgba-1");

  const activeTierKey = getActivePfoTierKey(activeKind, tier, backdropLayer);
  const pfoRef = useRef(pfoDoc);
  pfoRef.current = pfoDoc;

  useEffect(() => {
    let cancelled = false;
    setOverrideLoadError(null);
    setPast([]);
    setFuture([]);
    setDirty(false);

    if (!unitId) {
      setPfoDoc(null);
      return;
    }

    (async () => {
      try {
        const loaded = await studioApi.getOverride(unitId, activeKind);
        if (cancelled) return;
        const doc = loaded
          ? normalizePfoDocument(loaded, unitId, spec, activeKind)
          : createEmptyPfoDocument(unitId, spec, activeKind);
        setPfoDoc(doc);
        if (doc.proceduralTweaks) {
          onHydrateTweaks({
            extraYawDeg: doc.proceduralTweaks.extraYawDeg ?? 0,
            posePhase: doc.proceduralTweaks.posePhase ?? null,
            lightMood: doc.proceduralTweaks.lightMood ?? "Portrait",
            paletteOverrides: doc.proceduralTweaks.paletteOverrides ?? {},
          });
        } else {
          onHydrateTweaks(createDefaultTweaks());
        }
        const td = findTierData(doc, activeTierKey);
        if (td && td.rgbaLayers.length > 0) {
          setActiveLayerKind("rgba");
          setActiveLayerId(td.rgbaLayers[0].id);
        } else if (td && td.semanticLayers.length > 0) {
          setActiveLayerKind("semantic");
          setActiveLayerId(td.semanticLayers[0].id);
        }
      } catch (err) {
        if (cancelled) return;
        const msg =
          err instanceof Error ? err.message : "Failed to load override file.";
        setOverrideLoadError(msg);
        setPfoDoc(null);
      }
    })();

    return () => {
      cancelled = true;
    };
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [unitId, activeKind, loadSeq]);

  // A tier's canvas is the size the server rendered it at, so the tier is added when its first render arrives.
  const ensureTier = useCallback(
    (tierKey: PfoTierKey, width: number, height: number) => {
      setPfoDoc((prev) =>
        prev ? withTierData(prev, tierKey, width, height) : prev
      );
    },
    []
  );

  const mutatePfo = useCallback(
    (updater: (doc: PfoDocument) => PfoDocument, recordUndo = true) => {
      const current = pfoRef.current;
      if (current && !findTierData(current, activeTierKey)) {
        onToast("info", "Wait for the first render: it sets the canvas to paint on.");
        return;
      }
      setPfoDoc((prev) => {
        if (!prev) return prev;
        const next = updater(clonePfo(prev));
        if (recordUndo) {
          setPast((p) => [...p.slice(-49), prev]);
          setFuture([]);
        }
        setDirty(true);
        return next;
      });
    },
    [activeTierKey, onToast]
  );

  const handleUndo = useCallback(() => {
    setPast((p) => {
      if (p.length === 0 || !pfoDoc) return p;
      const previous = p[p.length - 1];
      setFuture((f) => [pfoDoc, ...f]);
      setPfoDoc(previous);
      setDirty(true);
      return p.slice(0, -1);
    });
  }, [pfoDoc]);

  const handleRedo = useCallback(() => {
    setFuture((f) => {
      if (f.length === 0 || !pfoDoc) return f;
      const next = f[0];
      setPast((p) => [...p, pfoDoc]);
      setPfoDoc(next);
      setDirty(true);
      return f.slice(1);
    });
  }, [pfoDoc]);

  const foundTierData = pfoDoc ? findTierData(pfoDoc, activeTierKey) : undefined;
  const hasTierData = foundTierData !== undefined;
  // Until the first render reports the canvas there is no tier to show, so a blank placeholder stands in.
  const currentTierData: PfoTierData = foundTierData ?? {
    canvasSize: [64, 64],
    semanticLayers: [],
    rgbaLayers: [],
  };

  const activeLayerResolved = resolveActiveLayer(currentTierData, {
    kind: activeLayerKind,
    id: activeLayerId,
  });

  const handleCommitRgbaBatch = useCallback(
    (edits: { x: number; y: number; rgba: string | null }[]) => {
      if (edits.length === 0) return;
      mutatePfo((doc) => {
        const td = requireTierData(doc, activeTierKey);
        const resolved = resolveActiveLayer(td, {
          kind: activeLayerKind,
          id: activeLayerId,
        });
        if (resolved.kind !== "rgba" || resolved.layer.locked) return doc;
        let pixels = resolved.layer.pixels;
        for (const edit of edits) {
          pixels = upsertRgbaPixel(pixels, edit.x, edit.y, edit.rgba);
        }
        td.rgbaLayers[resolved.index] = { ...resolved.layer, pixels };
        return doc;
      });
    },
    [mutatePfo, activeTierKey, activeLayerKind, activeLayerId]
  );

  const handleCommitSemanticBatch = useCallback(
    (
      edits: { x: number; y: number; op: SemanticOp | null }[],
      mode: "replace" | "delta"
    ) => {
      if (edits.length === 0) return;
      mutatePfo((doc) => {
        const td = requireTierData(doc, activeTierKey);
        const resolved = resolveActiveLayer(td, {
          kind: activeLayerKind,
          id: activeLayerId,
        });
        if (resolved.kind !== "semantic" || resolved.layer.locked) return doc;
        let ops = resolved.layer.ops;
        for (const edit of edits) {
          if (mode === "delta" && edit.op) {
            const prev = ops.find((o) => o.x === edit.x && o.y === edit.y);
            const nextTone = Math.max(
              0,
              Math.min(7, (prev?.tone ?? 3) + (edit.op.tone ?? 0))
            );
            ops = upsertSemanticOp(
              ops,
              {
                ...edit.op,
                material: prev?.material ?? edit.op.material,
                tone: nextTone,
              },
              edit.x,
              edit.y
            );
          } else {
            ops = upsertSemanticOp(ops, edit.op, edit.x, edit.y);
          }
        }
        td.semanticLayers[resolved.index] = { ...resolved.layer, ops };
        return doc;
      });
    },
    [mutatePfo, activeTierKey, activeLayerKind, activeLayerId]
  );

  const handleSave = useCallback(async () => {
    if (!pfoDoc || overrideLoadError) return;
    setSaving(true);
    try {
      const toSave = clonePfo(pfoDoc);
      toSave.updatedAt = new Date().toISOString();
      if (activeKind === "unitforge" && hasModifiedTweaks(tweaks)) {
        toSave.proceduralTweaks = tweaks;
      } else {
        delete toSave.proceduralTweaks;
      }
      const saved = await studioApi.saveOverride(unitId, toSave, activeKind);
      setPfoDoc(normalizePfoDocument(saved, unitId, spec, activeKind));
      setDirty(false);
      onSaved(unitId, activeKind, saved);
      onToast("success", `Saved override for ${unitId}`);
    } catch (err) {
      onToast(
        "error",
        err instanceof Error ? err.message : "Failed to save override"
      );
    } finally {
      setSaving(false);
    }
  }, [pfoDoc, overrideLoadError, activeKind, tweaks, unitId, onSaved, onToast]);

  const handleAutoAlign = useCallback(
    async (driftInfo: DriftInfo | null, anchor: AnchorInfo | null) => {
      if (!anchor || overrideLoadError) return;
      setAligning(true);
      try {
        const aligned = await studioApi.alignOverride(
          unitId,
          {
            tier: activeTierKey,
            dx: -Math.round(driftInfo?.dx ?? 0),
            dy: -Math.round(driftInfo?.dy ?? 0),
            newAnchor: anchor,
          },
          activeKind
        );
        setPfoDoc(normalizePfoDocument(aligned, unitId, spec, activeKind));
        setDirty(false);
        onToast("success", "Override layers aligned to current anchor");
      } catch (err) {
        onToast(
          "error",
          err instanceof Error ? err.message : "Failed to align override"
        );
      } finally {
        setAligning(false);
      }
    },
    [unitId, spec, activeKind, activeTierKey, overrideLoadError, onToast]
  );

  const handleAddRgbaLayer = useCallback(() => {
    mutatePfo((doc) => {
      const td = requireTierData(doc, activeTierKey);
      const id = nextUniqueLayerId(
        "rgba",
        td.rgbaLayers.map((l) => l.id)
      );
      const nextLayer: RgbaLayer = {
        id,
        name: `Polish ${td.rgbaLayers.length + 1}`,
        visible: true,
        locked: false,
        opacity: 1,
        blendMode: "normal",
        pixels: [],
      };
      td.rgbaLayers.unshift(nextLayer);
      setActiveLayerKind("rgba");
      setActiveLayerId(id);
      return doc;
    });
  }, [mutatePfo, activeTierKey]);

  const handleAddSemanticLayer = useCallback(() => {
    mutatePfo((doc) => {
      const td = requireTierData(doc, activeTierKey);
      const id = nextUniqueLayerId(
        "sem",
        td.semanticLayers.map((l) => l.id)
      );
      const nextLayer: SemanticLayer = {
        id,
        name: `Semantic ${td.semanticLayers.length + 1}`,
        stage: "pre_outline",
        visible: true,
        locked: false,
        ops: [],
      };
      td.semanticLayers.push(nextLayer);
      setActiveLayerKind("semantic");
      setActiveLayerId(id);
      return doc;
    });
  }, [mutatePfo, activeTierKey]);

  const handleUpdateRgbaLayer = useCallback(
    (id: string, patch: Partial<RgbaLayer>) => {
      mutatePfo((doc) => {
        const td = requireTierData(doc, activeTierKey);
        const idx = td.rgbaLayers.findIndex((l) => l.id === id);
        if (idx >= 0) {
          td.rgbaLayers[idx] = { ...td.rgbaLayers[idx], ...patch };
        }
        return doc;
      });
    },
    [mutatePfo, activeTierKey]
  );

  const handleUpdateSemanticLayer = useCallback(
    (id: string, patch: Partial<SemanticLayer>) => {
      mutatePfo((doc) => {
        const td = requireTierData(doc, activeTierKey);
        const idx = td.semanticLayers.findIndex((l) => l.id === id);
        if (idx >= 0) {
          td.semanticLayers[idx] = { ...td.semanticLayers[idx], ...patch };
        }
        return doc;
      });
    },
    [mutatePfo, activeTierKey]
  );

  const handleDeleteRgbaLayer = useCallback(
    (id: string) => {
      mutatePfo((doc) => {
        const td = requireTierData(doc, activeTierKey);
        td.rgbaLayers = td.rgbaLayers.filter((l) => l.id !== id);
        return doc;
      });
    },
    [mutatePfo, activeTierKey]
  );

  const handleDeleteSemanticLayer = useCallback(
    (id: string) => {
      mutatePfo((doc) => {
        const td = requireTierData(doc, activeTierKey);
        td.semanticLayers = td.semanticLayers.filter((l) => l.id !== id);
        return doc;
      });
    },
    [mutatePfo, activeTierKey]
  );

  const handleDuplicateRgbaLayer = useCallback(
    (id: string) => {
      mutatePfo((doc) => {
        const td = requireTierData(doc, activeTierKey);
        const idx = td.rgbaLayers.findIndex((l) => l.id === id);
        if (idx < 0) return doc;
        const src = td.rgbaLayers[idx];
        const newId = nextUniqueLayerId(
          "rgba",
          td.rgbaLayers.map((l) => l.id)
        );
        td.rgbaLayers.splice(idx, 0, {
          ...src,
          id: newId,
          name: `${src.name} copy`,
          pixels: src.pixels.map((p) => ({ ...p })),
        });
        setActiveLayerKind("rgba");
        setActiveLayerId(newId);
        return doc;
      });
    },
    [mutatePfo, activeTierKey]
  );

  const handleMoveRgbaLayer = useCallback(
    (id: string, dir: -1 | 1) => {
      mutatePfo((doc) => {
        const td = requireTierData(doc, activeTierKey);
        const idx = td.rgbaLayers.findIndex((l) => l.id === id);
        const nextIdx = idx + dir;
        if (idx < 0 || nextIdx < 0 || nextIdx >= td.rgbaLayers.length) {
          return doc;
        }
        const [item] = td.rgbaLayers.splice(idx, 1);
        td.rgbaLayers.splice(nextIdx, 0, item);
        return doc;
      });
    },
    [mutatePfo, activeTierKey]
  );

  const retryLoadOverride = useCallback(() => {
    setLoadSeq((s) => s + 1);
  }, []);

  return {
    pfoDoc,
    activeTierKey,
    currentTierData,
    hasTierData,
    ensureTier,
    activeLayerKind: activeLayerResolved.kind,
    activeLayerId: activeLayerResolved.layer.id,
    activeLayerLocked: activeLayerResolved.layer.locked,
    dirty,
    setDirty,
    saving,
    aligning,
    canUndo: past.length > 0,
    canRedo: future.length > 0,
    overrideLoadError,
    retryLoadOverride,
    mutatePfo,
    handleUndo,
    handleRedo,
    handleSave,
    handleAutoAlign,
    setActiveLayer: (kind: "rgba" | "semantic", id: string) => {
      setActiveLayerKind(kind);
      setActiveLayerId(id);
    },
    handleCommitRgbaBatch,
    handleCommitSemanticBatch,
    handleAddRgbaLayer,
    handleAddSemanticLayer,
    handleUpdateRgbaLayer,
    handleUpdateSemanticLayer,
    handleDeleteRgbaLayer,
    handleDeleteSemanticLayer,
    handleDuplicateRgbaLayer,
    handleMoveRgbaLayer,
  };
}
