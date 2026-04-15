using System.ComponentModel;
using System.Reflection;
using ATAS.Indicators;
using AtasObservationExporter.Config;
using AtasObservationExporter.Models;

namespace AtasObservationExporter;

[DisplayName("ATAS Observation Exporter")]
[Category("Export")]
public sealed class AtasObservationExporterIndicator : Indicator
{
    private readonly AtasIndicatorExporterConfig _config;
    private readonly AtasObservationExporterRuntime _runtime;
    private DateTimeOffset _lastExportAt = DateTimeOffset.MinValue;

    public AtasObservationExporterIndicator()
    {
        _config = AtasIndicatorExporterConfigLoader.Load();
        _runtime = new AtasObservationExporterRuntime(_config);
    }

    protected override void OnCalculate(int bar, decimal value)
    {
        if (bar < 0)
            return;

        var now = DateTimeOffset.UtcNow;
        if (!ShouldExport(now))
            return;

        if (!TryReadCandleSnapshot(bar, out var candle))
            return;

        var sourceSymbol = ResolveSymbol();
        var executionSymbol = string.IsNullOrWhiteSpace(_config.ExecutionSymbolDefault)
            ? sourceSymbol
            : _config.ExecutionSymbolDefault.Trim().ToUpperInvariant();
        var packetId = $"atas_dw_{now.ToUnixTimeMilliseconds()}";
        var freshUntil = now.AddSeconds(_config.FreshnessWindowSec);
        var sourceMode = string.IsNullOrWhiteSpace(_config.SourceMode)
            ? "LIVE"
            : _config.SourceMode.Trim().ToUpperInvariant();
        var qualityState = ResolveQuality(candle);
        var confidenceCeiling = Clamp(_config.ObservationConfidenceDefault, 0.0, 1.0);
        var suppressionActive = false;
        var suppressionFlags = "NONE";
        var suppressionReasons = "NONE";
        var packetValidity = "VALID";

        if (confidenceCeiling < 0.35)
        {
            suppressionActive = true;
            suppressionFlags = "LOW_CONFIDENCE";
            suppressionReasons = "CONFIDENCE_BELOW_MIN";
            packetValidity = "SUPPRESSED";
        }

        if (string.Equals(qualityState, "LOW", StringComparison.OrdinalIgnoreCase))
        {
            suppressionActive = true;
            suppressionFlags = suppressionFlags == "NONE" ? "LOW_QUALITY" : $"{suppressionFlags},LOW_QUALITY";
            suppressionReasons = suppressionReasons == "NONE" ? "QUALITY_LOW" : $"{suppressionReasons},QUALITY_LOW";
            packetValidity = "SUPPRESSED";
        }

        var packet = new AtasDirectWriteCorePacket
        {
            Envelope = new AtasDirectWriteEnvelope
            {
                PacketId = packetId,
                WrittenAt = now.ToString("O"),
                FreshUntil = freshUntil.ToString("O"),
                SourceSymbol = sourceSymbol,
                ExecutionSymbol = executionSymbol,
                SourceMode = sourceMode,
                PacketValidity = packetValidity
            },
            Quality = new AtasDirectWriteQuality
            {
                QualityState = qualityState,
                ConfidenceCeiling = confidenceCeiling,
                SuppressionActive = suppressionActive,
                SuppressionFlags = suppressionFlags,
                SuppressionReasonCodes = suppressionReasons
            },
            SignalPayload = BuildSignalPayload(candle)
        };

        _runtime.TryWrite(packet, out _);
        _lastExportAt = now;
    }

    private bool ShouldExport(DateTimeOffset now)
    {
        var minInterval = TimeSpan.FromMilliseconds(Math.Max(250, _config.ExportIntervalMs));
        return now - _lastExportAt >= minInterval;
    }

