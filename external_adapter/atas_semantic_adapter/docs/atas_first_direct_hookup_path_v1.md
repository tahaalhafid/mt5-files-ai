# ATAS First Direct Hookup Path v1

## Goal

Define the smallest truthful direct-hookup implementation path once mandatory SDK/plugin prerequisites are present.

## First Minimal Path (Recommended)

Phase 1 (first direct runtime bind):
- bind direct source for metadata/freshness/session context
- bind bounded microstructure state fields only
- bind one level-behavior candidate path (still bounded by candidate cap)
- route through existing acquisition abstraction to observation abstraction
- serialize producer evidence via exporter
- continue semantic adapter normalization before MT5 shadow output

Phase 2 (after first stable pass):
- expand to richer microstructure states already defined in producer contract
- expand to up to three bounded level behavior candidates

## What Must Stay Deferred In First Direct Path

- raw tick/depth/order-flow dump ingestion
- any canonical support/resistance authority
- execution/risk/governor/AI semantics
- webhook/server mode
- daemon/watcher mode

## Transition and Fallback Policy

During direct-hookup rollout:
- keep `ACQUISITION_SOURCE_FILE` available as fallback
- keep `ACQUISITION_INPUT_FILE` available for bounded test replay
- allow explicit operator mode selection only (no silent auto-switch)

## Staged Validation Path

1. Direct source capability probe succeeds.
2. Direct source produces bounded acquisition observations.
3. Exporter validates and writes producer evidence.
4. Semantic adapter accepts valid packets.
5. MT5 shadow packet remains `SHADOW_ONLY`.
6. Rejection paths are explicit when prerequisites or source data are invalid.

## Success Criteria For First Direct Path

- direct source runs without bypassing exporter/adapter boundaries
- producer evidence remains bounded and contract-compliant
- no authority leakage appears
- fallback file-drop path remains operational
