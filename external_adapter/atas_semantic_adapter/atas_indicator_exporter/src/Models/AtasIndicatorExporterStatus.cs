using System.Text.Json.Serialization;

namespace AtasObservationExporter.Models;

public sealed class AtasIndicatorExporterStatus
{
    [JsonPropertyName("schema_version")]
    public string SchemaVersion { get; set; } = "ATAS_DIRECT_WRITE_STATUS_V1";

    [JsonPropertyName("last_write_attempt_utc")]
    public string LastWriteAttemptUtc { get; set; } = string.Empty;

    [JsonPropertyName("output_path")]
    public string OutputPath { get; set; } = string.Empty;

    [JsonPropertyName("write_status")]
    public string WriteStatus { get; set; } = "NOT_RUN";

    [JsonPropertyName("last_rejection_reason")]
    public string LastRejectionReason { get; set; } = "NONE";

    [JsonPropertyName("last_packet_id")]
    public string LastPacketId { get; set; } = string.Empty;

    [JsonPropertyName("last_file_timestamp_utc")]
    public string LastFileTimestampUtc { get; set; } = string.Empty;

    [JsonPropertyName("source_symbol")]
    public string SourceSymbol { get; set; } = string.Empty;

    [JsonPropertyName("execution_symbol")]
    public string ExecutionSymbol { get; set; } = string.Empty;

    [JsonPropertyName("source_mode")]
    public string SourceMode { get; set; } = string.Empty;

    [JsonPropertyName("packet_validity")]
    public string PacketValidity { get; set; } = string.Empty;

    [JsonPropertyName("quality_state")]
    public string QualityState { get; set; } = string.Empty;

    [JsonPropertyName("confidence_ceiling")]
    public double ConfidenceCeiling { get; set; }
}
