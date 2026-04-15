# ATAS Semantic Contract v1

## Contract Purpose

Define the bounded ATAS semantic-source envelope for HY-2 and lock what the ATAS secondary branch may and may not emit.

## ATAS Semantic Branch May Emit

- source metadata:
  - `source_packet_id`
  - `source_mode`
  - `source_symbol`
  - `execution_symbol`
  - `event_time`, `created_time`, `fresh_until`
  - `source_health`, `data_quality_state`
  - `packet_confidence`
  - `trace_id`
  - `auto_promote_to_primary` (must remain `false`)
- bounded semantic interpretation fields:
  - `semantic_behavior_tags[]`
  - `microstructure_interpretation`
    - `liquidity_sweep_state`
    - `absorption_state`
    - `delta_bias_state`
    - `imbalance_state`
    - `continuation_exhaustion_hint`
- bounded level-behavior evidence fields for later fusion:
  - `level_behavior_evidence[]` with bounded candidate count (`1..3`)
  - candidate fields include semantic/behavior descriptors and bounded freshness

## ATAS Semantic Branch Must Not Emit

- execution authority fields
- decision authority or direct trading action semantics
- BUY/SELL, entry/exit trigger semantics
- risk/governor/AI authority semantics
- canonical support/resistance authority
- direct MT5 shadow packet fields
- direct MT5 write semantics
- unbounded raw market dumps

## Branch Separation In Hybrid

- Databento branch carries primary market-state substrate fields.
- ATAS semantic branch carries secondary semantic enrichment/parity evidence.
- Fusion stage (later HY-3) combines branch outputs externally under precedence and conflict policy.

## Downstream Invariant

Any path to MT5 must still pass semantic adapter normalization and remain `SHADOW_ONLY`.

