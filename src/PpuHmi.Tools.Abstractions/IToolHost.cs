using PpuHmi.Domain.Plc;
using PpuHmi.Domain.Ports;
using PpuHmi.Domain.Robot;

namespace PpuHmi.Tools.Abstractions;

public interface IToolHost
{
    IObservable<PlcSnapshot> Plc { get; }

    IObservable<RobotSnapshot> Robot { get; }

    IAlarmSink Alarms { get; }

    Task<WriteResult> WritePlcAsync(PlcWriteRequest request, CancellationToken cancellationToken = default);
}
