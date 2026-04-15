# File-Based Producer Workflow v1

## Workflow Goal

Provide a controlled file workflow for producer evidence before live ATAS exporter integration.

## Ingress and Egress

- Producer ingress directory:
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/runtime/producer_input/`
- Adapter output file:
  - `MQL5/Files/AI/atas_runtime_context.json`
- Adapter status file:
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/runtime/adapter_status.json`

## End-to-End Chain

1. ATAS-side producer writes producer evidence JSON into `runtime/producer_input/`.
2. Adapter one-shot command reads a selected producer file.
3. Adapter validates and maps producer evidence.
4. If accepted, adapter atomically writes normalized shadow packet to `MQL5/Files/AI/atas_runtime_context.json`.
5. Adapter writes status to `runtime/adapter_status.json` for both accepted and rejected outcomes.

## One-Shot Execution Examples

From `MQL5/Files/AI/external_adapter/atas_semantic_adapter/src`:

Direct file mode:

```powershell
dotnet run --project AtasSemanticAdapter.csproj -- --input ..\examples\atas_producer_evidence_valid.json --config ..\config\adapter_config.example.json --symbol-map ..\config\symbol_map.example.json
```

Producer-input staged mode:

```powershell
dotnet run --project AtasSemanticAdapter.csproj -- --input-mode PRODUCER_INPUT_FILE --producer-file atas_export_payload.json --config ..\config\adapter_config.example.json --symbol-map ..\config\symbol_map.example.json
```

## Acceptance and Rejection Behavior

- Accepted:
  - Adapter emits `ACCEPTED_SHADOW_ONLY`.
  - Shadow packet write succeeds to MT5 file.
  - Status marks `shadow_packet_written = true`.
- Rejected:
  - Adapter emits `REJECTED:<reason>`.
  - Shadow packet is not replaced.
  - Status records rejection reason and diagnostics.

## No Live Influence Guarantee

- No execution/risk/governor/AI authority is produced by this workflow.
- MT5 consumes only shadow context.
- This workflow does not add live influence or runtime mutation semantics.
- No webhook/server or background daemon is part of this phase.
