# HY-5 Utility Evidence Comparison v1

## Evidence Baseline Reviewed

Primary HY-4 evidence sources:

- `docs/hy4_shadow_validation_matrix_v1.md`
- `docs/hy4_end_to_end_shadow_validation_review_v1.md`
- `future_exporter/examples/fusion_input_databento_only_valid.json`
- `future_exporter/examples/fusion_input_databento_plus_atas_valid.json`
- `future_exporter/examples/fusion_input_databento_plus_atas_conflict_valid.json`
- `future_exporter/examples/fusion_input_atas_only_rejected.json`
- `future_exporter/examples/fusion_input_symbol_mismatch_rejected.json`
- `future_exporter/examples/fusion_input_stale_rejected.json`
- `future_exporter/examples/fusion_input_forbidden_semantics_rejected.json`
- `future_exporter/examples/fusion_input_missing_metadata_rejected.json`

Current status/runtime snapshots inspected:

- `future_exporter/runtime/fusion/fusion_status.json`
- `future_exporter/runtime/exporter_status.json`
- `runtime/adapter_status.json`
- `MQL5/Files/AI/atas_runtime_context.json`
- `MQL5/Files/AI/atas_runtime_context_status.json`

## Comparison Set

## 1) Databento-Only Accepted Path

Evidence:

- `fusion_input_databento_only_valid.json`
- HY-4 review accepted-case confirmation

Observed bounded value:

- Valid baseline packet admission with Databento as primary source.
- Demonstrates chain can run without ATAS enrichment.

Utility interpretation:

- Strong baseline reliability evidence.
- Confirms ATAS is not required for primary-market-state admission in bounded shadow path.

## 2) Databento + ATAS Concordant Accepted Path

Evidence:

- `fusion_input_databento_plus_atas_valid.json`
- HY-4 review accepted-case confirmation
- ATAS-origin level behavior preserved in downstream shadow payloads (`level_origin=ATAS_SEMANTIC_BRANCH` in current acquisition/producer/shadow snapshots)

Observed bounded value:

- Additional semantic context and level-behavior metadata layered on top of primary Databento state.
- No authority leakage observed.

Utility interpretation:

- Positive explainability and enrichment value.
- No evidence of mandatory dependence for acceptance.

## 3) Databento + ATAS Conflict-Observable Accepted Path

Evidence:

- `fusion_input_databento_plus_atas_conflict_valid.json`
- HY-4 review accepted-case confirmation with conflict observability

Observed bounded value:

- Conflict state can remain observable without blocking all downstream processing.
- Preserves Databento primary-source contract while exposing semantic divergence.

Utility interpretation:

- Positive institutional utility: disagreement becomes auditable instead of silent.
- Useful for parity/research and governance review workflows.

## 4) Rejected-Path Observability Contribution

Evidence:

- `fusion_input_atas_only_rejected.json`
- `fusion_input_symbol_mismatch_rejected.json`
- `fusion_input_stale_rejected.json`
- `fusion_input_forbidden_semantics_rejected.json`
- `fusion_input_missing_metadata_rejected.json`
- HY-4 review explicit blocked outcomes
- Current `fusion_status.json` showing rejected state with explicit reason

Observed bounded value:

- ATAS-only is blocked (no auto-promotion to primary).
- Symbol mismatch, stale, forbidden semantics, and missing metadata are rejected explicitly.
- Invalid branches do not silently propagate to MT5 shadow output path.

Utility interpretation:

- Strong governance and safety utility.
- Rejection surfaces materially improve auditability and boundary enforcement.

## Utility Outcome (Evidence-First)

- Demonstrated now:
  - semantic explainability gain
  - conflict visibility gain
  - governance/observability gain via explicit rejection surfaces
- Not demonstrated now:
  - live-market performance gain
  - execution-quality gain
  - trading-edge improvement
- Unknown due current lab/file-based conditions:
  - durability under continuous live cadence
  - long-horizon maintenance overhead under real source connectivity
