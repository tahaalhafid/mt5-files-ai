namespace AtasSemanticAdapter.Validation;

public static class AdapterAcceptanceStates
{
    public const string AcceptedShadowOnly = "ACCEPTED_SHADOW_ONLY";
    public const string Rejected = "REJECTED";
    public const string Error = "ERROR";
}

public static class AdapterInputModes
{
    public const string DirectFile = "DIRECT_FILE";
    public const string ProducerInputFile = "PRODUCER_INPUT_FILE";
}

public static class AdapterRejectionReasons
{
    public const string None = "NONE";
    public const string NotEvaluated = "NOT_EVALUATED";
    public const string SchemaInvalid = "SCHEMA_INVALID";
    public const string PacketStale = "PACKET_STALE";
    public const string SymbolMismatch = "SYMBOL_MISMATCH";
    public const string SourceModeForbidden = "SOURCE_MODE_FORBIDDEN";
    public const string QualityTooLow = "QUALITY_TOO_LOW";
    public const string FreshnessWindowExpired = "FRESHNESS_WINDOW_EXPIRED";
    public const string OverlayDisabled = "OVERLAY_DISABLED";
    public const string ForbiddenSemantics = "FORBIDDEN_SEMANTICS";
    public const string OverlayWeightCapExceeded = "OVERLAY_WEIGHT_CAP_EXCEEDED";
    public const string MalformedPayload = "MALFORMED_PAYLOAD";
    public const string ConfigInvalidMt5OutputPath = "CONFIG_INVALID_MT5_OUTPUT_PATH";
    public const string ConfigInvalidStatusOutputPath = "CONFIG_INVALID_STATUS_OUTPUT_PATH";
    public const string ConfigInvalidInputMode = "CONFIG_INVALID_INPUT_MODE";
    public const string ConfigInvalidProducerInputPath = "CONFIG_INVALID_PRODUCER_INPUT_PATH";
    public const string ConfigInvalidDefaultProducerInputFile = "CONFIG_INVALID_DEFAULT_PRODUCER_INPUT_FILE";
    public const string ConfigInvalidMaxLevelCandidates = "CONFIG_INVALID_MAX_LEVEL_CANDIDATES";
    public const string ConfigInvalidOverlayCap = "CONFIG_INVALID_OVERLAY_CAP";
    public const string ConfigInvalidConsumptionMode = "CONFIG_INVALID_CONSUMPTION_MODE";
    public const string ConfigInvalidSourceModes = "CONFIG_INVALID_SOURCE_MODES";
    public const string ConfigInvalidQualityStates = "CONFIG_INVALID_QUALITY_STATES";
    public const string ConfigInvalidMaxPacketAge = "CONFIG_INVALID_MAX_PACKET_AGE";
    public const string ConfigInvalidMinConfidence = "CONFIG_INVALID_MIN_CONFIDENCE";
    public const string MissingInputSource = "MISSING_INPUT_SOURCE";
}
