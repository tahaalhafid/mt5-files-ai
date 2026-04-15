using System.Text.Json.Serialization;

namespace AtasRealExporter.Models;

public static class FusionPrimarySources
{
    public const string Databento = "DATABENTO";
}

public static class FusionConcordanceStates
{
    public const string Concordant = "CONCORDANT";
    public const string Conflict = "CONFLICT";
    public const string Neutral = "NEUTRAL";
    public const string NotAvailable = "NOT_AVAILABLE";
}

public sealed class FusionDatabentoInputState
{
    [JsonPropertyName("present")]
    public bool Present { get; set; }

    [JsonPropertyName("packet_path")]
    public string PacketPath { get; set; } = string.Empty;

    [JsonPropertyName("validation_state")]
    public string ValidationState { get; set; } = "NOT_RUN";

    [JsonPropertyName("validation_reason")]
    public string ValidationReason { get; set; } = "NONE";

    [JsonPropertyName("packet")]
    public DatabentoSourceEnvelope? Packet { get; set; }
}

public sealed class FusionAtasInputState
{
    [JsonPropertyName("present")]
    public bool Present { get; set; }

    [JsonPropertyName("packet_path")]
    public string PacketPath { get; set; } = string.Empty;

    [JsonPropertyName("validation_state")]
    public string ValidationState { get; set; } = "NOT_RUN";

    [JsonPropertyName("validation_reason")]
    public string ValidationReason { get; set; } = "NONE";

    [JsonPropertyName("packet")]
    public AtasSemanticSourceEnvelope? Packet { get; set; }
}

public sealed class FusionConcordanceMetadata
{
    [JsonPropertyName("concordance_state")]
    public string ConcordanceState { get; set; } = FusionConcordanceStates.NotAvailable;

    [JsonPropertyName("conflict_state")]
    public string ConflictState { get; set; } = "NONE";

    [JsonPropertyName("symbol_alignment_state")]
    public string SymbolAlignmentState { get; set; } = "UNKNOWN";

    [JsonPropertyName("freshness_alignment_state")]
    public string FreshnessAlignmentState { get; set; } = "UNKNOWN";

    [JsonPropertyName("notes")]
    public string Notes { get; set; } = string.Empty;
}

public sealed class FusedAcquisitionPacketEnvelope
{
    [JsonPropertyName("fusion_packet_id")]
    public string FusionPacketId { get; set; } = string.Empty;

    [JsonPropertyName("trace_id")]
    public string TraceId { get; set; } = string.Empty;

    [JsonPropertyName("primary_source")]
    public string PrimarySource { get; set; } = FusionPrimarySources.Databento;

    [JsonPropertyName("atas_enrichment_present")]
    public bool AtasEnrichmentPresent { get; set; }

    [JsonPropertyName("source_health_summary")]
    public string SourceHealthSummary { get; set; } = "UNKNOWN";

    [JsonPropertyName("concordance")]
    public FusionConcordanceMetadata Concordance { get; set; } = new();

    [JsonPropertyName("acquisition_payload")]
    public AcquisitionInputPayload AcquisitionPayload { get; set; } = new();
}

public sealed class FusionRuntimeStatus
{
    [JsonPropertyName("schema_version")]
    public string SchemaVersion { get; set; } = "HYBRID_FUSION_STATUS_V1";

    [JsonPropertyName("fusion_state")]
    public string FusionState { get; set; } = "NOT_RUN";

    [JsonPropertyName("last_acceptance_state")]
    public string LastAcceptanceState { get; set; } = "NOT_RUN";

    [JsonPropertyName("last_rejection_reason")]
    public string LastRejectionReason { get; set; } = "NONE";

    [JsonPropertyName("fusion_packet_id")]
    public string FusionPacketId { get; set; } = string.Empty;

    [JsonPropertyName("trace_id")]
    public string TraceId { get; set; } = string.Empty;

    [JsonPropertyName("primary_source")]
    public string PrimarySource { get; set; } = FusionPrimarySources.Databento;

    [JsonPropertyName("databento_present")]
    public bool DatabentoPresent { get; set; }

    [JsonPropertyName("atas_present")]
    public bool AtasPresent { get; set; }

    [JsonPropertyName("atas_enrichment_present")]
    public bool AtasEnrichmentPresent { get; set; }

    [JsonPropertyName("concordance_state")]
    public string ConcordanceState { get; set; } = FusionConcordanceStates.NotAvailable;

    [JsonPropertyName("conflict_state")]
    public string ConflictState { get; set; } = "NONE";

    [JsonPropertyName("symbol_alignment_state")]
    public string SymbolAlignmentState { get; set; } = "UNKNOWN";

    [JsonPropertyName("freshness_alignment_state")]
    public string FreshnessAlignmentState { get; set; } = "UNKNOWN";

    [JsonPropertyName("source_symbol")]
    public string SourceSymbol { get; set; } = string.Empty;

    [JsonPropertyName("execution_symbol")]
    public string ExecutionSymbol { get; set; } = string.Empty;

    [JsonPropertyName("acquisition_output_path")]
    public string AcquisitionOutputPath { get; set; } = string.Empty;

    [JsonPropertyName("status_timestamp")]
    public string StatusTimestamp { get; set; } = string.Empty;

    [JsonPropertyName("semantic_adapter_mandatory")]
    public bool SemanticAdapterMandatory { get; set; } = true;

    [JsonPropertyName("direct_mt5_write_allowed")]
    public bool DirectMt5WriteAllowed { get; set; }

    [JsonPropertyName("shadow_only")]
    public bool ShadowOnly { get; set; } = true;

    [JsonPropertyName("notes")]
    public string Notes { get; set; } = string.Empty;
}

public sealed class FusionExecutionResult
{
    public bool Accepted { get; set; }
    public string RejectionReason { get; set; } = "NONE";
    public string FusionPacketId { get; set; } = string.Empty;
    public string TraceId { get; set; } = string.Empty;
    public string SourceSymbol { get; set; } = string.Empty;
    public string ExecutionSymbol { get; set; } = string.Empty;
    public int LevelCandidateCount { get; set; }
    public bool DatabentoPresent { get; set; }
    public bool AtasPresent { get; set; }
    public bool AtasEnrichmentPresent { get; set; }
    public string AcquisitionOutputPath { get; set; } = string.Empty;
    public string DatabentoInputPath { get; set; } = string.Empty;
    public string AtasInputPath { get; set; } = string.Empty;
}

