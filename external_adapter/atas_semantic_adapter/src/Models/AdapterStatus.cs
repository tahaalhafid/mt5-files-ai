using System.Text.Json.Serialization;

namespace AtasSemanticAdapter.Models;

public sealed class AdapterStatus
{
    [JsonPropertyName("schema_version")]
    public string SchemaVersion { get; set; } = "ATAS_ADAPTER_STATUS_V1";

    [JsonPropertyName("last_run_timestamp")]
    public string LastRunTimestamp { get; set; } = string.Empty;

    [JsonPropertyName("last_input_path")]
    public string LastInputPath { get; set; } = string.Empty;

    [JsonPropertyName("last_output_path")]
    public string LastOutputPath { get; set; } = string.Empty;

    [JsonPropertyName("last_packet_id")]
    public string LastPacketId { get; set; } = string.Empty;

    [JsonPropertyName("last_acceptance_state")]
    public string LastAcceptanceState { get; set; } = "REJECTED";

    [JsonPropertyName("last_rejection_reason")]
    public string LastRejectionReason { get; set; } = "NONE";

    [JsonPropertyName("source_symbol")]
    public string SourceSymbol { get; set; } = string.Empty;

    [JsonPropertyName("execution_symbol")]
    public string ExecutionSymbol { get; set; } = string.Empty;

    [JsonPropertyName("source_symbol_original")]
    public string SourceSymbolOriginal { get; set; } = string.Empty;

    [JsonPropertyName("cross_instrument_translation_applied")]
    public bool CrossInstrumentTranslationApplied { get; set; }

    [JsonPropertyName("price_anchor_fields_suppressed")]
    public bool PriceAnchorFieldsSuppressed { get; set; }

    [JsonPropertyName("cross_instrument_basis_value")]
    public double? CrossInstrumentBasisValue { get; set; }

    [JsonPropertyName("quality_state")]
    public string QualityState { get; set; } = "UNKNOWN";

    [JsonPropertyName("freshness_state")]
    public string FreshnessState { get; set; } = "UNKNOWN";

    [JsonPropertyName("level_candidate_count")]
    public int LevelCandidateCount { get; set; }

    [JsonPropertyName("packet_age_ms")]
    public long PacketAgeMs { get; set; } = -1;

    [JsonPropertyName("shadow_packet_written")]
    public bool ShadowPacketWritten { get; set; }

    [JsonPropertyName("adapter_mode")]
    public string AdapterMode { get; set; } = "ONE_SHOT_SHADOW_ONLY";

    [JsonPropertyName("trace_id")]
    public string TraceId { get; set; } = string.Empty;
}
