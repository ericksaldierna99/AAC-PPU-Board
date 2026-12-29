using PpuHmi.Domain.Export;

namespace PpuHmi.Domain.Ports;

public interface IExportWriter
{
    string FormatId { get; }

    Task ExportAsync(ExportRequest request, Stream destination, CancellationToken cancellationToken = default);
}
