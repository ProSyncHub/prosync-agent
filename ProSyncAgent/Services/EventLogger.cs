using System.Net.NetworkInformation;
using System.Text.Json;
using ProSyncAgent.Models;

namespace ProSyncAgent.Services
{
    public static class EventLogger
    {
        public static string LogsRootPath =>
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs");

        public static string DailyLogsPath =>
            Path.Combine(LogsRootPath, "daily");

        public static void EnsureLogFolders()
        {
            Directory.CreateDirectory(LogsRootPath);
            Directory.CreateDirectory(DailyLogsPath);
        }

        public static void LogEvent(string eventType)
        {
            EnsureLogFolders();

            var agentEvent = new AgentEvent
            {
                EventType = eventType,
                LocalTimestamp = DateTime.Now,
                UtcTimestamp = DateTime.UtcNow,
                InternetAvailable = NetworkInterface.GetIsNetworkAvailable()
            };

            string fileName = $"{DateTime.Now:yyyy-MM-dd}.jsonl";
            string filePath = Path.Combine(DailyLogsPath, fileName);

            string jsonLine = JsonSerializer.Serialize(agentEvent);
            File.AppendAllText(filePath, jsonLine + Environment.NewLine);
        }
    }
}