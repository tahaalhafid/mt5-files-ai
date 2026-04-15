using System.Text.Json.Serialization;

namespace AtasRealExporter.Models;

public sealed class FusionRuntimeConfig
{
    [JsonPropertyName("schema_version")]
    public string SchemaVersion { get; set; } = "HYBRID_FUSION_RUNTIME_CONFIG_V1";

    [JsonPropertyName("fusion_enabled")]
    public bool FusionEnabled { get; set; }

    [JsonPropertyName("databento_required_for_primary_market_state")]
    public bool DatabentoRequiredForPrimaryMarketState { get; set; } = true;

    [JsonPropertyName("atas_auto_promote_to_primary")]
    public bool AtasAutoPromoteToPrimary { get; set; }

    [JsonPropertyName("concordance_tracking_enabled")]
    public bool ConcordanceTrackingEnabled { get; set; } = true;

    [JsonPropertyName("conflict_tracking_enabled")]
    public bool ConflictTrackingEnabled { get; set; } = true;

    [JsonPropertyName("freshness_alignment_required")]
    public bool FreshnessAlignmentRequired { get; set; } = true;

    [JsonPropertyName("symbol_alignment_required")]
    public bool SymbolAlignmentRequired { get; set; } = true;

    [JsonPropertyName("semantic_adapter_mandatory")]
    public bool SemanticAdapterMandatory { get; set; } = true;

    [JsonPropertyName("direct_mt5_write_allowed")]
    public bool DirectMt5WriteAllowed { get; set; }

    [JsonPropertyName("max_branch_time_skew_sec")]
    public int MaxBranchTimeSkewSec { get; set; } = 120;

    [JsonPropertyName("databento_source_packet_path")]
    public string DatabentoSourcePacketPath { get; set; } = "..\\runtime\\databento_source\\databento_source_packet.json";

    [JsonPropertyName("atas_semantic_packet_path")]
    public string AtasSemanticPacketPath { get; set; } = "..\\runtime\\atas_source\\atas_semantic_packet.json";

    [JsonPropertyName("acquisition_output_path")]
    public string AcquisitionOutputPath { get; set; } = "..\\runtime\\acquisition_input\\acquisition_input_payload.json";

    [JsonPropertyName("fusion_status_output_path")]
    public string FusionStatusOutputPath { get; set; } = "..\\runtime\\fusion\\fusion_status.json";

    [JsonPropertyName("write_policy")]
    public FusionWritePolicy WritePolicy { get; set; } = new();
}

public sealed class FusionWritePolicy
{
    [JsonPropertyName("write_mode")]
    public string WriteMode { get; set; } = "ATOMIC_REPLACE";

    [JsonPropertyName("temp_suffix")]
    public string TempSuffix { get; set; } = ".tmp";
}

