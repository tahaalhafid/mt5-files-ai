namespace AtasRealExporter.Acquisition;

internal sealed class AcquisitionSourceContext
{
    public string SourceType { get; init; } = string.Empty;
    public string SourceInputPath { get; init; } = string.Empty;
    public string HandoffPath { get; init; } = string.Empty;
}
