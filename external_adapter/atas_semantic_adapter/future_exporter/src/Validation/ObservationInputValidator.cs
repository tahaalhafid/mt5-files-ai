using System.Text.Json;
using AtasRealExporter.Models;

namespace AtasRealExporter.Validation;

internal static class ObservationInputValidator
{
    public static ExporterValidationResult Validate(
        ObservationInputPayload payload,
        JsonDocument rawDocument,
        ExporterConfig config)
    {
        var core = ValidateCore(payload, config);
        if (!core.Accepted)
            return core;

        if (rawDocument is null)
            return ExporterValidationResult.Reject("OBSERVATION_INPUT_RAW_NULL");

        if (ExporterValidator.HasForbiddenField(rawDocument.RootElement))
            return ExporterValidationResult.Reject("OBSERVATION_FORBIDDEN_SEMANTICS_PRESENT");

        return ExporterValidationResult.Ok();
    }

    public static ExporterValidationResult ValidateMapped(
        ObservationInputPayload payload,
        ExporterConfig config)
    {
        return ValidateCore(payload, config);
    }

    private static ExporterValidationResult ValidateCore(
        ObservationInputPayload payload,
        ExporterConfig config)
    {
        if (payload is null)
            return ExporterValidationResult.Reject("OBSERVATION_INPUT_NULL");

        if (string.IsNullOrWhiteSpace(payload.ObservationSetId))
            return ExporterValidationResult.Reject("OBSERVATION_SET_ID_MISSING");

        if (string.IsNullOrWhiteSpace(payload.SourceSymbol) || string.IsNullOrWhiteSpace(payload.ExecutionSymbol))
            return ExporterValidationResult.Reject("OBSERVATION_SYMBOL_INVALID");

        if (!string.Equals(payload.SourceMode, "LIVE", StringComparison.OrdinalIgnoreCase))
            return ExporterValidationResult.Reject("OBSERVATION_SOURCE_MODE_NOT_LIVE");

        if (!TryParseUtc(payload.EventTime, out var eventTime) ||
            !TryParseUtc(payload.CreatedTime, out var createdTime) ||
            !TryParseUtc(payload.FreshUntil, out var freshUntil))
            return ExporterValidationResult.Reject("OBSERVATION_TIMESTAMP_INVALID");

        if (!(eventTime <= createdTime && createdTime < freshUntil))
            return ExporterValidationResult.Reject("OBSERVATION_TIMESTAMP_ORDER_INVALID");

        if (string.IsNullOrWhiteSpace(payload.SessionContext))
            return ExporterValidationResult.Reject("OBSERVATION_SESSION_CONTEXT_MISSING");

        if (payload.ObservationConfidence < 0.0 || payload.ObservationConfidence > 1.0)
            return ExporterValidationResult.Reject("OBSERVATION_CONFIDENCE_INVALID");

        if (payload.SignalStabilityWindowSec <= 0)
            return ExporterValidationResult.Reject("OBSERVATION_STABILITY_WINDOW_INVALID");

        if (payload.OverlayWeightHint < 0.0 || payload.OverlayWeightHint > 0.25)
            return ExporterValidationResult.Reject("OBSERVATION_OVERLAY_WEIGHT_EXCEEDS_CAP");

        if (payload.LevelBehaviorCandidates.Count < 1 || payload.LevelBehaviorCandidates.Count > 3)
            return ExporterValidationResult.Reject("OBSERVATION_LEVEL_CANDIDATE_COUNT_INVALID");

        foreach (var candidate in payload.LevelBehaviorCandidates)
        {
            if (string.IsNullOrWhiteSpace(candidate.LevelSideCandidate) ||
                string.IsNullOrWhiteSpace(candidate.LevelClass) ||
                string.IsNullOrWhiteSpace(candidate.LevelOrigin))
                return ExporterValidationResult.Reject("OBSERVATION_LEVEL_CANDIDATE_REQUIRED_FIELD_MISSING");

            if (!TryParseUtc(candidate.FreshUntil, out var candidateFreshUntil))
                return ExporterValidationResult.Reject("OBSERVATION_LEVEL_CANDIDATE_TIMESTAMP_INVALID");

            if (candidateFreshUntil < createdTime)
                return ExporterValidationResult.Reject("OBSERVATION_LEVEL_CANDIDATE_STALE");
        }

        if (config.TriggerPolicy.AllowDaemon || config.TriggerPolicy.AllowWatcher || config.TriggerPolicy.AllowWebhook)
            return ExporterValidationResult.Reject("CONFIG_TRIGGER_POLICY_NOT_BOUNDED");

        return ExporterValidationResult.Ok();
    }

    private static bool TryParseUtc(string value, out DateTimeOffset parsed)
    {
        return DateTimeOffset.TryParse(value, out parsed);
    }
}
