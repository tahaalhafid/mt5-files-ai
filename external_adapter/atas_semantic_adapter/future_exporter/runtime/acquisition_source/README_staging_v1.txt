Phase 4 acquisition-source staging folder.

Path:
MQL5/Files/AI/external_adapter/atas_semantic_adapter/future_exporter/runtime/acquisition_source/

Purpose:
- bounded ATAS-side export drop location for ACQUISITION_SOURCE_FILE mode
- source payload is read by exporter acquisition source abstraction
- payload is validated and handed off into:
  - future_exporter/runtime/acquisition_input/acquisition_input_payload.json

Constraints:
- file-based one-shot only
- no daemon/watcher/webhook behavior
- evidence-only payloads only
- no direct MT5 shadow write from source path
