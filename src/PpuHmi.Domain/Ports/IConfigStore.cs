using PpuHmi.Domain.Configuration;

namespace PpuHmi.Domain.Ports;

public interface IConfigStore
{
    Task<HmiConfiguration> LoadAsync(CancellationToken cancellationToken = default);

    Task SaveAsync(HmiConfiguration configuration, CancellationToken cancellationToken = default);
}
