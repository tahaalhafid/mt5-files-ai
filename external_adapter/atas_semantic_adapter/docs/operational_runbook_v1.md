# Operational Runbook v1

## Mode

Phase 1A supports one-shot adapter execution only.

## Prerequisites

- .NET 8 SDK installed
- valid producer evidence JSON
- adapter config JSON
- symbol map JSON

## Command

Run from `MQL5/Files/AI/external_adapter/atas_semantic_adapter/src`:

```powershell
dotnet build AtasSemanticAdapter.csproj
```

Optional producer prototype pre-step (from `producer_prototype/src`):

```powershell
dotnet build AtasProducerPrototype.csproj
dotnet run --project AtasProducerPrototype.csproj -- --profile minimal --symbol XAUUSD --execution-symbol XAUUSD --freshness-seconds 180 --config ..\config\producer_prototype_config.example.json
```

Optional real-exporter pre-step (from `future_exporter/src`):

```powershell
dotnet build AtasRealExporter.csproj
dotnet run --project AtasRealExporter.csproj -- --input-mode PROFILE_GENERATION --profile minimal --symbol XAUUSD --execution-symbol XAUUSD --freshness-seconds 180 --config ..\config\atas_exporter_runtime_config.example.json
```

Observation-input path (Phase 2A bounded real binding input):

```powershell
dotnet run --project AtasRealExporter.csproj -- --input-mode OBSERVATION_INPUT_FILE --observation-input ..\examples\observation_input_minimal_valid.json --config ..\config\atas_exporter_runtime_config.example.json
```

Observation-binding rich acceptance case:

```powershell
dotnet run --project AtasRealExporter.csproj -- --input-mode OBSERVATION_INPUT_FILE --observation-input ..\examples\observation_input_accept_rich.json --config ..\config\atas_exporter_runtime_config.example.json
```

Acquisition-hook path (Phase 3A bounded one-shot):

```powershell
dotnet run --project AtasRealExporter.csproj -- --input-mode ACQUISITION_INPUT_FILE --acquisition-input ..\runtime\acquisition_input\acquisition_input_payload.json --config ..\config\atas_exporter_runtime_config.example.json
```

Acquisition-source path (Phase 4 bounded ATAS-origin file-drop):

```powershell
dotnet run --project AtasRealExporter.csproj -- --input-mode ACQUISITION_SOURCE_FILE --acquisition-source-type ATAS_EXPORT_FILE_DROP --acquisition-source-input ..\runtime\acquisition_source\atas_observation_export.json --acquisition-input ..\runtime\acquisition_input\acquisition_input_payload.json --config ..\config\atas_exporter_runtime_config.example.json
```

Fusion path (HY-3 bounded branch merge):

```powershell
dotnet run --project AtasRealExporter.csproj -- --input-mode FUSION_RUNTIME_BRANCH --fusion-config ..\config\fusion_runtime.example.json --config ..\config\atas_exporter_runtime_config.example.json
```

HY-4 end-to-end accepted-path continuation:

```powershell
dotnet run --project AtasRealExporter.csproj -- --input-mode ACQUISITION_INPUT_FILE --acquisition-input ..\runtime\acquisition_input\acquisition_input_payload.json --output-file atas_export_payload.json --config ..\config\atas_exporter_runtime_config.example.json
```

Then run semantic adapter (from `MQL5/Files/AI/external_adapter/atas_semantic_adapter/src`):

```powershell
dotnet run --project AtasSemanticAdapter.csproj -- --input-mode PRODUCER_INPUT_FILE --producer-file atas_export_payload.json --config ..\config\adapter_config.example.json --symbol-map ..\config\symbol_map.example.json
```

Acquisition rejected-path examples:

