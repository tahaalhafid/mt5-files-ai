# HY-5B ATAS Single-Source Mode Review v1

## Why This Micro-Patch Was Needed

Current fusion-mode admission enforces Databento-primary behavior and rejects ATAS-only flow.  
Databento is currently deferred/inactive, so a temporary bounded operating mode was needed.

## Exact Blocker Removed Or Relaxed

No fusion logic redesign was applied.  
Instead, the active operating path was switched to the already-implemented ATAS acquisition-source path by setting exporter default input mode to:

- `ACQUISITION_SOURCE_FILE`

This bypasses active fusion/databento admission requirements for current operation while preserving all existing hybrid artifacts and history.

## Current Operating Mode After HY-5B

- active external source branch: ATAS only (file-drop acquisition source path)
- Databento branch: preserved, deferred/inactive
- fusion branch: preserved, not required for current admission path
- producer flow: unchanged (`runtime/producer_input/atas_export_payload.json`)
- semantic adapter: mandatory
- MT5: shadow-only consumer

## What Remained Unchanged

- MT5 runtime logic and authority boundaries
- execution/risk/governor/council/AI behavior
- shadow-only semantics and non-authoritative external evidence posture
- prohibition on direct source writes to `MQL5/Files/AI/atas_runtime_context.json`
- Hybrid architecture documentation/history and Databento branch artifacts

## Databento Reactivation Condition (Later)

To reactivate Databento as active primary branch operation:

1. restore an active fusion runtime path (`FUSION_RUNTIME_BRANCH`) with valid Databento source packet flow, and
2. provide fresh valid Databento branch artifacts that satisfy current fusion validation gates, and
3. execute bounded verification showing accepted Databento-primary flow through fusion -> acquisition_input -> producer_input -> semantic adapter -> MT5 shadow output.
