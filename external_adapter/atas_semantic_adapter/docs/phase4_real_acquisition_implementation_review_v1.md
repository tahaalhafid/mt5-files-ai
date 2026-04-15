# Phase 4 Real Acquisition Implementation Review v1

## Scope

This review covers only the bounded Phase 4 acquisition-source implementation inside:

- `MQL5/Files/AI/external_adapter/atas_semantic_adapter/`

No MT5 runtime logic was modified.

## Prerequisite Inspection Result

EVIDENCED:

- No in-project ATAS SDK/plugin runtime references were found in current adapter projects:
  - `future_exporter/src/AtasRealExporter.csproj`
  - `src/AtasSemanticAdapter.csproj`
- No verifiable ATAS SDK assembly bindings, package references, or hookable SDK interfaces are present in the current attached project scope.
- Existing acquisition capability before this phase was file-fed acquisition input (`ACQUISITION_INPUT_FILE`) and observation/profile modes.

INFERENCE:

- True direct SDK-driven acquisition cannot be completed in this phase without adding external prerequisites that are not currently present.

## What Was Implemented

EVIDENCED:

- A bounded source-side acquisition framework was added in future exporter source:
  - acquisition source abstraction interface
  - source factory
  - file-drop source implementation (`ATAS_EXPORT_FILE_DROP`)
  - acquisition source context/result models
  - bounded acquisition handoff writer
- New exporter mode added:
  - `ACQUISITION_SOURCE_FILE`
- Source-path chain implemented:
  - source file drop -> acquisition validation -> handoff write -> observation mapping -> producer evidence write
- Source runtime staging path adopted:
  - `future_exporter/runtime/acquisition_source/`

## What Was Only Prepared

EVIDENCED:

- Real SDK-driven ATAS acquisition remains unimplemented.
- File-drop source mode is the strongest truthful source path currently possible from available prerequisites.

## What Remains Blocked

EVIDENCED:

- Direct ATAS SDK/plugin observation acquisition binding.
- Any runtime hook requiring external SDK assemblies/interfaces not present in current project scope.

## Boundary Compliance

EVIDENCED:

- Exporter still writes producer evidence only.
- Exporter does not write MT5 shadow packet directly.
- Semantic adapter remains mandatory normalization firewall.
- MT5 remains shadow consumer only.
- No webhook/server mode added.
- No dxFeed parser added.
- No live influence semantics added.

## Readiness Conclusion

EVIDENCED:

- The project is ready for the next bounded step that introduces real ATAS SDK/plugin acquisition prerequisites and binds them into the existing acquisition abstraction.

INFERENCE:

- With required SDK prerequisites available, integration can be added without changing MT5 runtime authority or breaking the producer -> adapter -> shadow chain.

## Constraints That Must Remain In Force

- Keep `SHADOW_ONLY` downstream semantics mandatory.
- Keep producer-evidence-only exporter output.
- Keep semantic adapter as mandatory normalization/validation boundary.
- Keep MT5 as consumer-only for ATAS-origin context.
- Keep forbidden semantics blocked (no BUY/SELL, entry/exit, risk/governor/AI authority, canonical S/R authority).

## Phase 4B Cross-Reference

Direct SDK/plugin hookup readiness was further formalized in:

- `docs/atas_direct_hookup_prerequisites_v1.md`
- `docs/atas_direct_hookup_architecture_v1.md`
- `docs/atas_first_direct_hookup_path_v1.md`
- `docs/phase4b_direct_hookup_readiness_review_v1.md`

These documents do not add direct runtime hookup implementation; they define prerequisites and truthful next-step constraints only.
