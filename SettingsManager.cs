using System;
using System.IO;
using System.Text.Json;

namespace RoboCopyApp
{
    public class AppSettings
    {
        public int ThreadCount { get; set; } = Environment.ProcessorCount;
        public int BufferSize { get; set; } = 1048576; // 1 MB buffer for high throughput
        public int MaxRetries { get; set; } = 3;
        public bool VerifyChecksums { get; set; } = false;
        public TransferMode DefaultMode { get; set; } = TransferMode.Copy;
    }

    public static class SettingsManager
    {
        private static readonly string SettingsFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "settings.json");

        public static AppSettings LoadSettings()
        {
            if (!File.Exists(SettingsFile))
            {
                return new AppSettings();
            }

            try
            {
                string json = File.ReadAllText(SettingsFile);
                return JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
            }
            catch
            {
                return new AppSettings();
            }
        }

        public static void SaveSettings(AppSettings settings)
        {
            try
            {
                string json = JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(SettingsFile, json);
            }
            catch
            {
                // Ignore save errors in a simple app context
            }
        }
    }
}
