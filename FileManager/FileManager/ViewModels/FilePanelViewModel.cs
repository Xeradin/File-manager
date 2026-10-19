using FileManager.Models;
using FileManager.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Input;

namespace FileManager.ViewModels
{
    public class FilePanelViewModel : ViewModelBase
    {

        private string _filePath = @"C:\";
        private string _currentValidPath = @"C:\"; // Последний заведомо рабочий путь

        public string CurrentValidPath 
        {
            get => _currentValidPath;
        }

        public string FilePath
        {
            get => _filePath;
            set 
            {
                if (_filePath != value)
                {
                    _filePath = value;
                    OnPropertyChanged();
                }
            }
        }

        private FileItemViewModel _selectedItem;
        public FileItemViewModel SelectedItem
        {
            get => _selectedItem;
            set
            {
                _selectedItem = value;
                OnPropertyChanged();
            }
        }

        private string _statusText = "Элементов: 0";

        public string StatusText
        {
            get => _statusText;
            set
            {
                _statusText = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<FileItemViewModel> Items { get; } = new ObservableCollection<FileItemViewModel>();

        public ICommand OpenItemCommand { get; }
        public ICommand GoUpCommand { get; }

        public ICommand RefreshCommand { get; }

        public ICommand ApplyPathCommand { get; }

        public FilePanelViewModel()
        {
            OpenItemCommand = new RelayCommand(OpenItem);
            GoUpCommand = new RelayCommand(GoUp);
            RefreshCommand = new RelayCommand(Refresh);
            ApplyPathCommand = new RelayCommand(ApplyPath);

            // Инициализация стартовой директории
            LoadDirectory(_filePath);
        }

        public void Initialize(string path)
        {
            _currentValidPath = Directory.Exists(path) ? path : @"C:\";
            FilePath = _currentValidPath;
            LoadDirectory(_currentValidPath);
        }

        private void ApplyPath()
        {
            if (!ValidationService.IsValidPathFormat(FilePath))
            {
                StatusText = "Ошибка: некорректный формат пути";
                return;
            }

            if (Directory.Exists(FilePath))
            {
                _currentValidPath = FilePath;
                LoadDirectory(FilePath);
            }
            else
            {
                StatusText = $"Ошибка: папка '{FilePath}' не существует";
            }
        }

        public void LoadDirectory(string path)
        {
            if (string.IsNullOrEmpty(path) || !Directory.Exists(path))
            {
                StatusText = "Папка не существует";
                return;
            }

            try
            {
                Items.Clear();

                SelectedItem = null;

                var dirInfo = new DirectoryInfo(path);

                int dirCount = 0;
                // Добавляем папки
                foreach (var dir in dirInfo.GetDirectories())
                {
                    Items.Add(new FileItemViewModel
                    {
                        Name = dir.Name,
                        FullPath = dir.FullName,
                        IsDirectory = true,
                        LastModified = dir.LastWriteTime,
                        SizeDisplay = "DIR"
                    });
                    dirCount++;
                }

                int fileCount = 0;
                // Добавляем файлы
                foreach (var file in dirInfo.GetFiles())
                {
                    Items.Add(new FileItemViewModel
                    {
                        Name = file.Name,
                        FullPath = file.FullName,
                        IsDirectory = false,
                        FileExtension = file.Extension,
                        LastModified = file.LastWriteTime,
                        SizeBytes = file.Length,
                        SizeDisplay = FormatFileSize(file.Length)
                    });
                    fileCount++;
                }
                StatusText = $"Элементов: {dirCount + fileCount}";
            }
            catch (UnauthorizedAccessException)
            {
                StatusText = "Ошибка: Нет доступа к данной папке";
            }
            catch (Exception ex)
            {
                StatusText = $"Ошибка: {ex.Message}";
                System.Diagnostics.Debug.WriteLine($"Ошибка доступа к папке: {ex.Message}");
            }
        }

        // Переход внутрь выделенной папки
        private void OpenItem()
        {
            if (SelectedItem != null && SelectedItem.IsDirectory)
            {
                _currentValidPath = SelectedItem.FullPath;
                FilePath = _currentValidPath;
                LoadDirectory(_filePath);
            }
        }

        // Переход на уровень вверх
        private void GoUp()
        {
            try
            {
                var parent = Directory.GetParent(_filePath);
                if (parent != null)
                {
                    _currentValidPath = parent.FullName;
                    FilePath = _currentValidPath;
                    LoadDirectory(FilePath);
                }
            }
            catch (Exception ex)
            {
                StatusText = $"Ошибка навигации: {ex.Message}";
                System.Diagnostics.Debug.WriteLine($"{ex.Message}");
            }
        }

        private void Refresh()
        {
            if (ValidationService.IsValidPathFormat(FilePath) && Directory.Exists(FilePath))
            {
                _currentValidPath = FilePath;
                LoadDirectory(FilePath);
            }
            else
            {
                FilePath = _currentValidPath;
                LoadDirectory(_currentValidPath);
            }
        }

        // Форматирование размера файла
        private string FormatFileSize(long bytes)
        {
            string[] sizes = { "Б", "КБ", "МБ", "ГБ" };
            double len = bytes;
            int order = 0;
            while (len >= 1024 && order < sizes.Length - 1)
            {
                order++;
                len /= 1024;
            }
            return $"{len:0.##} {sizes[order]}";
        }
    }
}
