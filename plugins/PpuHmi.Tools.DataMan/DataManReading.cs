using PpuHmi.Domain;
using PpuHmi.Domain.Process;

namespace PpuHmi.Tools.DataMan;

public sealed record DataManReading(
    ChannelHealth Channel,
    TimedValue<string> SerialNumber)
{
    public static DataManReading Unavailable(string? error = null) =>
        new(
            ChannelHealth.Disconnected(BarcodeSnapshot.ChannelId, error),
            TimedValue<string>.Unavailable());
}
