using System;
using System.ComponentModel;
using System.Globalization;
using System.Resources;
using System.Threading;

namespace FileManager.Localization
{
    public class FileManagerLocalization : INotifyPropertyChanged
    {
        public static FileManagerLocalization Instance { get; } = new FileManagerLocalization();

        private static readonly ResourceManager _resourceManager =
            new ResourceManager("FileManager.Resources.Strings", typeof(FileManagerLocalization).Assembly);

        public event PropertyChangedEventHandler PropertyChanged;

        public CultureInfo CurrentCulture { get; private set; } = new CultureInfo("ru-RU");

        // Индексатор для привязки из XAML: {Binding [Menu_File], Source={x:Static loc:FileManagerLocalization.Instance}}
        public string this[string key]
        {
            get
            {
                if (string.IsNullOrEmpty(key)) return string.Empty;
                return _resourceManager.GetString(key, CurrentCulture) ?? $"[{key}]";
            }
        }

        public static string T(string key) => Instance[key];

        public void SetCulture(string cultureName)
        {
            if (string.IsNullOrWhiteSpace(cultureName))
                cultureName = "ru-RU";

            CultureInfo culture;
            try
            {
                culture = new CultureInfo(cultureName);
            }
            catch (CultureNotFoundException)
            {
                culture = new CultureInfo("ru-RU");
            }

            CurrentCulture = culture;
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;
            CultureInfo.DefaultThreadCurrentCulture = culture;
            CultureInfo.DefaultThreadCurrentUICulture = culture;

            // Уведомляем WPF, что все значения индексатора обновились
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Item[]"));
        }
    }
}