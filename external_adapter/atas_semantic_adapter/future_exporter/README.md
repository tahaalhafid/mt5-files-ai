# ATAS Real Exporter (Phase 1E Foundation)

This folder contains the first minimal executable ATAS-side exporter foundation.

Role boundary:

- real exporter: producer-evidence writer only
- semantic adapter: normalize/validate/map boundary
- MT5: shadow consumer only

Phase 3 acquisition boundary note:

- current `OBSERVATION_INPUT_FILE` is a transitional file-fed entry mode.
- `ACQUISITION_INPUT_FILE` is now the first bounded acquisition-hook mode.
- next source upgrade is a bounded ATAS acquisition layer placeholder under:
  - `future_exporter/acquisition/`
- acquisition remains evidence-only and feeds exporter observation abstraction.
- exporter still serializes producer evidence only.

Phase 4 acquisition source note:

- first bounded source-side acquisition mode is now implemented:
  - `ACQUISITION_SOURCE_FILE`
- this mode reads ATAS-origin acquisition-shaped payloads from:
  - `future_exporter/runtime/acquisition_source/`
- source data is validated, handed off into `runtime/acquisition_input/`, mapped to observation abstraction, then serialized to producer evidence.
- no ATAS SDK/plugin runtime is used in this phase; source acquisition is file-drop only.

Phase 4B direct-hookup readiness note:

- direct ATAS SDK/plugin hookup remains not implemented.
- prerequisites and hookup architecture are now formalized in:
  - `../docs/atas_direct_hookup_prerequisites_v1.md`
  - `../docs/atas_direct_hookup_architecture_v1.md`
  - `../docs/atas_first_direct_hookup_path_v1.md`
  - `../docs/phase4b_direct_hookup_readiness_review_v1.md`
- readiness example config:
  - `config/atas_direct_hookup_readiness.example.json`
- file-drop acquisition remains the current implemented source path.

Phase G prerequisite-gap closure note:

- direct runtime hookup remains blocked pending missing external prerequisites.
- prerequisite gap-closure artifacts are now documented in:
  - `../docs/atas_prerequisite_gap_register_v1.md`
  - `../docs/atas_external_artifact_intake_checklist_v1.md`
  - `../docs/atas_direct_hookup_start_conditions_v1.md`
  - `../docs/atas_direct_hookup_admission_review_template_v1.md`
- prerequisite-check example config:
  - `config/atas_direct_hookup_prerequisites_check.example.json`
- semantic adapter remains mandatory and MT5 remains shadow consumer only.

Phase DX-0 bounded compatibility note:

- ATAS direct runtime hookup remains dependency-blocked.
- dxFeed direct path is under bounded compatibility evaluation only.
- dxFeed spike artifacts:
  - `../docs/dxfeed_compatibility_spike_v1.md`
  - `../docs/dxfeed_prerequisites_inventory_v1.md`
  - `../docs/dxfeed_sidecar_architecture_v1.md`
  - `../docs/dxfeed_first_spike_checklist_v1.md`
  - `config/dxfeed_spike_readiness.example.json`
- current implemented source path remains file-drop boundary (`ACQUISITION_SOURCE_FILE`).

HY-0 hybrid contract-lock note:

- Hybrid architecture is now formally adopted at contract level.
- Databento is primary data substrate.
- ATAS is semantic enrichment/parity secondary branch.
- Fusion remains external to MT5.
- semantic adapter remains mandatory.
- MT5 remains shadow consumer-only.
- current state is still pre-runtime Hybrid implementation (documentation/scaffolding only).
- Hybrid contract artifacts:
  - `../docs/hybrid_source_architecture_v1.md`
  - `../docs/hybrid_source_precedence_v1.md`
  - `../docs/hybrid_conflict_policy_v1.md`
  - `../docs/hybrid_phase_roadmap_v1.md`
  - `../docs/hybrid_contract_lock_review_v1.md`
  - `config/hybrid_source_fusion.example.json`

HY-1 Databento source branch note:

- HY-1 introduces bounded Databento source branch scaffolding.
- Databento remains primary branch in Hybrid model.
- ATAS runtime branch is not implemented in HY-1.
- Fusion runtime is not implemented in HY-1.
- Databento branch writes to:
  - `runtime/databento_source/`
- Databento branch does not write directly to:
  - `runtime/producer_input/`
  - `MQL5/Files/AI/atas_runtime_context.json`
- HY-1 artifacts:
  - `../docs/databento_source_branch_v1.md`
  - `../docs/databento_source_contract_v1.md`
  - `../docs/hy1_databento_source_review_v1.md`
  - `config/databento_source_runtime.example.json`

HY-2 ATAS semantic branch note:

- HY-2 introduces bounded ATAS semantic branch scaffolding.
- ATAS remains secondary semantic/parity branch in Hybrid model.
- Databento remains primary branch and was structured in HY-1.
- Fusion runtime is not implemented in HY-2.
- ATAS semantic branch writes to:
  - `runtime/atas_source/`
- ATAS semantic branch does not write directly to:
  - `runtime/producer_input/`
  - `MQL5/Files/AI/atas_runtime_context.json`
