# Phase 4B Direct Hookup Readiness Review v1

## Scope

Phase 4B inventories direct-hookup prerequisites and formalizes readiness for a future direct ATAS SDK/plugin runtime hookup.

No MT5 runtime logic was modified.

## Inspection Summary

EVIDENCED:

- Exporter and adapter project files do not contain direct SDK/plugin references:
  - `future_exporter/src/AtasRealExporter.csproj`
  - `src/AtasSemanticAdapter.csproj`
- No direct ATAS SDK namespace imports were found in current exporter source.
- No non-build runtime SDK assemblies were found under adapter tree.
- Current implemented source path remains bounded file-drop (`ACQUISITION_SOURCE_FILE`).

## Is Direct Hookup Implementable Right Now?

EVIDENCED:

- Not yet implementable truthfully from current attached project prerequisites.

## Blocking Missing Prerequisites

EVIDENCED:

- Verified ATAS SDK/plugin assembly/package references not present.
- Verified direct plugin/runtime contract artifacts not present.
- Verified direct-source implementation binding to ATAS runtime not present.
- Capability probe and version-pinning artifacts for SDK not present.

## What Was Added In Phase 4B

EVIDENCED:

- Direct-hookup prerequisite inventory doc.
- Direct-hookup architecture doc.
- First minimal direct-hookup path doc.
- Direct-hookup readiness example config.
- Non-runtime placeholder scaffolding for readiness and direct-source contract intent.

## Next Honest Step

EVIDENCED:

- Next phase may add real SDK/plugin prerequisites and capability probe implementation.
- Direct hookup should only proceed after prerequisites are verifiable in-project.

INFERENCE:

- Existing bounded architecture is ready to accept direct source implementation once prerequisites are available, without changing MT5 authority boundaries.

## Constraints That Must Remain In Force

- Exporter remains producer serializer only.
- Semantic adapter remains mandatory normalization firewall.
- MT5 remains shadow consumer only.
- No direct exporter/acquisition write to `MQL5/Files/AI/atas_runtime_context.json`.
- No webhook, no dxFeed parser, no live influence, no authority leakage.

## Phase G Cross-Reference

Prerequisite gap-closure and admission artifacts are now defined in:

- `docs/atas_prerequisite_gap_register_v1.md`
- `docs/atas_external_artifact_intake_checklist_v1.md`
- `docs/atas_direct_hookup_start_conditions_v1.md`
- `docs/atas_direct_hookup_admission_review_template_v1.md`
- `future_exporter/config/atas_direct_hookup_prerequisites_check.example.json`

These additions preserve current truth:

- maximum implemented source path remains file-drop acquisition boundary
- direct SDK/plugin runtime hookup remains blocked pending verified prerequisites

## Phase DX-0 Cross-Reference

dxFeed branch evaluation is now formalized as bounded compatibility spike only:

- `docs/dxfeed_compatibility_spike_v1.md`
- `docs/dxfeed_prerequisites_inventory_v1.md`
- `docs/dxfeed_sidecar_architecture_v1.md`
- `docs/dxfeed_first_spike_checklist_v1.md`
- `future_exporter/config/dxfeed_spike_readiness.example.json`

This does not change current truth:

- ATAS direct runtime hookup remains dependency-blocked
- current implemented source path remains file-drop boundary
- semantic adapter remains mandatory
- MT5 remains consumer-only
