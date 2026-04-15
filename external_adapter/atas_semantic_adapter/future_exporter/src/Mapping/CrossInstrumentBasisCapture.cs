using System.Globalization;
using System.Text.Json;
using AtasRealExporter.IO;
using AtasRealExporter.Models;

namespace AtasRealExporter.Mapping;

internal static class CrossInstrumentBasisCapture
{
    public static string Apply(
        AcquisitionInputPayload payload,
        ExporterConfig config,
        string configDirectory,
        DateTimeOffset nowUtc)
    {
        var sourceSymbol = NormalizeUpper(payload.SourceSymbol);
        var executionSymbol = NormalizeUpper(payload.ExecutionSymbol);
        var sourceOriginal = string.IsNullOrWhiteSpace(payload.SourceSymbolOriginal)
            ? sourceSymbol
            : NormalizeUpper(payload.SourceSymbolOriginal);
        payload.SourceSymbolOriginal = sourceOriginal;

        var crossInstrument = !string.Equals(sourceOriginal, executionSymbol, StringComparison.OrdinalIgnoreCase);
        payload.PriceSpaceRelation = crossInstrument ? "CROSS_INSTRUMENT" : "SAME_INSTRUMENT";

        var sourceReferencePrice = ToPositive(payload.SourceReferencePrice);
        if (!sourceReferencePrice.HasValue)
            sourceReferencePrice = DeriveSourceReferencePrice(payload.LevelBehaviorCandidates);
        payload.SourceReferencePrice = sourceReferencePrice;

        if (!crossInstrument)
        {
            payload.ExecutionReferencePrice = sourceReferencePrice;
            payload.CrossInstrumentBasisValue = sourceReferencePrice.HasValue ? 0.0 : null;
            payload.CrossInstrumentTranslationApplied = false;
            payload.PriceAnchorFieldsSuppressed = false;
            payload.BasisCaptureState = sourceReferencePrice.HasValue
                ? "SAME_INSTRUMENT_REFERENCE_READY"
                : "SAME_INSTRUMENT_SOURCE_REFERENCE_MISSING";
            return payload.BasisCaptureState;
        }

        if (!sourceReferencePrice.HasValue)
        {
            payload.ExecutionReferencePrice = null;
            payload.CrossInstrumentBasisValue = null;
            payload.CrossInstrumentTranslationApplied = false;
            payload.PriceAnchorFieldsSuppressed = true;
            payload.BasisCaptureState = "CROSS_INSTRUMENT_SOURCE_REFERENCE_MISSING";
            return payload.BasisCaptureState;
        }

        var statusPath = PathResolver.Resolve(config.ExecutionReferenceStatusPath, configDirectory);
        if (!TryReadExecutionReference(
                statusPath,
                executionSymbol,
                out var executionReferencePrice,
                out var executionReferenceTimestamp,
                out var statusReason))
        {
            if (CanUsePayloadBasis(payload, sourceReferencePrice.Value, config.CrossInstrumentBasisAbsMax))
            {
                payload.BasisCaptureState = "TRANSLATION_BASIS_FROM_SOURCE_PAYLOAD";
                payload.PriceAnchorFieldsSuppressed = false;
                payload.CrossInstrumentTranslationApplied = true;
                return payload.BasisCaptureState;
            }

            payload.ExecutionReferencePrice = null;
            payload.CrossInstrumentBasisValue = null;
            payload.CrossInstrumentTranslationApplied = false;
            payload.PriceAnchorFieldsSuppressed = true;
            payload.BasisCaptureState = $"CROSS_INSTRUMENT_SUPPRESSED_{statusReason}";
            return payload.BasisCaptureState;
        }

        var sourceReferenceTimestamp = ResolveSourceReferenceTimestamp(payload, nowUtc);
        var ageMs = Math.Abs((nowUtc - executionReferenceTimestamp).TotalMilliseconds);
        if (ageMs > Math.Max(1, config.ExecutionReferenceMaxAgeSeconds) * 1000.0)
        {
            payload.ExecutionReferencePrice = null;
            payload.CrossInstrumentBasisValue = null;
            payload.CrossInstrumentTranslationApplied = false;
            payload.PriceAnchorFieldsSuppressed = true;
            payload.BasisCaptureState = "CROSS_INSTRUMENT_SUPPRESSED_EXECUTION_REFERENCE_STALE";
            return payload.BasisCaptureState;
        }

        var alignmentMs = Math.Abs((executionReferenceTimestamp - sourceReferenceTimestamp).TotalMilliseconds);
        if (alignmentMs > Math.Max(100, config.ReferenceAlignmentMaxMs))
        {
            payload.ExecutionReferencePrice = null;
            payload.CrossInstrumentBasisValue = null;
            payload.CrossInstrumentTranslationApplied = false;
            payload.PriceAnchorFieldsSuppressed = true;
            payload.BasisCaptureState = "CROSS_INSTRUMENT_SUPPRESSED_REFERENCE_ALIGNMENT_EXCEEDED";
            return payload.BasisCaptureState;
        }

        var basis = executionReferencePrice - sourceReferencePrice.Value;
        if (!double.IsFinite(basis) || Math.Abs(basis) > Math.Max(0.0001, config.CrossInstrumentBasisAbsMax))
        {
            payload.ExecutionReferencePrice = null;
            payload.CrossInstrumentBasisValue = null;
            payload.CrossInstrumentTranslationApplied = false;
            payload.PriceAnchorFieldsSuppressed = true;
            payload.BasisCaptureState = "CROSS_INSTRUMENT_SUPPRESSED_BASIS_OUT_OF_RANGE";
            return payload.BasisCaptureState;
        }

        payload.ExecutionReferencePrice = executionReferencePrice;
        payload.CrossInstrumentBasisValue = basis;
        payload.CrossInstrumentTranslationApplied = true;
        payload.PriceAnchorFieldsSuppressed = false;
        payload.BasisCaptureState = "TRANSLATION_BASIS_READY";
        return payload.BasisCaptureState;
    }

