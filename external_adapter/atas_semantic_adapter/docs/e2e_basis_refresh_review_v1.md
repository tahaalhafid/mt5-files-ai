# E2E Basis Refresh Review (E2E-BASIS-REFRESH-1)

## Pre-rerun status check
- MT5 status surface contained `execution_reference_price` and `execution_reference_capture_timestamp` before rerun.
- Latest acquisition source packet was fresh and live-updating.

## One-shot rerun executed
1. Exporter one-shot (`ACQUISITION_SOURCE_FILE`) from live acquisition source.
2. Semantic adapter one-shot (`PRODUCER_INPUT_FILE`) from refreshed producer output.

Both commands completed successfully (`EXPORTER_WRITE_SUCCESS`, `ACCEPTED_SHADOW_ONLY`).

## Downstream outcome after rerun
- Downstream packet flow updated (`packet_id=atas_ind_1775633733`).
- `source_reference_price` remained present.
- `execution_reference_price` remained `null` downstream.
- `cross_instrument_basis_value` remained `null`.
- `cross_instrument_translation_applied` remained `false`.
- `price_anchor_fields_suppressed` remained `true`.
- Translated execution-space level prices did not appear.
- Final mode remained `SHADOW_ONLY`.

## Exact remaining blocker
- Exporter basis-capture logic rejected execution reference as stale:
  - `basis_capture_state = CROSS_INSTRUMENT_SUPPRESSED_EXECUTION_REFERENCE_STALE`
  - condition emitted by `future_exporter/src/Mapping/CrossInstrumentBasisCapture.cs`
  - stale gate uses `execution_reference_max_age_seconds` (current config: `120`).
- MT5 status timestamp format (`yyyy.MM.dd HH:mm:ss`) is interpreted as UTC by the current parser path, causing an apparent age drift and stale rejection during basis capture.

## Current fallback posture
- Suppression fallback remains active and safe.
- No authority/trading behavior changed.
