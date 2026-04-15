using AtasRealExporter.Models;

namespace AtasRealExporter.Acquisition;

internal static class AcquisitionSourceFactory
{
    public static IAcquisitionSource? Create(string sourceType)
    {
        var normalized = (sourceType ?? string.Empty).Trim().ToUpperInvariant();
        return normalized switch
        {
            AcquisitionSourceTypes.AtasExportFileDrop => new FileDropAcquisitionSource(),
            _ => null
        };
    }
}