    private static bool TryReadExecutionReference(
        string statusPath,
        string expectedExecutionSymbol,
        out double executionReferencePrice,
        out DateTimeOffset executionReferenceTimestamp,
        out string rejectionReason)
    {
        executionReferencePrice = 0.0;
        executionReferenceTimestamp = DateTimeOffset.MinValue;
        rejectionReason = "NOT_EVALUATED";

        if (string.IsNullOrWhiteSpace(statusPath))
        {
            rejectionReason = "STATUS_PATH_MISSING";
            return false;
        }

        if (!File.Exists(statusPath))
        {
            rejectionReason = "STATUS_FILE_NOT_FOUND";
            return false;
        }

        JsonDocument document;
        try
        {
            document = JsonDocument.Parse(File.ReadAllText(statusPath));
        }
        catch
        {
            rejectionReason = "STATUS_JSON_INVALID";
            return false;
        }

        using (document)
        {
            var root = document.RootElement;

            var captureState = ReadString(root, "execution_reference_capture_state");
            if (!string.IsNullOrWhiteSpace(captureState) &&
                !string.Equals(captureState, "CAPTURED", StringComparison.OrdinalIgnoreCase))
            {
                rejectionReason = "STATUS_CAPTURE_STATE_NOT_CAPTURED";
                return false;
            }

            var executionSymbol = ReadString(root, "execution_reference_symbol");
            if (string.IsNullOrWhiteSpace(executionSymbol))
                executionSymbol = ReadString(root, "execution_symbol");
            if (string.IsNullOrWhiteSpace(executionSymbol))
            {
                rejectionReason = "STATUS_EXECUTION_SYMBOL_MISSING";
                return false;
            }

            if (!string.Equals(
                    NormalizeUpper(executionSymbol),
                    NormalizeUpper(expectedExecutionSymbol),
                    StringComparison.OrdinalIgnoreCase))
            {
                rejectionReason = "STATUS_EXECUTION_SYMBOL_MISMATCH";
                return false;
            }

            if (!TryReadExecutionReferencePrice(root, out executionReferencePrice))
            {
                rejectionReason = "STATUS_EXECUTION_REFERENCE_PRICE_MISSING";
                return false;
            }

            var ts = ReadString(root, "execution_reference_capture_timestamp");
            if (string.IsNullOrWhiteSpace(ts))
                ts = ReadString(root, "status_timestamp");
            if (string.IsNullOrWhiteSpace(ts))
                ts = ReadString(root, "evaluated_at");
            if (string.IsNullOrWhiteSpace(ts))
                ts = ReadString(root, "last_run_timestamp");
            if (!TryParseTimestamp(ts, out executionReferenceTimestamp))
            {
                rejectionReason = "STATUS_EXECUTION_REFERENCE_TIMESTAMP_INVALID";
                return false;
            }
        }

        rejectionReason = "NONE";
        return true;
    }

