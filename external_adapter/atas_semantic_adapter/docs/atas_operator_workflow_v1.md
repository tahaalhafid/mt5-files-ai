# ATAS Operator Workflow v1

## Purpose

This workflow defines the simplest operator path for Phase 1B-B without live ATAS exporter runtime.

Producer source note:

- Current temporary producer source: `producer_prototype/`
- Future real producer source (Phase 1E bounded one-shot foundation): `future_exporter/`
- Next source upgrade path: `future_exporter/observation_binding/` (Phase 2 planning scope)
- Phase 3 acquisition boundary/scaffolding path: `future_exporter/acquisition/`
- Phase 4 bounded source path: `future_exporter/runtime/acquisition_source/` via `ACQUISITION_SOURCE_FILE`
- Both feed the same staged ingress location:
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/runtime/producer_input/`

## Workflow Steps

1. ATAS-side logic produces producer evidence JSON (producer contract compliant).
2. Place the file into:
   - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/runtime/producer_input/`
3. Run adapter in one-shot mode from:
   - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/src/`
4. Adapter validates and normalizes producer evidence.
5. If accepted, adapter writes:
   - `MQL5/Files/AI/atas_runtime_context.json`
6. MT5 consumes the shadow packet only (non-authoritative context).

## One-Shot Command (Staged Producer File)

```powershell
dotnet run --project AtasSemanticAdapter.csproj -- --input-mode PRODUCER_INPUT_FILE --producer-file atas_export_payload.json --config ..\config\adapter_config.example.json --symbol-map ..\config\symbol_map.example.json
```

## Optional Real Exporter Command (Producer Step)

Run from:

- `MQL5/Files/AI/external_adapter/atas_semantic_adapter/future_exporter/src/`

```powershell
dotnet run --project AtasRealExporter.csproj -- --input-mode PROFILE_GENERATION --profile minimal --symbol XAUUSD --execution-symbol XAUUSD --freshness-seconds 180 --config ..\config\atas_exporter_runtime_config.example.json
```

Observation-input mode command:

```powershell
dotnet run --project AtasRealExporter.csproj -- --input-mode OBSERVATION_INPUT_FILE --observation-input ..\examples\observation_input_minimal_valid.json --config ..\config\atas_exporter_runtime_config.example.json
```

Acquisition-input mode command:

```powershell
dotnet run --project AtasRealExporter.csproj -- --input-mode ACQUISITION_INPUT_FILE --acquisition-input ..\runtime\acquisition_input\acquisition_input_payload.json --config ..\config\atas_exporter_runtime_config.example.json
```

Acquisition-source mode command (Phase 4 bounded ATAS-origin file-drop):

```powershell
dotnet run --project AtasRealExporter.csproj -- --input-mode ACQUISITION_SOURCE_FILE --acquisition-source-type ATAS_EXPORT_FILE_DROP --acquisition-source-input ..\runtime\acquisition_source\atas_observation_export.json --acquisition-input ..\runtime\acquisition_input\acquisition_input_payload.json --config ..\config\atas_exporter_runtime_config.example.json
```

Acquisition rejected-path command examples:

```powershell
dotnet run --project AtasRealExporter.csproj -- --input-mode ACQUISITION_INPUT_FILE --acquisition-input ..\acquisition\examples\acquisition_input_reject_stale.json --config ..\config\atas_exporter_runtime_config.example.json
dotnet run --project AtasRealExporter.csproj -- --input-mode ACQUISITION_INPUT_FILE --acquisition-input ..\acquisition\examples\acquisition_input_reject_forbidden_semantics.json --config ..\config\atas_exporter_runtime_config.example.json
dotnet run --project AtasRealExporter.csproj -- --input-mode ACQUISITION_INPUT_FILE --acquisition-input ..\acquisition\examples\acquisition_input_reject_required_metadata_missing.json --config ..\config\atas_exporter_runtime_config.example.json
dotnet run --project AtasRealExporter.csproj -- --input-mode ACQUISITION_INPUT_FILE --acquisition-input ..\acquisition\examples\acquisition_input_reject_candidate_count_invalid.json --config ..\config\atas_exporter_runtime_config.example.json
```

Rejected-path examples:

```powershell
dotnet run --project AtasRealExporter.csproj -- --input-mode OBSERVATION_INPUT_FILE --observation-input ..\examples\observation_input_reject_forbidden_semantics.json --config ..\config\atas_exporter_runtime_config.example.json
dotnet run --project AtasRealExporter.csproj -- --input-mode OBSERVATION_INPUT_FILE --observation-input ..\examples\observation_input_reject_required_metadata_missing.json --config ..\config\atas_exporter_runtime_config.example.json
dotnet run --project AtasRealExporter.csproj -- --input-mode INVALID_MODE --observation-input ..\examples\observation_input_reject_mode_invalid.json --config ..\config\atas_exporter_runtime_config.example.json
```

## Boundary and Safety Notes

- No ATAS execution authority is introduced.
- No live influence path is introduced.
- No support/resistance final authority is introduced.
- MT5 remains consumer-only for shadow packet context.
- Real ATAS exporter, when implemented later, must still route through the semantic adapter.
- Direct write to `MQL5/Files/AI/atas_runtime_context.json` by producer/exporter is forbidden.
- Observation binding inputs are evidence-only and do not grant any live authority.
- Acquisition boundary inputs remain evidence-only and must be mapped through exporter observation abstraction.
- `ACQUISITION_INPUT_FILE` is the first bounded acquisition-hook path.
- `ACQUISITION_SOURCE_FILE` is the first bounded ATAS-origin source-acquisition path.
- `OBSERVATION_INPUT_FILE` remains transitional support/test path.
- `PROFILE_GENERATION` remains fallback-only bounded support mode.
- Stale accepted-by-exporter payloads are expected to be rejected by adapter freshness policy.
- SHADOW_ONLY remains mandatory on accepted shadow output.
- Direct ATAS-side write to `MQL5/Files/AI/atas_runtime_context.json` remains forbidden.
- Acquisition-path validation and readiness references:
  - `docs/acquisition_path_acceptance_matrix_v1.md`
  - `docs/acquisition_path_readiness_review_v1.md`

## Success Verification

Check:

- `MQL5/Files/AI/external_adapter/atas_semantic_adapter/runtime/adapter_status.json`
- `MQL5/Files/AI/atas_runtime_context.json`

Accepted indicators:

- `last_acceptance_state = ACCEPTED_SHADOW_ONLY`
- `shadow_packet_written = true`
- `consumption_mode = SHADOW_ONLY`

Rejected indicators:

- `last_acceptance_state = REJECTED`
- `last_rejection_reason` has explicit rejection taxonomy
- `shadow_packet_written = false`
