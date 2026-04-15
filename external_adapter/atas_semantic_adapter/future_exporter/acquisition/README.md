# Acquisition Boundary And Source Staging (Phase 4)

This folder contains bounded acquisition scaffolding plus source-facing templates used by the first real source-side acquisition hook.

Current status:

- bounded file-drop source acquisition path implemented in exporter (`ACQUISITION_SOURCE_FILE`)
- source payload templates and examples maintained here
- no ATAS SDK/plugin runtime hooks
- no direct SDK-driven live acquisition logic

Purpose:

- define acquisition-facing templates
- document the handoff shape expected by exporter observation mapping
- preserve strict role separation:
  - ATAS-side source emits evidence payload
  - acquisition source abstraction ingests bounded source payload
  - exporter serializes producer evidence
  - semantic adapter normalizes to MT5 shadow packet
  - MT5 consumes shadow context only

Approved handoff direction:

- ATAS-origin file drop -> acquisition abstraction -> acquisition handoff -> exporter observation input

Source staging path used in this phase:

- `future_exporter/runtime/acquisition_source/atas_observation_export.json`

Forbidden behavior in this placeholder:

- direct write to `MQL5/Files/AI/atas_runtime_context.json`
- direct execution/risk/governor/AI semantics
- canonical support/resistance authority output
- live influence behavior
