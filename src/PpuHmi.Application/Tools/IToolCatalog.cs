using PpuHmi.Tools.Abstractions;

namespace PpuHmi.Application.Tools;

public interface IToolCatalog
{
    IReadOnlyList<IToolModule> Discovered { get; }

    IReadOnlyList<IToolModule> Enabled { get; }

    IToolModule? Selected { get; }

    IReadOnlyList<IToolViewFactory> Views { get; }

    IBarcodeTelemetry Barcode { get; }

    IToolModule? FindEnabled(string? id);
}
