# ATAS Observation Binding Scope v1

## Purpose

This document defines the first bounded ATAS observation set for real observation binding into the existing Phase 1E real exporter foundation.

This scope is intentionally narrow and evidence-only.

## First Approved Observation Set (IN)

### A) Freshness / Session / Context Metadata

- observation event timestamp
- observation creation timestamp
- bounded freshness horizon
- session context (for example `LONDON`, `LONDON_NY_OVERLAP`)
- source symbol and execution symbol pairing
- bounded data quality state
- bounded confidence estimate
- bounded signal stability window

Mapped target area: producer evidence metadata fields.

### B) Microstructure State Observations

Bounded categorical observations only:

- liquidity sweep state
- absorption state
- delta bias state
- imbalance state
- liquidity stability state
- continuation/exhaustion hint

Mapped target area: `microstructure.*` producer evidence fields.

### C) Level Behavior Evidence

Bounded evidence candidates only:

- up to 3 level behavior candidates
- level price, side candidate, class, origin
- level reaction/behavior evidence fields (absorption/reclaim/imbalance/stability)
- candidate freshness and invalidation-distance metadata

Mapped target area: `level_candidates[]` producer evidence fields.

## Explicitly Out of Scope (OUT)

- raw unbounded order-flow dumps
- raw tick-by-tick stream ingestion
- full depth-book snapshots as payload blobs
- direct dxFeed parser integration
- direct MT5 shadow file write by exporter
- canonical support/resistance authority assignment
- BUY/SELL intent, entry trigger, exit trigger semantics
- execution/risk/governor/AI semantics
- runtime tradability/zone/scoring authority semantics
- webhook, daemon, watcher, or background service behavior

## Guardrails for First Binding Pass

- producer evidence only
- `source_mode = LIVE`
- `replay_flag = false` for live path
- candidate cap `<= 3`
- overlay weight cap `<= 0.25`
- semantic adapter remains mandatory normalization boundary
- MT5 remains shadow consumer only
