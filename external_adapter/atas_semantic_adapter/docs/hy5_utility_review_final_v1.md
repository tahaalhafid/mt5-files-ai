# HY-5 Utility Review Final v1

## What Evidence Was Reviewed

- HY-4 validation matrix and HY-4 execution review.
- Accepted-path examples for:
  - Databento-only
  - Databento+ATAS concordant
  - Databento+ATAS conflict-observable
- Rejected-path examples for:
  - ATAS-only
  - symbol mismatch
  - stale primary
  - forbidden semantics
  - missing metadata
- Current status snapshots for fusion/exporter/adapter and MT5 shadow surfaces.

## Utility Demonstrated

- Bounded semantic enrichment utility from ATAS branch.
- Explicit concordance/conflict visibility utility.
- Strong rejection/audit observability utility.
- No authority leakage observed in reviewed evidence.

## Utility Not Demonstrated

- No demonstrated live-market performance gain.
- No demonstrated execution-quality gain.
- No demonstrated trading-edge effect.

## What Remains Uncertain

- Stability and operational friction under long-running live source conditions.
- Maintenance burden once live Databento and direct ATAS runtime prerequisites are introduced.
- Utility persistence beyond file-based/lab cadence.

## Recommended Architecture Post-HY-5

Keep current Hybrid architecture and boundaries unchanged:

- Databento remains primary substrate.
- ATAS remains optional semantic enrichment/parity branch.
- Fusion remains external to MT5.
- Semantic adapter remains mandatory.
- MT5 remains shadow consumer only.
- SHADOW_ONLY remains mandatory.

## HY-5 Decision Outcome

- Hybrid complexity is currently justified only as bounded optional enrichment plus observability framework.
- ATAS should not be required for primary path admission in the current state.

## Next Decision

Recommended immediate next action: `PAUSE_AND_ACCUMULATE_EVIDENCE` under unchanged bounded shadow-only architecture before any live/runtime escalation work.