- HY-2 artifacts:
  - `../docs/atas_semantic_branch_v1.md`
  - `../docs/atas_semantic_contract_v1.md`
  - `../docs/hy2_atas_semantic_review_v1.md`
  - `config/atas_semantic_runtime.example.json`

HY-3 Fusion layer note:

- HY-3 introduces bounded external fusion processing.
- Fusion reads:
  - `runtime/databento_source/databento_source_packet.json`
  - `runtime/atas_source/atas_semantic_packet.json`
- Fusion writes:
  - `runtime/acquisition_input/acquisition_input_payload.json`
  - `runtime/fusion/fusion_status.json`
- Databento remains primary branch.
- ATAS remains secondary semantic/parity branch.
- Fusion does not write directly to:
  - `runtime/producer_input/`
  - `MQL5/Files/AI/atas_runtime_context.json`
- HY-3 artifacts:
  - `../docs/fusion_layer_v1.md`
  - `../docs/fusion_contract_v1.md`
  - `../docs/hy3_fusion_review_v1.md`
  - `config/fusion_runtime.example.json`

HY-4 end-to-end shadow validation note:

- HY-4 executed bounded file-based end-to-end chain validation.
- validated chain:
  - branch packets -> fusion -> acquisition_input -> exporter acquisition mode -> producer_input -> semantic adapter -> MT5 shadow output
- accepted path set executed:
  - Databento-only
  - Databento+ATAS concordant
  - Databento+ATAS conflict-observable
- rejected path set executed:
  - ATAS-only
  - symbol mismatch
  - stale primary
  - forbidden semantics
  - missing metadata
- HY-4 artifacts:
  - `../docs/hy4_shadow_validation_matrix_v1.md`
  - `../docs/hy4_end_to_end_shadow_validation_review_v1.md`

HY-5 utility review note:

- HY-5 is review/evaluation only; no new runtime authority or source integrations are introduced.
- HY-5 evaluates utility of ATAS semantic enrichment over Databento-only baseline using bounded HY-4 evidence.
- HY-5 outcome: keep Databento as primary branch and keep ATAS as optional semantic enrichment/parity branch (not required for primary admission).
- HY-5 artifacts:
  - `../docs/hy5_utility_review_framework_v1.md`
  - `../docs/hy5_utility_evidence_comparison_v1.md`
  - `../docs/hy5_utility_decision_memo_v1.md`
  - `../docs/hy5_utility_review_final_v1.md`

HY-5B temporary operating-mode note:

- Databento branch artifacts are preserved but currently deferred/inactive for operation.
- ATAS is the only active external source branch in this temporary bounded mode.
- the bounded operating path uses `ACQUISITION_SOURCE_FILE` and does not require active fusion/databento admission.
- semantic adapter remains mandatory.
- MT5 remains shadow consumer only.
- no authority semantics or live influence behavior changed.
- HY-5B review artifact:
  - `../docs/hy5b_atas_single_source_mode_review_v1.md`

The exporter writes producer evidence JSON into:

- `MQL5/Files/AI/external_adapter/atas_semantic_adapter/runtime/producer_input/atas_export_payload.json`

It does not write directly to:

- `MQL5/Files/AI/atas_runtime_context.json`

## Source Layout

- `src/` executable one-shot exporter utility (`AtasRealExporter.csproj`)
  - `Models/` config, status, and producer packet models
  - `Generation/` bounded minimal/rich profile packet construction
  - `Validation/` bounded contract and forbidden-semantics validation
  - `IO/` path resolution, JSON read, atomic write
- `config/` runtime config example
- `examples/` producer-evidence templates
- `runtime/` exporter observability status (`exporter_status.json`)
- `acquisition/` Phase 3 placeholder scaffolding for future real ATAS observation acquisition (non-executable in this phase)
- `runtime/acquisition_source/` bounded source-side file-drop staging for `ACQUISITION_SOURCE_FILE` mode
- `runtime/fusion/` bounded fusion status/staging surfaces

## Build

From:

- `MQL5/Files/AI/external_adapter/atas_semantic_adapter/future_exporter/src/`

```powershell
dotnet build AtasRealExporter.csproj
```

## Run (One-Shot)

```powershell
dotnet run --project AtasRealExporter.csproj -- --input-mode PROFILE_GENERATION --profile minimal --symbol XAUUSD --execution-symbol XAUUSD --freshness-seconds 180 --config ..\config\atas_exporter_runtime_config.example.json
```

Optional rich profile:

```powershell
dotnet run --project AtasRealExporter.csproj -- --input-mode PROFILE_GENERATION --profile rich --symbol XAUUSD --execution-symbol XAUUSD --freshness-seconds 180 --config ..\config\atas_exporter_runtime_config.example.json
```

Observation-input mode (first real binding path):

```powershell
dotnet run --project AtasRealExporter.csproj -- --input-mode OBSERVATION_INPUT_FILE --observation-input ..\examples\observation_input_minimal_valid.json --config ..\config\atas_exporter_runtime_config.example.json
```

Observation-input rich case:

