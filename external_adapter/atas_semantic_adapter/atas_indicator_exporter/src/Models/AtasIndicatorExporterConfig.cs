using System.Text.Json.Serialization;

namespace AtasObservationExporter.Models;

public sealed class AtasIndicatorExporterConfig
{
    [JsonPropertyName("schema_version")]
    public string SchemaVersion { get; set; } = "ATAS_INDICATOR_EXPORTER_CONFIG_V1";

    [JsonPropertyName("exporter_mode")]
    public string ExporterMode { get; set; } = "ATAS_DIRECT_WRITE_CORE";

    [JsonPropertyName("source_platform")]
    public string SourcePlatform { get; set; } = "ATAS_INDICATOR_DLL";

    [JsonPropertyName("source_mode")]
    public string SourceMode { get; set; } = "LIVE";

    [JsonPropertyName("source_symbol_default")]
    public string SourceSymbolDefault { get; set; } = "XAUUSD";

    [JsonPropertyName("execution_symbol_default")]
    public string ExecutionSymbolDefault { get; set; } = "XAUUSD";

    [JsonPropertyName("session_context_default")]
    public string SessionContextDefault { get; set; } = "LONDON";

    [JsonPropertyName("quality_state_default")]
    public string QualityStateDefault { get; set; } = "MEDIUM";

    [JsonPropertyName("observation_confidence_default")]
    public double ObservationConfidenceDefault { get; set; } = 0.65;

    [JsonPropertyName("signal_stability_window_sec")]
    public int SignalStabilityWindowSec { get; set; } = 180;

    [JsonPropertyName("freshness_window_sec")]
    public int FreshnessWindowSec { get; set; } = 180;

    [JsonPropertyName("overlay_weight_hint")]
    public double OverlayWeightHint { get; set; } = 0.20;

    [JsonPropertyName("execution_reference_price_hint")]
    public double ExecutionReferencePriceHint { get; set; }

    [JsonPropertyName("execution_reference_status_path")]
    public string ExecutionReferenceStatusPath { get; set; } = string.Empty;

    [JsonPropertyName("execution_reference_max_age_seconds")]
    public int ExecutionReferenceMaxAgeSeconds { get; set; } = 120;

    [JsonPropertyName("reference_alignment_max_ms")]
    public int ReferenceAlignmentMaxMs { get; set; } = 120000;

    [JsonPropertyName("cross_instrument_basis_abs_max")]
    public double CrossInstrumentBasisAbsMax { get; set; } = 10000.0;

    [JsonPropertyName("allow_execution_reference_hint_fallback")]
    public bool AllowExecutionReferenceHintFallback { get; set; }

    [JsonPropertyName("max_level_candidates")]
    public int MaxLevelCandidates { get; set; } = 2;

    [JsonPropertyName("export_interval_ms")]
    public int ExportIntervalMs { get; set; } = 1500;

    [JsonPropertyName("output_path")]
    public string OutputPath { get; set; } = string.Empty;

    [JsonPropertyName("status_output_path")]
    public string StatusOutputPath { get; set; } = string.Empty;

    [JsonPropertyName("temp_suffix")]
    public string TempSuffix { get; set; } = ".tmp";
}
