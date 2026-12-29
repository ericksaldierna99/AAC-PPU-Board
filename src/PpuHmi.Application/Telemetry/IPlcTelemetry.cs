using PpuHmi.Domain.Plc;

namespace PpuHmi.Application.Telemetry;

public interface IPlcTelemetry
{
    PlcSnapshot Current { get; }

    IObservable<PlcSnapshot> Snapshots { get; }
}
