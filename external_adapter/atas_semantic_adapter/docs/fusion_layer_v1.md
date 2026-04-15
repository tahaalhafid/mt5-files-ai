# Fusion Layer v1

## Purpose

HY-3 introduces the first bounded Fusion Layer in the Hybrid architecture.

Fusion is external to MT5 and merges branch-local artifacts into one bounded acquisition packet for downstream exporter flow.

## Hybrid Role

- Databento remains primary base market-state branch.
- ATAS remains secondary semantic enrichment/parity branch.
- Fusion combines branch evidence without changing authority ownership.
- Semantic adapter remains mandatory downstream normalization boundary.
- MT5 remains shadow consumer only.

## Input/Output Boundary

Fusion reads:

- `future_exporter/runtime/databento_source/databento_source_packet.json`
- `future_exporter/runtime/atas_source/atas_semantic_packet.json`

Fusion writes:

- `future_exporter/runtime/acquisition_input/acquisition_input_payload.json`
- `future_exporter/runtime/fusion/fusion_status.json`

Fusion must not write:

- `runtime/producer_input/`
- `MQL5/Files/AI/atas_runtime_context.json`

## Precedence Cases (Locked)

1. Databento present + ATAS present
- Databento drives primary market-state content.
- ATAS contributes bounded semantic enrichment only.
- Concordance/conflict are observable only.

2. Databento present + ATAS absent
- Databento-only fused packet is admitted.
- ATAS enrichment absence is explicit.

3. Databento absent + ATAS present
- No packet is admitted.
- ATAS is not auto-promoted to primary.

4. Databento absent + ATAS absent
- No packet is admitted.

## Safety/Authority Invariants

- no execution authority transfer
- no decision/risk/governor/AI semantics
- no canonical support/resistance authority
- no direct MT5 write path
- `SHADOW_ONLY` downstream invariant preserved