```powershell
dotnet run --project AtasRealExporter.csproj -- --input-mode ACQUISITION_INPUT_FILE --acquisition-input ..\acquisition\examples\acquisition_input_reject_stale.json --config ..\config\atas_exporter_runtime_config.example.json
dotnet run --project AtasRealExporter.csproj -- --input-mode ACQUISITION_INPUT_FILE --acquisition-input ..\acquisition\examples\acquisition_input_reject_forbidden_semantics.json --config ..\config\atas_exporter_runtime_config.example.json
dotnet run --project AtasRealExporter.csproj -- --input-mode ACQUISITION_INPUT_FILE --acquisition-input ..\acquisition\examples\acquisition_input_reject_required_metadata_missing.json --config ..\config\atas_exporter_runtime_config.example.json
dotnet run --project AtasRealExporter.csproj -- --input-mode ACQUISITION_INPUT_FILE --acquisition-input ..\acquisition\examples\acquisition_input_reject_candidate_count_invalid.json --config ..\config\atas_exporter_runtime_config.example.json
dotnet run --project AtasRealExporter.csproj -- --input-mode INVALID_MODE --acquisition-input ..\acquisition\examples\acquisition_input_accept_minimal.json --config ..\config\atas_exporter_runtime_config.example.json
```

Observation-binding rejected cases (examples):

```powershell
dotnet run --project AtasRealExporter.csproj -- --input-mode OBSERVATION_INPUT_FILE --observation-input ..\examples\observation_input_reject_forbidden_semantics.json --config ..\config\atas_exporter_runtime_config.example.json
dotnet run --project AtasRealExporter.csproj -- --input-mode OBSERVATION_INPUT_FILE --observation-input ..\examples\observation_input_reject_required_metadata_missing.json --config ..\config\atas_exporter_runtime_config.example.json
dotnet run --project AtasRealExporter.csproj -- --input-mode INVALID_MODE --observation-input ..\examples\observation_input_reject_mode_invalid.json --config ..\config\atas_exporter_runtime_config.example.json
```

Then run one-shot:

```powershell
dotnet run --project AtasSemanticAdapter.csproj -- --input ..\examples\atas_producer_evidence_valid.json --config ..\config\adapter_config.example.json --symbol-map ..\config\symbol_map.example.json
```

ATAS export payload direct-file example:

```powershell
dotnet run --project AtasSemanticAdapter.csproj -- --input ..\examples\atas_export_payload_minimal_valid.json --config ..\config\adapter_config.example.json --symbol-map ..\config\symbol_map.example.json
```

Or run staged producer-input mode:

```powershell
dotnet run --project AtasSemanticAdapter.csproj -- --input-mode PRODUCER_INPUT_FILE --producer-file atas_export_payload.json --config ..\config\adapter_config.example.json --symbol-map ..\config\symbol_map.example.json
```

Input selection rule:

- use `--input` (or `-i`) for direct file mode
- or use `--input-mode PRODUCER_INPUT_FILE` with optional `--producer-file`

Optional arguments:

- `--config` (or `-c`) default `..\config\adapter_config.example.json`
- `--symbol-map` (or `-m`) default `..\config\symbol_map.example.json`
- `--input-mode` supports `DIRECT_FILE` or `PRODUCER_INPUT_FILE`
- `--producer-file` file name expected under `..\runtime\producer_input\`

## Output Behavior

When accepted:

- MT5 shadow packet is atomically written to configured `mt5_output_path`
- adapter status is written to configured `status_output_path`
- default MT5 output target is `MQL5/Files/AI/atas_runtime_context.json`
- default staged producer ingress path is `MQL5/Files/AI/external_adapter/atas_semantic_adapter/runtime/producer_input/`

When rejected:

- MT5 shadow packet is not updated
- adapter status is still written with rejection reason

Phase 2B rejection guidance:

- stale inputs are rejected by adapter freshness gates
- forbidden semantics are rejected by exporter validation
- symbol mapping failures are rejected by adapter (`SYMBOL_MISMATCH`)
- invalid input mode is rejected by exporter mode gate
- missing required metadata is rejected by exporter observation validation

## Adapter Status Inspection

Check:

- `MQL5/Files/AI/external_adapter/atas_semantic_adapter/runtime/adapter_status.json`

Key fields include:

- last run timestamp
- input/output paths
- packet id
- acceptance/rejection
- symbol/quality/freshness details
- candidate count
- shadow write flag
- trace id

## No Live Influence Guarantee

This adapter does not emit live decision semantics and cannot directly alter MT5 execution/risk/governor behavior. It exports bounded shadow evidence only.

Phase 1B-B scope note:

- ATAS export method is file-based only in this phase.
- No webhook/server and no background daemon are part of this workflow.

Phase 1D cross-reference note:

- `producer_prototype/` remains a temporary stand-in producer.
- `future_exporter/` now includes the first bounded executable real-exporter foundation (one-shot, file-based).
- real exporter now supports bounded modes:
  - `PROFILE_GENERATION`
  - `OBSERVATION_INPUT_FILE`
  - `ACQUISITION_INPUT_FILE`
  - `ACQUISITION_SOURCE_FILE`
- Both producer paths must write producer evidence into:
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/runtime/producer_input/`
- Only the semantic adapter may write normalized shadow packets to:
  - `MQL5/Files/AI/atas_runtime_context.json`

