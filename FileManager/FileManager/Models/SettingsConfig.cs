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

    /// <summary>
    /// Представляет элемент настройки горячей клавиши, связывающий идентификатор действия, локализованное название и комбинацию клавиш.
    /// </summary>
    public class HotkeyItem : ViewModelBase
    {
        /// <summary>
        /// Отображаемое название действия.
        /// </summary>
        private string _actionName;
        /// <summary>
        /// Текстовое обозначение комбинации клавиш.
        /// </summary>
        private string _gesture;
        /// <summary>
        /// Внутренний ключ действия (например, <c>Rename</c>, <c>Copy</c>, <c>MoveFromActivePane</c>).
        /// </summary>

        public string ActionKey { get; set; }
        /// <summary>
        /// Возвращает или задаёт локализованное название действия для отображения в интерфейсе.
        /// </summary>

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

        /// <summary>
        /// Возвращает или задаёт строковое представление горячей клавиши (например, <c>F2</c> или <c>Ctrl+C</c>).
        /// </summary>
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

        /// <summary>
        /// Создаёт независимую копию текущего элемента горячей клавиши.
        /// </summary>
        /// <returns>Новый экземпляр <see cref="HotkeyItem"/> с теми же значениями свойств.</returns>
        public HotkeyItem Clone() => new HotkeyItem
        {
            ActionKey = ActionKey,
            ActionName = ActionName,
            Gesture = Gesture
        };

        /// <summary>
        /// Обновляет <see cref="ActionName"/> в соответствии с текущей культурой локализации на основе <see cref="ActionKey"/>.
        /// </summary>
        public void RefreshLocalization()
        {
            if (string.IsNullOrWhiteSpace(ActionKey))
                return;

            ActionName = FileManagerLocalization.T($"Settings_Action_{ActionKey}");
        }
    }

    /// <summary>
    /// Модель конфигурации файлового менеджера, содержащая пути панелей, параметры оформления, поведения и горячих клавиш.
    /// </summary>
    public class SettingsConfig
    {
        /// <summary>
        /// Возвращает или задаёт стартовый или последний путь левой панели.
        /// </summary>
        [Required(ErrorMessage = "Путь не должен быть пустым")]
        public string LeftFilePath { get; set; } = @"C:\";
        /// <summary>
        /// Возвращает или задаёт стартовый или последний путь правой панели.
        /// </summary>
        [Required(ErrorMessage = "Путь не должен быть пустым")]
        public string RightFilePath { get; set; } = @"C:\";

        /// <summary>
        /// Возвращает или задаёт значение красного канала RGB (0–255) для цвета фона.
        /// </summary>
        [Display(Name = "Красный компонент цвета")]
        [Description("Интенсивность красного цвета от 0 до 255")]
        public byte BgRed { get; set; } = 255;
        /// <summary>
        /// Возвращает или задаёт значение зелёного канала RGB (0–255) для цвета фона.
        /// </summary>
        [Display(Name = "Зелёный компонент цвета")]
        [Description("Интенсивность зеленого цвета от 0 до 255")]
        public byte BgGreen { get; set; } = 255;
        /// <summary>
        /// Возвращает или задаёт значение синего канала RGB (0–255) для цвета фона.
        /// </summary>
        [Display(Name = "Синий компонент цвета")]
        [Description("Интенсивность синего цвета от 0 до 255")]
        public byte BgBlue { get; set; } = 255;

        // --- Общие настройки ---

        /// <summary>
        /// Возвращает или задаёт код выбранной культуры локализации (например, <c>ru-RU</c> или <c>en-US</c>).
        /// </summary>
        public string SelectedLanguage { get; set; } = "ru-RU";
        /// <summary>
        /// Возвращает или задаёт критерий сортировки элементов по умолчанию (например, <c>Name</c>).
        /// </summary>
        public string DefaultSortBy { get; set; } = "Name";
        /// <summary>
        /// Возвращает или задаёт значение, определяющее, используется ли по умолчанию двухпанельный режим (<see langword="true"/>) или однопанельный (<see langword="false"/>).
        /// </summary>
        public bool IsDualPanelMode { get; set; } = true;
        /// <summary>
        /// Возвращает или задаёт признак отображения скрытых файлов и каталогов.
        /// </summary>
        public bool ShowHiddenItems { get; set; } = true;
        /// <summary>
        /// Возвращает или задаёт признак сохранения и восстановления последних открытых путей между сессиями.
        /// </summary>
        public bool RememberLastPath { get; set; } = true;

        // --- Двухпанельный режим ---

        /// <summary>
        /// Возвращает или задаёт сторону активной панели по умолчанию (<c>Left</c> или <c>Right</c>).
        /// </summary>
        public string ActivePaneSide { get; set; } = "Left";
        /// <summary>
        /// Возвращает или задаёт признак подсветки различий при сравнении содержимого двух каталогов.
        /// </summary>
        public bool CompareDirectoriesHighlightDiffs { get; set; } = false;
        /// <summary>
        /// Возвращает или задаёт признак синхронной навигации по каталогам в обеих панелях.
        /// </summary>
        public bool SyncFolderNavigation { get; set; } = false;

        // --- Горячие клавиши ---

        /// <summary>
        /// Возвращает или задаёт список настроенных горячих клавиш.
        /// </summary>
        public List<HotkeyItem> Hotkeys { get; set; } = CreateDefaultHotkeys();

        /// <summary>
        /// Создаёт стандартный набор горячих клавиш файлового менеджера.
        /// </summary>
        /// <returns>Список элементов <see cref="HotkeyItem"/> с настройками по умолчанию.</returns>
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