# HY-3 Fusion Review v1

## Scope

HY-3 implements the first bounded Fusion Layer in the locked Hybrid architecture.

## Implemented In HY-3

- Fusion contract docs.
- Fusion runtime/config scaffolding.
- Fusion models for input states, concordance/conflict metadata, fused envelope, and runtime status.
- Fusion validation gates for precedence, symbol/freshness alignment, primary-source requirement, and secondary-only enforcement.
- Fusion branch merger and runtime writer.
- Fusion examples for accepted/rejected branch combinations.
- Exporter input mode support for one-shot bounded fusion processing.

## Intentionally Unimplemented In HY-3

- live Databento production connectivity
- direct ATAS in-process runtime hookup
- webhook/server integration
- direct MT5 write path
- live influence enablement

## Structural Readiness For HY-4

Fusion is structurally ready for HY-4 bounded end-to-end validation because:

- branch input contract boundaries are explicit
- precedence and rejection paths are implemented
- single bounded acquisition output path is enforced
- fusion observability/status surface is present

## Invariants Before HY-4

- Databento remains primary branch authority for base market-state substrate
- ATAS remains secondary semantic/parity branch
- no ATAS auto-promotion to primary
- semantic adapter remains mandatory downstream
- MT5 remains shadow consumer only
- no direct writes to `MQL5/Files/AI/atas_runtime_context.json` from fusion
- no authority leakage or live influence semantics

## External Dependencies Still Required

- live Databento runtime artifacts/credentials for production feed
- live ATAS runtime hookup prerequisites for direct in-process semantic branch
- deployment/runtime validation for full live HY-4 validation conditions

## HY-4 Cross-Reference

- HY-4 executed bounded end-to-end shadow validation from branch artifacts through fusion/exporter/adapter into MT5 shadow output.
- Fusion precedence and rejection paths were validated across accepted/rejected matrix cases.
- See `docs/hy4_shadow_validation_matrix_v1.md` and `docs/hy4_end_to_end_shadow_validation_review_v1.md`.

## HY-5 Cross-Reference

- HY-5 utility review used HY-3 fusion outputs (concordance/conflict observability and precedence enforcement) as core evidence inputs.
- Utility conclusion at HY-5: fusion remains operationally useful as a bounded observability and enrichment handoff layer, while ATAS remains optional semantic branch rather than mandatory admission dependency.
- See:
  - `docs/hy5_utility_review_framework_v1.md`
  - `docs/hy5_utility_evidence_comparison_v1.md`
  - `docs/hy5_utility_decision_memo_v1.md`
  - `docs/hy5_utility_review_final_v1.md`
