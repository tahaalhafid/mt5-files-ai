# ATAS Producer Contract v1

## Purpose

This contract defines the ATAS-facing producer evidence payload that is written to a file and consumed by the external semantic adapter.

It is an evidence contract only. It is not an execution, risk, governor, or AI authority contract.

## Producer Output Surface

- Producer writes JSON evidence files for adapter intake.
- Recommended staged ingress location:
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/runtime/producer_input/`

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

## Required Level Evidence Fields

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

## Freshness Expectations

- `event_time` and `created_time` must represent recent production time.
- `fresh_until` must be in the near future when the adapter validates the packet.
- Producer should emit UTC timestamps in ISO-8601 format (`yyyy-MM-ddTHH:mm:ssZ`) for consistency.

## Symbol Mapping Expectations

- Producer must provide both `source_symbol` and `execution_symbol`.
- Symbol pair must match adapter symbol-map policy.
- Symbol mismatch causes adapter rejection.

## Bounded Expectations

- Level candidate cap expectation: maximum 3 candidates.
- Overlay weight expectation: `overlay_weight_hint <= 0.25`.

## Forbidden Semantics

Producer payload must not contain:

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

Presence of forbidden semantics causes adapter rejection.

## Boundary Separation

- **Producer evidence**:
  - ATAS-side observation payload, pre-normalization.
- **Adapter normalized shadow packet**:
  - bounded and validated output written to `MQL5/Files/AI/atas_runtime_context.json`.
- **MT5 runtime consumption**:
  - shadow-only and non-authoritative; no live authority escalation.
