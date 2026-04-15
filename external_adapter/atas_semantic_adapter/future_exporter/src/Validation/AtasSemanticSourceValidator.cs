using System.Text.Json;
using AtasRealExporter.Models;

namespace AtasRealExporter.Validation;

internal static class AtasSemanticSourceValidator
{
    private static readonly HashSet<string> AllowedSourceModes = new(StringComparer.OrdinalIgnoreCase)
    {
        AtasSemanticSourceModes.FileOrPlaceholder,
        AtasSemanticSourceModes.ExternalExportPlaceholder
    };

    public static ExporterValidationResult Validate(
        AtasSemanticSourceEnvelope envelope,
        JsonDocument rawDocument)
    {
        if (envelope is null)
            return ExporterValidationResult.Reject("ATAS_SEMANTIC_SOURCE_NULL");

        if (rawDocument is null)
            return ExporterValidationResult.Reject("ATAS_SEMANTIC_SOURCE_RAW_NULL");

        if (string.IsNullOrWhiteSpace(envelope.SourcePacketId))
            return ExporterValidationResult.Reject("ATAS_SEMANTIC_PACKET_ID_MISSING");

        if (string.IsNullOrWhiteSpace(envelope.SourceSymbol) || string.IsNullOrWhiteSpace(envelope.ExecutionSymbol))
            return ExporterValidationResult.Reject("ATAS_SEMANTIC_SYMBOL_INVALID");

        if (string.IsNullOrWhiteSpace(envelope.SourceMode) || !AllowedSourceModes.Contains(envelope.SourceMode))
            return ExporterValidationResult.Reject("ATAS_SEMANTIC_SOURCE_MODE_INVALID");

        if (envelope.AutoPromoteToPrimary)
            return ExporterValidationResult.Reject("ATAS_SEMANTIC_AUTO_PROMOTION_FORBIDDEN");

        if (!TryParseUtc(envelope.EventTime, out var eventTime) ||
            !TryParseUtc(envelope.CreatedTime, out var createdTime) ||
            !TryParseUtc(envelope.FreshUntil, out var freshUntil))
            return ExporterValidationResult.Reject("ATAS_SEMANTIC_TIMESTAMP_INVALID");

        if (!(eventTime <= createdTime && createdTime < freshUntil))
            return ExporterValidationResult.Reject("ATAS_SEMANTIC_TIMESTAMP_ORDER_INVALID");

        if (freshUntil <= DateTimeOffset.UtcNow)
            return ExporterValidationResult.Reject("ATAS_SEMANTIC_SOURCE_STALE");

        if (envelope.PacketConfidence < 0.0 || envelope.PacketConfidence > 1.0)
            return ExporterValidationResult.Reject("ATAS_SEMANTIC_PACKET_CONFIDENCE_INVALID");

        if (envelope.MicrostructureInterpretation is null)
            return ExporterValidationResult.Reject("ATAS_SEMANTIC_MICROSTRUCTURE_MISSING");

        if (envelope.LevelBehaviorEvidence is null ||
            envelope.LevelBehaviorEvidence.Count < 1 ||
            envelope.LevelBehaviorEvidence.Count > 3)
            return ExporterValidationResult.Reject("ATAS_SEMANTIC_LEVEL_CANDIDATE_COUNT_INVALID");

        foreach (var candidate in envelope.LevelBehaviorEvidence)
        {
            if (candidate.LevelPrice <= 0.0)
                return ExporterValidationResult.Reject("ATAS_SEMANTIC_LEVEL_PRICE_INVALID");

            if (candidate.InvalidationDistanceTicks < 0.0)
                return ExporterValidationResult.Reject("ATAS_SEMANTIC_INVALIDATION_DISTANCE_INVALID");

            if (!TryParseUtc(candidate.FreshUntil, out var candidateFreshUntil))
                return ExporterValidationResult.Reject("ATAS_SEMANTIC_LEVEL_TIMESTAMP_INVALID");

            if (candidateFreshUntil < createdTime)
                return ExporterValidationResult.Reject("ATAS_SEMANTIC_LEVEL_FRESHNESS_INVALID");
        }

        if (ExporterValidator.HasForbiddenField(rawDocument.RootElement))
            return ExporterValidationResult.Reject("ATAS_SEMANTIC_FORBIDDEN_SEMANTICS_PRESENT");

        return ExporterValidationResult.Ok();
    }

    private static bool TryParseUtc(string value, out DateTimeOffset parsed)
    {
        return DateTimeOffset.TryParse(value, out parsed);
    }
}

