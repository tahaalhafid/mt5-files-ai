# ATAS Indicator Exporter Design v1

## Scope

This component is an ATAS custom indicator/exporter DLL design.

It is not a strategy module and it does not implement trading actions.

## Role

- read bounded ATAS indicator-context observations
- build a bounded acquisition JSON envelope
- atomically export JSON to acquisition-source staging
- emit exporter runtime status

## Mandatory Boundaries

- no BUY/SELL or entry/exit intent fields
- no risk/governor/AI semantics
- no canonical support/resistance authority semantics
- no direct write to `MQL5/Files/AI/atas_runtime_context.json`
- semantic adapter remains mandatory downstream
- MT5 remains shadow-only consumer

## Output Path

The indicator/exporter writes only to:

- `MQL5/Files/AI/external_adapter/atas_semantic_adapter/future_exporter/runtime/acquisition_source/atas_observation_export.json`

## Runtime Characteristics

- single deterministic output file
- atomic write with temp-file replace
- bounded field set only
- bounded level-candidate count (`<= 3`)
- bounded overlay hint (`<= 0.25`)

## Downstream Chain (Unchanged)

`ATAS indicator/exporter JSON -> acquisition_input -> producer_input -> semantic adapter -> MQL5/Files/AI/atas_runtime_context.json -> MT5 SHADOW_ONLY`
