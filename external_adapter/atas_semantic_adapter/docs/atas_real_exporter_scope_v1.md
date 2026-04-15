# ATAS Real Exporter Scope v1

## Purpose

This specification defines the first real ATAS-side exporter role that will eventually replace the temporary producer prototype.

The exporter exists to emit bounded ATAS market-behavior evidence into the producer-input workflow.

Phase 1E implementation note:

- first bounded one-shot executable foundation is now implemented under:
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/future_exporter/src/`

Phase 2 observation-binding note:

- first observation-binding plan/docs are now defined under:
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/docs/atas_observation_binding_scope_v1.md`
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/docs/atas_observation_to_producer_mapping_v1.md`
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/docs/atas_observation_source_points_v1.md`
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/docs/atas_binding_implementation_path_v1.md`
- observation binding remains producer-side evidence shaping only and does not bypass semantic adapter.

Phase 3 acquisition-boundary note:

- first real acquisition boundary/specification is now defined in:
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/docs/atas_real_observation_acquisition_boundary_v1.md`
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/docs/atas_real_observation_acquisition_path_v1.md`
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/docs/exporter_acquisition_integration_model_v1.md`
- placeholder scaffolding for future acquisition handoff is under:
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/future_exporter/acquisition/`
- Phase 3A now adds a bounded acquisition-hook input mode inside exporter:
  - `ACQUISITION_INPUT_FILE`
- no executable ATAS SDK/plugin acquisition runtime is added in this phase.

Phase 4 acquisition-source note:

- first bounded source-side acquisition mode is now implemented:
  - `ACQUISITION_SOURCE_FILE`
- source type currently supported:
  - `ATAS_EXPORT_FILE_DROP`
- acquisition-source payload path:
  - `future_exporter/runtime/acquisition_source/atas_observation_export.json`
- bounded acquisition handoff path:
  - `future_exporter/runtime/acquisition_input/acquisition_input_payload.json`
- no ATAS SDK/plugin runtime dependency is introduced by this mode.

Phase 4B readiness note:

- direct SDK/plugin hookup prerequisites are now explicitly inventoried:
  - `docs/atas_direct_hookup_prerequisites_v1.md`
- direct hookup architecture and first minimal path are documented:
  - `docs/atas_direct_hookup_architecture_v1.md`
  - `docs/atas_first_direct_hookup_path_v1.md`
- readiness conclusion is documented:
  - `docs/phase4b_direct_hookup_readiness_review_v1.md`
- current exporter implementation remains bounded file-drop source hookup, not direct SDK runtime hookup.

## Approved Boundary

The exporter is an evidence producer only.

It may:

- observe ATAS-side market behavior and microstructure context
- package producer-evidence payloads that follow `atas_producer_contract_v1.md`
- map acquisition-shaped input into observation abstraction, then producer evidence
- write producer-evidence JSON into:
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/runtime/producer_input/`

It may not:

- normalize to MT5 shadow packet schema directly
- write directly to `MQL5/Files/AI/atas_runtime_context.json`
- assign execution, risk, governor, or AI authority
- emit canonical support/resistance authority

## Why Exporter Is Evidence-Only

ATAS-side exporter output is pre-normalization observation evidence. It is not runtime truth and not execution truth.

Semantic boundaries are preserved as:

- ATAS exporter: evidence production only
- semantic adapter: normalize/sanitize/validate/bound/map
- MT5: shadow packet consumer only

## Why Semantic Adapter Remains Mandatory

The semantic adapter is the mandatory contract firewall that:

- validates required fields and source modes
- enforces freshness and symbol mapping policy
- enforces candidate cap (`<= 3`)
- enforces overlay cap (`<= 0.25`)
- rejects forbidden semantics
- writes only shadow-only output semantics for MT5 intake

Without adapter mediation, authority leakage and contract drift risk increase.

## Direct MT5 Write Is Forbidden

Real exporter implementation must not write:

- `MQL5/Files/AI/atas_runtime_context.json`
- `MQL5/Files/AI/atas_runtime_context_status.json`

These remain MT5-side shadow runtime surfaces and adapter-mediated surfaces.

## Authority Leakage Prohibition

Exporter payloads must never include:

- BUY/SELL intent
- entry/exit trigger semantics
- final support/resistance authority
- execution authority semantics
- risk sizing or guardrail action semantics
- governor action semantics
- AI actionability or authority semantics

If any such fields are present, payloads are invalid for this architecture.
