# Live Workspace Reconciliation Review v1

## Authoritative Live Path

- Terminal live root:
  - `C:\Users\INFINTY GROUP\AppData\Roaming\MetaQuotes\Terminal\D0E8209F77C8CF37AD8BF550E51FF075`
- Authoritative adapter tree:
  - `MQL5\Files\AI\external_adapter\atas_semantic_adapter\`

## Duplicate / Stale / Archive Findings

- Active duplicate `atas_semantic_adapter` trees inside the live terminal root: **none found**.
- Additional copies in other terminal IDs under `...MetaQuotes\Terminal\`: **none found**.
- Historical artifacts found:
  - `backup_archives\pre_change_*.zip` (including HY/HY5/HY5B/ATAS-EXPORT snapshots).
- Archive files were treated as historical only and **not** used as source of truth.

## Live-State Manifest (Current Disk State)

- `future_exporter/`: present
- `runtime/`: present
- `config/`: present
- `docs/`: present
- `atas_indicator_exporter/`: present

### Key Files Verified Present

- `docs\hy5_utility_review_framework_v1.md`
- `docs\hy5_utility_evidence_comparison_v1.md`
- `docs\hy5_utility_decision_memo_v1.md`
- `docs\hy5_utility_review_final_v1.md`
- `docs\hy5b_atas_single_source_mode_review_v1.md`
- `atas_indicator_exporter\src\AtasObservationExporter.csproj`
- `atas_indicator_exporter\src\AtasObservationExporterIndicator.cs`
- `atas_indicator_exporter\src\AtasObservationExporterRuntime.cs`
- `atas_indicator_exporter\docs\atas_indicator_exporter_framework_fix_review_v1.md`
- `atas_indicator_exporter\docs\atas_indicator_exporter_runtime_alignment_v1.md`
- `future_exporter\config\atas_exporter_runtime_config.example.json`
- `future_exporter\runtime\acquisition_source\atas_observation_export.json`
- `future_exporter\runtime\acquisition_input\acquisition_input_payload.json`
- `runtime\adapter_status.json`

### Key Files Checked Missing

- No missing files were found from the required key verification list in this audit.

## Exact Inconsistency Identified

- No structural tree duplication or branch copy ambiguity was found.
- One status-surface mismatch was observed:
  - `runtime\adapter_status.json` shows recent accepted shadow write.
  - `MQL5\Files\AI\atas_runtime_context_status.json` remains bootstrap/stale (`SHADOW_NOT_ATTACHED`).

Interpretation:
- This is a runtime-surface freshness mismatch, not an adapter tree duplication issue.
- The stale status surface appears MT5-side and was not force-edited here to avoid authority drift.

## Minimal Correction Applied

- Added this reconciliation review note to lock and document:
  - authoritative live path
  - non-authoritative archive treatment
  - current active operating mode
  - known unresolved status-surface mismatch
- No runtime code/config/authority behavior was changed.

## Current Live Operating Mode

- Active external path: **ATAS-only single-source file-drop**
  - exporter `input_mode = ACQUISITION_SOURCE_FILE`
  - source type `ATAS_EXPORT_FILE_DROP`
- Databento branch: present but deferred/inactive
- Fusion branch: present but not required for current admission path
- Semantic adapter: mandatory
- MT5: shadow-only consumer

## Unresolved Items

- `atas_runtime_context_status.json` freshness should be reconciled by its owning MT5-side runtime/status writer path, not by manual artifact edits.
