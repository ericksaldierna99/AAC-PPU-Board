using PpuHmi.Domain.Robot;

namespace PpuHmi.Domain.Ports;

public interface IJogPoseStore
{
    Task<IReadOnlyList<SavedJogPose>> LoadAsync(CancellationToken cancellationToken = default);

    Task SaveAsync(IReadOnlyList<SavedJogPose> poses, CancellationToken cancellationToken = default);
}
