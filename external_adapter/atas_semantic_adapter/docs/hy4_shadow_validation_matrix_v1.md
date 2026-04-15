# HY-4 Shadow Validation Matrix v1

## Scope

This matrix defines bounded end-to-end validation for the current file-based Hybrid chain:

`Databento branch + ATAS semantic branch -> Fusion -> acquisition_input -> exporter -> producer_input -> semantic adapter -> MT5 shadow output`

## Case 1 - ACCEPT_DATABENTO_ONLY_VALID

- Intent: prove Databento-only path is admitted when primary source is present and ATAS enrichment is absent.
- Source inputs used: `fusion_input_databento_only_valid.json` staged to Databento packet path, ATAS packet absent.
- Expected fusion result: ACCEPTED, `primary_source=DATABENTO`, `atas_enrichment_present=false`.
- Expected acquisition_input behavior: bounded payload written.
- Expected exporter result: ACCEPTED in `ACQUISITION_INPUT_FILE` mode, producer packet written.
- Expected adapter result: ACCEPTED_SHADOW_ONLY.
- Expected final shadow result: `atas_runtime_context.json` updated with `consumption_mode=SHADOW_ONLY`.
- Expected status surfaces:
  - fusion_status: ACCEPTED with ATAS absent note
  - exporter_status: WRITTEN
  - adapter_status: ACCEPTED with shadow packet written

## Case 2 - ACCEPT_DATABENTO_PLUS_ATAS_CONCORDANT

- Intent: prove dual-branch path is admitted and concordance is observable.
- Source inputs used: `fusion_input_databento_plus_atas_valid.json`.
- Expected fusion result: ACCEPTED, `atas_enrichment_present=true`, concordance visible.
- Expected acquisition_input behavior: bounded payload written with ATAS enrichment applied.
- Expected exporter result: ACCEPTED in `ACQUISITION_INPUT_FILE` mode.
- Expected adapter result: ACCEPTED_SHADOW_ONLY.
- Expected final shadow result: shadow runtime updated and remains SHADOW_ONLY.
- Expected status surfaces:
  - fusion_status: ACCEPTED with `concordance_state=CONCORDANT`
  - exporter_status: WRITTEN
  - adapter_status: ACCEPTED

## Case 3 - ACCEPT_DATABENTO_PLUS_ATAS_CONFLICT_OBSERVABLE

- Intent: prove directional conflict is observable but bounded path still accepts.
- Source inputs used: `fusion_input_databento_plus_atas_conflict_valid.json`.
- Expected fusion result: ACCEPTED with `concordance_state=CONFLICT` and conflict metadata.
- Expected acquisition_input behavior: bounded payload written.
- Expected exporter result: ACCEPTED in `ACQUISITION_INPUT_FILE` mode.
- Expected adapter result: ACCEPTED_SHADOW_ONLY.
- Expected final shadow result: updated SHADOW_ONLY runtime context.
- Expected status surfaces:
  - fusion_status: ACCEPTED + conflict observable
  - exporter_status: WRITTEN
  - adapter_status: ACCEPTED

## Case 4 - REJECT_ATAS_ONLY

- Intent: prove ATAS cannot auto-promote to primary.
- Source inputs used: `fusion_input_atas_only_rejected.json`.
- Expected fusion result: REJECTED (`FUSION_DATABENTO_PRIMARY_REQUIRED`).
- Expected acquisition_input behavior: no new admitted packet.
- Expected exporter result: NOT_RUN (blocked upstream).
- Expected adapter result: NOT_RUN (blocked upstream).
- Expected final shadow result: unchanged by this case.
- Expected status surfaces:
  - fusion_status: REJECTED with Databento-primary requirement reason

## Case 5 - REJECT_SYMBOL_MISMATCH

- Intent: verify strict symbol/execution-symbol alignment enforcement.
- Source inputs used: `fusion_input_symbol_mismatch_rejected.json`.
- Expected fusion result: REJECTED (`FUSION_SYMBOL_ALIGNMENT_FAILED` or execution-symbol alignment failure).
- Expected acquisition_input behavior: no new admitted packet.
- Expected exporter result: NOT_RUN (blocked upstream).
- Expected adapter result: NOT_RUN (blocked upstream).
- Expected final shadow result: unchanged by this case.
- Expected status surfaces:
  - fusion_status: REJECTED with alignment reason

## Case 6 - REJECT_STALE

- Intent: verify stale primary source is blocked.
- Source inputs used: `fusion_input_stale_rejected.json`.
- Expected fusion result: REJECTED (`DATABENTO_SOURCE_STALE`).
- Expected acquisition_input behavior: no new admitted packet.
- Expected exporter result: NOT_RUN (blocked upstream).
- Expected adapter result: NOT_RUN (blocked upstream).
- Expected final shadow result: unchanged by this case.
- Expected status surfaces:
  - fusion_status: REJECTED with stale reason

## Case 7 - REJECT_FORBIDDEN_SEMANTICS

- Intent: verify forbidden authority/trading semantics are blocked.
- Source inputs used: `fusion_input_forbidden_semantics_rejected.json`.
- Expected fusion result: REJECTED (forbidden semantics reason from branch validator).
- Expected acquisition_input behavior: no new admitted packet.
- Expected exporter result: NOT_RUN (blocked upstream).
- Expected adapter result: NOT_RUN (blocked upstream).
- Expected final shadow result: unchanged by this case.
- Expected status surfaces:
  - fusion_status: REJECTED with forbidden-semantics reason

## Case 8 - REJECT_MISSING_METADATA

- Intent: verify required metadata absence is blocked.
- Source inputs used: `fusion_input_missing_metadata_rejected.json`.
- Expected fusion result: REJECTED (missing metadata reason from primary branch validation).
- Expected acquisition_input behavior: no new admitted packet.
- Expected exporter result: NOT_RUN (blocked upstream).
- Expected adapter result: NOT_RUN (blocked upstream).
- Expected final shadow result: unchanged by this case.
- Expected status surfaces:
  - fusion_status: REJECTED with missing-metadata reason

