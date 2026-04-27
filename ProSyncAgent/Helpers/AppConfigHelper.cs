using System.Text.Json;
using ProSyncAgent.Models;

namespace ProSyncAgent.Helpers
{
    public static class AppConfigHelper
    {
        private static readonly string ConfigFolder =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config");

        private static readonly string ConfigPath =
            Path.Combine(ConfigFolder, "appsettings.json");

        public static AppConfig LoadConfig()
        {
            Directory.CreateDirectory(ConfigFolder);

            if (!File.Exists(ConfigPath))
            {
                var defaultConfig = new AppConfig();

                string defaultJson = JsonSerializer.Serialize(
                    defaultConfig,
                    new JsonSerializerOptions { WriteIndented = true }
                );

                File.WriteAllText(ConfigPath, defaultJson);

                return defaultConfig;
            }

            try
            {
                string json = File.ReadAllText(ConfigPath);
                var config = JsonSerializer.Deserialize<AppConfig>(json);

                return config ?? new AppConfig();
            }
            catch
            {
                return new AppConfig();
            }
        }
    }
}