Phase 2 cross-reference note:

- next source upgrade is bounded ATAS observation binding input for the real exporter
- observation-binding scaffolding is under:
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/future_exporter/observation_binding/`
- observation binding does not change semantic adapter ownership of normalization
- MT5 remains shadow consumer only
- SHADOW_ONLY remains mandatory for accepted shadow output

Phase 3 cross-reference note:

- file-fed observation-input mode remains transitional.
- acquisition-input file mode is now the first bounded acquisition hook path.
- next bounded source upgrade is the acquisition boundary and placeholder scaffolding under:
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/future_exporter/acquisition/`
- acquisition layer remains evidence-only and must feed exporter observation abstraction.
- exporter remains producer serializer only across all three bounded modes.
- semantic adapter remains mandatory normalization boundary before MT5 shadow output.
- no direct ATAS-side write to `MQL5/Files/AI/atas_runtime_context.json` is allowed.

Phase 4 cross-reference note:

- first bounded ATAS-origin source mode is file-drop only:
  - `ACQUISITION_SOURCE_FILE`
- source staging path:
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/future_exporter/runtime/acquisition_source/`
- acquisition source handoff is still bounded through:
  - `future_exporter/runtime/acquisition_input/acquisition_input_payload.json`
- no ATAS SDK/plugin runtime dependency is introduced in this phase.

Phase 4B cross-reference note:

- direct ATAS SDK/plugin runtime hookup remains not implemented.
- prerequisite inventory and direct hookup plan are documented in:
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/docs/atas_direct_hookup_prerequisites_v1.md`
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/docs/atas_direct_hookup_architecture_v1.md`
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/docs/atas_first_direct_hookup_path_v1.md`
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/docs/phase4b_direct_hookup_readiness_review_v1.md`
- current operational source mode remains file-drop acquisition (`ACQUISITION_SOURCE_FILE`).

Phase G cross-reference note:

- active next step is prerequisite gap closure for truthful direct runtime hookup.
- prerequisite gap and intake/start/admission artifacts:
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/docs/atas_prerequisite_gap_register_v1.md`
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/docs/atas_external_artifact_intake_checklist_v1.md`
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/docs/atas_direct_hookup_start_conditions_v1.md`
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/docs/atas_direct_hookup_admission_review_template_v1.md`
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/future_exporter/config/atas_direct_hookup_prerequisites_check.example.json`
- direct runtime hookup remains blocked until start conditions are satisfied.
- semantic adapter remains mandatory normalization boundary.
- MT5 remains shadow consumer only.

Phase DX-0 cross-reference note:

- dxFeed direct path is now under bounded compatibility evaluation only.
- dxFeed spike docs/config:
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/docs/dxfeed_compatibility_spike_v1.md`
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/docs/dxfeed_prerequisites_inventory_v1.md`
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/docs/dxfeed_sidecar_architecture_v1.md`
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/docs/dxfeed_first_spike_checklist_v1.md`
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/future_exporter/config/dxfeed_spike_readiness.example.json`
- current implemented path remains file-drop source boundary.
- semantic adapter remains mandatory normalization firewall.
- MT5 remains shadow consumer only.

HY-0 cross-reference note:

- Hybrid architecture is now adopted at contract level.
- Databento = primary data substrate.
- ATAS = semantic secondary/parity branch.
- Fusion remains external to MT5.
- semantic adapter remains mandatory normalization firewall.
- MT5 remains shadow consumer only.
- current Hybrid state is pre-runtime implementation (contract lock/scaffolding only).
- Hybrid references:
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/docs/hybrid_source_architecture_v1.md`
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/docs/hybrid_source_precedence_v1.md`
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/docs/hybrid_conflict_policy_v1.md`
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/docs/hybrid_phase_roadmap_v1.md`
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/docs/hybrid_contract_lock_review_v1.md`
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/future_exporter/config/hybrid_source_fusion.example.json`

HY-1 cross-reference note:

- HY-1 is Databento Source Branch scaffolding phase.
- Databento branch is primary in Hybrid contract model.
- ATAS runtime branch remains unimplemented in HY-1.
- Fusion runtime remains unimplemented in HY-1.
- Databento branch artifacts:
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/docs/databento_source_branch_v1.md`
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/docs/databento_source_contract_v1.md`
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/docs/hy1_databento_source_review_v1.md`
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/future_exporter/config/databento_source_runtime.example.json`
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/future_exporter/runtime/databento_source/`
- semantic adapter remains mandatory for any downstream MT5 path.
- MT5 remains shadow consumer only.

