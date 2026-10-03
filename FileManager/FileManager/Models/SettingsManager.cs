using System;

namespace FileManager.Models
{
    public class SettingsManager
    {
        private readonly JsonSerializationManager _jsonManager;
        private const string JsonFileName = "config.json";

        public SettingsManager()
        {
            _jsonManager = new JsonSerializationManager(JsonFileName);
        }

        public void SaveSettings(SettingsConfig settings)
        {
            if (settings == null) return;

            try
            {
                // Передаем объект на запись напрямую в наш сериализатор
                _jsonManager.WriteString(settings);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Save error: {ex.Message}");
            }
        }

        public SettingsConfig LoadSettings()
        {
            try
            {
                SettingsConfig loadedConfig = _jsonManager.ReadString();
                return loadedConfig ?? new SettingsConfig();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Load error: {ex.Message}");
                return new SettingsConfig();
            }
        }
    }
}