using System;
using System.Collections.Generic;
using System.Globalization;
using System.Resources;
using System.Text;

namespace FileManager.Localization
{
    public static class FileManagerLocalization
    {
        public static CultureInfo CurrentCulture { get; set; } = new CultureInfo("ru-RU");

        public static string T(string key) => GetDictionaryString(key, CurrentCulture.Name);

        // Задание 1.1: вынос строк в словарь
        private static readonly Dictionary<string, Dictionary<string, string>> _stringsByCulture =
            new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase)
            {
                ["ru-RU"] = new Dictionary<string, string>
                {
                    ["Welcome"] = "Добро пожаловать в FileManager",
                    ["Menu"] = "1. Открыть | 2. Создать папку | 0. Выход",
                    ["Error"] = "Ошибка выполнения операции"
                },
                ["en-US"] = new Dictionary<string, string>
                {
                    ["Welcome"] = "Welcome to FileManager",
                    ["Menu"] = "1. Open | 2. Create folder | 0. Exit",
                    ["Error"] = "Operation error"
                }
            };

        public static string GetDictionaryString(string key, string cultureName)
        {
            if (!_stringsByCulture.TryGetValue(cultureName, out var dict))
                dict = _stringsByCulture["ru-RU"];

            return dict.TryGetValue(key, out var value) ? value : key;
        }

        // Задание 2.1: загрузка через ResourceManager с fallback на словарь, если .resx ещё не добавлен
        public static string GetGreetingFromResource(string cultureName)
        {
            var culture = new CultureInfo(cultureName);
            try
            {
                var rm = new ResourceManager("FileManager.Properties.Strings", typeof(FileManagerLocalization).Assembly);
                string resValue = rm.GetString("Greeting", culture);
                if (!string.IsNullOrEmpty(resValue))
                    return resValue;
            }
            catch (MissingManifestResourceException)
            {

            }

            return GetDictionaryString("Welcome", culture.Name);
        }

        // Задание 3.1: финансовый отчёт для en-US и de-DE
        public static string FormatFinancialReport(decimal amount, DateTime date, double share, string cultureName)
        {
            var culture = new CultureInfo(cultureName);
            var sb = new StringBuilder();
            sb.AppendLine($"[{culture.Name}]");
            sb.AppendLine($"Amount: {amount.ToString("C", culture)}");
            sb.AppendLine($"Date: {date.ToString("d", culture)}");
            sb.AppendLine($"Share: {share.ToString("P2", culture)}");
            return sb.ToString();
        }
    }
}