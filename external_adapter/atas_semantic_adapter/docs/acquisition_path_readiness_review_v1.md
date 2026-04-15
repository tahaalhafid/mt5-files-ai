# Acquisition Path Readiness Review v1

## Scope

Review target:

`ACQUISITION_INPUT_FILE -> exporter -> producer_input -> semantic adapter -> atas_runtime_context.json`

Review intent:

- verify accepted and rejected path behavior
- verify status readability
- verify staging/overwrite hygiene assumptions
- confirm shadow-only and authority boundaries remain intact

## What Is Proven

- ACQUISITION_INPUT_FILE path can serialize bounded producer evidence on valid acquisition payloads.
- Adapter accepts valid acquisition-derived producer payloads and emits shadow output with `SHADOW_ONLY`.
- Exporter rejections are explicit for bounded fail reasons (stale, forbidden semantics, metadata invalid, candidate cap violations, mode invalid).
- Adapter rejection remains explicit for symbol mapping mismatches when exporter input is syntactically valid.
- Exporter and adapter statuses remain readable for last-run acceptance/rejection reasoning.
- Producer and shadow files remain free from forbidden authority semantics.

## What Remains Transitional

- Acquisition source is still file-fed one-shot input, not ATAS SDK/plugin runtime.
- No continuous observation feed, daemon, watcher, webhook, or network ingestion exists.
- Manual staging of `acquisition_input_payload.json` remains operator/test workflow.

## Readiness Judgment

Readiness for next phase (real ATAS observation acquisition integration): **READY_WITH_GUARDS**.

Reason:

- bounded acquisition hook, validation, mapping, and downstream adapter firewall are in place
- rejection taxonomy and accepted path behavior are observable and testable
- architecture boundaries remain preserved

## Mandatory Constraints For Next Phase

The following constraints must remain unchanged:

- exporter remains producer serializer only
- semantic adapter remains mandatory normalization firewall
- MT5 remains shadow consumer only
- `SHADOW_ONLY` remains mandatory on accepted shadow output
- no direct write from acquisition/exporter to `MQL5/Files/AI/atas_runtime_context.json`
- no authority leakage semantics (execution/risk/governor/AI/entry/exit)

## Still Out Of Scope

- real ATAS SDK/plugin runtime implementation
- webhook/server ingestion path
- dxFeed parser ingestion
- any live influence on MT5 decision/governance/execution/risk layers

## Staging Hygiene Notes

- Acquisition staging is single-file and overwrite-by-design:
  - `future_exporter/runtime/acquisition_input/acquisition_input_payload.json`
- Producer staging is single-file and atomically rewritten by exporter:
  - `runtime/producer_input/atas_export_payload.json`
- Rejected exporter runs should not overwrite producer payload.
- Rejected adapter runs should not overwrite shadow output from last accepted run.
