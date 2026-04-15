using System.Text.Json;
using AtasObservationExporter.IO;
using AtasObservationExporter.Models;

namespace AtasObservationExporter;

internal sealed class AtasObservationExporterRuntime
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = null
    };

    private readonly AtasIndicatorExporterConfig _config;

    public AtasObservationExporterRuntime(AtasIndicatorExporterConfig config)
    {
        _config = config;
    }

    public bool TryWrite(AtasDirectWriteCorePacket packet, out string rejectionReason)
    {
        if (!Validate(packet, out rejectionReason))
        {
            WriteStatus(packet, "REJECTED", rejectionReason);
            return false;
        }

        try
        {
            AtomicJsonFileWriter.WriteAtomic(_config.OutputPath, packet, JsonOptions, _config.TempSuffix);
            WriteLegacyContextMirrorIfEnabled(packet);
            WriteStatus(packet, "WRITTEN", "NONE");
            rejectionReason = "NONE";
            return true;
        }
        catch (Exception ex)
        {
            rejectionReason = $"DIRECT_WRITE_FAILED:{ex.GetType().Name}";
            WriteStatus(packet, "REJECTED", rejectionReason);
            return false;
        }
    }

    private static bool Validate(AtasDirectWriteCorePacket packet, out string reason)
    {
        var envelope = packet.Envelope ?? new AtasDirectWriteEnvelope();
        var quality = packet.Quality ?? new AtasDirectWriteQuality();

        if (!string.Equals(packet.SchemaVersion, "ATAS_DIRECT_WRITE_CORE_V1", StringComparison.OrdinalIgnoreCase))
        {
            reason = "SCHEMA_VERSION_INVALID";
            return false;
        }

        if (string.IsNullOrWhiteSpace(envelope.PacketId))
        {
            reason = "PACKET_ID_MISSING";
            return false;
        }

        if (string.IsNullOrWhiteSpace(envelope.SourceSymbol) || string.IsNullOrWhiteSpace(envelope.ExecutionSymbol))
        {
            reason = "SYMBOL_INVALID";
            return false;
        }

        if (!string.Equals(envelope.SourceMode, "LIVE", StringComparison.OrdinalIgnoreCase))
        {
            reason = "SOURCE_MODE_NOT_LIVE";
            return false;
        }

        var validity = (envelope.PacketValidity ?? string.Empty).Trim().ToUpperInvariant();
        var validityKnown = validity == "VALID" || validity == "SUPPRESSED" || validity == "INVALID";
        if (!validityKnown)
        {
            reason = "PACKET_VALIDITY_INVALID";
            return false;
        }

        if (quality.SuppressionActive && validity == "VALID")
        {
            reason = "SUPPRESSION_CONFLICT_WITH_VALID_PACKET";
            return false;
        }

        if (!DateTimeOffset.TryParse(envelope.WrittenAt, out var writtenAt) ||
            !DateTimeOffset.TryParse(envelope.FreshUntil, out var freshUntil))
        {
            reason = "TIMESTAMP_INVALID";
            return false;
        }

        if (!(writtenAt < freshUntil))
        {
            reason = "TIMESTAMP_ORDER_INVALID";
            return false;
        }

        if (quality.ConfidenceCeiling < 0.0 || quality.ConfidenceCeiling > 1.0)
        {
            reason = "CONFIDENCE_INVALID";
            return false;
        }

        if (string.IsNullOrWhiteSpace(quality.QualityState))
        {
            reason = "QUALITY_STATE_INVALID";
            return false;
        }

        reason = "NONE";
        return true;
    }

    private void WriteStatus(AtasDirectWriteCorePacket packet, string writeStatus, string rejectionReason)
    {
        var envelope = packet.Envelope ?? new AtasDirectWriteEnvelope();
        var quality = packet.Quality ?? new AtasDirectWriteQuality();

        var status = new AtasIndicatorExporterStatus
        {
            LastWriteAttemptUtc = DateTimeOffset.UtcNow.ToString("O"),
            OutputPath = _config.OutputPath,
            WriteStatus = writeStatus,
            LastRejectionReason = rejectionReason,
            LastPacketId = envelope.PacketId ?? string.Empty,
            LastFileTimestampUtc = envelope.WrittenAt ?? string.Empty,
            SourceSymbol = envelope.SourceSymbol ?? string.Empty,
            ExecutionSymbol = envelope.ExecutionSymbol ?? string.Empty,
            SourceMode = envelope.SourceMode ?? string.Empty,
            PacketValidity = envelope.PacketValidity ?? string.Empty,
            QualityState = quality.QualityState ?? string.Empty,
            ConfidenceCeiling = quality.ConfidenceCeiling
        };

        AtomicJsonFileWriter.WriteAtomic(_config.StatusOutputPath, status, JsonOptions, _config.TempSuffix);
    }

    private void WriteLegacyContextMirrorIfEnabled(AtasDirectWriteCorePacket packet)
    {
        var mirrorPath = ResolveLegacyContextMirrorPath(_config.OutputPath);
        if (string.IsNullOrWhiteSpace(mirrorPath))
            return;

        try
        {
            AtomicJsonFileWriter.WriteAtomic(mirrorPath, packet, JsonOptions, _config.TempSuffix);
        }
        catch
        {
            // Legacy mirror write is transitional-only and must not fail the primary direct-write path.
        }
    }

    private static string ResolveLegacyContextMirrorPath(string primaryPath)
    {
        if (string.IsNullOrWhiteSpace(primaryPath))
            return string.Empty;

        var fileName = Path.GetFileName(primaryPath);
        if (!string.Equals(fileName, "atas_microstructure_context.json", StringComparison.OrdinalIgnoreCase))
            return string.Empty;

        var directory = Path.GetDirectoryName(primaryPath);
        if (string.IsNullOrWhiteSpace(directory))
            return string.Empty;

        var legacyPath = Path.Combine(directory, "atas_runtime_context.json");
        if (string.Equals(legacyPath, primaryPath, StringComparison.OrdinalIgnoreCase))
            return string.Empty;

        return legacyPath;
    }
}
