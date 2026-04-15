using System.Text.Json;
using AtasRealExporter.Models;

namespace AtasRealExporter.Validation;

internal static class AcquisitionInputValidator
{
    public static ExporterValidationResult Validate(
        AcquisitionInputPayload payload,
        JsonDocument rawDocument,
        ExporterConfig config)
    {
        if (payload is null)
            return ExporterValidationResult.Reject("ACQUISITION_INPUT_NULL");

        if (rawDocument is null)
            return ExporterValidationResult.Reject("ACQUISITION_INPUT_RAW_NULL");

        if (string.IsNullOrWhiteSpace(payload.PacketId))
            payload.PacketId = payload.AcquisitionEventId?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(payload.AcquisitionEventId))
            payload.AcquisitionEventId = payload.PacketId?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(payload.SourcePacketId))
            payload.SourcePacketId = payload.PacketId?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(payload.SourceTraceId))
            payload.SourceTraceId = payload.TraceId?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(payload.SourceStage))
            payload.SourceStage = "ACQUISITION_INPUT";
        if (string.IsNullOrWhiteSpace(payload.LineageContinuityState))
            payload.LineageContinuityState = "SOURCE_PROMOTED_TO_ACQUISITION";

        if (string.IsNullOrWhiteSpace(payload.AcquisitionEventId))
            return ExporterValidationResult.Reject("ACQUISITION_EVENT_ID_MISSING");

        if (string.IsNullOrWhiteSpace(payload.SourceSymbol) || string.IsNullOrWhiteSpace(payload.ExecutionSymbol))
            return ExporterValidationResult.Reject("ACQUISITION_SYMBOL_INVALID");

        if (!string.Equals(payload.SourceMode, "LIVE", StringComparison.OrdinalIgnoreCase))
            return ExporterValidationResult.Reject("ACQUISITION_SOURCE_MODE_NOT_LIVE");

        if (!TryParseUtc(payload.EventTime, out var eventTime) ||
            !TryParseUtc(payload.CreatedTime, out var createdTime) ||
            !TryParseUtc(payload.FreshUntil, out var freshUntil))
            return ExporterValidationResult.Reject("ACQUISITION_TIMESTAMP_INVALID");

        if (!(eventTime <= createdTime && createdTime < freshUntil))
            return ExporterValidationResult.Reject("ACQUISITION_TIMESTAMP_ORDER_INVALID");

        if (freshUntil <= DateTimeOffset.UtcNow)
            return ExporterValidationResult.Reject("ACQUISITION_FRESHNESS_EXPIRED");

        if (string.IsNullOrWhiteSpace(payload.SessionContext))
            return ExporterValidationResult.Reject("ACQUISITION_SESSION_CONTEXT_MISSING");

        if (payload.ObservationConfidence < 0.0 || payload.ObservationConfidence > 1.0)
            return ExporterValidationResult.Reject("ACQUISITION_CONFIDENCE_INVALID");

        if (payload.SignalStabilityWindowSec <= 0)
            return ExporterValidationResult.Reject("ACQUISITION_STABILITY_WINDOW_INVALID");

        if (payload.OverlayWeightHint < 0.0 || payload.OverlayWeightHint > 0.25)
            return ExporterValidationResult.Reject("ACQUISITION_OVERLAY_WEIGHT_EXCEEDS_CAP");

        if (payload.LevelBehaviorCandidates.Count < 1 || payload.LevelBehaviorCandidates.Count > 3)
            return ExporterValidationResult.Reject("ACQUISITION_LEVEL_CANDIDATE_COUNT_INVALID");

        foreach (var candidate in payload.LevelBehaviorCandidates)
        {
            if (string.IsNullOrWhiteSpace(candidate.LevelSideCandidate) ||
                string.IsNullOrWhiteSpace(candidate.LevelClass) ||
                string.IsNullOrWhiteSpace(candidate.LevelOrigin))
                return ExporterValidationResult.Reject("ACQUISITION_LEVEL_CANDIDATE_REQUIRED_FIELD_MISSING");

            if (!TryParseUtc(candidate.FreshUntil, out var candidateFreshUntil))
                return ExporterValidationResult.Reject("ACQUISITION_LEVEL_CANDIDATE_TIMESTAMP_INVALID");

            if (candidateFreshUntil < createdTime)
                return ExporterValidationResult.Reject("ACQUISITION_LEVEL_CANDIDATE_STALE");
        }

        if (ExporterValidator.HasForbiddenField(rawDocument.RootElement))
            return ExporterValidationResult.Reject("ACQUISITION_FORBIDDEN_SEMANTICS_PRESENT");

        if (config.TriggerPolicy.AllowDaemon || config.TriggerPolicy.AllowWatcher || config.TriggerPolicy.AllowWebhook)
            return ExporterValidationResult.Reject("CONFIG_TRIGGER_POLICY_NOT_BOUNDED");

        return ExporterValidationResult.Ok();
    }

    private static bool TryParseUtc(string value, out DateTimeOffset parsed)
    {
        return DateTimeOffset.TryParse(value, out parsed);
    }
}
