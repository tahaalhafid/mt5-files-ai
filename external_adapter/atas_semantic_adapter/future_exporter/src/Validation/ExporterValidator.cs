using System.Text.Json;
using AtasRealExporter.Models;

namespace AtasRealExporter.Validation;

internal static class ExporterValidator
{
    public static readonly HashSet<string> ForbiddenSemantics = new(StringComparer.OrdinalIgnoreCase)
    {
        "buy_intent",
        "sell_intent",
        "entry_trigger",
        "exit_trigger",
        "final_support",
        "final_resistance",
        "execution_authority",
        "risk_sizing",
        "governor_state",
        "governor_action",
        "ai_actionability",
        "ai_authority",
        "consumption_mode"
    };

    public static ExporterValidationResult ValidateProfileName(string profile)
    {
        var normalizedProfile = profile.Trim().ToLowerInvariant();
        return normalizedProfile is "minimal" or "rich"
            ? ExporterValidationResult.Ok()
            : ExporterValidationResult.Reject("PROFILE_INVALID");
    }

    public static ExporterValidationResult ValidateInputMode(string mode)
    {
        var normalizedMode = NormalizeUpper(mode);
        return normalizedMode is
            ExporterInputModes.ProfileGeneration or
            ExporterInputModes.ObservationInputFile or
            ExporterInputModes.AcquisitionInputFile or
            ExporterInputModes.AcquisitionSourceFile or
            ExporterInputModes.FusionRuntimeBranch
            ? ExporterValidationResult.Ok()
            : ExporterValidationResult.Reject("INPUT_MODE_INVALID");
    }

    public static ExporterValidationResult ValidateProducerPacket(
        ProducerEvidencePacket packet,
        int freshnessSeconds,
        ExporterConfig config,
        JsonSerializerOptions jsonOptions)
    {
        if (packet is null)
            return ExporterValidationResult.Reject("PACKET_NULL");

        if (!string.Equals(packet.SourceMode, "LIVE", StringComparison.OrdinalIgnoreCase))
            return ExporterValidationResult.Reject("SOURCE_MODE_NOT_LIVE");

        if (packet.ReplayFlag)
            return ExporterValidationResult.Reject("REPLAY_FLAG_FORBIDDEN");

        if (string.IsNullOrWhiteSpace(packet.SourceSymbol) || string.IsNullOrWhiteSpace(packet.ExecutionSymbol))
            return ExporterValidationResult.Reject("SYMBOL_INVALID");

        if (freshnessSeconds <= 0 || freshnessSeconds > 1800)
            return ExporterValidationResult.Reject("FRESHNESS_SECONDS_INVALID");

        if (packet.PacketConfidence < 0.0 || packet.PacketConfidence > 1.0)
            return ExporterValidationResult.Reject("PACKET_CONFIDENCE_INVALID");

        if (packet.OverlayWeightHint < 0.0 || packet.OverlayWeightHint > 0.25)
            return ExporterValidationResult.Reject("OVERLAY_WEIGHT_EXCEEDS_CAP");

        if (packet.LevelCandidates.Count < 1 || packet.LevelCandidates.Count > 3)
            return ExporterValidationResult.Reject("LEVEL_CANDIDATE_COUNT_INVALID");

        if (!string.Equals(config.SourceModeDefault, "LIVE", StringComparison.OrdinalIgnoreCase))
            return ExporterValidationResult.Reject("CONFIG_SOURCE_MODE_MUST_BE_LIVE");

        if (config.TriggerPolicy.AllowDaemon || config.TriggerPolicy.AllowWatcher || config.TriggerPolicy.AllowWebhook)
            return ExporterValidationResult.Reject("CONFIG_TRIGGER_POLICY_NOT_BOUNDED");

        if (!config.WritePolicy.SingleFileStaging)
            return ExporterValidationResult.Reject("CONFIG_SINGLE_FILE_STAGING_REQUIRED");

        if (!string.Equals(config.WritePolicy.WriteMode, "ATOMIC_REPLACE", StringComparison.OrdinalIgnoreCase))
            return ExporterValidationResult.Reject("CONFIG_WRITE_MODE_INVALID");

        if (!config.ContractGuarantees.ProducerEvidenceOnly ||
            !config.ContractGuarantees.NoDirectMt5ShadowWrite ||
            !config.ContractGuarantees.NoAuthoritySemantics)
            return ExporterValidationResult.Reject("CONFIG_CONTRACT_GUARANTEES_INVALID");

        if (!TryParseUtc(packet.EventTime, out var eventTime) ||
            !TryParseUtc(packet.CreatedTime, out var createdTime) ||
            !TryParseUtc(packet.FreshUntil, out var freshUntil))
            return ExporterValidationResult.Reject("TIMESTAMP_INVALID");

        if (!(eventTime <= createdTime && createdTime < freshUntil))
            return ExporterValidationResult.Reject("TIMESTAMP_ORDER_INVALID");

        foreach (var candidate in packet.LevelCandidates)
        {
            if (!TryParseUtc(candidate.FreshUntil, out var candidateFreshUntil))
                return ExporterValidationResult.Reject("CANDIDATE_TIMESTAMP_INVALID");
            if (candidateFreshUntil < createdTime)
                return ExporterValidationResult.Reject("CANDIDATE_FRESHNESS_INVALID");
        }

        var json = JsonSerializer.Serialize(packet, jsonOptions);
        using var doc = JsonDocument.Parse(json);
        if (HasForbiddenField(doc.RootElement))
            return ExporterValidationResult.Reject("FORBIDDEN_SEMANTICS_PRESENT");

        return ExporterValidationResult.Ok();
    }

    public static bool HasForbiddenField(JsonElement element)
    {
        switch (element.ValueKind)
        {
            case JsonValueKind.Object:
                foreach (var property in element.EnumerateObject())
                {
                    if (ForbiddenSemantics.Contains(property.Name))
                        return true;
                    if (HasForbiddenField(property.Value))
                        return true;
                }
                break;
            case JsonValueKind.Array:
                foreach (var item in element.EnumerateArray())
                {
                    if (HasForbiddenField(item))
                        return true;
                }
                break;
        }

        return false;
    }

    private static bool TryParseUtc(string value, out DateTimeOffset parsed)
    {
        return DateTimeOffset.TryParse(value, out parsed);
    }

    private static string NormalizeUpper(string? value)
    {
        return (value ?? string.Empty).Trim().ToUpperInvariant();
    }
}
