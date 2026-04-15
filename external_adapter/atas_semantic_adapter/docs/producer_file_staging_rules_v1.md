# Producer File Staging Rules v1

## Approved Producer Input Directory

- `MQL5/Files/AI/external_adapter/atas_semantic_adapter/runtime/producer_input/`

## File Naming Convention

Recommended deterministic name for staged one-shot operation:

- `atas_export_payload.json`

Optional timestamped variant for manual traceability:

- `atas_export_payload_YYYYMMDD_HHMMSS.json`

## Single-File vs Multi-File Policy

- Phase 1B-B default policy: single active staged file.
- Adapter one-shot command should point to one explicit file (`--producer-file`), or use configured default filename.
- Multi-file batch processing is out of scope for this phase.

## Overwrite Policy

- Single-file policy allows overwrite of `atas_export_payload.json` by latest producer evidence.
- Overwrite should be atomic from producer side (write temp file then replace target).

## Freshness Expectations

- Producer file timestamps (`event_time`, `created_time`, `fresh_until`) must be fresh at adapter run time.
- Stale files may remain on disk, but stale payloads are expected to be rejected by adapter validation.

## Atomic Write Expectations

Producer-side staging should follow:

1. write full JSON to temp file in `producer_input/`
2. atomically rename/replace into final staged filename

This prevents partially written payload reads.

## Adapter Read Expectation

Adapter should read the exact selected file:

- default configured file (`default_producer_input_file`)
- or CLI-selected file via `--producer-file`

## Operational Treatment of Stale Files

- Stale staged files are not auto-deleted by adapter in this phase.
- Operator should replace stale staged files with fresh payloads before one-shot processing.
- Rejection reason is expected in adapter status when stale payload is processed.
