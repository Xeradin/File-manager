using FileManager.Localization;
using FileManager.Models;
using FileManager.Views;
using Microsoft.VisualBasic.FileIO;
using MVVM.Core;
using Serilog;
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

        private bool _isItemContextMenu;
        public bool IsItemContextMenu
        {
            get => _isItemContextMenu;
            set
            {
                if (_isItemContextMenu != value)
                {
                    _isItemContextMenu = value;
                    OnPropertyChanged();
                }
            }
        }

        private bool _isEditing;
        public bool IsEditing
        {
            get => _isEditing;
            set
            {
                if (_isEditing != value)
                {
                    _isEditing = value;
                    OnPropertyChanged();
                }
            }
        }

        private bool _showHiddenItems = true;
        public bool ShowHiddenItems
        {
            get => _showHiddenItems;
            set
            {
                if (_showHiddenItems != value)
                {
                    _showHiddenItems = value;
                    OnPropertyChanged();
                    Refresh(); 
                }
            }
        }

        private string _defaultSortBy = "Name";
        public string DefaultSortBy
        {
            get => _defaultSortBy;
            set
            {
                if (_defaultSortBy != value)
                {
                    _defaultSortBy = value;
                    OnPropertyChanged();
                    ApplyDefaultSort();
                }
            }
        }

        public event Action<FileItemViewModel> RequestBeginEditItem;

        private string _clipboardSourcePath;
        private bool _clipboardIsCut;

        private readonly FileSystemOperationsService _opsService = new FileSystemOperationsService();

        private SortCriterion _currentSortCriterion = SortCriterion.Name;
        public SortCriterion CurrentSortCriterion
        {
            get => _currentSortCriterion;
            set
            {
                if (_currentSortCriterion != value)
                {
                    _currentSortCriterion = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(IsSortByName));
                    OnPropertyChanged(nameof(IsSortByDate));
                    OnPropertyChanged(nameof(IsSortByType));
                    OnPropertyChanged(nameof(IsSortBySize));
                    ApplySorting();
                }
            }
        }

        private bool _isSortDescending = false; // по умолчанию false = "По возрастанию"
        public bool IsSortDescending
        {
            get => _isSortDescending;
            set
            {
                if (_isSortDescending != value)
                {
                    _isSortDescending = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(IsSortAscending));
                    ApplySorting();
                }
            }
        }

        public bool IsSortByName => CurrentSortCriterion == SortCriterion.Name;
        public bool IsSortByDate => CurrentSortCriterion == SortCriterion.DateModified;
        public bool IsSortByType => CurrentSortCriterion == SortCriterion.Type;
        public bool IsSortBySize => CurrentSortCriterion == SortCriterion.Size;
        public bool IsSortAscending => !IsSortDescending;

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

        private bool HasSelectedItem() => SelectedItem != null && !string.IsNullOrWhiteSpace(SelectedItem.FullPath);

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

        public ICommand CreateFolderCommand { get; }
        public ICommand CreateFileCommand { get; }
        public ICommand SetSortCriterionCommand { get; }
        public ICommand SetSortDirectionCommand { get; }
        public ICommand CurrentFolderPropertiesCommand { get; }
        public ICommand PasteCommand { get; }

        public ICommand OpenWithCommand { get; }
        public ICommand ArchiveCommand { get; }
        public ICommand SendToDesktopCommand { get; }
        public ICommand SendToDocumentsCommand { get; }
        public ICommand CutCommand { get; }
        public ICommand CopyCommand { get; }
        public ICommand CreateShortcutCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand RenameCommand { get; }
        public ICommand PropertiesCommand { get; }



        public FilePanelViewModel()
        {
            OpenItemCommand = new RelayCommand(OpenItem);
            GoUpCommand = new RelayCommand(GoUp);
            GoBackCommand = new RelayCommand(GoBack, CanGoBack);
            GoForwardCommand = new RelayCommand(GoForward, CanGoForward);

            RefreshCommand = new RelayCommand(Refresh);
            ApplyPathCommand = new RelayCommand(ApplyPath);
            SearchCommand = new RelayCommand(Search);

            CreateFolderCommand = new RelayCommand(CreateFolder);
            CreateFileCommand = new RelayCommand(CreateFile);
            SetSortCriterionCommand = new RelayCommand(OnSetSortCriterion);
            SetSortDirectionCommand = new RelayCommand(OnSetSortDirection);
            CurrentFolderPropertiesCommand = new RelayCommand(ShowCurrentFolderProperties);
            PasteCommand = new RelayCommand(PasteItem, CanPaste);

            OpenWithCommand = new RelayCommand(OpenWith, HasSelectedItem);
            ArchiveCommand = new RelayCommand(ArchiveSelectedItem, HasSelectedItem);
            SendToDesktopCommand = new RelayCommand(() => SendToSpecialFolder(Environment.SpecialFolder.Desktop), HasSelectedItem);
            SendToDocumentsCommand = new RelayCommand(() => SendToSpecialFolder(Environment.SpecialFolder.MyDocuments), HasSelectedItem);
            CutCommand = new RelayCommand(CutSelectedItem, HasSelectedItem);
            CopyCommand = new RelayCommand(CopySelectedItem, HasSelectedItem);
            CreateShortcutCommand = new RelayCommand(CreateShortcutForSelectedItem, HasSelectedItem);
            DeleteCommand = new RelayCommand(DeleteSelectedItem, HasSelectedItem);
            RenameCommand = new RelayCommand(RenameSelectedItem, HasSelectedItem);
            PropertiesCommand = new RelayCommand(ShowSelectedItemProperties, HasSelectedItem);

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
                StatusText = string.Format(FileManagerLocalization.T("Status_ItemsFormat"), DIR_Items.Count);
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
                    StatusText = string.Format(FileManagerLocalization.T("Status_ItemsFormat"), DIR_Items.Count);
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

        private static bool IsHidden(FileSystemInfo info)
        {
            return (info.Attributes & FileAttributes.Hidden) == FileAttributes.Hidden;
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
                    if (!ShowHiddenItems && IsHidden(dir))
                        continue;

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
                    if (!ShowHiddenItems && IsHidden(file))
                        continue;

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
                ApplyDefaultSort();
                StatusText = string.Format(FileManagerLocalization.T("Status_ItemsFormat"), DIR_Items.Count);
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

        // Папка открывается внутри панели, файл — системным приложением
        private void OpenItem()
        {
            if (SelectedItem == null) return;

            if (SelectedItem.IsDirectory)
            {
                _currentValidPath = SelectedItem.FullPath;
                FilePath = _currentValidPath;
                LoadDirectory(_currentValidPath);
                return;
            }

            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = SelectedItem.FullPath,
                    UseShellExecute = true
                });
                StatusText = $"Открыт файл: {SelectedItem.Name}";
            }
            catch (Exception ex)
            {
                _log.Error(ex, "Ошибка открытия файла {Path}", SelectedItem.FullPath);
                StatusText = $"Ошибка открытия файла: {ex.Message}";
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

        public void ApplyDefaultSort()
        {
            SortCriterion criterion;
            switch (DefaultSortBy)
            {
                case "Size":
                    criterion = SortCriterion.Size;
                    break;
                case "DateModified":
                    criterion = SortCriterion.DateModified;
                    break;
                case "Type":
                    criterion = SortCriterion.Type;
                    break;
                case "Name":
                default:
                    criterion = SortCriterion.Name;
                    break;
            }

            if (CurrentSortCriterion == criterion)
            {
                ApplySorting();
            }
            else
            {
                CurrentSortCriterion = criterion;
            }
        }

        private void OnSetSortCriterion(object parameter)
        {
            if (parameter is SortCriterion criterion)
            {
                CurrentSortCriterion = criterion;
            }
        }

        private void OnSetSortDirection(object parameter)
        {
            if (parameter is bool descending)
            {
                IsSortDescending = descending;
            }
        }

        private void ApplySorting()
        {
            if (CurrentItems == null || CurrentItems.Count == 0) return;

            IEnumerable<FileItemViewModel> ordered;

            switch (CurrentSortCriterion)
            {
                case SortCriterion.DateModified:
                    ordered = IsSortDescending
                        ? CurrentItems.OrderByDescending(i => i.LastModified)
                        : CurrentItems.OrderBy(i => i.LastModified);
                    break;

                case SortCriterion.Type:
                    ordered = IsSortDescending
                        ? CurrentItems.OrderByDescending(i => i.FileExtension ?? string.Empty, StringComparer.OrdinalIgnoreCase)
                        : CurrentItems.OrderBy(i => i.FileExtension ?? string.Empty, StringComparer.OrdinalIgnoreCase);
                    break;

                case SortCriterion.Size:
                    ordered = IsSortDescending
                        ? CurrentItems.OrderByDescending(i => i.SizeBytes)
                        : CurrentItems.OrderBy(i => i.SizeBytes);
                    break;

                case SortCriterion.Name:
                default:
                    ordered = IsSortDescending
                        ? CurrentItems.OrderByDescending(i => i.Name, StringComparer.OrdinalIgnoreCase)
                        : CurrentItems.OrderBy(i => i.Name, StringComparer.OrdinalIgnoreCase);
                    break;
            }

            var sortedList = ordered.ToList();
            CurrentItems.Clear();
            foreach (var item in sortedList)
                CurrentItems.Add(item);

            _log.Debug("Сортировка в {Path}: {Criterion}, Descending={Descending}",
                _currentValidPath, CurrentSortCriterion, IsSortDescending);
        }

        private void CreateFolder()
        {
            try
            {
                var createdPath = _opsService.CreateFolder(_currentValidPath);
                Refresh();

                var createdItem = CurrentItems?.FirstOrDefault(i =>
                    string.Equals(i.FullPath, createdPath, StringComparison.OrdinalIgnoreCase));

                if (createdItem != null)
                {
                    SelectedItem = createdItem;
                    RequestBeginEditItem?.Invoke(createdItem);
                }

                StatusText = $"Создана папка: {Path.GetFileName(createdPath)}";
            }
            catch (Exception ex)
            {
                _log.Error(ex, "Ошибка создания папки в {Path}", _currentValidPath);
                StatusText = $"Ошибка создания папки: {ex.Message}";
            }
        }

        private void CreateFile()
        {
            try
            {
                var createdPath = _opsService.CreateTextFile(_currentValidPath);
                Refresh();

                var createdItem = CurrentItems?.FirstOrDefault(i =>
                    string.Equals(i.FullPath, createdPath, StringComparison.OrdinalIgnoreCase));

                if (createdItem != null)
                {
                    SelectedItem = createdItem;
                    RequestBeginEditItem?.Invoke(createdItem);
                }

                StatusText = $"Создан файл: {Path.GetFileName(createdPath)}";
            }
            catch (Exception ex)
            {
                _log.Error(ex, "Ошибка создания файла в {Path}", _currentValidPath);
                StatusText = $"Ошибка создания файла: {ex.Message}";
            }
        }

        private void ShowCurrentFolderProperties()
        {
            try
            {
                var props = _opsService.GetDirectoryProperties(_currentValidPath);
                string message =
                    $"Путь: {props.FullPath}\n" +
                    $"Создана: {props.CreationTime:dd.MM.yyyy HH:mm}\n" +
                    $"Изменена: {props.LastWriteTime:dd.MM.yyyy HH:mm}\n" +
                    $"Папок: {props.FolderCount}, файлов: {props.FileCount}\n" +
                    $"Размер файлов в папке: {FormatFileSize(props.TotalFilesSizeBytes)}";

                System.Windows.MessageBox.Show(
                    message,
                    "Свойства папки",
                    System.Windows.MessageBoxButton.OK,
                    System.Windows.MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                _log.Error(ex, "Ошибка получения свойств папки {Path}", _currentValidPath);
                StatusText = $"Ошибка свойств: {ex.Message}";
            }
        }

        private void OpenWith()
        {
            if (!HasSelectedItem() || SelectedItem.IsDirectory) return;

            try
            {
                _opsService.OpenWithDialog(SelectedItem.FullPath);
            }
            catch (Exception ex)
            {
                _log.Error(ex, "Ошибка вызова 'Открыть с помощью' для {Path}", SelectedItem.FullPath);
                StatusText = $"Ошибка: {ex.Message}";
            }
        }

        private void ArchiveSelectedItem()
        {
            if (!HasSelectedItem()) return;

            try
            {
                string zipPath = _opsService.ArchiveItem(SelectedItem.FullPath, _currentValidPath);
                Refresh();
                StatusText = $"Создан архив: {Path.GetFileName(zipPath)}";
            }
            catch (Exception ex)
            {
                _log.Error(ex, "Ошибка архивации {Path}", SelectedItem.FullPath);
                StatusText = $"Ошибка архивации: {ex.Message}";
            }
        }

        private void SendToSpecialFolder(Environment.SpecialFolder folder)
        {
            if (!HasSelectedItem()) return;

            try
            {
                string targetDir = _opsService.CopyToSpecialFolder(SelectedItem.FullPath, folder);
                StatusText = $"Отправлено в: {targetDir}";
            }
            catch (Exception ex)
            {
                _log.Error(ex, "Ошибка отправки {Path} в {Folder}", SelectedItem.FullPath, folder);
                StatusText = $"Ошибка отправки: {ex.Message}";
            }
        }

        private void CutSelectedItem()
        {
            if (!HasSelectedItem()) return;
            _clipboardSourcePath = SelectedItem.FullPath;
            _clipboardIsCut = true;
            StatusText = $"Вырезано: {SelectedItem.Name}";
        }

        private void CopySelectedItem()
        {
            if (!HasSelectedItem()) return;
            _clipboardSourcePath = SelectedItem.FullPath;
            _clipboardIsCut = false;
            StatusText = $"Скопировано: {SelectedItem.Name}";
        }

        private void CreateShortcutForSelectedItem()
        {
            if (!HasSelectedItem()) return;

            try
            {
                string shortcutPath = _opsService.CreateShortcut(SelectedItem.FullPath, _currentValidPath);
                Refresh();
                StatusText = $"Создан ярлык: {Path.GetFileName(shortcutPath)}";
            }
            catch (Exception ex)
            {
                _log.Error(ex, "Ошибка создания ярлыка для {Path}", SelectedItem.FullPath);
                StatusText = $"Ошибка создания ярлыка: {ex.Message}";
            }
        }

        private void DeleteSelectedItem()
        {
            if (!HasSelectedItem()) return;

            string path = SelectedItem.FullPath;
            string name = SelectedItem.Name;

            try
            {
                _opsService.MoveToRecycleBin(path);
                Refresh();
                StatusText = $"Перемещено в корзину: {name}";
            }
            catch (OperationCanceledException)
            {
                StatusText = "Удаление отменено";
            }
            catch (Exception ex)
            {
                _log.Error(ex, "Ошибка перемещения в корзину {Path}", path);
                StatusText = $"Ошибка удаления: {ex.Message}";
            }
        }

        private void RenameSelectedItem()
        {
            if (!HasSelectedItem()) return;
            RequestBeginEditItem?.Invoke(SelectedItem);
        }

        private void ShowSelectedItemProperties()
        {
            if (!HasSelectedItem()) return;

            try
            {
                if (SelectedItem.IsDirectory)
                {
                    var props = _opsService.GetDirectoryProperties(SelectedItem.FullPath);
                    string message =
                        $"Путь: {props.FullPath}\n" +
                        $"Создана: {props.CreationTime:dd.MM.yyyy HH:mm}\n" +
                        $"Изменена: {props.LastWriteTime:dd.MM.yyyy HH:mm}\n" +
                        $"Папок: {props.FolderCount}, файлов: {props.FileCount}\n" +
                        $"Размер файлов: {FormatFileSize(props.TotalFilesSizeBytes)}";

                    System.Windows.MessageBox.Show(message, "Свойства папки",
                        System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
                }
                else
                {
                    var info = _opsService.GetFileProperties(SelectedItem.FullPath);
                    string message =
                        $"Имя: {info.Name}\n" +
                        $"Путь: {info.FullPath}\n" +
                        $"Размер: {FormatFileSize(info.SizeBytes)} ({info.SizeBytes:N0} Б)\n" +
                        $"Создан: {info.CreationTime:dd.MM.yyyy HH:mm}\n" +
                        $"Изменён: {info.LastWriteTime:dd.MM.yyyy HH:mm}\n" +
                        $"Атрибуты: {info.Attributes}";

                    System.Windows.MessageBox.Show(message, "Свойства файла",
                        System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                _log.Error(ex, "Ошибка получения свойств {Path}", SelectedItem.FullPath);
                StatusText = $"Ошибка свойств: {ex.Message}";
            }
        }

        private bool CanPaste() =>
            !string.IsNullOrWhiteSpace(_clipboardSourcePath) &&
            (File.Exists(_clipboardSourcePath) || Directory.Exists(_clipboardSourcePath));

        private void PasteItem()
        {
            if (!CanPaste()) return;

            string source = _clipboardSourcePath;
            bool isCut = _clipboardIsCut;
            string name = Path.GetFileName(source);

            try
            {
                _opsService.PasteItem(source, _currentValidPath, isCut);

                if (isCut)
                {
                    _clipboardSourcePath = null;
                    _clipboardIsCut = false;
                }

                Refresh();
                StatusText = isCut ? $"Перемещено: {name}" : $"Скопировано: {name}";
            }
            catch (Exception ex)
            {
                _log.Error(ex, "Ошибка вставки {Source} в {Target}", source, _currentValidPath);
                StatusText = $"Ошибка вставки: {ex.Message}";
            }
        }

        public void RefreshLocalization() 
        {
            StatusText = string.Format(FileManagerLocalization.T("Status_ItemsFormat"), DIR_Items.Count);
        }
    }

    public enum SortCriterion
    {
        Name,
        DateModified,
        Type,
        Size
    }
}