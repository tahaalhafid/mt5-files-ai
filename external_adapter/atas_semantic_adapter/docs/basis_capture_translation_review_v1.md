# BASIS-1 Review: Bounded Basis Capture and Translation

## Purpose
This patch adds bounded source/execution reference-price capture so cross-instrument handling can move from suppression-only to translation-when-valid, while preserving all existing shadow-only authority boundaries.

## Inputs Added
- Source reference price capture:
  - ATAS indicator/exporter now emits `source_reference_price` from bounded local market context (close/open-based anchor when available).
- Execution reference price capture:
  - MT5 status surface now captures `execution_reference_price_live` for the execution symbol.
  - Exporter-side basis capture reads this status surface as bounded execution anchor input.

## Where Basis Is Computed
- Basis is computed in future exporter acquisition processing:
  - `cross_instrument_basis_value = execution_reference_price - source_reference_price`
- Computation occurs only inside bounded acquisition mapping flow and is serialized into acquisition/producer evidence only when valid.

## Basis Validity Rules
Translation is allowed only when all checks pass:
- source reference price exists and is finite positive
- execution reference price exists and is finite positive
- capture state indicates valid execution reference capture
- execution reference age is within configured freshness window
- source and execution timestamps are aligned within configured max delta
- basis is finite and within configured absolute sanity bound

If any check fails:
- no basis is used
- `cross_instrument_translation_applied = false`
- `price_anchor_fields_suppressed = true`
- semantic/non-price evidence remains available

## Translation vs Suppression Behavior
- When basis is valid:
  - translation is enabled (`cross_instrument_translation_applied = true`)
  - price-anchor suppression is disabled (`price_anchor_fields_suppressed = false`)
  - downstream adapter emits execution-space level prices in MT5 shadow context
- When basis is invalid or stale:
  - suppression remains active
  - raw source-space absolute levels are not treated as native execution-space levels

## Boundaries Preserved
- Semantic adapter remains mandatory normalization boundary.
- MT5 remains shadow consumer only.
- `consumption_mode` remains `SHADOW_ONLY`.
- No trading/execution/risk/governor/AI authority semantics were introduced.

## Current Limitations
- Translation quality depends on availability and freshness of execution reference capture on MT5 side.
- In periods where execution reference capture is missing/stale, system safely reverts to suppression fallback.
