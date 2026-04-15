Producer staging directory (Phase 1B-B)

Path:
MQL5/Files/AI/external_adapter/atas_semantic_adapter/runtime/producer_input/

Recommended staged filename:
atas_export_payload.json

Workflow:
1) ATAS-side producer writes a full JSON payload to a temp file in this folder.
2) Producer atomically replaces/renames temp file to atas_export_payload.json.
3) Adapter one-shot reads this staged file and writes normalized shadow output to:
   MQL5/Files/AI/atas_runtime_context.json

Notes:
- This folder is for producer evidence only.
- No runtime authority semantics are granted by files staged here.
- No webhook/server/daemon behavior is implied in this phase.
