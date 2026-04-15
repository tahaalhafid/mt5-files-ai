# dxFeed Sidecar Architecture v1

## Architecture Goal

If dxFeed is adopted, the recommended model is sidecar isolation with bounded packet handoff into the existing exporter/adapter boundary.

## Recommended Chain

`dxFeed sidecar branch -> bounded normalized packet -> exporter/adapter boundary -> MQL5/Files/AI/atas_runtime_context.json -> MT5 shadow-only consumption`

## Boundary Rules

- dxFeed sidecar remains external to MT5 runtime logic
- sidecar emits bounded evidence packet only
- exporter/adapter path remains controlled and policy-checked
- semantic adapter remains mandatory before shadow runtime output
- MT5 remains consumer-only
- ATAS path remains available as optional validation/research path

## Why Sidecar Isolation Is Preferred

- avoids embedding unverified external dependency assumptions directly into core exporter runtime path
- reduces blast radius of runtime/API or entitlement failures
- preserves existing truth/authority boundaries
- allows staged validation and rollback without touching MT5 runtime logic

## Non-Negotiable Constraints

- no direct sidecar write to MT5 execution logic surfaces
- no bypass of semantic adapter
- no authority leakage (execution/risk/governor/AI semantics forbidden)
- no live influence beyond bounded shadow packet flow
