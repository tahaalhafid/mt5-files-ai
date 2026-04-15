# LIVE-BASIS-TIGHTEN-1 Review

## Prior Suppression Cause (Evidenced)
- Prior live exporter status showed:
  - `basis_capture_state = CROSS_INSTRUMENT_SUPPRESSED_STATUS_CAPTURE_STATE_NOT_CAPTURED`
- Source reference existed (derived from bounded source levels), but execution-side basis input was not accepted.
- Live MT5 status surface did not provide a usable execution reference capture payload for the reader path.

## Tightening Applied (Minimal)
1. Basis-reader compatibility tightening:
   - Accept missing `execution_reference_capture_state` only when a valid execution reference price/timestamp is present.
   - Accept execution price from either:
     - `execution_reference_price_live`
     - `execution_reference_price` (legacy-compatible fallback)
   - Accept timestamp fallback keys:
     - `execution_reference_capture_timestamp`
     - `status_timestamp`
     - `evaluated_at`
     - `last_run_timestamp`
2. Live-window tightening for ordinary operation:
   - `execution_reference_max_age_seconds`: `10` -> `120`
   - `reference_alignment_max_ms`: `5000` -> `120000`
3. Updated indicator/exporter binaries were rebuilt and redeployed to the ATAS indicators folder to keep live runtime aligned with current source.

## New Live Verification Outcome
- Source reference price: present.
- Execution reference price: still missing in live natural path.
- Basis value: still missing.
- Translation: did not activate in this live run.
- Current suppression reason is now explicit and more precise:
  - `CROSS_INSTRUMENT_SUPPRESSED_STATUS_EXECUTION_REFERENCE_PRICE_MISSING`

## Safety and Fallback
- Suppression fallback remains active and unchanged when basis is missing/invalid.
- Semantic evidence still passes through.
- SHADOW_ONLY mode and authority boundaries remain unchanged.

## Remaining Limitation
- Active MT5 status surface currently does not expose a usable execution reference price field for the live reader path, so translation cannot activate in normal flow until that execution-reference feed is present.
