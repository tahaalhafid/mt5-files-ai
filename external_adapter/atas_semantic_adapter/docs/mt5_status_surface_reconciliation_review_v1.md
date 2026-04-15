# MT5 Status Surface Reconciliation Review v1

## Scope
This micro-fix reconciles the MT5 status-surface writer path for:

- `MQL5/Files/AI/atas_runtime_context_status.json`
- against the already accepted shadow packet in `MQL5/Files/AI/atas_runtime_context.json`

No MT5 trade authority, execution routing, risk, governor, council voting, AI authority, or semantic adapter contract behavior was changed.

## Proven Owner/Writer
The owner/writer of `atas_runtime_context_status.json` is MT5 intake code:

- `MQL5/Experts/AI/atas_intake_layer.mqh`
  - `AtasRuntimeContextStatusPath()` -> `AI\\atas_runtime_context_status.json`
  - `AtasEmitRuntimeContextStatus(...)` writes the JSON file
  - called from `AtasAttachShadowRuntimeContext(...)`

Invocation path is from MT5 environment evaluation:

- `MQL5/Experts/AI/council_environment.mqh`
  - calls `AtasAttachShadowRuntimeContext(...)`

## Mismatch Observed
At reconciliation time:

- `atas_runtime_context.json` had packet `atas_ind_1775618689` with UTC-style temporal fields (`+00:00`).
- `atas_runtime_context_status.json` referenced the same packet id but showed:
  - `acceptance_state = SHADOW_NOT_ATTACHED`
  - `rejection_reason = FRESHNESS_WINDOW_EXPIRED`
  - `freshness_state = EXPIRED`

This indicated temporal interpretation mismatch in the status validation path.

## Root Cause
`AtasParseTimestamp(...)` in `atas_intake_layer.mqh` did not correctly normalize ISO timestamps with timezone offsets (`Z`, `+HH:MM`, `-HH:MM`) into MT5 local runtime time before freshness checks.

As a result, freshness checks in `AtasLoadAndValidatePacket(...)` could evaluate a valid UTC packet as expired.

## Minimal Correction Applied
Updated only `AtasParseTimestamp(...)` in:

- `MQL5/Experts/AI/atas_intake_layer.mqh`

Change:

- Parse timezone marker from ISO string.
- Compute source offset seconds.
- Convert parsed local-clock timestamp to MT5 local runtime baseline using:
  - `local_offset_seconds = TimeCurrent() - TimeGMT()`
  - `ts += (local_offset_seconds - source_offset_seconds)`

No other acceptance rules were changed.
No symbol, quality, authority, or routing semantics were changed.

## Expected Status-Surface Behavior After Fix
For fresh packets with valid UTC timestamps, status writer should no longer false-reject due to timezone skew.

Invariant remains:

- `consumption_mode = SHADOW_ONLY`
- MT5 remains consumer-only of external shadow packet artifacts.
- semantic adapter remains mandatory upstream boundary.

## Operational Note
This fix is source-level in MT5 module code and must be active in the running compiled EA artifact for runtime status files to reflect corrected temporal validation behavior.
