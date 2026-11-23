using FileManager.Models;
using FileManager.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Shapes;
using MVVM.Core;
using Serilog;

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

        private static readonly ILogger _log = Log.ForContext<FilePanelViewModel>();

        private readonly List<string> _history = new List<string>();
        private int _currentIndex = -1;
        private bool _isNavigatingHistory = false;

        private bool _isSearching = false;
        public bool IsSearching 
        {
            get => _isSearching;
            set 
            {
                _isSearching = value;
                OnPropertyChanged();
            }
        }

        private string _searchQuery = "";

        public string SearchQuery
        {
            get => _searchQuery;
            set
            {
                if (_searchQuery != value) 
                {
                    _searchQuery = value;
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

        public ObservableCollection<FileItemViewModel> DIR_Items { get; } = new ObservableCollection<FileItemViewModel>();
        public ObservableCollection<FileItemViewModel> Search_Items { get; } = new ObservableCollection<FileItemViewModel>();

        private ObservableCollection<FileItemViewModel> _currentItems;
        public ObservableCollection<FileItemViewModel> CurrentItems
        {
            get => _currentItems;
            set 
            { 
                _currentItems = value; 
                OnPropertyChanged(); 
            }
        }

        public ICommand OpenItemCommand { get; }
        public ICommand GoUpCommand { get; }
        public ICommand GoBackCommand { get; }
        public ICommand GoForwardCommand { get; }

        public ICommand RefreshCommand { get; }

        public ICommand ApplyPathCommand { get; }

        public ICommand SearchCommand { get;  }

        public FilePanelViewModel()
        {
            OpenItemCommand = new RelayCommand(OpenItem);
            GoUpCommand = new RelayCommand(GoUp);
            GoBackCommand = new RelayCommand(GoBack, CanGoBack);
            GoForwardCommand = new RelayCommand(GoForward, CanGoForward);
            RefreshCommand = new RelayCommand(Refresh);
            ApplyPathCommand = new RelayCommand(ApplyPath);
            SearchCommand = new RelayCommand(Search);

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
                _log.Warning("Некорректный формат пути: {Path}", FilePath);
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
                _log.Warning("Папка не существует: {Path}", FilePath);
            }
        }

        private bool CanGoBack() => _currentIndex > 0;
        private bool CanGoForward() => _currentIndex < _history.Count - 1;

        private void GoBack()
        {
            if (!CanGoBack()) return;

            _isNavigatingHistory = true;
            _currentIndex--;
            string targetPath = _history[_currentIndex];

            LoadDirectoryInternal(targetPath);
            _isNavigatingHistory = false;
        }

        private void GoForward()
        {
            if (!CanGoForward()) return;

            _isNavigatingHistory = true;
            _currentIndex++;
            string targetPath = _history[_currentIndex];

            LoadDirectoryInternal(targetPath);
            _isNavigatingHistory = false;

        }

        private void AddToHistory(string path)
        {
            if (_isNavigatingHistory) return;

            if (_currentIndex < _history.Count - 1)
            {
                _history.RemoveRange(_currentIndex + 1, _history.Count - (_currentIndex + 1));
            }

            // Избегаем дублирования подряд
            if (_history.Count == 0 || _history[_history.Count - 1] != path)
            {
                _history.Add(path);
                _currentIndex = _history.Count - 1;
            }
        }

        private CancellationTokenSource _searchCts;

        // Вложенный приватный класс — только для внутреннего использования
        private sealed class SearchCounters
        {
            public int ScannedFolders;
            public int FoundItems;
        }

        private async void Search()
        {
            if (string.IsNullOrWhiteSpace(SearchQuery))
            {
                _searchCts?.Cancel();
                IsSearching = false;
                CurrentItems = DIR_Items;
                StatusText = $"Элементов: {DIR_Items.Count}";
                return;
            }

            _searchCts?.Cancel();
            _searchCts?.Dispose();
            _searchCts = new CancellationTokenSource();
            var cts = _searchCts;
            var token = cts.Token;

            var query = SearchQuery;
            var rootPath = _currentValidPath;

            Search_Items.Clear();
            CurrentItems = Search_Items;
            StatusText = "Поиск: инициализация...";

            // Прогресс по статусу
            var statusProgress = new Progress<string>(s => StatusText = s);

            // Прогресс по найденным элементам — выполняется в UI-потоке
            var itemProgress = new Progress<FileItemViewModel>(item => Search_Items.Add(item));

            var counters = new SearchCounters();

            IsSearching = true;

            try
            {
                await Task.Run(() =>
                {
                    RecursiveSearch(rootPath, query, counters, statusProgress, itemProgress, token);
                }, token);

                StatusText = $"Поиск завершен. Найдено совпадений: {Search_Items.Count}";
            }
            catch (OperationCanceledException) // Отмена поиска
            {
                if (ReferenceEquals(_searchCts, cts))
                    StatusText = $"Элементов: {DIR_Items.Count}";
                IsSearching = false;
            }
            catch (Exception ex)
            {
                StatusText = $"Ошибка поиска: {ex.Message}";
                IsSearching = false;
            }
        }

        private void RecursiveSearch(string path, string query, SearchCounters counters, IProgress<string> statusProgress, IProgress<FileItemViewModel> itemProgress, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            counters.ScannedFolders++;

            if (counters.ScannedFolders % 10 == 0)
                statusProgress.Report($"Идет поиск... Проверено папок: {counters.ScannedFolders} | Найдено совпадений: {counters.FoundItems}");

            var dirInfo = new DirectoryInfo(path);

            FileInfo[] files;
            try { files = dirInfo.GetFiles(); }
            catch (UnauthorizedAccessException) { files = Array.Empty<FileInfo>(); }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetFiles {path}: {ex.Message}");
                files = Array.Empty<FileInfo>();
            }

            foreach (var file in files)
            {
                token.ThrowIfCancellationRequested();
                if (file.Name.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    counters.FoundItems++;
                    itemProgress.Report(new FileItemViewModel
                    {
                        Name = file.Name,
                        FullPath = file.FullName,
                        IsDirectory = false,
                        FileExtension = file.Extension,
                        LastModified = file.LastWriteTime,
                        SizeBytes = file.Length,
                        SizeDisplay = FormatFileSize(file.Length)
                    });
                }
            }

            DirectoryInfo[] dirs;
            try { dirs = dirInfo.GetDirectories(); }
            catch (UnauthorizedAccessException) { return; }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetDirectories {path}: {ex.Message}");
                return;
            }

            foreach (var dir in dirs)
            {
                token.ThrowIfCancellationRequested();
                if (dir.Name.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    counters.FoundItems++;
                    itemProgress.Report(new FileItemViewModel
                    {
                        Name = dir.Name,
                        FullPath = dir.FullName,
                        IsDirectory = true,
                        LastModified = dir.LastWriteTime,
                        SizeDisplay = "DIR"
                    });
                }

                RecursiveSearch(dir.FullName, query, counters, statusProgress, itemProgress, token);
            }
        }

        public void LoadDirectory(string path)
        {
            if (string.IsNullOrEmpty(path) || !Directory.Exists(path)) return;

            // Пользовательский переход
            AddToHistory(path);

            LoadDirectoryInternal(path);
        }

        private void LoadDirectoryInternal(string path)
        {
            _searchCts?.Cancel();
            IsSearching = false;

            if (string.IsNullOrEmpty(path) || !Directory.Exists(path))
            {
                StatusText = "Папка не существует";
                return;
            }

            _filePath = path;
            _currentValidPath = path;
            OnPropertyChanged(nameof(FilePath));

            try
            {
                DIR_Items.Clear();
                SelectedItem = null;

                var dirInfo = new DirectoryInfo(path);

                // Добавляем папки
                foreach (var dir in dirInfo.GetDirectories())
                {
                    DIR_Items.Add(new FileItemViewModel
                    {
                        Name = dir.Name,
                        FullPath = dir.FullName,
                        IsDirectory = true,
                        LastModified = dir.LastWriteTime,
                        SizeDisplay = "DIR"
                    });
                }

                // Добавляем файлы
                foreach (var file in dirInfo.GetFiles())
                {
                    DIR_Items.Add(new FileItemViewModel
                    {
                        Name = file.Name,
                        FullPath = file.FullName,
                        IsDirectory = false,
                        FileExtension = file.Extension,
                        LastModified = file.LastWriteTime,
                        SizeBytes = file.Length,
                        SizeDisplay = FormatFileSize(file.Length)
                    });
                }

                CurrentItems = DIR_Items;
                StatusText = $"Элементов: {DIR_Items.Count}";
            }
            catch (UnauthorizedAccessException)
            {
                StatusText = "Ошибка: Нет доступа к данной папке";
                _log.Warning("Нет доступа к папке {Path}", path);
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
                LoadDirectory(_currentValidPath);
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
