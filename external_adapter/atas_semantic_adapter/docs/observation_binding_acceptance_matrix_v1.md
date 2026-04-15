# Observation Binding Acceptance Matrix v1

## Purpose

This matrix defines bounded Phase 2B acceptance/rejection coverage for the observation-binding pipeline:

`observation input -> real exporter -> producer_input -> semantic adapter -> atas_runtime_context.json`

## Matrix

| Case | Intent | Expected exporter result | Expected adapter result | Expected final shadow behavior | Expected status outcome |
|---|---|---|---|---|---|
| `ACCEPT_MINIMAL_VALID` | Validate minimal bounded observation payload | ACCEPT (`EXPORTER_WRITE_SUCCESS`) | ACCEPT (`ACCEPTED_SHADOW_ONLY`) | `atas_runtime_context.json` updates with new packet | exporter `write_status=WRITTEN`; adapter `last_acceptance_state=ACCEPTED_SHADOW_ONLY` |
| `ACCEPT_RICH_VALID` | Validate rich bounded observation payload (`<=3` candidates) | ACCEPT | ACCEPT | shadow packet updates with rich candidate set | exporter `WRITTEN`; adapter `ACCEPTED_SHADOW_ONLY` |
| `REJECT_TOO_MANY_CANDIDATES` | Ensure cap enforcement (`>3`) | REJECT (`OBSERVATION_LEVEL_CANDIDATE_COUNT_INVALID`) | Not executed for that failed payload | no new valid producer-output from that run | exporter `write_status=REJECTED`, bounded reason |
| `REJECT_STALE_INPUT` | Ensure stale timestamps do not pass end-to-end | Exporter may write (observation shape valid) | REJECT (`PACKET_STALE` or `FRESHNESS_WINDOW_EXPIRED`) | shadow packet not updated from stale payload | adapter `last_acceptance_state=REJECTED`, freshness reason |
| `REJECT_FORBIDDEN_SEMANTICS` | Ensure forbidden semantic keys are blocked | REJECT (`OBSERVATION_FORBIDDEN_SEMANTICS_PRESENT`) | Not executed for that failed payload | no shadow update from rejected payload | exporter rejection reason explicit |
| `REJECT_SYMBOL_MISSING_OR_INVALID` | Ensure symbol presence/mapping boundaries | Missing symbols: exporter reject. Invalid but present symbols: adapter reject (`SYMBOL_MISMATCH`) | If exporter passes invalid symbol, adapter rejects | no accepted shadow update for invalid symbol payload | explicit symbol-related rejection in exporter or adapter |
| `REJECT_MODE_INVALID_OR_MISSING` | Ensure bounded mode gate is enforced | REJECT (`INPUT_MODE_INVALID`) | Not executed | no producer write for invalid mode run | exporter mode rejection status |
| `REJECT_REQUIRED_METADATA_MISSING` | Ensure required metadata is mandatory | REJECT (metadata/timestamp missing reason) | Not executed | no shadow update from rejected payload | exporter rejection reason explicit |

## Notes

- Matrix intentionally mixes exporter-side and adapter-side fail points.
- `SHADOW_ONLY` must remain mandatory in all accepted paths.
- Forbidden semantics must never appear in accepted producer or shadow outputs.
