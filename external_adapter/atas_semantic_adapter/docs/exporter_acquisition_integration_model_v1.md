# Exporter-Acquisition Integration Model v1

## Purpose

This document defines how the future ATAS observation-acquisition layer integrates with the existing exporter without changing role boundaries.

## Exporter Role Before Acquisition

Current exporter responsibilities:

- accept bounded profile generation input or file-fed observation input
- validate bounded observation semantics
- map observation payload into producer evidence contract
- atomically write producer evidence JSON into producer_input

## Exporter Role After Acquisition (Target)

After acquisition integration, exporter responsibilities remain the same at serialization boundary:

- receive bounded observation abstraction from acquisition layer
- run exporter validation gates
- map into producer evidence
- write producer evidence JSON for semantic adapter intake

Phase 4 bounded implementation now present:

- `ACQUISITION_SOURCE_FILE` source mode is implemented.
- source type supported:
  - `ATAS_EXPORT_FILE_DROP`
- source staging path:
  - `future_exporter/runtime/acquisition_source/atas_observation_export.json`
- bounded handoff path:
  - `future_exporter/runtime/acquisition_input/acquisition_input_payload.json`

What does not change:

- exporter does not normalize to MT5 shadow contract
- exporter does not write MT5 shadow runtime file directly

## Observation Input Abstraction

Acquisition handoff should use a bounded abstraction equivalent to existing observation-input schema categories:

- metadata and freshness context
- bounded microstructure states
- bounded level behavior candidates (`<=3`)

This abstraction is intentionally evidence-only and pre-normalization.

## Handoff Boundary

Handoff contract:

`acquisition layer -> exporter observation input -> exporter mapping -> producer evidence`

This keeps a clear producer serialization boundary and prevents authority leakage.

Phase 4 source path chain:

`ATAS-origin file-drop -> acquisition source abstraction -> acquisition payload validation -> acquisition handoff file -> observation abstraction mapping -> producer evidence`

## Producer Evidence Serialization Boundary

Exporter output boundary remains:

- output path:
  - `MQL5/Files/AI/external_adapter/atas_semantic_adapter/runtime/producer_input/atas_export_payload.json`
- output type:
  - producer evidence contract payload

Next mandatory stage:

- semantic adapter consumes producer file
- semantic adapter validates/normalizes
- semantic adapter writes MT5 shadow context

## Why Exporter Must Not Emit MT5 Shadow Packet Directly

Direct exporter-to-MT5 shadow writes would bypass:

- symbol mapping authority checks
- freshness/quality policy checks at adapter boundary
- forbidden semantic enforcement at adapter boundary
- normalization consistency guarantees

Therefore semantic adapter remains mandatory.

## Transitional and Future Modes

Transitional mode:

- file-fed observation-input mode remains valid for controlled testing.

Future mode:

- real acquisition feed populates same bounded observation abstraction.

Both modes must preserve:

- producer-only output
- adapter mediation
- MT5 shadow-only consumption

Current bounded source modes:

- `PROFILE_GENERATION` (fallback)
- `OBSERVATION_INPUT_FILE` (transitional)
- `ACQUISITION_INPUT_FILE` (direct acquisition-shaped file hook)
- `ACQUISITION_SOURCE_FILE` (ATAS-origin source file-drop hook)

Constraints that remain in force:

- no ATAS SDK/plugin runtime dependency in current project scope
- no webhook/server
- no dxFeed parser
- no direct exporter write to `MQL5/Files/AI/atas_runtime_context.json`

## Phase 3B Validation Notes

Current bounded validation artifacts:

- acquisition-path acceptance matrix:
  - `docs/acquisition_path_acceptance_matrix_v1.md`
- acquisition-path readiness review:
  - `docs/acquisition_path_readiness_review_v1.md`

Operational staging hygiene expectations validated in Phase 3B:

- acquisition input staging is single-file overwrite:
  - `future_exporter/runtime/acquisition_input/acquisition_input_payload.json`
- exporter producer staging is atomic single-file overwrite:
  - `runtime/producer_input/atas_export_payload.json`
- semantic adapter remains explicit accepted/rejected boundary before shadow packet update.
