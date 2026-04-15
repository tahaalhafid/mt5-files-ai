# ATAS Producer Prototype v1

## Purpose

The producer prototype is the first bounded ATAS-side stand-in utility for file-based export.

It exists to generate fresh producer evidence JSON files that feed the existing semantic adapter workflow.

## Boundary Role

- **Producer prototype**:
  - emits producer evidence payloads only
  - writes staged file into `runtime/producer_input/`
- **Semantic adapter**:
  - validates, normalizes, and maps producer evidence
  - writes MT5 shadow packet to `MQL5/Files/AI/atas_runtime_context.json`
- **MT5 runtime**:
  - consumes shadow packet only
  - remains execution/governance authority owner

## Phase Constraints

This prototype does not implement:

- real ATAS SDK/plugin integration
- webhook/server export
- dxFeed ingestion
- background watcher/daemon
- live influence or authority semantics

## Producer Output Contract

Prototype payloads conform to the ATAS producer contract (`atas_producer_contract_v1.md`) and intentionally avoid forbidden semantics.

## Operational Use

1. Run prototype one-shot to stage `atas_export_payload.json`.
2. Run adapter one-shot in staged producer-input mode.
3. Verify adapter acceptance and shadow packet update.
