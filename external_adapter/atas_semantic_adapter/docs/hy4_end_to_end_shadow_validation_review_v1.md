# HY-4 End-to-End Shadow Validation Review v1

## Scope

HY-4 executed bounded file-based end-to-end validation for:

`Databento source packet + optional ATAS semantic packet -> Fusion -> acquisition_input -> exporter acquisition mode -> producer_input -> semantic adapter -> MT5 shadow runtime context`

## What Was Actually Executed

Accepted-path executions:

1. Databento-only valid chain
2. Databento+ATAS concordant valid chain
3. Databento+ATAS conflict-observable valid chain

Rejected-path executions:

4. ATAS-only rejected
5. Symbol mismatch rejected
6. Stale primary rejected
7. Forbidden semantics rejected
8. Missing metadata rejected

## Accepted Results

- Fusion accepted all three required valid cases.
- `acquisition_input_payload.json` was written for accepted cases.
- Exporter in `ACQUISITION_INPUT_FILE` mode accepted and wrote `runtime/producer_input/atas_export_payload.json`.
- Semantic adapter accepted and updated `MQL5/Files/AI/atas_runtime_context.json`.
- Final output remained `SHADOW_ONLY`.

## Rejected Results

- All required reject cases were blocked with explicit rejection reasons at fusion stage.
- No ATAS auto-promotion to primary was allowed.
- Rejected cases did not proceed to exporter/acquisition-to-producer and adapter execution steps.
- Forbidden semantics did not propagate downstream.

## Proven Invariants

- Databento remained primary source for admitted fused packets.
- ATAS remained secondary semantic enrichment branch.
- Fusion remained external to MT5.
- Semantic adapter remained mandatory for MT5 shadow packet updates.
- MT5 remained shadow consumer only.
- No execution/risk/governor/AI/canonical-level authority semantics were emitted.

## Intentionally Unimplemented

- live Databento production connectivity
- direct ATAS in-process runtime hookup
- webhook/server or watcher/daemon runtime behavior
- any live influence behavior

## Readiness After HY-4

The bounded Hybrid chain is now proven end-to-end in shadow-only file-based mode.

System is structurally ready for HY-5 utility review, while live/runtime source prerequisites remain externally dependent.

## Required Invariants Before HY-5

- Keep Databento primary and ATAS secondary.
- Keep semantic adapter mandatory.
- Keep MT5 shadow-consumer-only posture.
- Keep direct MT5 write prohibition from source/fusion branches.
- Keep SHADOW_ONLY output semantics.

## HY-5 Utility Feed

HY-4 outputs are sufficient for bounded utility review because they include:

- accepted Databento-only path evidence
- accepted Databento+ATAS concordant path evidence
- accepted Databento+ATAS conflict-observable path evidence
- rejected-path observability evidence for ATAS-only, symbol mismatch, stale, forbidden semantics, and missing metadata

HY-5 must still treat the evidence as bounded file-based/lab evidence only, with no live-market utility claims.
