using FileManager.Localization;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;


namespace FileManager.Models
{
    using FileManager.Localization;
    using MVVM.Core;

    public class HotkeyItem : ViewModelBase
    {
        private string _actionName;
        private string _gesture;

        public string ActionKey { get; set; }

        public string ActionName
        {
            get => _actionName;
            set
            {
                if (_actionName != value)
                {
                    _actionName = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Gesture
        {
            get => _gesture;
            set
            {
                if (_gesture != value)
                {
                    _gesture = value;
                    OnPropertyChanged();
                }
            }
        }

        public HotkeyItem Clone() => new HotkeyItem
        {
            ActionKey = ActionKey,
            ActionName = ActionName,
            Gesture = Gesture
        };

        public void RefreshLocalization()
        {
            if (string.IsNullOrWhiteSpace(ActionKey))
                return;

            ActionName = FileManagerLocalization.T($"Settings_Action_{ActionKey}");
        }
    }

    public class SettingsConfig
    {
        [Required(ErrorMessage = "Путь не должен быть пустым")]
        public string LeftFilePath { get; set; } = @"C:\";
        [Required(ErrorMessage = "Путь не должен быть пустым")]
        public string RightFilePath { get; set; } = @"C:\";

        [Display(Name = "Красный компонент цвета")]
        [Description("Интенсивность красного цвета от 0 до 255")]
        public byte BgRed { get; set; } = 255;
        [Display(Name = "Зелёный компонент цвета")]
        [Description("Интенсивность зеленого цвета от 0 до 255")]
        public byte BgGreen { get; set; } = 255;
        [Display(Name = "Синий компонент цвета")]
        [Description("Интенсивность синего цвета от 0 до 255")]
        public byte BgBlue { get; set; } = 255;

        // --- Общие настройки ---
        public string SelectedLanguage { get; set; } = "ru-RU";
        public string DefaultSortBy { get; set; } = "Name";
        public bool IsDualPanelMode { get; set; } = true;
        public bool ShowHiddenItems { get; set; } = true;
        public bool RememberLastPath { get; set; } = true;

        // --- Двухпанельный режим ---
        public string ActivePaneSide { get; set; } = "Left";
        public bool CompareDirectoriesHighlightDiffs { get; set; } = false;
        public bool SyncFolderNavigation { get; set; } = false;

        // --- Горячие клавиши ---
        public List<HotkeyItem> Hotkeys { get; set; } = CreateDefaultHotkeys();

        public static List<HotkeyItem> CreateDefaultHotkeys()
        {
            return new List<HotkeyItem>
            {
                new HotkeyItem { ActionKey = "Rename", ActionName = "Переименовать", Gesture = "F2" },
                new HotkeyItem { ActionKey = "Copy", ActionName = "Копировать", Gesture = "Ctrl+C" },
                new HotkeyItem { ActionKey = "Paste", ActionName = "Вставить", Gesture = "Ctrl+V" },
                new HotkeyItem { ActionKey = "CopyActivePath", ActionName = "Копировать путь из активной панели", Gesture = "=" },
                new HotkeyItem { ActionKey = "MoveFromActivePane", ActionName = "Перенести файл из активной панели", Gesture = "F5" }
            };
        }
    }
}