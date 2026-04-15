# MT5 Exec Reference Verify After Reload (MT5-EXEC-REF-VERIFY-2)

## Verification result
- The MT5 recompile/reload activation is reflected in live status output.
- `atas_runtime_context_status.json` now emits:
  - `execution_reference_price`
  - `execution_reference_capture_timestamp`

## Execution-reference emission rule (active)
- MT5 status writer (`AtasEmitRuntimeContextStatus`) uses bounded capture from `AtasTryCaptureExecutionReferencePrice`:
  1. bid/ask midpoint when both are available,
  2. bid only,
  3. ask only,
  4. otherwise capture unavailable.

## Current downstream basis state
- Status surface now shows a computed basis value.
- Downstream exporter/producer/adapter/context surfaces are still on older one-shot timestamps and still show:
  - `execution_reference_price = null`
  - `cross_instrument_basis_value = null`
  - `cross_instrument_translation_applied = false`
  - translated execution-space level prices absent.

## Exact blocker
- Exporter/adapter one-shot path has not been rerun after MT5 status refresh; downstream files still reflect the prior run.

## Fallback safety
- Suppression fallback remains active (`price_anchor_fields_suppressed = true`) in downstream artifacts.
- `SHADOW_ONLY` remains unchanged.

## Next action
- Trigger the current bounded one-shot exporter -> producer -> adapter pass against the latest acquisition source packet so downstream context can ingest the newly emitted MT5 execution reference.
