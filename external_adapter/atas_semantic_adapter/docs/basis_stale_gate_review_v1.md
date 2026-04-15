# BASIS-STALE-GATE-1 Review

## Exact stale-gate cause
- Stale suppression was triggered in:
  - `future_exporter/src/Mapping/CrossInstrumentBasisCapture.cs`
  - condition: `ageMs > execution_reference_max_age_seconds * 1000`
  - emitted state: `CROSS_INSTRUMENT_SUPPRESSED_EXECUTION_REFERENCE_STALE`
- MT5 status timestamp format (`yyyy.MM.dd HH:mm:ss`) had been interpreted as UTC in the original parse path, inflating age by timezone offset.

## Minimal correction applied
1. Timestamp parse normalization fix in `CrossInstrumentBasisCapture.cs`:
   - prefer round-trip parsing for offset-aware values,
   - parse MT5 local-format timestamps (`yyyy.MM.dd HH:mm:ss` / `yyyy-MM-dd HH:mm:ss`) with `AssumeLocal`,
   - keep universal fallback parse.
2. Tiny stale-gate threshold adjustment in live exporter config:
   - `execution_reference_max_age_seconds`: `120 -> 300`
   - file: `future_exporter/config/atas_exporter_runtime_config.example.json`

## Why the threshold update was needed
- After timezone fix, stale rejections still occurred during normal one-shot timing gaps when MT5 status capture lag exceeded 120s.
- Observed gap example: ~183s (valid live capture, but rejected by old 120s gate).

## Post-fix bounded rerun outcome
- Exporter one-shot: `EXPORTER_WRITE_SUCCESS`
- Adapter one-shot: `ACCEPTED_SHADOW_ONLY`
- Downstream now shows:
  - `execution_reference_price` present
  - `cross_instrument_basis_value` present
  - `cross_instrument_translation_applied = true`
  - `price_anchor_fields_suppressed = false`
  - translated execution-space level prices present in `atas_runtime_context.json`

## Fallback safety preserved
- Suppression fallback remains active whenever execution reference is genuinely stale/invalid/misaligned.
- No MT5 trading/authority behavior was changed.
