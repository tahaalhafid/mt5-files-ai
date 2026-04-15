# ATAS Indicator Exporter Deployment v1

## Component Type

This project is a custom indicator/exporter DLL class library.

It is not a ChartStrategy and must not be deployed as a trading strategy.

## Project Entry

- project file: `src/AtasObservationExporter.csproj`
- indicator class: `src/AtasObservationExporterIndicator.cs`

## Build Command

From `atas_indicator_exporter/src`:

```powershell
dotnet build AtasObservationExporter.csproj
```

## Local Build Notes

The project references ATAS platform assemblies via:

- `C:\Program Files (x86)\ATAS Platform\ATAS.Indicators.dll`
- `C:\Program Files (x86)\ATAS Platform\ATAS.Types.dll`
- `C:\Program Files (x86)\ATAS Platform\Utils.Common.dll`

If ATAS is installed elsewhere, pass:

```powershell
dotnet build AtasObservationExporter.csproj -p:AtasPlatformRoot="D:\Path\To\ATAS Platform"
```

## Runtime Config

Config file:

- `config/atas_indicator_exporter.example.json`

Optional environment override:

- `ATAS_INDICATOR_EXPORTER_CONFIG=<full path to config json>`

## Export Target

The exporter writes to (Direct Write primary path):

- `MQL5/Files/AI/atas_microstructure_context.json`

Legacy mirror (written automatically when primary is active):

- `MQL5/Files/AI/atas_runtime_context.json`

## Status Surface

Direct Write writer status path:

- `MQL5/Files/AI/atas_microstructure_writer_status.json`

Note: `atas_indicator_exporter/runtime/atas_indicator_exporter_status.json` is the OLD chain status file (schema ATAS_INDICATOR_EXPORTER_STATUS_V1). It is legacy and inactive for the Direct Write path.

## Deployment Into ATAS

1. Build the DLL in an ATAS-compatible .NET SDK environment.
2. Deploy the DLL into the ATAS custom indicator loading path used by the local ATAS installation.
3. Attach the indicator to the chart/instrument used for bounded export.
4. Confirm status file updates and downstream adapter acceptance.

This deployment must preserve shadow-only, non-authoritative semantics.
