using System;

namespace FileManager.Models
{
    /// <summary>
    /// Управляет загрузкой и сохранением настроек приложения через сериализатор JSON.
    /// </summary>
    public class SettingsManager
    {
        /// <summary>
        /// Менеджер JSON-сериализации для работы с файлом конфигурации.
        /// </summary>
        private readonly JsonSerializationManager _jsonManager;
        /// <summary>
        /// Имя файла конфигурации в директории приложения.
        /// </summary>
        private const string JsonFileName = "config.json";
        /// <summary>
        /// Инициализирует менеджер настроек и создаёт экземпляр <see cref="JsonSerializationManager"/> для файла <c>config.json</c>.
        /// </summary>

        public SettingsManager()
        {
            _jsonManager = new JsonSerializationManager(JsonFileName);
        }

        /// <summary>
        /// Сохраняет переданную конфигурацию настроек в файл.
        /// </summary>
        /// <param name="settings">Объект настроек <see cref="SettingsConfig"/> для сохранения.</param>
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

        /// <summary>
        /// Загружает конфигурацию настроек из файла. При ошибке или отсутствии данных возвращает конфигурацию по умолчанию.
        /// </summary>
        /// <returns>Загруженный экземпляр <see cref="SettingsConfig"/> или новый объект со значениями по умолчанию.</returns>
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