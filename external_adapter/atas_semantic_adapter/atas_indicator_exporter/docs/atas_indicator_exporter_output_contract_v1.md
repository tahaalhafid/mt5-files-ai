# ATAS Indicator Exporter Output Contract v1

## Contract Role

This contract defines bounded ATAS indicator/export payload shape for acquisition-source staging.

It is an evidence-only export contract.

## Output File

- `MQL5/Files/AI/external_adapter/atas_semantic_adapter/future_exporter/runtime/acquisition_source/atas_observation_export.json`

## Required Top-Level Fields

- `acquisition_schema_version`
- `acquisition_event_id`
- `packet_id`
- `trace_id`
- `source_platform`
- `source_mode`
- `source_symbol`
- `execution_symbol`
- `event_time`
- `created_time`
- `fresh_until`
- `session_context`
- `quality_state`
- `observation_confidence`
- `signal_stability_window_sec`
- `market_state_class`
- `overlay_weight_hint`
- `microstructure_observation`
- `level_behavior_candidates`

## Required Microstructure Fields

- `liquidity_sweep_state`
- `absorption_state`
- `delta_bias_state`
- `imbalance_state`
- `liquidity_stability_state`
- `continuation_exhaustion_hint`

## Required Level Candidate Fields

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

## Bounds

- `source_mode` must be `LIVE`
- `overlay_weight_hint` must be `0.0 .. 0.25`
- `level_behavior_candidates` must be `1 .. 3`
- `observation_confidence` must be `0.0 .. 1.0`
- timestamps must satisfy `event_time <= created_time < fresh_until`

## Forbidden Semantics

This contract must not contain:

- BUY/SELL or entry/exit instructions
- execution/risk/governor/AI action semantics
- canonical support/resistance authority semantics
- direct MT5 mutation semantics

## Downstream Boundary

The semantic adapter remains mandatory and owns normalization into MT5-facing shadow packet format.
