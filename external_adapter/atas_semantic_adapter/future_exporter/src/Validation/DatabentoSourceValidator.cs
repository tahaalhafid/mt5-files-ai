using System.Text.Json;
using AtasRealExporter.Models;

namespace AtasRealExporter.Validation;

internal static class DatabentoSourceValidator
{
    private static readonly HashSet<string> AllowedSourceModes = new(StringComparer.OrdinalIgnoreCase)
    {
        DatabentoSourceModes.FileOrPlaceholder,
        DatabentoSourceModes.SidecarPlaceholder
    };

    public static ExporterValidationResult Validate(
        DatabentoSourceEnvelope envelope,
        JsonDocument rawDocument)
    {
        if (envelope is null)
            return ExporterValidationResult.Reject("DATABENTO_SOURCE_NULL");

        if (rawDocument is null)
            return ExporterValidationResult.Reject("DATABENTO_SOURCE_RAW_NULL");

        if (string.IsNullOrWhiteSpace(envelope.SourcePacketId))
            return ExporterValidationResult.Reject("DATABENTO_SOURCE_PACKET_ID_MISSING");

        if (string.IsNullOrWhiteSpace(envelope.SourceSymbol) || string.IsNullOrWhiteSpace(envelope.ExecutionSymbol))
            return ExporterValidationResult.Reject("DATABENTO_SYMBOL_INVALID");

        if (string.IsNullOrWhiteSpace(envelope.SourceMode) || !AllowedSourceModes.Contains(envelope.SourceMode))
            return ExporterValidationResult.Reject("DATABENTO_SOURCE_MODE_INVALID");

        if (!TryParseUtc(envelope.EventTime, out var eventTime) ||
            !TryParseUtc(envelope.CreatedTime, out var createdTime) ||
            !TryParseUtc(envelope.FreshUntil, out var freshUntil))
            return ExporterValidationResult.Reject("DATABENTO_TIMESTAMP_INVALID");

        if (!(eventTime <= createdTime && createdTime < freshUntil))
            return ExporterValidationResult.Reject("DATABENTO_TIMESTAMP_ORDER_INVALID");

        if (freshUntil <= DateTimeOffset.UtcNow)
            return ExporterValidationResult.Reject("DATABENTO_SOURCE_STALE");

        if (envelope.PacketConfidence < 0.0 || envelope.PacketConfidence > 1.0)
            return ExporterValidationResult.Reject("DATABENTO_PACKET_CONFIDENCE_INVALID");

        if (envelope.MarketState.MidPrice <= 0.0)
            return ExporterValidationResult.Reject("DATABENTO_MID_PRICE_INVALID");

        if (envelope.MarketState.SpreadTicks < 0.0)
            return ExporterValidationResult.Reject("DATABENTO_SPREAD_INVALID");

        if (envelope.BookTradeState.BestBidPrice <= 0.0 ||
            envelope.BookTradeState.BestAskPrice <= 0.0 ||
            envelope.BookTradeState.LastTradePrice <= 0.0)
            return ExporterValidationResult.Reject("DATABENTO_BOOK_TRADE_STATE_INVALID");

        if (ExporterValidator.HasForbiddenField(rawDocument.RootElement))
            return ExporterValidationResult.Reject("DATABENTO_FORBIDDEN_SEMANTICS_PRESENT");

        return ExporterValidationResult.Ok();
    }

    private static bool TryParseUtc(string value, out DateTimeOffset parsed)
    {
        return DateTimeOffset.TryParse(value, out parsed);
    }
}
