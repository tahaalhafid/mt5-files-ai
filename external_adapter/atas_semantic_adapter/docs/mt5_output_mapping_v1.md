# MT5 Output Mapping v1

This document defines how producer evidence is mapped to MT5 runtime shadow packet output.

## Output Target

- `MQL5/Files/AI/atas_runtime_context.json`
- emitted by external utility adapter at `MQL5/Files/AI/external_adapter/atas_semantic_adapter/`

## Output Semantics

- strict shadow-only
- non-authoritative external runtime context
- evidence-only attachment
- no execution/risk/governor/AI authority

## Core Output Fields

The adapter writes packet fields aligned with MT5 shadow intake expectations, including:

- `artifact_role = ATAS_RUNTIME_CONTEXT`
- `artifact_authority_class = EXTERNAL_NON_AUTHORITATIVE_RUNTIME_SHADOW_INPUT`
- `schema_version = ATAS_RUNTIME_CONTEXT_V1`
- `consumption_mode = SHADOW_ONLY`
- bounded microstructure evidence fields
- bounded `level_candidates` evidence

## Symbol Mapping Behavior

The adapter validates producer symbols against configured map:

- producer `source_symbol` must map to configured execution symbol
- producer `execution_symbol` must equal mapped execution symbol

For MT5 shadow-intake compatibility:

- output `execution_symbol` is mapped execution symbol
- output `source_symbol` is set to mapped execution symbol
- output `source_symbol_original` preserves original producer source symbol

## Level Evidence Authority Constraint

`level_candidates` are exported as evidence candidates only. They are not canonical support/resistance authority and do not carry execution meaning.

## Rejection Behavior

On rejection:

- no shadow packet write is performed
- adapter status is still written with rejection taxonomy

This preserves packet integrity and avoids malformed or policy-breaking output writes.

## Governance Boundary Reminder

The adapter output is a producer-side external shadow artifact. Backup inclusion for `MQL5/Files/AI/external_adapter/atas_semantic_adapter/` does not make adapter output execution-authoritative in MT5.
