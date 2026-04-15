# ATAS Real Exporter Atomic Write Rules v1

## Purpose

These rules define deterministic, no-partial-write behavior for producer files written by the future real ATAS exporter.

Phase 1E implementation alignment:

- `future_exporter/src` implements temp-file then replace/move behavior for producer file emission.

Target staged directory:

- `MQL5/Files/AI/external_adapter/atas_semantic_adapter/runtime/producer_input/`

## Required Temp-File Strategy

Exporter must write to a temporary file first, in the same target directory:

1. Create temp file name (example: `atas_export_payload.json.tmp`).
2. Serialize full strict-valid JSON payload into temp file.
3. Flush/close file handle.
4. Atomically replace/move temp file to final staged file name.

## Replace/Move Behavior

Approved deterministic behavior:

- replace existing final file atomically if present
- move temp to final name if final file absent
- never leave mixed old/new final content

## No Partial Writes

Forbidden:

- direct streaming writes into final file without temp stage
- truncated/interrupted final file replacement
- writing malformed JSON into final staged filename

## Stale File Handling

Operational stale handling policy:

- staged file freshness is determined by payload timestamps (`event_time`, `created_time`, `fresh_until`)
- exporter may replace older staged payload with a newer one
- exporter should not intentionally emit stale payloads for live path
- adapter remains final freshness gate and may reject stale packets

## Deterministic Producer-Input Rules

- default filename: `atas_export_payload.json`
- single-file staging is the initial deterministic policy
- one successful export attempt yields one complete staged file
- failed export attempt must not overwrite prior valid file with malformed data

## Separation Reminder

Atomic write rules apply to producer evidence staging only.

They do not authorize direct write to:

- `MQL5/Files/AI/atas_runtime_context.json`

Only semantic adapter may write MT5 shadow output.
