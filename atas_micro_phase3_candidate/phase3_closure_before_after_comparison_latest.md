# Phase 3 Closure Before/After Comparison

- Generated At (UTC): 2026-04-10T23:04:56.739366Z
- Validator Result (Current): PARTIAL_PASS
- Closure Gate Assessment: PARTIALLY_CLOSED

## Score Deltas
- continuity_score: +0.5000
- freshness_score: +0.0000
- completeness_score: +0.9400
- lineage_continuity_score: +0.5000
- source_coverage_score: -0.0714
- explainability_score: +0.0000

## Lineage
- Before: {"lineage_state": "PARTIAL_INCOMPLETE", "first_break_stage": "observation_to_acquisition", "lineage_reason": "LINEAGE_MISSING_STAGE_DATA"}
- After: {"lineage_state": "DIVERGED", "first_break_stage": "observation_to_acquisition", "lineage_reason": "LINEAGE_PACKET_ID_MISMATCH"}

## Current Open Blockers
- Count: 3
- IDs: B001_OBSERVATION_TO_ACQUISITION_CONTINUITY, B002_EARLY_STAGE_TIMING_ALIGNMENT, B005_LINEAGE_CONTINUITY_NOT_STABLE
