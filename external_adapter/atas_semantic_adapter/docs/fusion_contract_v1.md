# Fusion Contract v1

## Contract Purpose

Define bounded fusion semantics for combining HY-1 Databento branch artifacts and HY-2 ATAS semantic branch artifacts into a single acquisition packet.

## Fusion May Emit

- one bounded acquisition payload compatible with exporter acquisition-input contract
- explicit fusion metadata:
  - `fusion_packet_id`
  - `trace_id`
  - `primary_source = DATABENTO`
  - `atas_enrichment_present`
  - `concordance_state`
  - `conflict_state`
  - symbol/freshness alignment states
  - source-health summary
- bounded status output in fusion status surface

## Fusion Must Never Emit

- execution authority fields
- decision routing semantics
- BUY/SELL, entry/exit trigger semantics
- risk/governor/AI authority semantics
- canonical support/resistance authority
- raw unbounded dumps
- direct MT5 shadow packet output
- direct MT5 write semantics

## Validation Gates

Fusion enforces:

- primary-source requirement (`Databento` required)
- ATAS secondary-only enforcement (no auto-promotion)
- Databento/ATAS packet schema and freshness validation
- symbol alignment when both branches exist
- freshness alignment when both branches exist
- forbidden-semantics rejection

## Output Admission Rules

- Databento+ATAS: admit with semantic enrichment.
- Databento-only: admit with enrichment absent.
- ATAS-only: reject.
- both absent: reject.

## Downstream Invariant

Fusion output remains bounded acquisition-input only.
Semantic adapter remains mandatory before any MT5 shadow surface update.

