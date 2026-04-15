using System.Globalization;
using System.Text.Json;

namespace AtasObservationExporter.IO;

internal static class Mt5ExecutionReferenceReader
{
    public static bool TryRead(
        string statusPath,
        string expectedExecutionSymbol,
        DateTimeOffset sourceReferenceTimestampUtc,
        int maxAgeSeconds,
        int maxAlignmentMs,
        out decimal executionReferencePrice,
        out DateTimeOffset executionReferenceTimestampUtc,
        out string rejectionReason)
    {
        executionReferencePrice = 0m;
        executionReferenceTimestampUtc = DateTimeOffset.MinValue;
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

            var referenceSymbol = ReadString(root, "execution_reference_symbol");
            if (string.IsNullOrWhiteSpace(referenceSymbol))
                referenceSymbol = ReadString(root, "execution_symbol");
            if (string.IsNullOrWhiteSpace(referenceSymbol))
            {
                rejectionReason = "STATUS_EXECUTION_SYMBOL_MISSING";
                return false;
            }

            if (!string.Equals(
                    referenceSymbol.Trim(),
                    expectedExecutionSymbol.Trim(),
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

            var timestampText = ReadString(root, "execution_reference_capture_timestamp");
            if (string.IsNullOrWhiteSpace(timestampText))
                timestampText = ReadString(root, "status_timestamp");
            if (string.IsNullOrWhiteSpace(timestampText))
                timestampText = ReadString(root, "evaluated_at");
            if (string.IsNullOrWhiteSpace(timestampText))
                timestampText = ReadString(root, "last_run_timestamp");
            if (!TryParseTimestamp(timestampText, out executionReferenceTimestampUtc))
            {
                rejectionReason = "STATUS_EXECUTION_REFERENCE_TIMESTAMP_INVALID";
                return false;
            }

            var nowUtc = DateTimeOffset.UtcNow;
            var ageMs = Math.Abs((nowUtc - executionReferenceTimestampUtc).TotalMilliseconds);
            if (ageMs > Math.Max(1, maxAgeSeconds) * 1000.0)
            {
                rejectionReason = "STATUS_EXECUTION_REFERENCE_STALE";
                return false;
            }

            var alignmentMs = Math.Abs((executionReferenceTimestampUtc - sourceReferenceTimestampUtc).TotalMilliseconds);
            if (alignmentMs > Math.Max(100, maxAlignmentMs))
            {
                rejectionReason = "STATUS_REFERENCE_ALIGNMENT_EXCEEDED";
                return false;
            }

            rejectionReason = "NONE";
            return true;
        }
    }

    private static string ReadString(JsonElement root, string propertyName)
    {
        if (!root.TryGetProperty(propertyName, out var value))
            return string.Empty;

        return value.ValueKind == JsonValueKind.String
            ? value.GetString() ?? string.Empty
            : string.Empty;
    }

    private static bool TryReadPositiveDecimal(JsonElement root, string propertyName, out decimal value)
    {
        value = 0m;
        if (!root.TryGetProperty(propertyName, out var property))
            return false;

        switch (property.ValueKind)
        {
            case JsonValueKind.Number:
                if (!property.TryGetDecimal(out var num))
                    return false;
                if (num <= 0m)
                    return false;
                value = num;
                return true;
            case JsonValueKind.String:
                var raw = property.GetString();
                if (string.IsNullOrWhiteSpace(raw))
                    return false;
                if (!decimal.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out var parsed))
                    return false;
                if (parsed <= 0m)
                    return false;
                value = parsed;
                return true;
            default:
                return false;
        }
    }

    private static bool TryReadExecutionReferencePrice(JsonElement root, out decimal value)
    {
        if (TryReadPositiveDecimal(root, "execution_reference_price_live", out value))
            return true;

        return TryReadPositiveDecimal(root, "execution_reference_price", out value);
    }

    private static bool TryParseTimestamp(string raw, out DateTimeOffset timestamp)
    {
        timestamp = DateTimeOffset.MinValue;
        if (string.IsNullOrWhiteSpace(raw))
            return false;

        if (DateTimeOffset.TryParse(raw, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out timestamp))
            return true;

        if (DateTimeOffset.TryParseExact(
                raw.Trim(),
                new[] { "yyyy.MM.dd HH:mm:ss", "yyyy-MM-dd HH:mm:ss" },
                CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal,
                out timestamp))
        {
            return true;
        }

        return false;
    }
}
