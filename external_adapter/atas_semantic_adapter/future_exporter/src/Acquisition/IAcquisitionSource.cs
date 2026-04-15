using System.Text.Json;

namespace AtasRealExporter.Acquisition;

internal interface IAcquisitionSource
{
    AcquisitionSourceResult TryAcquire(AcquisitionSourceContext context, JsonSerializerOptions options);
}
