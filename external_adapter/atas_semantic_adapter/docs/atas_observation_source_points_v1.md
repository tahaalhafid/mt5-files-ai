# ATAS Observation Source Points v1

## Purpose

This document defines conceptual ATAS-side source categories for first-pass real observation binding.

This is a source-point specification only. It does not claim SDK hook implementation in this phase.

## Conceptual Source Categories

### 1) Chart / Cluster-Derived Observation

Conceptual signals:

- recent sweep-like behavior around local extremes
- absorption-like behavior around cluster zones
- delta bias and imbalance state classification

Target use:

- mapped into bounded `microstructure.*` producer fields.

### 2) Market Behavior Around Candidate Levels

Conceptual signals:

- reclaim/non-reclaim behavior near observed levels
- reaction strength and short-window stability
- local touch count and invalidation distance proxy

Target use:

- mapped into bounded `level_candidates[]` evidence records.

### 3) Session / Time Context

Conceptual signals:

- session window classification (for example London, overlap windows)
- event and creation timestamps
- bounded freshness horizon

Target use:

- mapped into producer metadata (`event_time`, `created_time`, `fresh_until`, `session_context`).

### 4) Bounded Quality / Confidence Envelope

Conceptual signals:

- coarse quality state
- bounded confidence estimate
- bounded stability window

Target use:

- mapped into metadata confidence/stability fields only.

## Explicit Non-Sources For First Pass

These are intentionally excluded from first binding:

- raw tick stream dumps
- unbounded depth-book payload blobs
- direct dxFeed parsing in exporter
- execution/risk/governor/AI decision signals

## Separation Reminder

Source-point observations remain exporter-side evidence inputs only.

Semantic adapter remains required for normalization and MT5 shadow packet production.
