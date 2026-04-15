using System.Text.Json.Serialization;

namespace AtasRealExporter.Models;

public sealed class ExporterStatus
{
    [JsonPropertyName("last_run_timestamp")]
    public string LastRunTimestamp { get; set; } = string.Empty;

    [JsonPropertyName("exporter_mode")]
    public string ExporterMode { get; set; } = "ONE_SHOT_FILE_EXPORT";

    [JsonPropertyName("input_mode")]
    public string InputMode { get; set; } = ExporterInputModes.ProfileGeneration;

    [JsonPropertyName("source_input_path")]
    public string SourceInputPath { get; set; } = string.Empty;

    [JsonPropertyName("source_type")]
    public string SourceType { get; set; } = string.Empty;

    [JsonPropertyName("acquisition_handoff_path")]
    public string AcquisitionHandoffPath { get; set; } = string.Empty;

    [JsonPropertyName("profile_used")]
    public string ProfileUsed { get; set; } = string.Empty;

    [JsonPropertyName("packet_id")]
    public string PacketId { get; set; } = string.Empty;

    [JsonPropertyName("source_symbol")]
    public string SourceSymbol { get; set; } = string.Empty;

    [JsonPropertyName("execution_symbol")]
    public string ExecutionSymbol { get; set; } = string.Empty;

    [JsonPropertyName("freshness_seconds")]
    public int FreshnessSeconds { get; set; }

    [JsonPropertyName("level_candidate_count")]
    public int LevelCandidateCount { get; set; }

    [JsonPropertyName("source_reference_price")]
    public double? SourceReferencePrice { get; set; }

    [JsonPropertyName("execution_reference_price")]
    public double? ExecutionReferencePrice { get; set; }

    [JsonPropertyName("cross_instrument_basis_value")]
    public double? CrossInstrumentBasisValue { get; set; }

    [JsonPropertyName("cross_instrument_translation_applied")]
    public bool? CrossInstrumentTranslationApplied { get; set; }

    [JsonPropertyName("price_anchor_fields_suppressed")]
    public bool? PriceAnchorFieldsSuppressed { get; set; }

    [JsonPropertyName("basis_capture_state")]
    public string BasisCaptureState { get; set; } = "NOT_EVALUATED";

    [JsonPropertyName("producer_output_path")]
    public string ProducerOutputPath { get; set; } = string.Empty;

    [JsonPropertyName("write_status")]
    public string WriteStatus { get; set; } = "NOT_RUN";

    [JsonPropertyName("rejection_reason")]
    public string RejectionReason { get; set; } = "NONE";

    [JsonPropertyName("trace_id")]
    public string TraceId { get; set; } = string.Empty;
}
