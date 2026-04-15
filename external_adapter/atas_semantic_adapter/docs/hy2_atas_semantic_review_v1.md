# HY-2 ATAS Semantic Review v1

## Scope

HY-2 implements bounded ATAS Semantic Branch scaffolding inside the locked Hybrid architecture.

## Implemented In HY-2

- ATAS semantic branch contract docs.
- ATAS semantic runtime/config scaffolding.
- ATAS semantic branch models for bounded envelope/metadata/semantic evidence.
- ATAS semantic validation for required metadata, freshness, source mode, forbidden semantics, and no auto-promotion.
- ATAS semantic writer that writes only to `future_exporter/runtime/atas_source/`.
- ATAS semantic example payload set (valid/reject cases).

## Intentionally Unimplemented In HY-2

- direct ATAS SDK/plugin runtime integration
- Databento runtime branch changes
- Fusion runtime logic
- producer/adapter handoff from ATAS semantic branch in this phase

## Structural Readiness

ATAS semantic branch is structurally ready for later fusion because:

- bounded semantic payload model exists
- bounded validation gates exist
- branch-local runtime status/output surfaces exist
- authority boundaries are preserved

## Invariants Before HY-3

- Databento remains primary branch authority for base market-state substrate
- ATAS branch remains secondary semantic/parity branch
- no auto-promotion of ATAS to primary authority
- semantic adapter remains mandatory downstream
- MT5 remains shadow consumer only
- no direct write to `MQL5/Files/AI/atas_runtime_context.json` from ATAS semantic branch
- no live influence or authority leakage semantics

## External Dependencies Still Required

- verified ATAS runtime/plugin or SDK artifacts for direct in-process hookup
- deployment/runtime path details for ATAS-side integration
- confirmed compatibility and lifecycle constraints for direct semantic branch runtime binding

## HY-3 Cross-Reference

- HY-3 fusion now consumes ATAS semantic branch artifacts as secondary enrichment input.
- See `docs/hy3_fusion_review_v1.md` and `docs/fusion_layer_v1.md`.

## HY-4 Cross-Reference

- HY-4 executed end-to-end shadow validation with ATAS as secondary semantic branch only.
- conflict-observable and concordant enrichment cases were validated in bounded mode.
- See `docs/hy4_shadow_validation_matrix_v1.md` and `docs/hy4_end_to_end_shadow_validation_review_v1.md`.
