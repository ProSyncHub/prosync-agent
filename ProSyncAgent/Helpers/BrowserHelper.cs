using System;
using System.Diagnostics;
using System.IO;
using Newtonsoft.Json.Linq;

namespace ProSyncAgent.Helpers
{
    public static class BrowserHelper
    {
        private static readonly string ConfigFolder =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config");

        private static readonly string BrowserConfigPath =
            Path.Combine(ConfigFolder, "browserconfig.json");

        private static string GetPreferredBrowser()
        {
            if (!File.Exists(BrowserConfigPath))
            {
                return "chrome"; // Default if config file is missing
            }

            string json = File.ReadAllText(BrowserConfigPath);
            var config = JObject.Parse(json);
            return config["preferred_browser"]?.ToString() ?? "chrome";
        }

        public static string GetBrowserPath()
        {
            string preferredBrowser = GetPreferredBrowser();

            if (preferredBrowser.Equals("brave", StringComparison.OrdinalIgnoreCase))
            {
                // Check if Brave is installed
                string bravePath = @"C:\Program Files\BraveSoftware\Brave-Browser\Application\brave.exe";
                if (File.Exists(bravePath))
                {
                    return bravePath;
                }
            }

            // Fallback to Chrome if Brave is not available or if Chrome is selected
            string chromePath = @"C:\Program Files\Google\Chrome\Application\chrome.exe";
            if (File.Exists(chromePath))
            {
                return chromePath;
            }

            // Return empty if neither is found
            return string.Empty;
        }

        public static void LaunchWebsite(string url)
        {
            string browserPath = GetBrowserPath();

            if (!string.IsNullOrEmpty(browserPath))
            {
                Process.Start(browserPath, url);
            }
            else
            {
                // If no browser is found, fallback to opening in default browser
                Process.Start(url);
            }
        }
    }
}