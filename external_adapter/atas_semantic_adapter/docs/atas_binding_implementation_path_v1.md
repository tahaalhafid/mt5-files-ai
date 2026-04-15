# ATAS Binding Implementation Path v1

## Purpose

This document defines the recommended implementation path for moving from profile-based generation to bounded real observation binding in the existing real exporter foundation.

## Current Baseline (Phase 1E)

- real exporter foundation exists in `future_exporter/src/`
- exporter currently builds producer evidence via bounded minimal/rich profiles
- semantic adapter already validates/maps producer evidence to MT5 shadow packet

## Recommended Next Path

### Phase 2A (Bounded Observation-Binding Integration)

1. Add a bounded observation-input model in `future_exporter/observation_binding/`.
2. Add exporter-side read/validation path for bound observation input JSON (one-shot only).
3. Add mapping from observation input model -> producer evidence model.
4. Keep profile generation as fallback while observation binding path is validated.
5. Preserve existing hard bounds:
   - `source_mode = LIVE`
   - `replay_flag = false`
   - candidate cap `<= 3`
   - overlay cap `<= 0.25`

### Phase 2B (Observation-First Export Path)

1. Make observation-binding path primary for one-shot exporter runs.
2. Keep fallback profile mode gated and explicit (for dry-run safety only).
3. Expand negative tests for stale/malformed/out-of-bounds observation input.
4. Keep producer evidence schema unchanged unless governance approves changes.

## Testing Staging Recommendation

1. Static template validation:
   - observation-binding minimal template
   - observation-binding rich template
2. Exporter run verification:
   - producer_input file emitted atomically
3. Adapter acceptance verification:
   - `ACCEPTED_SHADOW_ONLY`
   - `consumption_mode = SHADOW_ONLY`
4. Negative-path verification:
   - malformed/forbidden observation input rejected before output write

## Shadow-Only Preservation Rules

At every stage:

- no direct write to `MQL5/Files/AI/atas_runtime_context.json` by exporter
- no execution/risk/governor/AI semantics in observation binding
- no canonical support/resistance authority output
- no webhook/daemon/watcher behavior introduced

## Ownership Boundary

- observation binding and producer output: `future_exporter/`
- normalization and shadow packet mapping: semantic adapter `src/`
- MT5 runtime consumption: `MQL5/Files/AI/atas_runtime_context.json` (shadow-only)
