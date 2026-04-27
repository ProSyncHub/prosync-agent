using System.Text.Json;

namespace ProSyncAgent.Helpers
{
    public static class DeviceHelper
    {
        private static readonly string ConfigFolder =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config");

        private static readonly string DeviceFilePath =
            Path.Combine(ConfigFolder, "device.json");

        public static string GetOrCreateDeviceId()
        {
            Directory.CreateDirectory(ConfigFolder);

            if (File.Exists(DeviceFilePath))
            {
                try
                {
                    string json = File.ReadAllText(DeviceFilePath);
                    var deviceInfo = JsonSerializer.Deserialize<DeviceInfo>(json);

                    if (deviceInfo != null && !string.IsNullOrWhiteSpace(deviceInfo.DeviceId))
                    {
                        return deviceInfo.DeviceId;
                    }
                }
                catch
                {
                    // If file is corrupted, generate a new one below
                }
            }

            string newDeviceId = Guid.NewGuid().ToString();

            var newDeviceInfo = new DeviceInfo
            {
                DeviceId = newDeviceId
            };

            string newJson = JsonSerializer.Serialize(newDeviceInfo, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(DeviceFilePath, newJson);

            return newDeviceId;
        }

        private class DeviceInfo
        {
            public string DeviceId { get; set; } = string.Empty;
        }
    }
}