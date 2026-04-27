using ProSyncAgent.Helpers;

namespace ProSyncAgent.Models
{
    public class AgentEvent
    {
        public string EventId { get; set; } = Guid.NewGuid().ToString();
        public string EventType { get; set; } = string.Empty;
        public DateTime LocalTimestamp { get; set; }
        public DateTime UtcTimestamp { get; set; }
        public string MachineName { get; set; } = Environment.MachineName;
        public string WindowsUsername { get; set; } = Environment.UserName;
        public string DeviceId { get; set; } = DeviceHelper.GetOrCreateDeviceId();
        public bool InternetAvailable { get; set; }
        public string AppVersion { get; set; } = "1.0.0";
    }
}