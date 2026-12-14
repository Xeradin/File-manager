using FileManager.Localization;
using FileManager.Models;
using FileManager.Properties;
using FileManager.Views;
using MVVM.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows.Media;

namespace FileManager.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly SettingsManager _settingsManager = new SettingsManager();
        private SettingsConfig _loadedConfig = new SettingsConfig();
        private byte _red = 255;

        public byte Red
        {
            get => _red;
            set 
            {
                if (_red != value) 
                {
                    _red = value;
                    OnPropertyChanged();
                    UpdateBackgroundBrush();
                }
            }
        }

        private byte _green = 255;

        public byte Green
        {
            get => _green;
            set
            {
                if (_green != value)
                {
                    _green = value;
                    OnPropertyChanged();
                    UpdateBackgroundBrush();
                }
            }
        }

        private byte _blue = 255;

        public byte Blue
        {
            get => _blue;
            set
            {
                if (_blue != value)
                {
                    _blue = value;
                    OnPropertyChanged();
                    UpdateBackgroundBrush();
                }
            }
        }

        private SolidColorBrush _backGroundBrush = new SolidColorBrush(Colors.White);
        public SolidColorBrush BackGroundBrush
        {
            get => _backGroundBrush;
            set
            {
                _backGroundBrush = value;
                OnPropertyChanged();
            }
        }

        private void UpdateBackgroundBrush()
        {
            BackGroundBrush = new SolidColorBrush(Color.FromRgb(Red, Green, Blue));
        }

        private string _selectedLanguage = "ru-RU";
        public string SelectedLanguage
        {
            get => _selectedLanguage;
            set
            {
                if (_selectedLanguage != value)
                {
                    _selectedLanguage = value;
                    FileManagerLocalization.Instance.SetCulture(SelectedLanguage);
                    RefreshHotkeysLocalization();
                    OnPropertyChanged();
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
                }
            }
        }

        private bool _rememberLastPath = true;
        public bool RememberLastPath
        {
            get => _rememberLastPath;
            set
            {
                if (_rememberLastPath != value)
                {
                    _rememberLastPath = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _activePaneSide = "Left";
        public string ActivePaneSide
        {
            get => _activePaneSide;
            set
            {
                if (_activePaneSide != value)
                {
                    _activePaneSide = value;
                    OnPropertyChanged();
                }
            }
        }

        private bool _compareDirectoriesHighlightDiffs;
        public bool CompareDirectoriesHighlightDiffs
        {
            get => _compareDirectoriesHighlightDiffs;
            set
            {
                if (_compareDirectoriesHighlightDiffs != value)
                {
                    _compareDirectoriesHighlightDiffs = value;
                    OnPropertyChanged();
                }
            }
        }

        private bool _syncFolderNavigation;
        public bool SyncFolderNavigation
        {
            get => _syncFolderNavigation;
            set
            {
                if (_syncFolderNavigation != value)
                {
                    _syncFolderNavigation = value;
                    OnPropertyChanged();
                }
            }
        }

        private List<HotkeyItem> _hotkeys = SettingsConfig.CreateDefaultHotkeys();
        public List<HotkeyItem> Hotkeys
        {
            get => _hotkeys;
            set
            {
                _hotkeys = value ?? SettingsConfig.CreateDefaultHotkeys();
                OnPropertyChanged();
            }
        }

        private bool _isDualPanelMode = true;

        public bool IsDualPanelMode
        {
            get => _isDualPanelMode;
            set
            {
                if (_isDualPanelMode != value)
                {
                    _isDualPanelMode = value;
                    if (!_isDualPanelMode && string.Equals(ActivePaneSide, "Right", StringComparison.OrdinalIgnoreCase))
                    {
                        ActivePaneSide = "Left";
                    }
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(IsRightPanelVisible));
                    UpdateDirectoryComparison();
                }
            }
        }

        public bool IsRightPanelVisible => IsDualPanelMode;

        public ClipboardService Clipboard { get; } = new ClipboardService();

        public FilePanelViewModel LeftPanel { get; } = new FilePanelViewModel();
        public FilePanelViewModel RightPanel { get; } = new FilePanelViewModel();

        public ICommand ChangeBackColor { get; }

        public ICommand TogglePanelModeCommand { get; }

        public ICommand SetSinglePanelModeCommand { get; }

        public ICommand SetDualPanelModeCommand { get; }

        public ICommand ClearPathsCommand { get; }


        public MainViewModel()
        {
            // Инициализация команд
            TogglePanelModeCommand = new RelayCommand(() => IsDualPanelMode = !IsDualPanelMode);
            SetSinglePanelModeCommand = new RelayCommand(() => IsDualPanelMode = false);
            SetDualPanelModeCommand = new RelayCommand(() => IsDualPanelMode = true);
            ClearPathsCommand = new RelayCommand(ClearPaths);

            LeftPanel.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(FilePanelViewModel.FilePath) &&
                    SyncFolderNavigation && IsDualPanelMode &&
                    RightPanel.FilePath != LeftPanel.FilePath)
                {
                    RightPanel.LoadDirectory(LeftPanel.FilePath);
                }

                if (e.PropertyName == nameof(FilePanelViewModel.CurrentItems) ||
                    e.PropertyName == nameof(FilePanelViewModel.FilePath))
                {
                    UpdateDirectoryComparison();
                }
            };

            RightPanel.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(FilePanelViewModel.FilePath) &&
                    SyncFolderNavigation && IsDualPanelMode &&
                    LeftPanel.FilePath != RightPanel.FilePath)
                {
                    LeftPanel.LoadDirectory(RightPanel.FilePath);
                }

                if (e.PropertyName == nameof(FilePanelViewModel.CurrentItems) ||
                    e.PropertyName == nameof(FilePanelViewModel.FilePath))
                {
                    UpdateDirectoryComparison();
                }
            };

            LeftPanel.SetSharedClipboard(Clipboard);
            RightPanel.SetSharedClipboard(Clipboard);
            // Загружаем настройки при создании ViewModel
            // LoadSettings();
        }

        private void ClearPaths()
        {
            const string defaultPath = @"C:\";

            if (IsDualPanelMode)
            {
                LeftPanel.Initialize(defaultPath);
                RightPanel.Initialize(defaultPath);
                LeftPanel.RefreshLocalization();
                RightPanel.RefreshLocalization();
            }
            else
            {
                bool isRightActive = string.Equals(ActivePaneSide, "Right", StringComparison.OrdinalIgnoreCase);
                var targetPanel = isRightActive ? RightPanel : LeftPanel;
                targetPanel.Initialize(defaultPath);
                targetPanel.RefreshLocalization();
            }

            UpdateDirectoryComparison();
        }

        public void UpdateDirectoryComparison()
        {
            var leftItems = LeftPanel?.CurrentItems?.ToList() ?? new List<FileItemViewModel>();
            var rightItems = RightPanel?.CurrentItems?.ToList() ?? new List<FileItemViewModel>();

            if (!CompareDirectoriesHighlightDiffs || !IsDualPanelMode)
            {
                foreach (var item in leftItems) item.IsDifferentFromOtherPane = false;
                foreach (var item in rightItems) item.IsDifferentFromOtherPane = false;
                return;
            }

            var rightByName = rightItems
                .GroupBy(x => x.Name, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

            var leftByName = leftItems
                .GroupBy(x => x.Name, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

            foreach (var left in leftItems)
            {
                if (!rightByName.TryGetValue(left.Name, out var right))
                {
                    left.IsDifferentFromOtherPane = true;
                }
                else
                {
                    left.IsDifferentFromOtherPane = !left.IsDirectory &&
                        (left.SizeBytes != right.SizeBytes || left.LastModified != right.LastModified);
                }
            }

            foreach (var right in rightItems)
            {
                if (!leftByName.TryGetValue(right.Name, out var left))
                {
                    right.IsDifferentFromOtherPane = true;
                }
                else
                {
                    right.IsDifferentFromOtherPane = !right.IsDirectory &&
                        (left.SizeBytes != right.SizeBytes || left.LastModified != right.LastModified);
                }
            }
        }

        public SettingsConfig BuildCurrentConfig()
        {
            return new SettingsConfig
            {
                LeftFilePath = RememberLastPath ? LeftPanel.CurrentValidPath : _loadedConfig.LeftFilePath,
                RightFilePath = RememberLastPath ? RightPanel.CurrentValidPath : _loadedConfig.RightFilePath,
                IsDualPanelMode = _loadedConfig?.IsDualPanelMode ?? true,
                BgRed = Red,
                BgGreen = Green,
                BgBlue = Blue,
                SelectedLanguage = SelectedLanguage,
                DefaultSortBy = DefaultSortBy,
                ShowHiddenItems = ShowHiddenItems,
                RememberLastPath = RememberLastPath,
                ActivePaneSide = ActivePaneSide,
                CompareDirectoriesHighlightDiffs = CompareDirectoriesHighlightDiffs,
                SyncFolderNavigation = SyncFolderNavigation,
                Hotkeys = Hotkeys?.Select(h => h.Clone()).ToList() ?? SettingsConfig.CreateDefaultHotkeys()
            };
        }

        public void ApplySettings(SettingsConfig config)
        {
            if (config == null) return;

            _loadedConfig.IsDualPanelMode = config.IsDualPanelMode;
            IsDualPanelMode = config.IsDualPanelMode;

            Red = config.BgRed;
            Green = config.BgGreen;
            Blue = config.BgBlue;

            SelectedLanguage = config.SelectedLanguage ?? "ru-RU";
            FileManagerLocalization.Instance.SetCulture(SelectedLanguage);
            DefaultSortBy = config.DefaultSortBy ?? "Name";
            ShowHiddenItems = config.ShowHiddenItems;
            RememberLastPath = config.RememberLastPath;
            ActivePaneSide = config.ActivePaneSide ?? "Left";
            CompareDirectoriesHighlightDiffs = config.CompareDirectoriesHighlightDiffs;
            SyncFolderNavigation = config.SyncFolderNavigation;
            Hotkeys = (config.Hotkeys != null && config.Hotkeys.Count > 0)
                ? config.Hotkeys.Select(h => h.Clone()).ToList()
                : SettingsConfig.CreateDefaultHotkeys();

            LeftPanel.ShowHiddenItems = ShowHiddenItems;
            RightPanel.ShowHiddenItems = ShowHiddenItems;

            LeftPanel.DefaultSortBy = DefaultSortBy;
            RightPanel.DefaultSortBy = DefaultSortBy;

            LeftPanel.Initialize(config.LeftFilePath);
            RightPanel.Initialize(config.RightFilePath);

            LeftPanel.RefreshLocalization();
            RightPanel.RefreshLocalization();

            RefreshHotkeysLocalization();
            UpdateDirectoryComparison();
        }

        public new void LoadSettings()
        {
            _loadedConfig = _settingsManager.LoadSettings() ?? new SettingsConfig();
            ApplySettings(_loadedConfig);
        }

        public new void SaveSettings()
        {
            _settingsManager.SaveSettings(BuildCurrentConfig());
        }

        public void RefreshHotkeysLocalization()
        {
            if (Hotkeys == null) return;

            foreach (var hotkey in Hotkeys)
            {
                hotkey?.RefreshLocalization();
            }
        }

        public bool TryExecuteHotkey(string gestureText, FilePanelViewModel focusedPanel)
        {
            if (string.IsNullOrWhiteSpace(gestureText) || Hotkeys == null)
                return false;

            var match = Hotkeys.FirstOrDefault(h =>
                !string.IsNullOrWhiteSpace(h.Gesture) &&
                string.Equals(h.Gesture.Trim(), gestureText.Trim(), StringComparison.OrdinalIgnoreCase));

            if (match == null || string.IsNullOrWhiteSpace(match.ActionKey))
                return false;

            bool isRightActive = IsDualPanelMode && string.Equals(ActivePaneSide, "Right", StringComparison.OrdinalIgnoreCase);
            var activePaneBySetting = isRightActive ? RightPanel : LeftPanel;
            var targetPaneBySetting = isRightActive ? LeftPanel : RightPanel;

            if (match.ActionKey == "Copy" || match.ActionKey == "Paste")
            {
                var panelForClipboard = focusedPanel ?? activePaneBySetting;
                return TryExecuteAction(panelForClipboard, null, match.ActionKey);
            }

            return TryExecuteAction(activePaneBySetting, targetPaneBySetting, match.ActionKey);
        }


        private bool TryExecuteAction(FilePanelViewModel activePanel, FilePanelViewModel targetPanel, string actionKey)
        {
            if (activePanel == null || string.IsNullOrWhiteSpace(actionKey))
                return false;

            switch (actionKey)
            {
                case "Rename":
                    if (activePanel.RenameCommand?.CanExecute(null) == true)
                    {
                        activePanel.RenameCommand.Execute(null);
                        return true;
                    }
                    return false;

                case "Copy":
                    if (activePanel.CopyCommand?.CanExecute(null) == true)
                    {
                        activePanel.CopyCommand.Execute(null);
                        return true;
                    }
                    return false;

                case "Paste":
                    if (activePanel.PasteCommand?.CanExecute(null) == true)
                    {
                        activePanel.PasteCommand.Execute(null);
                        return true;
                    }
                    return false;

                case "CopyActivePath":
                    if (IsDualPanelMode && activePanel != null && targetPanel != null && !string.IsNullOrWhiteSpace(activePanel.CurrentValidPath))
                    {
                        string pathToApply = activePanel.CurrentValidPath;
                        targetPanel.FilePath = pathToApply;
                        targetPanel.LoadDirectory(pathToApply);
                        activePanel.StatusText = $"Путь скопирован в другую панель: {pathToApply}";
                        return true;
                    }
                    return false;

                case "MoveFromActivePane":
                    if (!IsDualPanelMode)
                        return false;
                    return MoveSelectedItemToOtherPanel(activePanel, targetPanel);

                default:
                    return false;
            }
        }

        private bool MoveSelectedItemToOtherPanel(FilePanelViewModel sourcePanel, FilePanelViewModel targetPanel)
        {
            if (sourcePanel == null || targetPanel == null)
                return false;

            if (string.IsNullOrWhiteSpace(targetPanel.CurrentValidPath))
                return false;

            var itemsToMove = sourcePanel.SelectedItems != null && sourcePanel.SelectedItems.Count > 0
                ? sourcePanel.SelectedItems.Where(i => i != null && !string.IsNullOrWhiteSpace(i.FullPath)).ToList()
                : (sourcePanel.SelectedItem != null && !string.IsNullOrWhiteSpace(sourcePanel.SelectedItem.FullPath)
                    ? new List<FileItemViewModel> { sourcePanel.SelectedItem }
                    : new List<FileItemViewModel>());

            if (itemsToMove.Count == 0)
                return false;

            if (sourcePanel.CutCommand == null || !sourcePanel.CutCommand.CanExecute(null))
                return false;

            sourcePanel.CutCommand.Execute(null);

            if (targetPanel.PasteCommand != null && targetPanel.PasteCommand.CanExecute(null))
            {
                targetPanel.PasteCommand.Execute(null);
                sourcePanel.Refresh();
                targetPanel.Refresh();
                targetPanel.StatusText = itemsToMove.Count == 1
                    ? $"Перемещено: {itemsToMove[0].Name}"
                    : $"Перемещено элементов: {itemsToMove.Count}";
                return true;
            }

            return false;
        }

    }
}