    private static bool CanUsePayloadBasis(AcquisitionInputPayload payload, double sourceReferencePrice, double basisAbsMax)
    {
        if (!string.Equals(payload.BasisCaptureState, "TRANSLATION_BASIS_READY", StringComparison.OrdinalIgnoreCase))
            return false;

        var executionReference = ToPositive(payload.ExecutionReferencePrice);
        var basis = ToFinite(payload.CrossInstrumentBasisValue);
        if (!executionReference.HasValue || !basis.HasValue)
            return false;

        var reconstructedBasis = executionReference.Value - sourceReferencePrice;
        if (!double.IsFinite(reconstructedBasis))
            return false;

        if (Math.Abs(reconstructedBasis) > Math.Max(0.0001, basisAbsMax))
            return false;

        if (Math.Abs(reconstructedBasis - basis.Value) > 0.0001)
            return false;

        return payload.CrossInstrumentTranslationApplied == true &&
               payload.PriceAnchorFieldsSuppressed != true;
    }

    private static DateTimeOffset ResolveSourceReferenceTimestamp(AcquisitionInputPayload payload, DateTimeOffset fallback)
    {
        if (TryParseTimestamp(payload.CreatedTime, out var created))
            return created;
        if (TryParseTimestamp(payload.EventTime, out var eventTime))
            return eventTime;
        return fallback;
    }

    private static double? DeriveSourceReferencePrice(List<AcquisitionLevelBehaviorCandidate> candidates)
    {
        var values = new List<double>();
        foreach (var candidate in candidates)
        {
            var raw = ToPositive(candidate.SourceLevelPriceRaw) ?? ToPositive(candidate.LevelPrice);
            if (raw.HasValue)
                values.Add(raw.Value);
        }

        if (values.Count == 0)
            return null;

        return values.Average();
    }

    private static bool TryReadPositiveDouble(JsonElement root, string propertyName, out double value)
    {
        value = 0.0;
        if (!root.TryGetProperty(propertyName, out var property))
            return false;

        switch (property.ValueKind)
        {
            case JsonValueKind.Number:
                if (!property.TryGetDouble(out var num))
                    return false;
                if (!double.IsFinite(num) || num <= 0.0)
                    return false;
                value = num;
                return true;
            case JsonValueKind.String:
                var raw = property.GetString();
                if (string.IsNullOrWhiteSpace(raw))
                    return false;
                if (!double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out var parsed))
                    return false;
                if (!double.IsFinite(parsed) || parsed <= 0.0)
                    return false;
                value = parsed;
                return true;
            default:
                return false;
        }
    }

    private static bool TryReadExecutionReferencePrice(JsonElement root, out double value)
    {
        if (TryReadPositiveDouble(root, "execution_reference_price_live", out value))
            return true;

        return TryReadPositiveDouble(root, "execution_reference_price", out value);
    }

    private static string ReadString(JsonElement root, string propertyName)
    {
        if (!root.TryGetProperty(propertyName, out var property))
            return string.Empty;
        if (property.ValueKind != JsonValueKind.String)
            return string.Empty;
        return property.GetString() ?? string.Empty;
    }

    private static bool TryParseTimestamp(string raw, out DateTimeOffset timestamp)
    {
        timestamp = DateTimeOffset.MinValue;
        if (string.IsNullOrWhiteSpace(raw))
            return false;

        var trimmed = raw.Trim();
        if (DateTimeOffset.TryParse(trimmed, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out timestamp))
            return true;

        if (DateTimeOffset.TryParseExact(
            trimmed,
            new[] { "yyyy.MM.dd HH:mm:ss", "yyyy-MM-dd HH:mm:ss" },
            CultureInfo.InvariantCulture,
            DateTimeStyles.AssumeLocal,
            out timestamp))
        {
            return true;
        }

        return DateTimeOffset.TryParse(trimmed, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out timestamp);
    }

    private static double? ToPositive(double? value)
    {
        if (!value.HasValue || !double.IsFinite(value.Value) || value.Value <= 0.0)
            return null;
        return value.Value;
    }

    private static double? ToPositive(double value)
    {
        if (!double.IsFinite(value) || value <= 0.0)
            return null;
        return value;
    }

    private static double? ToFinite(double? value)
    {
        if (!value.HasValue || !double.IsFinite(value.Value))
            return null;
        return value.Value;
    }

    private static string NormalizeUpper(string? value)
    {
        return (value ?? string.Empty).Trim().ToUpperInvariant();
    }
}
