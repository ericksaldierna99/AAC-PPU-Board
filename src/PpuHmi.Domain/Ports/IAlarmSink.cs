using PpuHmi.Domain.Alarms;

namespace PpuHmi.Domain.Ports;

public interface IAlarmSink
{
    void Raise(AlarmRecord alarm);

    void Clear(string alarmId, DateTimeOffset clearedUtc);
}
