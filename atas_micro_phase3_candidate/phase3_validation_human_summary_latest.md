# Phase 3.1 Candidate Validation Summary

- Evaluated At (UTC): 2026-04-10T23:04:56.420167Z
- Result: PARTIAL_PASS
- Error Count: 0
- Warning Count: 0

## Quality Scores
- Family Population Score: 0.94
- Source Coverage Score: 0.9286
- Continuity Score: 0.5
- Lineage Continuity Score: 0.5
- Freshness Quality Score: 0.0
- Freshness Score: 0.0
- Completeness Score: 0.94
- Explainability Score: 1.0

## Stale vs Missing
- Breakdown: {"missing_sources": 0, "stale_sources": 0, "expired_sources": 8, "partial_sources": 0}

## Lineage
- Continuity: {"lineage_state": "DIVERGED", "lineage_reason": "LINEAGE_PACKET_ID_MISMATCH", "first_break_stage": "observation_to_acquisition"}

## Notes
- PASS requires boundary safety plus stronger continuity/freshness/completeness/explainability.
- PARTIAL_PASS indicates boundary-safe but closure stability still limited.
- FAIL indicates schema/contract/boundary violations.
