# ATAS Semantic Adapter Architecture v1

## Why This Adapter Exists

The MT5 governed runtime owns live decision truth, execution authority, risk authority, and canonical level semantics.

Adapter location for governed operations:

- `MQL5/Files/AI/external_adapter/atas_semantic_adapter/`

ATAS-origin evidence is external and must not be written directly into MT5 decision semantics. The adapter exists to:

- normalize producer evidence shape
- sanitize payload semantics
- validate temporal/symbol/quality boundaries
- bound packet influence metadata
- export a strict non-authoritative shadow packet for MT5 Phase 0/0.5 intake

## Role Split

- **ATAS producer side**: emits bounded evidence observations
- **Semantic adapter**: validates, normalizes, bounds, maps, and writes shadow packet
- **MT5 runtime**: consumes shadow packet as non-authoritative context only

Backup/governance posture:

- Adapter artifacts are included in governed backups.
- Inclusion in backup scope does not grant runtime authority.
- MT5 runtime remains sole execution/governance authority.

## Authority Boundary

The adapter is not allowed to emit:

- BUY/SELL intent
- entry/exit triggers
- execution/gov/risk fields
- AI actionability/authority semantics
- canonical support/resistance authority

The adapter must always enforce `consumption_mode = SHADOW_ONLY`.

## Execution Model (Phase 1A)

- one-shot CLI only
- read producer JSON
- validate/reject
- if accepted: atomically write MT5 shadow packet
- always write adapter-local status file

No always-on service, webhook server, Windows service, or raw feed parser is included in this phase.
