using Microsoft.Win32;
using System.Diagnostics;

namespace ProSyncAgent.Services
{
    public static class StartupManager
    {
        private const string AppName = "ProSyncAgent";
        private const string RunKeyPath = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run";

        public static void EnableStartup()
        {
            string exePath = Process.GetCurrentProcess().MainModule?.FileName ?? string.Empty;

            if (string.IsNullOrWhiteSpace(exePath))
                return;

            using RegistryKey? key = Registry.CurrentUser.OpenSubKey(RunKeyPath, true);
            key?.SetValue(AppName, $"\"{exePath}\"");
        }

        public static void DisableStartup()
        {
            using RegistryKey? key = Registry.CurrentUser.OpenSubKey(RunKeyPath, true);
            if (key?.GetValue(AppName) != null)
            {
                key.DeleteValue(AppName, false);
            }
        }

        public static bool IsStartupEnabled()
        {
            using RegistryKey? key = Registry.CurrentUser.OpenSubKey(RunKeyPath, false);
            return key?.GetValue(AppName) != null;
        }
    }
}