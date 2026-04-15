using System.Text.Json.Serialization;

namespace AtasRealExporter.Models;

public sealed class ExporterConfig
{
    [JsonPropertyName("schema_version")]
    public string SchemaVersion { get; set; } = "ATAS_EXPORTER_RUNTIME_CONFIG_V1";

    [JsonPropertyName("exporter_mode")]
    public string ExporterMode { get; set; } = "ONE_SHOT_FILE_EXPORT";

    [JsonPropertyName("producer_input_target_path")]
    public string ProducerInputTargetPath { get; set; } = "..\\..\\runtime\\producer_input\\";

    [JsonPropertyName("default_producer_filename")]
    public string DefaultProducerFilename { get; set; } = "atas_export_payload.json";

    [JsonPropertyName("status_output_path")]
    public string StatusOutputPath { get; set; } = "..\\runtime\\exporter_status.json";

    [JsonPropertyName("source_platform")]
    public string SourcePlatform { get; set; } = "ATAS";

    [JsonPropertyName("source_mode_default")]
    public string SourceModeDefault { get; set; } = "LIVE";

    [JsonPropertyName("symbol_defaults")]
    public ExporterSymbolDefaults SymbolDefaults { get; set; } = new();

    [JsonPropertyName("freshness_window_seconds_default")]
    public int FreshnessWindowSecondsDefault { get; set; } = 180;

    [JsonPropertyName("trigger_policy")]
    public ExporterTriggerPolicy TriggerPolicy { get; set; } = new();

    [JsonPropertyName("write_policy")]
    public ExporterWritePolicy WritePolicy { get; set; } = new();

    [JsonPropertyName("profile_mode_default")]
    public string ProfileModeDefault { get; set; } = "minimal";

    [JsonPropertyName("input_mode")]
    public string InputMode { get; set; } = ExporterInputModes.ProfileGeneration;

    [JsonPropertyName("observation_input_path")]
    public string ObservationInputPath { get; set; } = "..\\examples\\observation_input_minimal_valid.json";

    [JsonPropertyName("acquisition_input_path")]
    public string AcquisitionInputPath { get; set; } = "..\\runtime\\acquisition_input\\acquisition_input_payload.json";

    [JsonPropertyName("acquisition_source_type")]
    public string AcquisitionSourceType { get; set; } = AcquisitionSourceTypes.AtasExportFileDrop;

    [JsonPropertyName("acquisition_source_input_path")]
    public string AcquisitionSourceInputPath { get; set; } = "..\\runtime\\acquisition_source\\atas_observation_export.json";

    [JsonPropertyName("acquisition_handoff_path")]
    public string AcquisitionHandoffPath { get; set; } = "..\\runtime\\acquisition_input\\acquisition_input_payload.json";

    [JsonPropertyName("execution_reference_status_path")]
    public string ExecutionReferenceStatusPath { get; set; } = "..\\..\\..\\..\\atas_runtime_context_status.json";

    [JsonPropertyName("execution_reference_max_age_seconds")]
    public int ExecutionReferenceMaxAgeSeconds { get; set; } = 120;

    [JsonPropertyName("reference_alignment_max_ms")]
    public int ReferenceAlignmentMaxMs { get; set; } = 120000;

    [JsonPropertyName("cross_instrument_basis_abs_max")]
    public double CrossInstrumentBasisAbsMax { get; set; } = 10000.0;

    [JsonPropertyName("profile_fallback_behavior")]
    public string ProfileFallbackBehavior { get; set; } = "MANUAL_MODE_SWITCH_ONLY";

    [JsonPropertyName("profile_defaults")]
    public ExporterProfileDefaults ProfileDefaults { get; set; } = new();

    [JsonPropertyName("contract_guarantees")]
    public ExporterContractGuarantees ContractGuarantees { get; set; } = new();
}

public sealed class ExporterSymbolDefaults
{
    [JsonPropertyName("source_symbol")]
    public string SourceSymbol { get; set; } = "XAUUSD";

    [JsonPropertyName("execution_symbol")]
    public string ExecutionSymbol { get; set; } = "XAUUSD";
}

public sealed class ExporterTriggerPolicy
{
    [JsonPropertyName("allowed_trigger_mode")]
    public string AllowedTriggerMode { get; set; } = "MANUAL_ONE_SHOT";

    [JsonPropertyName("allow_daemon")]
    public bool AllowDaemon { get; set; }

    [JsonPropertyName("allow_watcher")]
    public bool AllowWatcher { get; set; }

    [JsonPropertyName("allow_webhook")]
    public bool AllowWebhook { get; set; }
}

public sealed class ExporterWritePolicy
{
    [JsonPropertyName("write_mode")]
    public string WriteMode { get; set; } = "ATOMIC_REPLACE";

    [JsonPropertyName("temp_suffix")]
    public string TempSuffix { get; set; } = ".tmp";

    [JsonPropertyName("single_file_staging")]
    public bool SingleFileStaging { get; set; } = true;
}

public sealed class ExporterProfileDefaults
{
    [JsonPropertyName("minimal")]
    public ExporterProfileTemplate Minimal { get; set; } = new()
    {
        DataQualityState = "MEDIUM",
        PacketConfidence = 0.56,
        OverlayWeightHint = 0.18,
        MarketStateClass = "BALANCED",
        SessionContext = "LONDON"
    };

    [JsonPropertyName("rich")]
    public ExporterProfileTemplate Rich { get; set; } = new()
    {
        DataQualityState = "HIGH",
        PacketConfidence = 0.78,
        OverlayWeightHint = 0.23,
        MarketStateClass = "BALANCED_TO_EXPANSION",
        SessionContext = "LONDON_NY_OVERLAP"
    };
}

public sealed class ExporterProfileTemplate
{
    [JsonPropertyName("data_quality_state")]
    public string DataQualityState { get; set; } = "MEDIUM";

    [JsonPropertyName("packet_confidence")]
    public double PacketConfidence { get; set; } = 0.56;

    [JsonPropertyName("overlay_weight_hint")]
    public double OverlayWeightHint { get; set; } = 0.18;

    [JsonPropertyName("market_state_class")]
    public string MarketStateClass { get; set; } = "BALANCED";

    [JsonPropertyName("session_context")]
    public string SessionContext { get; set; } = "LONDON";
}

public sealed class ExporterContractGuarantees
{
    [JsonPropertyName("producer_evidence_only")]
    public bool ProducerEvidenceOnly { get; set; } = true;

    [JsonPropertyName("no_direct_mt5_shadow_write")]
    public bool NoDirectMt5ShadowWrite { get; set; } = true;

    [JsonPropertyName("no_authority_semantics")]
    public bool NoAuthoritySemantics { get; set; } = true;
}
