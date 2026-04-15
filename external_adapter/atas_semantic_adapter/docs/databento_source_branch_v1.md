# Databento Source Branch v1

## Purpose

HY-1 introduces the first bounded Databento Source Branch scaffolding as the primary market-data substrate branch in the Hybrid architecture.

## Branch Role In Hybrid

- Databento branch = primary base market-state branch.
- ATAS branch = semantic enrichment/parity branch (not implemented in HY-1).
- Fusion layer = external and not implemented in HY-1.
- Semantic adapter remains mandatory for any downstream packet that reaches MT5.
- MT5 remains shadow consumer only.

## HY-1 Scope

HY-1 implements:

- bounded Databento source models
- bounded Databento validation rules
- Databento branch runtime writer/status surfaces
- Databento branch examples and config scaffolding

HY-1 does not implement:

- Databento production connectivity
- ATAS runtime branch
- Fusion runtime logic
- producer/adaptor handoff from Databento branch in this phase

## Output Boundary In HY-1

Databento branch writes only to:

- `future_exporter/runtime/databento_source/`

It must not write directly to:

- `runtime/producer_input/`
- `MQL5/Files/AI/atas_runtime_context.json`

## Authority and Safety Invariants

- no execution authority transfer
- no decision/risk/governor/AI semantics
- no canonical support/resistance authority
- no live influence in HY-1
