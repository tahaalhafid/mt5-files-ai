# HY-5 Utility Decision Memo v1

## Decision Scope

This memo decides ATAS branch utility role using bounded HY-4 shadow-validation evidence only.

## Explicit Decisions

## 1) Is ATAS adding utility now?

Yes, but bounded utility only.

Demonstrated utility type:

- semantic enrichment/context over Databento baseline
- conflict visibility for governance/review
- replay/audit explainability through explicit branch and rejection surfaces

Not demonstrated:

- live-market trading benefit
- execution-performance improvement

## 2) Is that utility worth added branch complexity now?

Conditionally yes.

- Yes if ATAS remains optional enrichment/parity and bounded by current shadow-only controls.
- No if ATAS is treated as mandatory dependency for primary-market-state admission at this stage.

## 3) Should ATAS be REQUIRED, OPTIONAL, or RESEARCH/PARITY ONLY?

Recommended operational role after HY-5:

- `OPTIONAL_ENRICHMENT_PARITY_BRANCH`

Interpretation:

- Keep Databento as primary required substrate.
- Keep ATAS available for bounded semantic enrichment and parity/research observability.
- Do not require ATAS presence to admit primary-market-state packet flow in the current architecture.

## 4) Recommended next-step posture

- Preserve current Hybrid contracts and authority boundaries unchanged.
- Continue with bounded shadow-only operation for further evidence accumulation.
- Gate any future escalation (including live/runtime adoption work) on external source prerequisites and additional utility telemetry, not on HY-5 lab evidence alone.

## Boundary Confirmation

This decision does not change:

- MT5 runtime authority
- semantic adapter mandatory boundary
- Databento-primary / ATAS-secondary runtime contract
- SHADOW_ONLY requirement
