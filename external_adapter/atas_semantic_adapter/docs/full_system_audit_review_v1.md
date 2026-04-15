# FULL-SYSTEM-AUDIT-1 (Live Workspace)

## Authoritative live root
- `C:\Users\INFINTY GROUP\AppData\Roaming\MetaQuotes\Terminal\D0E8209F77C8CF37AD8BF550E51FF075`

## A) Live tree audit (current authoritative subtrees)
- `MQL5/Experts/AI/`
  - MT5 runtime source authority (includes `main_ea.mq5`, `main_ea.ex5`, `atas_intake_layer.mqh`, `atas_runtime_contract.mqh`)
- `MQL5/Files/AI/`
  - runtime/status/evidence surfaces consumed or emitted by MT5 and external adapter chain
- `MQL5/Files/AI/external_adapter/atas_semantic_adapter/`
  - external chain root
  - key subtrees:
    - `atas_indicator_exporter/` (ATAS indicator exporter source/status/config/docs)
    - `future_exporter/` (acquisition-source -> acquisition-input -> producer one-shot)
    - `src/` (semantic adapter one-shot to MT5 shadow packet)
    - `runtime/` (adapter status + producer_input + evidence_archive)
    - `docs/` (phase lineage, runbooks, audits/reviews)

## B) Operating mode audit (actual live)
- Source mode: `ATAS_EXPORT_FILE_DROP` via `ACQUISITION_SOURCE_FILE`
  - evidenced by `future_exporter/runtime/exporter_status.json`
- Exporter mode: `ONE_SHOT_FILE_EXPORT`
  - evidenced by `future_exporter/runtime/exporter_status.json`
- Adapter mode: `ONE_SHOT_SHADOW_ONLY`
  - evidenced by `runtime/adapter_status.json` and `config/adapter_config.example.json`
- MT5 consumption mode: `SHADOW_ONLY`
  - evidenced by `MQL5/Files/AI/atas_runtime_context.json` and `MQL5/Files/AI/atas_runtime_context_status.json`
- Databento branch: present but deferred/inactive in current operation
  - no active use of `FUSION_RUNTIME_BRANCH`; live path runs ATAS-only file-drop
  - HY-5B review explicitly locks this temporary operating mode
- ATAS role in current practice: required active external source for this baseline path
- Cross-instrument behavior: conditional translation
  - translation when basis valid; suppression fallback when invalid/stale

## C) Contract-surface audit (chain + classification)
1. `future_exporter/runtime/acquisition_source/atas_observation_export.json`
   - owner/writer: `atas_indicator_exporter` (ATAS DLL exporter)
   - class: external input truth (non-authoritative evidence input)
   - required: yes (current ATAS-only baseline)
2. `future_exporter/runtime/acquisition_input/acquisition_input_payload.json`
   - owner/writer: `future_exporter` one-shot
   - class: transformation-stage truth (bounded handoff truth, still non-authoritative)
   - required: yes
3. `runtime/producer_input/atas_export_payload.json`
   - owner/writer: `future_exporter` one-shot
   - class: producer evidence truth (adapter input truth)
   - required: yes
4. `runtime/adapter_status.json`
   - owner/writer: `atas_semantic_adapter/src/Program.cs`
   - class: status surface
   - required: operationally required for observability, not execution authority
5. `MQL5/Files/AI/atas_runtime_context.json`
   - owner/writer: semantic adapter one-shot output
   - class: MT5 intake truth surface (external shadow packet truth for MT5 shadow consumption)
   - required: yes
6. `MQL5/Files/AI/atas_runtime_context_status.json`
   - owner/writer: MT5 (`atas_intake_layer.mqh`, `AtasEmitRuntimeContextStatus`)
   - class: MT5-side status surface (runtime observability)
   - required: status/diagnostic required; not execution authority

## D) Cross-instrument audit
Active fields in live chain:
- `source_symbol_original`
- `execution_symbol`
- `source_reference_price`
- `execution_reference_price`
- `cross_instrument_basis_value`
- `cross_instrument_translation_applied`
- `price_anchor_fields_suppressed`
- `execution_level_price_translated`

