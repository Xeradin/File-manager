using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.IO;
using FileManager.Models;

namespace FileManager.Models
{
    /// <summary>
    /// Управляет чтением и записью конфигурации приложения в формате JSON.
    /// </summary>
    public class JsonSerializationManager
    {
        /// <summary>
        /// Полный путь к JSON-файлу настроек.
        /// </summary>
        private readonly string _filePath;

        /// <summary>
        /// Инициализирует менеджер сериализации для указанного имени файла в базовой директории приложения.
        /// </summary>
        /// <param name="fileName">Имя файла конфигурации (например, <c>settings.json</c>).</param>
        public JsonSerializationManager(string fileName)
        {
            string path = AppDomain.CurrentDomain.BaseDirectory;
            _filePath = System.IO.Path.Combine(path, fileName);
        }

        /// <summary>
        /// Считывает настройки из JSON-файла. Если файл отсутствует, повреждён или не удалось десериализовать данные, возвращает конфигурацию по умолчанию.
        /// </summary>
        /// <returns>Загруженный объект <see cref="SettingsConfig"/> или новый экземпляр с настройками по умолчанию.</returns>
        public SettingsConfig ReadString()
        {
            try
            {
                if (File.Exists(_filePath))
                {
                    string loadedJson = File.ReadAllText(_filePath);
                    var loadedConfig = JsonSerializer.Deserialize<SettingsConfig>(loadedJson);

                    return loadedConfig ?? new SettingsConfig();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка чтения конфигурации: {ex.Message}");
            }

            // Если файла нет или произошла ошибка — возвращаем настройки по умолчанию
            return new SettingsConfig();
        }

        /// <summary>
        /// Сериализует объект настроек в читаемый JSON и записывает его в файл конфигурации.
        /// </summary>
        /// <param name="settings">Экземпляр настроек <see cref="SettingsConfig"/> для сохранения.</param>
        public void WriteString(SettingsConfig settings)
        {
            try
            {
                JsonSerializerOptions options = new JsonSerializerOptions
                {
                    WriteIndented = true // Делает JSON древовидным и читаемым для Git
                };

                // Сериализация
                string jsonString = JsonSerializer.Serialize(settings, options);
                File.WriteAllText(_filePath, jsonString);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка сохранения конфигурации: {ex.Message}");
            }
        }
    }
}
