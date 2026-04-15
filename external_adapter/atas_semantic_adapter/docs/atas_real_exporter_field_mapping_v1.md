# ATAS Real Exporter Field Mapping v1

## Mapping Intent

This document defines how real ATAS-side observations must map into producer-evidence fields.

This is not MT5 shadow mapping. MT5 shadow mapping remains adapter responsibility.

## Four-Layer Separation

- ATAS observation:
  - raw/derived signals observed inside ATAS context.
- producer evidence:
  - bounded exporter output JSON in producer contract format.
- adapter-normalized shadow packet:
  - semantic-adapter output for MT5 shadow intake.
- MT5 shadow consumption:
  - non-authoritative context attachment only.

## Metadata Mapping

ATAS observation -> producer evidence:

- observation timestamp -> `event_time`
- exporter write timestamp -> `created_time`
- bounded validity horizon -> `fresh_until`
- venue/session context -> `session_context`
- source market mode -> `source_mode`
- observation symbol -> `source_symbol`
- execution symbol target -> `execution_symbol`
- quality assessment -> `data_quality_state`
- bounded confidence estimate -> `packet_confidence`
- stability horizon -> `signal_stability_window_sec`
- replay marker -> `replay_flag`
- producer ingestion readiness -> `ingestion_status`

Required producer metadata fields:

- `packet_id`
- `source_platform`
- `source_mode`
- `source_symbol`
- `execution_symbol`
- `event_time`
- `created_time`
- `fresh_until`
- `session_context`
- `data_quality_state`
- `packet_confidence`
- `signal_stability_window_sec`
- `replay_flag`
- `market_state_class`
- `ingestion_status`
- `overlay_enabled`
- `overlay_weight_hint`

## Microstructure Evidence Mapping

ATAS-side microstructure interpretation maps into:

- `microstructure.liquidity_sweep_state`
- `microstructure.absorption_state`
- `microstructure.delta_bias_state`
- `microstructure.imbalance_state`
- `microstructure.liquidity_stability_state`
- `microstructure.continuation_exhaustion_hint`

## Level Evidence Mapping

ATAS-side level behavior observations map into `level_candidates[]`.

Per candidate fields:

- `level_price`
- `level_side_candidate`
- `level_class`
- `level_origin`
- `session_context`
- `absorption_strength`
- `sweep_detected`
- `reclaim_confirmed`
- `imbalance_ratio`
- `delta_divergence_state`
- `exhaustion_hint`
- `touch_count_local`
- `reaction_strength`
- `stability_score`
- `fresh_until`
- `invalidation_distance_ticks`
- `candidate_role`
- `market_behavior_tag`

Candidate cap: maximum 3.

## Adapter-Only Mapping Boundary

Exporter does not map to MT5 shadow-only semantics such as:

- `consumption_mode`
- intake acceptance/rejection taxonomy
- adapter trace/status output fields

These are produced by the semantic adapter only.

## Forbidden Exporter Semantics

Exporter payload must not include:

- BUY/SELL intent fields
- entry/exit trigger fields
- final support/resistance authority fields
- execution/risk/governor/AI authority fields

Forbidden semantics are contract violations and must be rejected before MT5 shadow output.
