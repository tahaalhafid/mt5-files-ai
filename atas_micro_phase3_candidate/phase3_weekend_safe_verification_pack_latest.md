# Phase 3 Weekend-Safe Pre-Live Verification Pack

- Generated At (UTC): 2026-04-10T23:04:57.006898Z
- Live Verification State: LIVE_VERIFICATION_DEFERRED_MARKET_CLOSED
- Pre-Live Verification State: PRELIVE_VERIFICATION_READY
- Closure State: CLOSURE_STILL_PARTIAL
- Closure Gate Assessment (Current): PARTIALLY_CLOSED

## Open Blockers
- Count: 3
- IDs: B001_OBSERVATION_TO_ACQUISITION_CONTINUITY, B002_EARLY_STAGE_TIMING_ALIGNMENT, B005_LINEAGE_CONTINUITY_NOT_STABLE

## Score Snapshot
- continuity_score: 0.5
- freshness_score: 0.0
- completeness_score: 0.94
- explainability_score: 1.0
- lineage_state: DIVERGED

## Consistency
- Scores Consistent: True
- Lineage Classification Consistent: True

## Next Live Run Order
- Step 1: `powershell -ExecutionPolicy Bypass -File .\atas_microstructure_phase3_sandbox_v1\tools\run_phase3_candidate_pipeline.ps1`
- Step 2: `powershell -ExecutionPolicy Bypass -File .\atas_microstructure_phase3_sandbox_v1\tools\run_phase3_1_refinement_cycles.ps1 -Cycles 5 -IntervalSeconds 1`
- Step 3: `python .\atas_microstructure_phase3_sandbox_v1\tools\build_phase3_closure_before_after_comparison.py --output-dir .\..\..\Files\AI\atas_micro_phase3_candidate`
- Step 4: `python .\atas_microstructure_phase3_sandbox_v1\tools\build_phase3_weekend_safe_prelive_pack.py --output-dir .\..\..\Files\AI\atas_micro_phase3_candidate --market-state LIVE_WINDOW`

## Closure Gate Criteria
- G1_VALIDATOR_PASS: phase3_validation_latest.result == PASS (met_now=False)
- G2_NO_OPEN_BLOCKERS: phase3_closure_blocker_consolidation_latest.blocker_count == 0 (met_now=False)
- G3_LINEAGE_COHERENT_FRESH: lineage_state == COHERENT_FRESH (met_now=False)
- G4_NO_EXPIRED_STATES: source_state_counts.EXPIRED == 0 and family_freshness_counts.EXPIRED == 0 (met_now=False)
- G5_LIVE_CHAIN_PROGRESS_PROVEN: fresh live window confirms coherent packet progression across observation->acquisition->exporter->adapter->runtime->status (met_now=False)

## Current Partial Evidence
- open_blockers:B001_OBSERVATION_TO_ACQUISITION_CONTINUITY,B002_EARLY_STAGE_TIMING_ALIGNMENT,B005_LINEAGE_CONTINUITY_NOT_STABLE
- validator_result:PARTIAL_PASS
- lineage_state:DIVERGED
- expired_states:sources=8,families=5
- market_closed_no_fresh_live_window

## Note
- This pack does not claim live continuity closure while market is closed.
