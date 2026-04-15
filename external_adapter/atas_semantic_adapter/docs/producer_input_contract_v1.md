# Producer Input Contract v1

This legacy reference remains for compatibility. For the Phase 1B-A ATAS-facing producer boundary, use `atas_producer_contract_v1.md`.

This contract defines the adapter incoming evidence payload shape.

## Input File

- Read by adapter in one-shot mode
- JSON object payload
- Evidence-only semantics

## Required Metadata Fields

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

Optional:

- `schema_version`

## Required Microstructure Evidence Fields

Under `microstructure`:

- `liquidity_sweep_state`
- `absorption_state`
- `delta_bias_state`
- `imbalance_state`
- `liquidity_stability_state`
- `continuation_exhaustion_hint`

## Level Evidence Candidates

Under `level_candidates` array, each candidate may include:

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

Candidate count is bounded by adapter policy (`max_level_candidates`, hard ceiling 3).

## Forbidden Semantics

The payload must not include any of these keys:

- `buy_intent`
- `sell_intent`
- `entry_trigger`
- `exit_trigger`
- `final_support`
- `final_resistance`
- `execution_authority`
- `risk_sizing`
- `governor_state`
- `governor_action`
- `ai_actionability`
- `ai_authority`

If forbidden semantics are present, the adapter rejects the packet.
