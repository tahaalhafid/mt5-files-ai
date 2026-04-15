# Hybrid Contract Lock Review v1

## Scope

HY-0 formally locks the Hybrid architecture contract without implementing runtime source logic.

## Officially Locked

- Databento is primary data substrate.
- ATAS is semantic enrichment/parity secondary branch.
- Fusion remains outside MT5.
- Semantic adapter remains mandatory.
- MT5 remains shadow consumer only.
- `SHADOW_ONLY` remains mandatory.
- Single bounded packet path into MT5 is preserved.

## Still Unimplemented

- Databento runtime source branch logic.
- ATAS runtime semantic branch logic (Hybrid-native implementation).
- Fusion runtime logic.
- End-to-end Hybrid runtime operation.

## Governing Invariants For Future Hybrid Phases

- No direct write to `MQL5/Files/AI/atas_runtime_context.json`.
- No authority transfer to external branches.
- No BUY/SELL, entry/exit, risk/governor/AI authority semantics in branch packets.
- No canonical support/resistance authority transfer.
- No live influence enablement in HY-0.

## Runtime Authority Statement

MT5 runtime authority remains unchanged by HY-0.
HY-0 introduces no execution-path mutation and no governance-boundary changes.

## Next Phase

Next implementation phase: `HY-1 - Databento Source Branch`.

## HY-1 Cross-Reference

HY-1 Databento source branch implementation review:

- `docs/hy1_databento_source_review_v1.md`

HY-1 preserves HY-0 invariants:

- ATAS runtime branch remains unimplemented in HY-1
- Fusion runtime remains unimplemented in HY-1
- semantic adapter remains mandatory
- MT5 remains shadow consumer-only

## HY-2 Cross-Reference

HY-2 ATAS semantic branch implementation review:

- `docs/hy2_atas_semantic_review_v1.md`

HY-2 preserves HY-0 invariants:

- Databento remains primary branch and ATAS remains secondary semantic/parity branch
- no auto-promotion of ATAS to primary authority
- Fusion runtime remains unimplemented in HY-2
- semantic adapter remains mandatory
- MT5 remains shadow consumer-only

## HY-3 Cross-Reference

HY-3 Fusion layer implementation review:

- `docs/hy3_fusion_review_v1.md`

HY-3 preserves HY-0 invariants:

- Databento remains primary and ATAS remains secondary
- Fusion remains external to MT5
- only one bounded acquisition packet is emitted from fusion
- semantic adapter remains mandatory
- MT5 remains shadow consumer-only
