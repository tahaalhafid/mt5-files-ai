using System.Text.Json;
using AtasObservationExporter.Models;

namespace AtasObservationExporter.Config;

internal static class AtasIndicatorExporterConfigLoader
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true
    };

    public static AtasIndicatorExporterConfig Load(string? explicitConfigPath = null)
    {
        var envPath = Environment.GetEnvironmentVariable("ATAS_INDICATOR_EXPORTER_CONFIG");
        var configPath = FirstNonEmpty(explicitConfigPath, envPath, DefaultConfigPath());
        if (string.IsNullOrWhiteSpace(configPath) || !File.Exists(configPath))
            return DefaultConfig();

        try
        {
            var raw = File.ReadAllText(configPath);
            var parsed = JsonSerializer.Deserialize<AtasIndicatorExporterConfig>(raw, JsonOptions);
            if (parsed is null)
                return DefaultConfig();
            return Normalize(parsed);
        }
        catch
        {
            return DefaultConfig();
        }
    }

    private static AtasIndicatorExporterConfig Normalize(AtasIndicatorExporterConfig cfg)
    {
        var defaults = DefaultConfig();
        if (string.IsNullOrWhiteSpace(cfg.OutputPath))
            cfg.OutputPath = defaults.OutputPath;
        if (string.IsNullOrWhiteSpace(cfg.StatusOutputPath))
            cfg.StatusOutputPath = defaults.StatusOutputPath;
        if (cfg.MaxLevelCandidates < 1 || cfg.MaxLevelCandidates > 3)
            cfg.MaxLevelCandidates = defaults.MaxLevelCandidates;
        if (cfg.OverlayWeightHint < 0.0 || cfg.OverlayWeightHint > 0.25)
            cfg.OverlayWeightHint = defaults.OverlayWeightHint;
        if (cfg.ExportIntervalMs < 250)
            cfg.ExportIntervalMs = defaults.ExportIntervalMs;
        if (cfg.FreshnessWindowSec < 30)
            cfg.FreshnessWindowSec = defaults.FreshnessWindowSec;
        if (cfg.SignalStabilityWindowSec < 30)
            cfg.SignalStabilityWindowSec = defaults.SignalStabilityWindowSec;
        if (cfg.ObservationConfidenceDefault < 0.0 || cfg.ObservationConfidenceDefault > 1.0)
            cfg.ObservationConfidenceDefault = defaults.ObservationConfidenceDefault;
        if (cfg.ExecutionReferencePriceHint < 0.0)
            cfg.ExecutionReferencePriceHint = 0.0;
        if (string.IsNullOrWhiteSpace(cfg.ExecutionReferenceStatusPath))
            cfg.ExecutionReferenceStatusPath = defaults.ExecutionReferenceStatusPath;
        if (cfg.ExecutionReferenceMaxAgeSeconds < 1)
            cfg.ExecutionReferenceMaxAgeSeconds = defaults.ExecutionReferenceMaxAgeSeconds;
        if (cfg.ReferenceAlignmentMaxMs < 100)
            cfg.ReferenceAlignmentMaxMs = defaults.ReferenceAlignmentMaxMs;
        if (cfg.CrossInstrumentBasisAbsMax <= 0.0)
            cfg.CrossInstrumentBasisAbsMax = defaults.CrossInstrumentBasisAbsMax;
        if (string.IsNullOrWhiteSpace(cfg.TempSuffix))
            cfg.TempSuffix = defaults.TempSuffix;
        return cfg;
    }

    private static AtasIndicatorExporterConfig DefaultConfig()
    {
        return new AtasIndicatorExporterConfig
        {
            OutputPath = @"C:\Users\INFINTY GROUP\AppData\Roaming\MetaQuotes\Terminal\D0E8209F77C8CF37AD8BF550E51FF075\MQL5\Files\AI\atas_microstructure_context.json",
            StatusOutputPath = @"C:\Users\INFINTY GROUP\AppData\Roaming\MetaQuotes\Terminal\D0E8209F77C8CF37AD8BF550E51FF075\MQL5\Files\AI\atas_microstructure_writer_status.json",
            ExecutionReferenceStatusPath = @"C:\Users\INFINTY GROUP\AppData\Roaming\MetaQuotes\Terminal\D0E8209F77C8CF37AD8BF550E51FF075\MQL5\Files\AI\atas_microstructure_status.json"
        };
    }

    private static string DefaultConfigPath()
    {
        var baseDir = AppContext.BaseDirectory;
        var candidate = Path.GetFullPath(Path.Combine(baseDir, "..", "config", "atas_indicator_exporter.example.json"));
        return candidate;
    }

    private static string FirstNonEmpty(params string?[] values)
    {
        foreach (var value in values)
        {
            if (!string.IsNullOrWhiteSpace(value))
                return value.Trim();
        }

        return string.Empty;
    }
}
