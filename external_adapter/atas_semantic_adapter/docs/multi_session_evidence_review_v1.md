# MULTI-SESSION-EVIDENCE-1 Consolidated Review

## Scope
Three bounded live sessions were executed on the current ATAS-only baseline using the existing one-shot chain:

- ATAS acquisition source -> exporter one-shot -> producer input -> semantic adapter one-shot -> MT5 shadow context

No architecture or authority behavior changes were introduced.

## Session comparison

### session_A_calm
- Packet: `atas_ind_1775635326`
- Observed activity: `market_state_class=BALANCED_TO_EXPANSION`, `quality_state=MEDIUM`, `session_context=LONDON`
- Adapter result: `ACCEPTED_SHADOW_ONLY`
- Translation: `false`
- Suppression: `true`
- Translated levels: `false`

### session_B_normal
- Packet: `atas_ind_1775635345`
- Observed activity: `market_state_class=BALANCED`, `quality_state=MEDIUM`, `session_context=LONDON`
- Adapter result: `ACCEPTED_SHADOW_ONLY`
- Translation: `true`
- Suppression: `false`
- Translated levels: `true`

### session_C_active
- Packet: `atas_ind_1775635367`
- Observed activity: `market_state_class=BALANCED`, `quality_state=MEDIUM`, `session_context=LONDON`
- Adapter result: `ACCEPTED_SHADOW_ONLY`
- Translation: `true`
- Suppression: `false`
- Translated levels: `true`

## Consolidated findings
- Sessions with valid basis/translation active: **2/3** (`B`, `C`).
- Sessions that remained in suppression fallback: **1/3** (`A`).
- Translation activation frequency: **66.7%** across this bounded run.
- Freshness at adapter acceptance remained stable (`FRESH`) in all three sessions.
- `atas_runtime_context.json` updated in all sessions.
- `atas_runtime_context_status.json` updated during session A and then remained unchanged during B/C (status writer cadence differs from exporter/adapter one-shot cadence).
- Context/status remained consistent on operating invariants (`SHADOW_ONLY`, source/execution identity discipline), but not packet-id synchronized on every session.
- Semantic-only fallback remained useful: session A accepted safely with suppression active.
- New blocker emergence: **none**. Remaining behavior is conditional activation by basis validity/freshness gates, as designed.

## Evidence locations
- `runtime/evidence_archive/session_20260408_110216_A_calm/`
- `runtime/evidence_archive/session_20260408_110237_B_normal/`
- `runtime/evidence_archive/session_20260408_110303_C_active/`
