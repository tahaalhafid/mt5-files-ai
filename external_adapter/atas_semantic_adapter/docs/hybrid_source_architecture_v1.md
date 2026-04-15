# Hybrid Source Architecture v1

## Purpose

This document formally locks the Hybrid external-source architecture before Hybrid runtime implementation begins.

## Official Hybrid Model (HY-0 Lock)

- Databento = primary data substrate.
- ATAS = semantic enrichment/parity branch (secondary).
- Fusion = outside MT5.
- Semantic adapter = mandatory normalization firewall.
- MT5 = consumer-only of bounded shadow packet output.
- `SHADOW_ONLY` remains mandatory.

## Bounded Packet Rule

Exactly one bounded packet path may enter MT5:

`external source branches -> bounded exporter output -> semantic adapter -> MQL5/Files/AI/atas_runtime_context.json -> MT5 shadow consumption`

No direct branch write to `MQL5/Files/AI/atas_runtime_context.json` is allowed.

## Authority and Runtime Invariants

- No execution authority transfer to external sources.
- No risk/governor/AI authority transfer.
- No BUY/SELL, entry/exit, or live mutation semantics in Hybrid branch payloads.
- No canonical support/resistance authority assignment from external branches.
- Fusion remains external to MT5 runtime logic in this phase.

## Scope Boundary

This architecture lock is contract/scaffolding only.
It does not implement Databento runtime, ATAS runtime, or Fusion runtime behavior.
