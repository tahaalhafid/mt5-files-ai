# ATAS Semantic Branch v1

## Purpose

HY-2 introduces the first bounded ATAS Semantic Branch scaffolding as the secondary semantic enrichment and parity branch in the locked Hybrid architecture.

## Branch Role In Hybrid

- Databento branch remains the primary base market-state branch.
- ATAS branch remains secondary semantic enrichment and parity branch.
- Fusion remains external and is not implemented in HY-2.
- Semantic adapter remains mandatory for any packet that can reach MT5.
- MT5 remains shadow consumer only.

## HY-2 Scope

HY-2 implements:

- bounded ATAS semantic branch models
- bounded ATAS semantic validation gates
- ATAS semantic runtime writer and status surfaces
- ATAS semantic branch examples and config scaffolding

HY-2 does not implement:

- direct ATAS SDK/plugin runtime hookup
- Databento runtime branch changes
- Fusion runtime logic
- producer/adaptor handoff from ATAS semantic branch in this phase

## Output Boundary In HY-2

ATAS semantic branch writes only to:

- `future_exporter/runtime/atas_source/`

It must not write directly to:

- `runtime/producer_input/`
- `MQL5/Files/AI/atas_runtime_context.json`

## Authority and Safety Invariants

- no execution authority transfer
- no decision/risk/governor/AI semantics
- no canonical support/resistance authority
- no auto-promotion of ATAS branch to primary authority
- no live influence in HY-2

