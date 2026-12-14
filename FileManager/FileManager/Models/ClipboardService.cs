using MVVM.Core;
using System.IO;

namespace FileManager.Models
{
    /// <summary>
    /// Сервис внутреннего буфера обмена файлового менеджера, хранящий путь к выбранному элементу и режим операции (копирование или перемещение).
    /// </summary>
    public class ClipboardService : ViewModelBase
    {
        /// <summary>
        /// Полный путь к исходному файлу или каталогу в буфере обмена.
        /// </summary>
        private string _sourcePath;
        /// <summary>
        /// Признак операции перемещения (вырезания) вместо копирования.
        /// </summary>
        private bool _isCut;

        /// <summary>
        /// Возвращает путь к исходному файлу или каталогу, сохранённому в буфере обмена.
        /// </summary>
        public string SourcePath
        {
            get => _sourcePath;
            private set
            {
                if (_sourcePath != value)
                {
                    _sourcePath = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(CanPaste));
                }
            }
        }

        /// <summary>
        /// Возвращает значение, указывающее, является ли текущая операция вырезанием (<see langword="true"/>) или копированием (<see langword="false"/>).
        /// </summary>
        public bool IsCut
        {
            get => _isCut;
            private set
            {
                if (_isCut != value)
                {
                    _isCut = value;
                    OnPropertyChanged();
                }
            }
        }

        /// <summary>
        /// Возвращает значение, указывающее, доступна ли вставка (путь задан и соответствующий файл или каталог существует).
        /// </summary>
        public bool CanPaste =>
            !string.IsNullOrWhiteSpace(SourcePath) &&
            (File.Exists(SourcePath) || Directory.Exists(SourcePath));

        /// <summary>
        /// Помещает указанный путь в буфер обмена в режиме копирования.
        /// </summary>
        /// <param name="sourcePath">Полный путь к копируемому файлу или каталогу.</param>
        public void SetCopy(string sourcePath)
        {
            SourcePath = sourcePath;
            IsCut = false;
        }

        // <summary>
        /// Помещает указанный путь в буфер обмена в режиме вырезания (перемещения).
        /// </summary>
        /// <param name="sourcePath">Полный путь к перемещаемому файлу или каталогу.</param>
        public void SetCut(string sourcePath)
        {
            SourcePath = sourcePath;
            IsCut = true;
        }

        /// <summary>
        /// Очищает буфер обмена и сбрасывает флаг вырезания.
        /// </summary>
        public void Clear()
        {
            SourcePath = null;
            IsCut = false;
        }
    }
}
