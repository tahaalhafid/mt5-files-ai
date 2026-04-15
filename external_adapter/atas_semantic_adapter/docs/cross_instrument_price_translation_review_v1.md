# CROSS-INSTRUMENT-PRICE-1 Review

## Why this patch was needed
When ATAS source and MT5 execution operate in different price spaces (example `GC` vs `XAUUSD`), raw absolute ATAS `level_price` values can be misread as execution-space prices. This introduces shadow-environment distortion even when symbols are mapped for routing.

## Exact distortion point
- `atas_indicator_exporter` emitted bounded semantic packet data with source identity (`GC`) and raw level prices in source space.
- The bounded pipeline preserved symbol mapping to `execution_symbol` (`XAUUSD`), but price-anchored candidates still carried source-space absolute levels.
- Without a cross-instrument basis, those anchors can be unsafe for execution-space shadow interpretation.

## What was added
The patch adds bounded cross-instrument translation metadata and a safety-first suppression path:
- Preserve both identities:
  - `source_symbol_original`
  - `execution_symbol`
- Carry optional translation basis inputs when available:
  - `source_reference_price`
  - `execution_reference_price`
  - `cross_instrument_basis_value`
  - `price_space_relation`
- Add explicit safety flags:
  - `cross_instrument_translation_applied`
  - `price_anchor_fields_suppressed`
- Carry per-level split when available:
  - `source_level_price_raw`
  - `execution_level_price_translated`

## Runtime behavior now
For cross-instrument packets:
- If a valid basis exists, execution-space level anchors are translated.
- If no valid basis exists, price-anchored level fields are suppressed.
- Semantic/non-price microstructure fields remain available.

This preserves safe shadow observability without introducing false precision.

## Current live result
Current ATAS-only live flow (`GC` source to `XAUUSD` execution) is now producing:
- `price_space_relation = CROSS_INSTRUMENT`
- `cross_instrument_translation_applied = false`
- `price_anchor_fields_suppressed = true`
- `level_candidates = []` in MT5 shadow runtime context when basis is unavailable

This is the intended safe behavior for missing basis.

## What remains intentionally limited
- No authority-bearing semantics were added.
- No MT5 trading/execution logic was changed.
- No direct write to final MT5 runtime surface from external source code was introduced.
- Translation quality is basis-dependent; when basis is absent, suppression remains preferred.
