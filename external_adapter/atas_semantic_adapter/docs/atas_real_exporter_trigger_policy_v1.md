# ATAS Real Exporter Trigger Policy v1

## Initial Trigger Model

Approved initial model is deterministic single-shot export.

Phase 1E implementation alignment:

- `future_exporter/src/AtasRealExporter.csproj` runs in one-shot CLI mode only.

Exporter may write producer evidence only when one of these occurs:

- explicit operator/manual invocation
- explicit bounded strategy-side invocation inside ATAS context for one export event

No always-on background loop is approved in this phase.

## Disallowed Trigger Models in Initial Exporter Phase

- no filesystem watcher loop
- no daemon/service loop
- no webhook push/pull server trigger
- no uncontrolled periodic writer

## Write Eligibility Conditions

Exporter write is allowed only if:

- producer payload satisfies required producer contract fields
- `source_mode` is allowed (`LIVE` in normal operational mode)
- `replay_flag` is `false` for live path
- symbol pair is configured for adapter mapping
- freshness window is bounded and valid

## Single-Shot Behavior

Each trigger results in one bounded export attempt that writes one producer-evidence JSON file.

No automatic retry burst behavior is required in this phase.

## File Overwrite Policy

Approved initial policy:

- canonical staged filename may be reused (default `atas_export_payload.json`)
- each successful export atomically replaces prior staged file contents
- partial-write overwrite is forbidden

Optional future extension may support timestamped file fan-out, but not required in this phase.

## Operator Assumptions

Operational baseline:

1. Exporter writes staged producer file into `runtime/producer_input/`.
2. Operator runs semantic adapter in one-shot mode.
3. Adapter validates/maps and writes shadow packet if accepted.

This preserves explicit human-visible control during early rollout.

## No Webhook / No Watcher / No Daemon

Initial real exporter specification remains file-based and one-shot.

No webhook integration, no background process model, and no watcher auto-run are included at this stage.
