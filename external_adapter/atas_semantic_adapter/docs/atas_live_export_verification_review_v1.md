# ATAS Live Export Verification Review v1

## Scope and Method

- Live filesystem only; no archive-based restore/merge was used.
- Verification target chain:
  - `ATAS indicator/exporter -> acquisition_source -> acquisition_input -> producer_input -> semantic adapter -> MQL5/Files/AI/atas_runtime_context.json`

## Source-Side Live Verification

- `future_exporter/runtime/acquisition_source/atas_observation_export.json` exists and is valid JSON.
- File is live-updating from ATAS indicator runtime (recent packet IDs and recent write times observed).
- Required bounded fields are present (metadata, freshness, microstructure observation, level behavior candidates).
- `atas_indicator_exporter/runtime/atas_indicator_exporter_status.json` shows active writes with:
  - `write_status = WRITTEN`
  - `rejection_reason = NONE`
  - recent `last_run_timestamp`

## Downstream Verification

- Initial adapter attempt failed with:
  - `SYMBOL_MISMATCH`
- Root cause:
  - source payload used `source_symbol = GC`
  - active symbol map did not include `GC -> XAUUSD`

## Minimal Correction Applied

- Updated symbol map (`config/symbol_map.example.json`) with:
  - `source_symbol: GC`
  - `execution_symbol: XAUUSD`

No architecture or runtime-boundary changes were made.

## Post-Fix Result

- Exporter run in ATAS-only acquisition source mode succeeded.
- Semantic adapter run succeeded with:
  - `ACCEPTED_SHADOW_ONLY`
- `MQL5/Files/AI/atas_runtime_context.json` updated with new packet and preserved:
  - `consumption_mode = SHADOW_ONLY`
- No forbidden authority-bearing execution/risk/governor/AI semantics were introduced by this fix.

## Status Surface Alignment

- `runtime/adapter_status.json` and `atas_runtime_context.json` are now aligned to accepted shadow write.
- `MQL5/Files/AI/atas_runtime_context_status.json` remains stale/mismatched (still reports expired/SHADOW_NOT_ATTACHED for an older packet).
- This mismatch appears to be owned by MT5-side status emission timing/path and was not force-edited here.

## Current Operating Mode

- ATAS-only single-source bounded mode remains active.
- Semantic adapter remains mandatory.
- MT5 remains shadow-only consumer.
