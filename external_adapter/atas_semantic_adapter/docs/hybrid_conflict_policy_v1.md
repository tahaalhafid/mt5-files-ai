# Hybrid Conflict Policy v1

## Purpose

This policy defines how concordance/conflict between Databento and ATAS should be understood during Hybrid planning.

## Concordance vs Conflict

- Concordance: branches align on bounded comparable context (symbol/session/freshness-aligned state).
- Conflict: branches disagree on bounded comparable context while both are valid.

Conflict is observable and bounded metadata, not runtime authority.

## Freshness Alignment Rules

- Compare only observations within the allowed bounded freshness window.
- If one branch is stale, mark it degraded and exclude it from concordance checks.
- Stale-state handling must not elevate secondary branch authority.

## Symbol Alignment Rules

- Branch comparison requires symbol mapping alignment to the same execution symbol.
- Symbol mismatch is treated as incompatibility for parity/conflict evaluation.
- Symbol mismatch must be surfaced as status, not silently coerced.

## Source Health Expectations

- Each branch must expose health/readiness state.
- Unhealthy branch remains non-authoritative for primary market state.
- Health degradation must remain explicitly observable in status surfaces.

## Disagreement Handling

- Databento remains primary for base market state.
- ATAS disagreement is retained as semantic parity/conflict metadata.
- No conflict outcome may force live decision authority in this phase.

## Invariant

Conflict policy is visibility/control-plane guidance only in HY-0 and does not modify MT5 live behavior.
