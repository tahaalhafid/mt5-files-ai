# Hybrid Phase Roadmap v1

## HY-0 - Contract Lock

- Purpose: lock Hybrid architecture, precedence, conflict policy, and invariants.
- Allowed scope: documentation, config examples, runtime scaffolding.
- Forbidden scope: runtime source implementation, fusion runtime, MT5/runtime authority changes.
- Expected output: locked Hybrid contract set and readiness note.

## HY-1 - Databento Source Branch

- Purpose: implement first bounded Databento source branch to feed exporter path.
- Allowed scope: Databento branch-side acquisition and bounded packet shaping outside MT5.
- Forbidden scope: live influence, direct MT5 writes, authority transfer.
- Expected output: Databento branch producing bounded external packet for adapter path.
- HY-1 current status: initial bounded source branch scaffolding implemented (models/validation/writer/examples/status surfaces), production connectivity still out of scope.

## HY-2 - ATAS Semantic Branch

- Purpose: implement bounded ATAS semantic enrichment/parity branch aligned to precedence policy.
- Allowed scope: semantic/parity metadata branch integration outside MT5.
- Forbidden scope: ATAS primary promotion, direct MT5 writes, authority transfer.
- Expected output: ATAS secondary semantic branch integrated under Hybrid policy.
- HY-2 current status: initial bounded semantic branch scaffolding implemented (models/validation/writer/examples/status surfaces), direct in-process ATAS runtime hookup remains out of scope.

## HY-3 - Fusion Layer

- Purpose: implement bounded external Fusion layer combining primary/secondary branch outputs.
- Allowed scope: external fusion metadata synthesis and conflict observability.
- Forbidden scope: fusion execution authority, MT5 mutation controls, direct runtime authority changes.
- Expected output: external fused bounded packet path into semantic adapter.
- HY-3 current status: bounded fusion layer scaffolding and merge path implemented (precedence/conflict/alignment validation + single acquisition-input output + fusion status surface), live source connectivity remains out of scope.

## HY-4 - End-to-End Shadow Validation

- Purpose: validate full Hybrid chain in `SHADOW_ONLY` mode.
- Allowed scope: acceptance/rejection/freshness/conflict validation, observability checks.
- Forbidden scope: live influence enablement, authority boundary weakening.
- Expected output: verified Hybrid shadow-only behavior and coherence evidence.
- HY-4 current status: bounded end-to-end shadow validation executed for accepted and rejected matrix cases; file-based chain proven without live source connectivity.

## HY-5 - Utility Review

- Purpose: assess operational utility and readiness for any future policy decisions.
- Allowed scope: evidence review, coverage review, bounded quality/readiness assessment.
- Forbidden scope: implicit authority promotion, uncontrolled scope expansion.
- Expected output: utility review with explicit recommendations and preserved authority boundaries.
- HY-5 current status: utility review completed from HY-4 bounded file-based evidence.
- HY-5 decision outcome: keep Databento primary and keep ATAS as optional semantic enrichment/parity branch (not required for primary-market-state admission).
- HY-5 complexity conclusion: Hybrid complexity is justified only as bounded optional enrichment and observability support, not as mandatory branch coupling.
- Post HY-5 recommendation: hold current bounded shadow-only architecture, preserve all authority boundaries, and gate any live/runtime adoption on external prerequisite readiness plus additional utility evidence.
