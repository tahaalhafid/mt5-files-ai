using System.Text.Json.Serialization;

namespace AtasSemanticAdapter.Models;

public sealed class AdapterConfig
{
    [JsonPropertyName("schema_version")]
    public string SchemaVersion { get; set; } = "ATAS_ADAPTER_CONFIG_V1";

    [JsonPropertyName("adapter_mode")]
    public string AdapterMode { get; set; } = "ONE_SHOT_SHADOW_ONLY";

    [JsonPropertyName("input_mode")]
    public string InputMode { get; set; } = "DIRECT_FILE";

    [JsonPropertyName("producer_input_path")]
    public string ProducerInputPath { get; set; } = "..\\runtime\\producer_input";

    [JsonPropertyName("default_producer_input_file")]
    public string DefaultProducerInputFile { get; set; } = "atas_export_payload.json";

    [JsonPropertyName("mt5_output_path")]
    public string Mt5OutputPath { get; set; } = "..\\..\\..\\atas_runtime_context.json";

    [JsonPropertyName("status_output_path")]
    public string StatusOutputPath { get; set; } = "..\\runtime\\adapter_status.json";

    [JsonPropertyName("max_packet_age_ms")]
    public int MaxPacketAgeMs { get; set; } = 180000;

    [JsonPropertyName("min_packet_confidence")]
    public double MinPacketConfidence { get; set; } = 0.35;

    [JsonPropertyName("allowed_source_modes")]
    public List<string> AllowedSourceModes { get; set; } = new() { "LIVE" };

    [JsonPropertyName("allowed_quality_states")]
    public List<string> AllowedQualityStates { get; set; } = new() { "HIGH", "MEDIUM" };

    [JsonPropertyName("max_level_candidates")]
    public int MaxLevelCandidates { get; set; } = 3;

    [JsonPropertyName("overlay_weight_cap")]
    public double OverlayWeightCap { get; set; } = 0.25;

    [JsonPropertyName("enforce_shadow_only")]
    public bool EnforceShadowOnly { get; set; } = true;
}
