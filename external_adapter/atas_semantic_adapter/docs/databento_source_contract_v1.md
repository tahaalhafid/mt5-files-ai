# Databento Source Contract v1

## Contract Purpose

Define the bounded Databento source envelope for HY-1 and lock what the branch may and may not emit.

## Databento Source May Emit

- source metadata:
  - `source_packet_id`
  - `source_mode`
  - `source_symbol`
  - `execution_symbol`
  - `event_time`, `created_time`, `fresh_until`
  - `source_health`, `data_quality_state`
  - `packet_confidence`
  - `trace_id`
- bounded market-state abstractions for later fusion:
  - `session_context`
  - `mid_price`
  - `spread_ticks`
  - `trade_intensity_state`
  - `book_pressure_state`
  - `volatility_state`
  - `liquidity_state`
- bounded book/trade snapshot abstractions:
  - `best_bid_price`
  - `best_ask_price`
  - `last_trade_price`
  - `last_trade_size`
  - `rolling_volume_hint`

## Databento Source Must Not Emit

- raw unbounded feed dumps
- execution authority fields
- BUY/SELL, entry/exit, decision-routing semantics
- risk/governor/AI authority semantics
- canonical support/resistance authority
- MT5 shadow packet fields or direct MT5 output semantics

## Branch Separation

- Databento contract carries primary base market-state substrate fields.
- ATAS semantic-only branch fields are not part of Databento source payload in HY-1.
- Fusion remains the later external stage where branch outputs are combined.

## Downstream Invariant

Any path to MT5 must still pass through semantic adapter and remain `SHADOW_ONLY`.
