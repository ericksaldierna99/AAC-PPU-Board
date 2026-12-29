using PpuHmi.Domain.Robot;

namespace PpuHmi.Application.Telemetry;

public interface IRobotTelemetry
{
    RobotSnapshot Current { get; }

    IObservable<RobotSnapshot> Snapshots { get; }
}
