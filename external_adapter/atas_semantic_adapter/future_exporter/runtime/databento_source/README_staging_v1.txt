HY-1 Databento source branch staging folder.

Path:
MQL5/Files/AI/external_adapter/atas_semantic_adapter/future_exporter/runtime/databento_source/

Purpose:
- bounded Databento source branch payload and status staging
- writes remain inside Databento branch runtime surface in HY-1

Constraints:
- no direct write to runtime/producer_input in HY-1 Databento branch step
- no direct write to MQL5/Files/AI/atas_runtime_context.json
- no ATAS runtime branch logic in HY-1
- no Fusion runtime logic in HY-1
- no live influence