```powershell
dotnet run --project AtasRealExporter.csproj -- --input-mode OBSERVATION_INPUT_FILE --observation-input ..\examples\observation_input_accept_rich.json --config ..\config\atas_exporter_runtime_config.example.json
```

Acquisition-input mode (first bounded acquisition-hook path):

```powershell
dotnet run --project AtasRealExporter.csproj -- --input-mode ACQUISITION_INPUT_FILE --acquisition-input ..\runtime\acquisition_input\acquisition_input_payload.json --config ..\config\atas_exporter_runtime_config.example.json
```

Acquisition-source mode (first bounded ATAS-origin source path):

```powershell
dotnet run --project AtasRealExporter.csproj -- --input-mode ACQUISITION_SOURCE_FILE --acquisition-source-type ATAS_EXPORT_FILE_DROP --acquisition-source-input ..\runtime\acquisition_source\atas_observation_export.json --acquisition-input ..\runtime\acquisition_input\acquisition_input_payload.json --config ..\config\atas_exporter_runtime_config.example.json
```

Fusion mode (HY-3 bounded branch merge):

```powershell
dotnet run --project AtasRealExporter.csproj -- --input-mode FUSION_RUNTIME_BRANCH --fusion-config ..\config\fusion_runtime.example.json --config ..\config\atas_exporter_runtime_config.example.json
```

HY-4 end-to-end accepted-path sequence:

```powershell
dotnet run --project AtasRealExporter.csproj -- --input-mode FUSION_RUNTIME_BRANCH --fusion-config ..\config\fusion_runtime.example.json --config ..\config\atas_exporter_runtime_config.example.json
dotnet run --project AtasRealExporter.csproj -- --input-mode ACQUISITION_INPUT_FILE --acquisition-input ..\runtime\acquisition_input\acquisition_input_payload.json --output-file atas_export_payload.json --config ..\config\atas_exporter_runtime_config.example.json
```

Then run semantic adapter:

```powershell
dotnet run --project AtasSemanticAdapter.csproj -- --input-mode PRODUCER_INPUT_FILE --producer-file atas_export_payload.json --config ..\config\adapter_config.example.json --symbol-map ..\config\symbol_map.example.json
```

Phase 3B validated acquisition-path cases:

- accepted minimal and rich acquisition inputs
- rejected stale / forbidden semantics / required metadata missing / candidate count invalid
- rejected mode-invalid
- adapter-side symbol-mismatch rejection for syntactically valid exporter output

Phase 3 acquisition placeholders (templates only):

- `acquisition/examples/acquisition_input_minimal_template.json`
- `acquisition/examples/acquisition_input_rich_template.json`

## Guarantees in This Phase

- producer evidence only
- `source_mode = LIVE`
- `replay_flag = false`
- candidate count bounded (`<= 3`)
- overlay weight bounded (`<= 0.25`)
- atomic single-file write behavior
- no webhook/daemon/watcher
- no execution/risk/governor/AI authority semantics
- no canonical support/resistance authority
- observation-input mode maps bounded observation fields into producer evidence only
- acquisition-input mode maps bounded acquisition fields into observation abstraction first, then producer evidence
- acquisition-source mode reads ATAS-origin file-drop payloads through acquisition source abstraction before observation mapping
- fusion mode reads Databento/ATAS branch artifacts and writes one bounded acquisition-input packet only
- observation-input mode remains transitional support/test path
- profile generation remains bounded fallback only (`PROFILE_GENERATION`)

## Acceptance And Rejection Expectations

Accepted-path expectations:

- exporter returns `EXPORTER_WRITE_SUCCESS`
- exporter status shows `write_status = WRITTEN`
- producer output file updates under `runtime/producer_input/`
- semantic adapter accepts as `ACCEPTED_SHADOW_ONLY`
- MT5 shadow output remains `consumption_mode = SHADOW_ONLY`

Rejected-path expectations:

- invalid mode => exporter rejects (`INPUT_MODE_INVALID`)
- forbidden semantics in observation input => exporter rejects
- missing/invalid required metadata => exporter rejects
- too many level candidates (`>3`) => exporter rejects
- stale payload may pass exporter shape checks but adapter rejects as stale/expired
- invalid symbol mapping may pass exporter shape checks but adapter rejects (`SYMBOL_MISMATCH`)

Acquisition-path validation references:

- `../docs/acquisition_path_acceptance_matrix_v1.md`
- `../docs/acquisition_path_readiness_review_v1.md`

See formal matrix:

- `../docs/observation_binding_acceptance_matrix_v1.md`

See exporter specification docs:

- `../docs/atas_real_exporter_scope_v1.md`
- `../docs/atas_real_exporter_field_mapping_v1.md`
- `../docs/atas_real_exporter_trigger_policy_v1.md`
- `../docs/atas_real_exporter_atomic_write_rules_v1.md`
- `../docs/atas_observation_binding_scope_v1.md`
- `../docs/atas_observation_to_producer_mapping_v1.md`
- `../docs/atas_real_observation_acquisition_boundary_v1.md`
- `../docs/atas_real_observation_acquisition_path_v1.md`
- `../docs/exporter_acquisition_integration_model_v1.md`
