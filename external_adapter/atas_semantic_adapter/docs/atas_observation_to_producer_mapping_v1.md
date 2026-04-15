# ATAS Observation To Producer Mapping v1

## Purpose

This document maps first-pass ATAS observation concepts into the producer evidence contract used by the real exporter.

Mapping is evidence-only and bounded.

## Observation -> Producer Field Mapping

| ATAS observation concept | Producer target field(s) | Bounded rule |
|---|---|---|
| Observation event time | `event_time` | UTC ISO-8601 required |
| Observation creation time | `created_time` | UTC ISO-8601 required |
| Observation validity horizon | `fresh_until` | must be later than `created_time` |
| Source platform mode | `source_mode` | must remain `LIVE` for live path |
| Source symbol | `source_symbol` | must pair with execution symbol |
| Execution symbol mapping target | `execution_symbol` | symbol-pair must be mappable by adapter |
| Session context | `session_context` | bounded categorical values |
| Quality classification | `data_quality_state` | bounded category, no free-form confidence narrative |
| Confidence estimate | `packet_confidence` | bounded in `[0.0, 1.0]` |
| Stability horizon | `signal_stability_window_sec` | bounded integer window |
| Sweep cue | `microstructure.liquidity_sweep_state` | categorical state |
| Absorption cue | `microstructure.absorption_state` | categorical state |
| Delta bias cue | `microstructure.delta_bias_state` | categorical state |
| Imbalance cue | `microstructure.imbalance_state` | categorical state |
| Liquidity stability cue | `microstructure.liquidity_stability_state` | categorical state |
| Continuation/exhaustion cue | `microstructure.continuation_exhaustion_hint` | categorical state |
| Level behavior observation(s) | `level_candidates[]` | max 3 candidates |
| Level side behavior | `level_candidates[].level_side_candidate` | candidate-level evidence only |
| Level class and origin | `level_candidates[].level_class`, `level_candidates[].level_origin` | descriptive evidence only |
| Level freshness | `level_candidates[].fresh_until` | candidate freshness must be bounded |

## Evidence-Only Preservation Rules

- Level observations remain behavior evidence candidates only.
- No final support/resistance authority field is allowed.
- No tradability or decision authority field is allowed.
- No execution path controls are allowed.

## Must Remain Absent

The bound observation mapping must not emit:

- BUY/SELL intent
- entry/exit triggers
- final support/final resistance authority
- execution authority/risk sizing/governor/AI semantics
- MT5 shadow-only adapter fields (for example `consumption_mode`)

Those remain outside exporter observation mapping scope.
