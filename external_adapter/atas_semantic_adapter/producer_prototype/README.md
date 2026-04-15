# ATAS Producer Prototype (Phase 1C)

This utility is a bounded stand-in for future ATAS-side export logic.

It does:

- emit producer evidence JSON only
- write into the staged producer-input directory used by the external semantic adapter

It does not:

- normalize to MT5 shadow packet format directly
- change MT5 runtime logic
- introduce execution/risk/governor/AI authority semantics

## Path

- Project: `MQL5/Files/AI/external_adapter/atas_semantic_adapter/producer_prototype/`
- Default output target: `MQL5/Files/AI/external_adapter/atas_semantic_adapter/runtime/producer_input/atas_export_payload.json`

## Build

From `producer_prototype/src`:

```powershell
dotnet build AtasProducerPrototype.csproj
```

## Run

Minimal profile:

```powershell
dotnet run --project AtasProducerPrototype.csproj -- --profile minimal --symbol XAUUSD --execution-symbol XAUUSD --freshness-seconds 180 --config ..\config\producer_prototype_config.example.json
```

Rich profile:

```powershell
dotnet run --project AtasProducerPrototype.csproj -- --profile rich --symbol XAUUSD --execution-symbol XAUUSD --freshness-seconds 180 --config ..\config\producer_prototype_config.example.json
```

## Next Step in Chain

After prototype export writes the staged producer file, run the semantic adapter one-shot to validate/map and write:

- `MQL5/Files/AI/atas_runtime_context.json`
