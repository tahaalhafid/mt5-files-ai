# Observation Binding Placeholder (Phase 2)

This folder contains bounded scaffolding for real ATAS observation binding inputs.

Purpose:

- define structured observation input shapes for future exporter binding
- keep observation inputs bounded and evidence-oriented
- prepare for Phase 2A/2B implementation without adding SDK runtime code yet

Current contents:

- `examples/observation_binding_minimal_template.json`
- `examples/observation_binding_rich_template.json`

Boundary rules:

- observation input is not MT5 shadow output
- observation input is not execution authority
- no BUY/SELL, entry/exit, risk, governor, or AI semantics
- no canonical support/resistance authority semantics

Flow remains:

`ATAS observation input -> future exporter -> runtime/producer_input/atas_export_payload.json -> semantic adapter -> MQL5/Files/AI/atas_runtime_context.json`
