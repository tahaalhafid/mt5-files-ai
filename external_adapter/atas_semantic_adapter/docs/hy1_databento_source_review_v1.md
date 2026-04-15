# HY-1 Databento Source Review v1

## Scope

HY-1 implements bounded Databento Source Branch scaffolding inside the Hybrid architecture.

## Implemented In HY-1

- Databento source branch contract docs.
- Databento source runtime/config scaffolding.
- Databento source models for bounded envelope/metadata/market-state/book-trade abstractions.
- Databento source validation for required metadata, freshness, source mode, and forbidden semantics.
- Databento source writer that writes only to `future_exporter/runtime/databento_source/`.
- Databento source example payload set (valid/reject cases).

## Intentionally Unimplemented In HY-1

- production Databento connectivity
- Databento authentication runtime integration
- ATAS runtime branch logic
- Fusion runtime logic
- producer/adaptor handoff from Databento branch in this phase

## Structural Readiness

Databento source branch is structurally ready for later Hybrid fusion because:

- bounded payload model exists
- bounded validation gates exist
- branch-local runtime status/output surfaces exist
- authority boundaries are preserved

## Invariants Before HY-2 and HY-3

- semantic adapter remains mandatory for MT5 downstream path
- MT5 remains shadow consumer only
- no direct write to `MQL5/Files/AI/atas_runtime_context.json` from Databento branch
- no live influence or authority leakage semantics
- no canonical support/resistance authority transfer

## External Dependencies Still Required

- verified Databento runtime/API artifacts
- auth/entitlement details
- symbol mapping readiness for live branch operation
- deployment/runtime model confirmation

## HY-3 Cross-Reference

- HY-3 fusion now consumes Databento branch artifacts as primary input.
- See `docs/hy3_fusion_review_v1.md` and `docs/fusion_layer_v1.md`.

## HY-4 Cross-Reference

- HY-4 executed end-to-end shadow validation with Databento primary path admitted cases.
- See `docs/hy4_shadow_validation_matrix_v1.md` and `docs/hy4_end_to_end_shadow_validation_review_v1.md`.
