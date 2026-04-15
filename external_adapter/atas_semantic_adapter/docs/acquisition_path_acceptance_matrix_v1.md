# Acquisition Path Acceptance Matrix v1

## Purpose

This matrix defines bounded Phase 3B validation coverage for the acquisition-hook pipeline:

`ACQUISITION_INPUT_FILE -> exporter -> producer_input/atas_export_payload.json -> semantic adapter -> atas_runtime_context.json`

## Matrix

| Case | Intent | Expected exporter result | Expected adapter result | Expected producer_input behavior | Expected final shadow behavior | Expected status behavior |
|---|---|---|---|---|---|---|
| `ACCEPT_ACQUISITION_MINIMAL_VALID` | Validate minimal bounded acquisition payload | ACCEPT (`EXPORTER_WRITE_SUCCESS`) | ACCEPT (`ACCEPTED_SHADOW_ONLY`) | `atas_export_payload.json` updated atomically with minimal producer evidence | `atas_runtime_context.json` updates to accepted packet | exporter `write_status=WRITTEN`; adapter `last_acceptance_state=ACCEPTED_SHADOW_ONLY` |
| `ACCEPT_ACQUISITION_RICH_VALID` | Validate rich bounded acquisition payload (`<=3` candidates) | ACCEPT | ACCEPT | producer file updated atomically with rich producer evidence | shadow packet updates to rich accepted packet | exporter `WRITTEN`; adapter `ACCEPTED_SHADOW_ONLY` |
| `REJECT_ACQUISITION_STALE` | Ensure stale acquisition payloads are blocked | REJECT (`ACQUISITION_FRESHNESS_EXPIRED`) | Not executed for that payload | producer file not rewritten by rejected run | no new shadow update from stale run | exporter `write_status=REJECTED`, explicit stale reason |
| `REJECT_ACQUISITION_FORBIDDEN_SEMANTICS` | Ensure forbidden semantics are blocked before serialization | REJECT (`ACQUISITION_FORBIDDEN_SEMANTICS_PRESENT`) | Not executed for that payload | producer file not rewritten by rejected run | no new shadow update from forbidden run | exporter rejection reason explicit |
| `REJECT_ACQUISITION_REQUIRED_METADATA_MISSING` | Ensure required metadata/timestamps are mandatory | REJECT (`ACQUISITION_TIMESTAMP_INVALID`) | Not executed for that payload | producer file not rewritten by rejected run | no new shadow update from metadata-invalid run | exporter rejection reason explicit |
| `REJECT_ACQUISITION_CANDIDATE_COUNT_INVALID` | Ensure candidate cap (`>3`) is enforced | REJECT (`ACQUISITION_LEVEL_CANDIDATE_COUNT_INVALID`) | Not executed for that payload | producer file not rewritten by rejected run | no new shadow update from invalid-candidate run | exporter rejection reason explicit |
| `REJECT_ACQUISITION_MODE_INVALID` | Ensure bounded input-mode gate is enforced | REJECT (`INPUT_MODE_INVALID`) | Not executed | no producer write for invalid-mode run | no shadow update | exporter mode rejection status |
| `REJECT_ACQUISITION_SYMBOL_INVALID_OR_MISMATCH` | Ensure symbol consistency through adapter boundary | Exporter may ACCEPT if symbols are present syntactically | REJECT at adapter (`SYMBOL_MISMATCH`) when mapping is invalid | producer file may be written | shadow file not updated from mismatched-symbol run | exporter `WRITTEN`, adapter `REJECTED` with explicit symbol reason |

## Staging and Overwrite Expectations

- Acquisition staging path is single-file:
  - `future_exporter/runtime/acquisition_input/acquisition_input_payload.json`
- Exporter one-shot runs read staged acquisition file and write producer file atomically.
- Producer staging path is single-file:
  - `runtime/producer_input/atas_export_payload.json`
- Rejected exporter runs must not silently emit new producer payloads.
- Adapter rejected runs must not overwrite shadow packet from last accepted run.

## Boundary Guarantees

- Exporter remains producer serializer only.
- Semantic adapter remains mandatory normalization firewall.
- MT5 remains shadow consumer only.
- `SHADOW_ONLY` remains mandatory for accepted shadow output.