HY-2 cross-reference note:

- HY-2 is ATAS Semantic Branch scaffolding phase.
- ATAS branch is secondary semantic/parity branch in Hybrid model.
- Databento branch remains primary and unchanged in HY-2.
- Fusion runtime remains unimplemented in HY-2.
- ATAS semantic branch artifacts:
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/docs/atas_semantic_branch_v1.md`
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/docs/atas_semantic_contract_v1.md`
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/docs/hy2_atas_semantic_review_v1.md`
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/future_exporter/config/atas_semantic_runtime.example.json`
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/future_exporter/runtime/atas_source/`
- ATAS semantic branch writes branch-local artifacts only and does not directly write:
  - `runtime/producer_input/`
  - `MQL5/Files/AI/atas_runtime_context.json`
- semantic adapter remains mandatory normalization boundary for any later MT5-facing path.
- MT5 remains shadow consumer only.

HY-3 cross-reference note:

- HY-3 is Fusion Layer implementation phase.
- Fusion reads bounded branch artifacts from:
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/future_exporter/runtime/databento_source/`
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/future_exporter/runtime/atas_source/`
- Fusion writes only:
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/future_exporter/runtime/acquisition_input/acquisition_input_payload.json`
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/future_exporter/runtime/fusion/fusion_status.json`
- Fusion does not write:
  - `runtime/producer_input/`
  - `MQL5/Files/AI/atas_runtime_context.json`
- Databento remains primary and ATAS remains secondary.
- semantic adapter remains mandatory before MT5 shadow packet output.

HY-4 cross-reference note:

- HY-4 executed bounded end-to-end shadow validation for the current file-based chain.
- matrix and execution review:
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/docs/hy4_shadow_validation_matrix_v1.md`
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/docs/hy4_end_to_end_shadow_validation_review_v1.md`
- live Databento and direct ATAS in-process runtime hookups remain out of scope.
- semantic adapter remains mandatory.
- MT5 remains shadow consumer only.

HY-5 cross-reference note:

- HY-5 is utility review only; no runtime authority changes are introduced.
- utility assessment compares:
  - Databento-only accepted path
  - Databento+ATAS concordant accepted path
  - Databento+ATAS conflict-observable accepted path
  - rejected-path observability contribution
- HY-5 decision artifacts:
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/docs/hy5_utility_review_framework_v1.md`
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/docs/hy5_utility_evidence_comparison_v1.md`
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/docs/hy5_utility_decision_memo_v1.md`
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/docs/hy5_utility_review_final_v1.md`
- semantic adapter remains mandatory and MT5 remains shadow consumer only.

HY-5B micro-patch operating-mode note:

- temporary operating mode is ATAS-only single-source external input.
- Databento branch remains present but is deferred/inactive for current operation.
- do not use fusion as the active admission requirement in this temporary mode.
- run exporter with `input_mode=ACQUISITION_SOURCE_FILE` using:
  - `future_exporter/runtime/acquisition_source/atas_observation_export.json`
- producer output target remains:
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/runtime/producer_input/atas_export_payload.json`
- semantic adapter remains mandatory before MT5 shadow output update.
- MT5 remains shadow consumer only and SHADOW_ONLY semantics remain mandatory.

Phase 3B cross-reference note:

- acquisition-hook path has bounded acceptance/rejection validation coverage.
- acquisition-path matrix:
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/docs/acquisition_path_acceptance_matrix_v1.md`
- readiness review:
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/docs/acquisition_path_readiness_review_v1.md`
