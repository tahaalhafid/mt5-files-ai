# HY-5 Utility Review Framework v1

## Purpose

Define a bounded, evidence-first utility review method after HY-4 shadow validation.

This framework evaluates utility only for the external Hybrid branch chain and does not change runtime authority.

## Authority And Surface Discipline

- `MQL5/Files/AI/atas_runtime_context.json` is treated as external shadow output only.
- `MQL5/Files/AI/atas_runtime_context_status.json` is treated as MT5-side status visibility surface.
- `future_exporter/runtime/*` and `runtime/adapter_status.json` are treated as branch/adapter observability surfaces.
- No utility conclusion may be interpreted as execution authority change.

## Review Dimensions

| Dimension | Evidence Reviewed | Positive Utility | Neutral Utility | Negative Utility |
|---|---|---|---|---|
| Semantic gain | HY-4 accepted-case outputs and ATAS semantic fields in fused/acquisition/producer payloads | Adds bounded context not present in Databento-only case and remains evidence-only | Adds little additional context but does not degrade clarity | Adds no actionable context and increases ambiguity |
| Noise reduction | Rejected-case blocking behavior and accepted payload boundedness | Reduces downstream noise via clear rejection and bounded candidate surfaces | No meaningful reduction but no additional noise introduced | Adds noisy or inconsistent semantic payloads |
| Conflict visibility | Fusion concordance/conflict fields and conflict-observable accepted case | Conflicts are explicit, bounded, and traceable without authority leakage | Conflict is present but hard to interpret operationally | Conflict is hidden or inconsistently reported |
| Replay usefulness | Example payload set and matrix reproducibility | Cases are reproducible and useful for audit/replay review | Replay is possible but incomplete | Replay cannot be repeated with consistent outcomes |
| Explainability | Trace IDs, rejection reasons, and source-role visibility in status/docs | Operators can explain why a packet was accepted/rejected and which branch contributed | Partial explanation only | Acceptance/rejection rationale is opaque |
| Added complexity | Number of branch surfaces and documented operational steps | Complexity is bounded and justified by measurable observability value | Complexity exists but value is marginal | Complexity materially exceeds evidenced value |
| Operational friction | Steps needed for bounded chain operation and review | Workflow is manageable for current phase and does not require hidden operators | Workflow is workable but burdensome | Workflow is brittle or high-friction for routine validation |
| Maintainability | Contract clarity, config/docs coherence, and role separation | Boundaries remain clear and docs are coherent across phases | Some inconsistencies but still manageable | Documentation drift or role confusion makes upkeep risky |
| Institutional robustness | Ability to retain governance boundaries under accepted/rejected cases | Databento-primary and ATAS-secondary rules remain stable and observable | Rules hold but monitoring is thin | Precedence/authority rules are easy to violate |
| ATAS enrichment justification | Comparison across Databento-only, concordant, conflict-observable, and rejected paths | ATAS provides bounded semantic/explainability utility without authority leakage | ATAS adds little beyond parity and can be parked | ATAS adds no utility and mostly increases complexity |

## Evidence Inputs Required

Minimum evidence set for a valid HY-5 review:

1. HY-4 matrix and execution review docs.
2. Accepted path artifacts for Databento-only, concordant, and conflict-observable scenarios.
3. Rejected path artifacts showing blocked propagation.
4. Current runtime status surfaces for fusion/exporter/adapter and MT5 shadow files.

## Decision Gate Outputs

HY-5 must produce explicit answers for:

- whether ATAS utility is currently demonstrated
- whether ATAS role should be `REQUIRED`, `OPTIONAL`, or `RESEARCH_ONLY`
- whether Hybrid complexity is currently justified
- whether to proceed, pause, or de-scope before live/runtime adoption phases
