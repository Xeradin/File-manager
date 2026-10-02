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
    public class JsonSerializationManager
    {
        private readonly string _filePath;

        public JsonSerializationManager(string fileName)
        {
            string path = AppDomain.CurrentDomain.BaseDirectory;
            _filePath = System.IO.Path.Combine(path, fileName);
        }

        // Чтение из файла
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

        // Запись в файл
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
