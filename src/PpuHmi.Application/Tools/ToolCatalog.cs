using PpuHmi.Domain.Configuration;
using PpuHmi.Tools.Abstractions;

namespace PpuHmi.Application.Tools;

public sealed class ToolCatalog : IToolCatalog
{
    public ToolCatalog(
        IReadOnlyList<IToolModule> discovered,
        ToolsConfiguration configuration,
        IReadOnlyList<IToolViewFactory>? views = null)
    {
        ArgumentNullException.ThrowIfNull(discovered);
        ArgumentNullException.ThrowIfNull(configuration);

        Discovered = discovered;
        Views = views ?? [];
        var enabledIds = new HashSet<string>(configuration.Enabled, StringComparer.Ordinal);
        Enabled = discovered
            .Where(module => enabledIds.Contains(module.Id))
            .ToArray();
        Selected = FindEnabled(configuration.SelectedId);
        foreach (var module in Enabled)
        {
            module.Activate();
        }

        Barcode = Enabled.OfType<IBarcodeTelemetry>().FirstOrDefault()
            ?? NullBarcodeTelemetry.Instance;
    }

    public IReadOnlyList<IToolModule> Discovered { get; }

    public IReadOnlyList<IToolModule> Enabled { get; }

    public IToolModule? Selected { get; }

    public IReadOnlyList<IToolViewFactory> Views { get; }

    public IBarcodeTelemetry Barcode { get; }

    public IToolModule? FindEnabled(string? id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return null;
        }

        return Enabled.FirstOrDefault(module =>
            string.Equals(module.Id, id, StringComparison.Ordinal));
    }
}
