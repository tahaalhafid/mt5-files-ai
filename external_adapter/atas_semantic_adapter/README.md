# ATAS Semantic Adapter (Phase 1A Foundation)

This folder contains the external adapter foundation for shadow-only ATAS runtime context export into MT5.

Final adapter path:

`MQL5/Files/AI/external_adapter/atas_semantic_adapter/`

Pipeline:

`ATAS producer evidence -> semantic adapter -> MQL5/Files/AI/atas_runtime_context.json`

Producer ingress location (Phase 1B-A):

`MQL5/Files/AI/external_adapter/atas_semantic_adapter/runtime/producer_input/`

This foundation is intentionally bounded:

- Shadow-only output (`consumption_mode = SHADOW_ONLY`)
- No execution authority
- No risk authority
- No governor authority
- No AI authority
- No canonical support/resistance authority

The adapter runs in one-shot mode and does not host servers or background services in Phase 1A.

Governance note:

- This adapter is external utility logic, not MT5 runtime authority.
- MT5 remains consumer-only for shadow packets.
- This path is included in governed backup scope.

## Folder Layout

- `src/` C#/.NET console implementation
  - `Models/` input/output/status contract models
  - `Validation/` schema/rule enforcement and rejection taxonomy
  - `Mapping/` producer-evidence to MT5-shadow mapping
  - `IO/` path resolution, JSON load, atomic output writes
- `docs/` contracts, mapping, runbook
- `config/` example adapter and symbol-map config
- `examples/` valid/rejected producer payload examples
- `runtime/` adapter-local status output
  - `runtime/producer_input/` staged producer evidence ingress

## One-Shot Run Example

From `MQL5/Files/AI/external_adapter/atas_semantic_adapter/src`:

```powershell
dotnet run --project AtasSemanticAdapter.csproj -- --input ..\examples\atas_producer_evidence_valid.json --config ..\config\adapter_config.example.json --symbol-map ..\config\symbol_map.example.json
```

Producer-input staged mode:

```powershell
dotnet run --project AtasSemanticAdapter.csproj -- --input-mode PRODUCER_INPUT_FILE --producer-file producer_evidence.json --config ..\config\adapter_config.example.json --symbol-map ..\config\symbol_map.example.json
```

Producer contract references:

- `docs/atas_producer_contract_v1.md`
- `docs/file_based_producer_workflow_v1.md`
- `docs/atas_export_method_v1.md`
- `docs/producer_file_staging_rules_v1.md`
- `docs/atas_operator_workflow_v1.md`
- `docs/atas_producer_prototype_v1.md`
- `docs/atas_real_exporter_scope_v1.md`
- `docs/atas_real_exporter_field_mapping_v1.md`
- `docs/atas_real_exporter_trigger_policy_v1.md`
- `docs/atas_real_exporter_atomic_write_rules_v1.md`
- `docs/atas_observation_binding_scope_v1.md`
- `docs/atas_observation_to_producer_mapping_v1.md`
- `docs/atas_observation_source_points_v1.md`
- `docs/atas_binding_implementation_path_v1.md`

Exit codes:

- `0` accepted shadow packet written
- `2` rejected (status written, no shadow packet update)
- `1` runtime error

See `docs/operational_runbook_v1.md` for details.

Phase 1B-B export boundary:

- ATAS-side method is file-based export only.
- No webhook, no direct MT5 write, and no background daemon are used in this phase.

Phase 1C producer prototype:

- Producer prototype project path:
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/producer_prototype/`
- Prototype emits producer evidence only into:
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/runtime/producer_input/atas_export_payload.json`
- Adapter remains the only normalization/validation/mapping boundary.

Phase 1E real-exporter foundation:

- Future exporter implementation path:
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/future_exporter/`
- Bounded one-shot real exporter is implemented under:
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/future_exporter/src/`
- Future exporter output target (producer side) remains:
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/runtime/producer_input/`
- Semantic adapter remains the only boundary allowed to normalize/map into:
  - `MQL5/Files/AI/atas_runtime_context.json`

Phase 2 observation-binding planning:

- Observation-binding scaffolding path:
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/future_exporter/observation_binding/`
- Observation binding is the next source upgrade for real exporter inputs.
- Producer prototype remains temporary generator logic.
- Real exporter + observation binding must still route through semantic adapter before MT5 shadow consumption.