    private string ResolveSymbol()
    {
        try
        {
            var instrumentInfo = GetPropertyValue(this, "InstrumentInfo");
            var candidate = FirstStringProperty(instrumentInfo, "Symbol", "Instrument", "Code", "Name");
            if (!string.IsNullOrWhiteSpace(candidate))
                return candidate.Trim().ToUpperInvariant();
        }
        catch
        {
            // Fall back to config default.
        }

        return _config.SourceSymbolDefault.Trim().ToUpperInvariant();
    }

    private static string ResolveQuality(CandleSnapshot candle)
    {
        if (candle.Volume >= 1000m)
            return "HIGH";
        if (candle.Volume >= 200m)
            return "MEDIUM";
        return "LOW";
    }

    private static AtasDirectWriteSignalPayload BuildSignalPayload(CandleSnapshot candle)
    {
        var bullish = candle.Close >= candle.Open;
        var range = candle.High - candle.Low;
        var lowerWick = Math.Max(0m, Math.Min(candle.Open, candle.Close) - candle.Low);
        var upperWick = Math.Max(0m, candle.High - Math.Max(candle.Open, candle.Close));

        return new AtasDirectWriteSignalPayload
        {
            LiquiditySweepState = range > 0m && Math.Max(lowerWick, upperWick) / range > 0.45m
                ? "RECENT_SWEEP_DETECTED"
                : "NO_SWEEP",
            AbsorptionState = lowerWick > upperWick ? "BID_ABSORPTION_BUILDING" : "ASK_ABSORPTION_BUILDING",
            DeltaBiasState = bullish ? "POSITIVE" : "NEGATIVE",
            ImbalanceState = bullish ? "BUY_IMBALANCE_PRESENT" : "SELL_IMBALANCE_PRESENT",
            LiquidityStabilityState = range < Math.Max(1m, candle.Close * 0.0015m) ? "STABLE" : "TRANSITIONAL",
            ContinuationExhaustionHint = range > Math.Max(1m, candle.Close * 0.003m) ? "ELEVATED" : "LOW"
        };
    }

    private bool TryReadCandleSnapshot(int bar, out CandleSnapshot snapshot)
    {
        snapshot = default;
        try
        {
            var method = GetType().GetMethod(
                "GetCandle",
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
                null,
                new[] { typeof(int) },
                null);

            if (method is null)
                return false;

            var candle = method.Invoke(this, new object[] { bar });
            if (candle is null)
                return false;

            snapshot = new CandleSnapshot(
                ReadDecimal(candle, "Open"),
                ReadDecimal(candle, "High"),
                ReadDecimal(candle, "Low"),
                ReadDecimal(candle, "Close"),
                ReadDecimal(candle, "Volume"));

            return snapshot.High > 0m && snapshot.Low > 0m;
        }
        catch
        {
            return false;
        }
    }

    private static decimal ReadDecimal(object source, string propertyName)
    {
        var prop = source.GetType().GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public);
        if (prop is null)
            return 0m;
        var raw = prop.GetValue(source);
        if (raw is null)
            return 0m;
        return raw switch
        {
            decimal d => d,
            double f => Convert.ToDecimal(f),
            float g => Convert.ToDecimal(g),
            int i => i,
            long l => l,
            _ => 0m
        };
    }

    private static object? GetPropertyValue(object source, string propertyName)
    {
        var prop = source.GetType().GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        return prop?.GetValue(source);
    }

    private static string FirstStringProperty(object? source, params string[] propertyNames)
    {
        if (source is null)
            return string.Empty;

        foreach (var name in propertyNames)
        {
            var prop = source.GetType().GetProperty(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            var value = prop?.GetValue(source)?.ToString();
            if (!string.IsNullOrWhiteSpace(value))
                return value;
        }

        return string.Empty;
    }

    private static double Clamp(double value, double min, double max)
    {
        if (value < min)
            return min;
        if (value > max)
            return max;
        return value;
    }

    private readonly record struct CandleSnapshot(decimal Open, decimal High, decimal Low, decimal Close, decimal Volume);
}
