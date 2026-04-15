# Hybrid Source Precedence v1

## Purpose

This policy locks source precedence for Hybrid operation planning.

## Precedence Rule

- Databento has precedence for base market state.
- ATAS is secondary semantic enrichment/parity branch only.
- ATAS must not auto-promote to primary source authority in HY-0.

## Decision Matrix

### 1) Databento present + ATAS present

- Base market state source: Databento.
- ATAS role: semantic enrichment/parity context.
- If disagreement exists, mark conflict as observable metadata; do not transfer authority.

### 2) Databento present + ATAS absent

- Base market state source: Databento.
- ATAS enrichment: marked absent/unavailable.
- Continue with Databento-only bounded packet path.

### 3) Databento absent + ATAS present

- ATAS is not allowed to become primary in this phase.
- No primary-market-state Hybrid packet is admitted downstream.
- Emit bounded readiness/conflict status only (no authority promotion).

### 4) Databento absent + ATAS absent

- No bounded packet admitted downstream.
- Surface unavailable-source status only.

## Invariant

Precedence policy does not alter MT5 runtime authority or live execution behavior in HY-0.
