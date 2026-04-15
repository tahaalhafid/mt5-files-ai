using System.Globalization;
using System.Text.Json;
using AtasSemanticAdapter.Models;

namespace AtasSemanticAdapter.Validation;

public static class EvidenceValidator
{
    private static readonly HashSet<string> ForbiddenSemantics = new(StringComparer.OrdinalIgnoreCase)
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
        "ai_authority"
    };

    public static ValidationResult Validate(
        ProducerEvidencePacket packet,
        JsonDocument inputDocument,
        AdapterConfig config,
        SymbolMapConfig symbolMap,
        DateTimeOffset nowUtc)
    {
        var result = new ValidationResult
        {
            QualityState = NormalizeUpper(packet.DataQualityState),
            TraceId = $"ATAS_ADAPTER_{nowUtc.ToUnixTimeSeconds()}_{TrimForTrace(packet.PacketId)}"
        };

        if (!packet.OverlayEnabled)
            return Reject(result, AdapterRejectionReasons.OverlayDisabled);

        if (ContainsForbiddenSemantics(inputDocument.RootElement))
            return Reject(result, AdapterRejectionReasons.ForbiddenSemantics);

        if (!HasRequiredMetadata(packet))
            return Reject(result, AdapterRejectionReasons.SchemaInvalid);

        var sourceMode = NormalizeUpper(packet.SourceMode);
        var allowedModes = new HashSet<string>(config.AllowedSourceModes.Select(NormalizeUpper));
        if (!allowedModes.Contains(sourceMode) || packet.ReplayFlag)
            return Reject(result, AdapterRejectionReasons.SourceModeForbidden);

        var (mappingOk, normalizedExecution) = ResolveExecutionSymbol(packet.SourceSymbol, packet.ExecutionSymbol, symbolMap);
        if (!mappingOk)
            return Reject(result, AdapterRejectionReasons.SymbolMismatch);

        result.NormalizedSourceSymbol = NormalizeUpper(packet.SourceSymbol);
        result.NormalizedExecutionSymbol = normalizedExecution;

        if (!IsQualityAllowed(packet, config))
            return Reject(result, AdapterRejectionReasons.QualityTooLow);

        if (packet.OverlayWeightHint > 0 && packet.OverlayWeightHint > config.OverlayWeightCap)
            return Reject(result, AdapterRejectionReasons.OverlayWeightCapExceeded);

        if (!TryParseFlexibleTimestamp(packet.EventTime, out var eventTs) ||
            !TryParseFlexibleTimestamp(packet.CreatedTime, out _) ||
            !TryParseFlexibleTimestamp(packet.FreshUntil, out var freshUntilTs))
        {
            return Reject(result, AdapterRejectionReasons.SchemaInvalid);
        }

        var ageMs = (long)(nowUtc - eventTs).TotalMilliseconds;
        result.PacketAgeMs = ageMs;
        if (nowUtc > freshUntilTs)
        {
            result.FreshnessState = "EXPIRED";
            return Reject(result, AdapterRejectionReasons.FreshnessWindowExpired);
        }

        if (ageMs < 0 || ageMs > config.MaxPacketAgeMs)
        {
            result.FreshnessState = "STALE";
            return Reject(result, AdapterRejectionReasons.PacketStale);
        }

        if (packet.SignalStabilityWindowSec > 0 && ageMs > (long)packet.SignalStabilityWindowSec * 1000L)
        {
            result.FreshnessState = "STALE";
            return Reject(result, AdapterRejectionReasons.PacketStale);
        }

        result.FreshnessState = "FRESH";

        var boundedCount = Math.Min(packet.LevelCandidates.Count, Math.Max(1, config.MaxLevelCandidates));
        result.BoundedLevelCandidateCount = boundedCount;
        result.OverlayEnabled = packet.OverlayEnabled;

        result.Accepted = true;
        result.AcceptanceState = AdapterAcceptanceStates.AcceptedShadowOnly;
        result.RejectionReason = AdapterRejectionReasons.None;
        return result;
    }

    private static bool HasRequiredMetadata(ProducerEvidencePacket p)
    {
        return !string.IsNullOrWhiteSpace(p.PacketId) &&
               !string.IsNullOrWhiteSpace(p.SourcePlatform) &&
               !string.IsNullOrWhiteSpace(p.SourceMode) &&
               !string.IsNullOrWhiteSpace(p.SourceSymbol) &&
               !string.IsNullOrWhiteSpace(p.ExecutionSymbol) &&
               !string.IsNullOrWhiteSpace(p.EventTime) &&
               !string.IsNullOrWhiteSpace(p.CreatedTime) &&
               !string.IsNullOrWhiteSpace(p.FreshUntil) &&
               !string.IsNullOrWhiteSpace(p.SessionContext) &&
               !string.IsNullOrWhiteSpace(p.DataQualityState);
    }

    private static (bool ok, string normalizedExecutionSymbol) ResolveExecutionSymbol(
        string sourceSymbol,
        string executionSymbol,
        SymbolMapConfig symbolMap)
    {
        var source = NormalizeUpper(sourceSymbol);
        var execution = NormalizeUpper(executionSymbol);
        var map = symbolMap.Mappings.FirstOrDefault(m => NormalizeUpper(m.SourceSymbol) == source);
        if (map is null)
            return (false, string.Empty);

        var mappedExecution = NormalizeUpper(map.ExecutionSymbol);
        if (!string.Equals(mappedExecution, execution, StringComparison.OrdinalIgnoreCase))
            return (false, string.Empty);

        return (true, mappedExecution);
    }

    private static bool IsQualityAllowed(ProducerEvidencePacket packet, AdapterConfig config)
    {
        var quality = NormalizeUpper(packet.DataQualityState);
        var allowed = new HashSet<string>(config.AllowedQualityStates.Select(NormalizeUpper));
        if (!allowed.Contains(quality))
            return false;

        return packet.PacketConfidence >= config.MinPacketConfidence;
    }

    private static bool ContainsForbiddenSemantics(JsonElement element)
    {
        switch (element.ValueKind)
        {
            case JsonValueKind.Object:
                foreach (var property in element.EnumerateObject())
                {
                    if (ForbiddenSemantics.Contains(property.Name))
                        return true;
                    if (ContainsForbiddenSemantics(property.Value))
                        return true;
                }
                break;
            case JsonValueKind.Array:
                foreach (var item in element.EnumerateArray())
                {
                    if (ContainsForbiddenSemantics(item))
                        return true;
                }
                break;
        }

        return false;
    }

    private static ValidationResult Reject(ValidationResult result, string reason)
    {
        result.Accepted = false;
        result.AcceptanceState = AdapterAcceptanceStates.Rejected;
        result.RejectionReason = reason;
        return result;
    }

    private static bool TryParseFlexibleTimestamp(string value, out DateTimeOffset timestamp)
    {
        timestamp = default;
        value = value.Trim();
        if (string.IsNullOrWhiteSpace(value))
            return false;

        if (long.TryParse(value, out var epoch))
        {
            if (epoch > 1000000000000)
            {
                timestamp = DateTimeOffset.FromUnixTimeMilliseconds(epoch);
                return true;
            }

            if (epoch > 100000000)
            {
                timestamp = DateTimeOffset.FromUnixTimeSeconds(epoch);
                return true;
            }
        }

        if (DateTimeOffset.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out timestamp))
            return true;

        var normalized = value.Replace("T", " ").Replace("Z", "");
        if (DateTime.TryParseExact(
                normalized,
                new[] { "yyyy.MM.dd HH:mm:ss", "yyyy-MM-dd HH:mm:ss" },
                CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeLocal,
                out var local))
        {
            timestamp = new DateTimeOffset(local);
            return true;
        }

        return false;
    }

    private static string NormalizeUpper(string value)
    {
        return (value ?? string.Empty).Trim().ToUpperInvariant();
    }

    private static string TrimForTrace(string packetId)
    {
        var v = (packetId ?? string.Empty).Trim();
        if (v.Length == 0)
            return "NO_PACKET";
        return v.Length <= 32 ? v : v[..32];
    }
}
