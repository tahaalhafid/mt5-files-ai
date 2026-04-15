# MT5 Execution Reference Emission Review (MT5-EXEC-REF-EMIT-1)

## Scope
Bounded status-surface enhancement only. No MT5 trading/authority behavior change.

## Emission Insertion Point
- File: `MQL5/Experts/AI/atas_intake_layer.mqh`
- Function: `AtasEmitRuntimeContextStatus(...)`
- Status writer path function: `AtasRuntimeContextStatusPath()` -> `AI\\atas_runtime_context_status.json`

## Added/Adjusted Emission Behavior
- `execution_reference_price` is now emitted from:
  - live-captured execution reference price when available (`AtasTryCaptureExecutionReferencePrice`)
  - otherwise existing packet value fallback
- `execution_reference_capture_timestamp` is emitted when live capture succeeds.
- Existing suppression fallback remains intact for downstream basis/translation safety.

## Execution Reference Price Rule
The capture helper uses bounded market reference selection:
1. midpoint of bid/ask when both are available,
2. bid if only bid is available,
3. ask if only ask is available,
4. otherwise no capture.

## Live Verification Outcome (Current)
- Source patch is present in live `.mqh`.
- Current `MQL5/Files/AI/atas_runtime_context_status.json` still reflects pre-patch schema output.
- `main_ea.ex5` timestamp did not advance after command-line compile probes from this environment.
- Result: downstream basis remains blocked by runtime not yet emitting the new status fields.

## Current Limitation
Runtime activation is still blocked until MT5 is running a newly compiled/reloaded EA binary that includes this patched `atas_intake_layer.mqh`.

## Invariants Preserved
- SHADOW_ONLY unchanged.
- No execution/risk/governor/AI/council authority semantics changed.
- No semantic adapter contract redesign.
