using MVVM.Core;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace FileManager.Models
{
    /// <summary>
    /// Сервис внутреннего буфера обмена файлового менеджера, хранящий пути к выбранным элементам и режим операции (копирование или перемещение).
    /// </summary>
    public class ClipboardService : ViewModelBase
    {
        private IReadOnlyList<string> _sourcePaths = Array.Empty<string>();
        private bool _isCut;

        /// <summary>
        /// Возвращает список путей к исходным файлам или каталогам в буфере обмена.
        /// </summary>
        public IReadOnlyList<string> SourcePaths
        {
            get => _sourcePaths;
            private set
            {
                _sourcePaths = value ?? Array.Empty<string>();
                OnPropertyChanged();
                OnPropertyChanged(nameof(CanPaste));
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
        /// Возвращает значение, указывающее, доступна ли вставка хотя бы одного существующего элемента.
        /// </summary>
        public bool CanPaste =>
            SourcePaths.Any(p => !string.IsNullOrWhiteSpace(p) && (File.Exists(p) || Directory.Exists(p)));

        public void SetCopy(string sourcePath)
        {
            SetCopy(string.IsNullOrWhiteSpace(sourcePath) ? Array.Empty<string>() : new[] { sourcePath });
        }

        public void SetCopy(IEnumerable<string> sourcePaths)
        {
            SourcePaths = NormalizePaths(sourcePaths);
            IsCut = false;
        }

        public void SetCut(string sourcePath)
        {
            SetCut(string.IsNullOrWhiteSpace(sourcePath) ? Array.Empty<string>() : new[] { sourcePath });
        }

        public void SetCut(IEnumerable<string> sourcePaths)
        {
            SourcePaths = NormalizePaths(sourcePaths);
            IsCut = true;
        }

        public void Clear()
        {
            SourcePaths = Array.Empty<string>();
            IsCut = false;
        }

        private static IReadOnlyList<string> NormalizePaths(IEnumerable<string> paths)
        {
            if (paths == null)
                return Array.Empty<string>();

            return paths
                .Where(p => !string.IsNullOrWhiteSpace(p))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
        }
    }
}