Active modules using these fields:
- `future_exporter/src/Mapping/CrossInstrumentBasisCapture.cs`
- `future_exporter/src/Mapping/AcquisitionInputMapper.cs`
- `future_exporter/src/Mapping/ObservationInputMapper.cs`
- `atas_semantic_adapter/src/Mapping/PacketMapper.cs`
- `MQL5/Experts/AI/atas_runtime_contract.mqh`
- `MQL5/Experts/AI/atas_intake_layer.mqh`

Behavior classification:
- stable and bounded, but conditional by design:
  - translation active only when reference/basis validation passes
  - suppression remains active fallback when invalid/stale
- not misclassified; current conditional behavior is intentional safety posture

## E) Legacy / drift / ambiguity audit
Legacy-or-non-active (not harmful, but easy to misread):
- `future_exporter/runtime/atas_exporter_runtime_config.basis_test.json`
- `future_exporter/runtime/mt5_execution_reference_status_test.json`
- `future_exporter/runtime/databento_source/*` (HY scaffolding, not active in current ATAS-only mode)
- `future_exporter/runtime/atas_source/*` and `future_exporter/runtime/fusion/*` (HY scaffolding/history)
- `producer_prototype/` subtree (historical prototype path, not active live path)
- many `MQL5/Files/AI/strategy_transfer_*` / `dashboard_phase*` files (historical lineage/evidence)

Ambiguity hotspots:
- `atas_runtime_context_status.json` can show stale/freshness/attachment state independent of latest adapter packet acceptance.
- runtime folder contains test helper configs near active runtime files, which can be mistaken for active config.

## F) Runtime/status divergence audit
Divergence by design:
- `atas_runtime_context.json` updates when adapter one-shot accepts packet.
- `atas_runtime_context_status.json` updates on MT5-side status emission cadence and attachment/freshness evaluation.
- these two are not guaranteed synchronized per packet id/timestamp.

Divergence potentially confusing but expected:
- context may show latest accepted packet while status still reports `SHADOW_NOT_ATTACHED` / `FRESHNESS_WINDOW_EXPIRED` for MT5-side status cycle.
- status fields are observability-centric, not adapter acceptance truth.

## G) Minimal safe classification output (current baseline)
Required baseline-defining files/paths:
- `atas_indicator_exporter/runtime/atas_indicator_exporter_status.json`
- `future_exporter/config/atas_exporter_runtime_config.example.json`
- `config/adapter_config.example.json`
- `config/symbol_map.example.json`
- `future_exporter/runtime/acquisition_source/atas_observation_export.json`
- `future_exporter/runtime/acquisition_input/acquisition_input_payload.json`
- `runtime/producer_input/atas_export_payload.json`
- `runtime/adapter_status.json`
- `MQL5/Files/AI/atas_runtime_context.json`
- `MQL5/Files/AI/atas_runtime_context_status.json`
- `MQL5/Experts/AI/atas_intake_layer.mqh`
- `MQL5/Experts/AI/atas_runtime_contract.mqh`

Classification summary:
- Truth surfaces:
  - acquisition source, acquisition input, producer input, MT5 runtime context
- Status surfaces:
  - exporter_status, adapter_status, mt5 runtime context status, indicator exporter status
- Evidence/archive only:
  - `runtime/evidence_archive/*`, phase review docs, strategy transfer/pilot lineage files
- Enrichment/derived:
  - translated level prices, basis/translation flags, dashboard snapshots, summary txt/json mirrors
- Optional/deferred:
  - Databento/Fusion runtime branch artifacts in current baseline
- Required/current:
  - ATAS file-drop source branch + exporter one-shot + adapter one-shot + MT5 shadow consumption

## Audit conclusion
The live system is coherent and operational under the current ATAS-only bounded baseline.  
Cross-instrument translation is conditionally active with suppression fallback preserved.  
Main residual risk is operator ambiguity between MT5 status cadence and adapter-context truth, plus nearby legacy/test helper files in runtime directories.
