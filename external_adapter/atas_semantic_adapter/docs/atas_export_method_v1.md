# ATAS Export Method v1

## Approved Initial Export Method

The approved initial ATAS-side export method is:

- file-based producer export only

This phase explicitly does not use:

- webhook ingestion
- direct MT5 write from ATAS-side logic
- direct dxFeed-to-MT5 path
- background daemon or watcher requirement

## Expected ATAS-Side Emission

ATAS-side logic is expected to emit producer evidence JSON matching the producer contract (`atas_producer_contract_v1.md`), including:

- required metadata
- required microstructure evidence
- bounded level evidence candidates
- freshness-compatible timestamps

## ATAS-Side Forbidden Emission

ATAS-side export must not emit:

- BUY/SELL intent fields
- entry/exit trigger fields
- execution/risk/governor authority fields
- AI authority/actionability fields
- canonical support/resistance authority

## Producer File Target

ATAS-side output must be written to:

- `MQL5/Files/AI/external_adapter/atas_semantic_adapter/runtime/producer_input/`

## Next Consumer

The next consumer is the external semantic adapter one-shot process under:

- `MQL5/Files/AI/external_adapter/atas_semantic_adapter/src/`

The adapter validates, normalizes, and writes the shadow packet to:

- `MQL5/Files/AI/atas_runtime_context.json`

## Authority Boundary Preservation

- ATAS-side export remains producer evidence only.
- Adapter remains the boundary for validation and normalization.
- MT5 remains consumer-only for shadow packet input.
- No ATAS-side export action grants runtime execution authority.
