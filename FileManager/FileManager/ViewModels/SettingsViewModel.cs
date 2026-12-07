using FileManager.Models;
using MVVM.Core;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace FileManager.ViewModels
{
    public class SettingsViewModel : ViewModelBase
    {
        private readonly SettingsConfig _baseConfig;
        private readonly Window _ownerWindow;

        private string _selectedLanguage;
        private string _defaultSortBy;
        private bool _isDualPanelMode;
        private bool _showHiddenItems;
        private bool _rememberLastPath;
        private string _activePaneSide;
        private bool _compareDirectoriesHighlightDiffs;
        private bool _syncFolderNavigation;

        public SettingsViewModel(SettingsConfig currentConfig = null, Window ownerWindow = null)
        {
            _baseConfig = currentConfig ?? new SettingsConfig();
            _ownerWindow = ownerWindow;

            Hotkeys = new ObservableCollection<HotkeyItem>();
            ApplyConfigToFields(_baseConfig);

            ResetSettingsCommand = new RelayCommand(ResetSettings);
            SaveCommand = new RelayCommand(Save);
        }

        public event Action<SettingsConfig> SettingsSaved;

        public ObservableCollection<HotkeyItem> Hotkeys { get; }

        public string SelectedLanguage
        {
            get => _selectedLanguage;
            set
            {
                if (_selectedLanguage != value)
                {
                    _selectedLanguage = value;
                    OnPropertyChanged();
                }
            }
        }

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

        public bool IsDualPanelMode
        {
            get => _isDualPanelMode;
            set
            {
                if (_isDualPanelMode != value)
                {
                    _isDualPanelMode = value;
                    OnPropertyChanged();
                }
            }
        }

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

        public ICommand ResetSettingsCommand { get; }

        public ICommand SaveCommand { get; }

        private void ApplyConfigToFields(SettingsConfig config)
        {
            SelectedLanguage = config.SelectedLanguage ?? "ru-RU";
            DefaultSortBy = config.DefaultSortBy ?? "Name";
            IsDualPanelMode = config.IsDualPanelMode;
            ShowHiddenItems = config.ShowHiddenItems;
            RememberLastPath = config.RememberLastPath;
            ActivePaneSide = config.ActivePaneSide ?? "Left";
            CompareDirectoriesHighlightDiffs = config.CompareDirectoriesHighlightDiffs;
            SyncFolderNavigation = config.SyncFolderNavigation;

            var sourceHotkeys = (config.Hotkeys != null && config.Hotkeys.Count > 0)
                ? config.Hotkeys
                : SettingsConfig.CreateDefaultHotkeys();

            Hotkeys.Clear();
            foreach (var item in sourceHotkeys)
            {
                Hotkeys.Add(item.Clone());
            }
        }

        private void ResetSettings()
        {
            var defaults = new SettingsConfig();
            ApplyConfigToFields(defaults);
        }

        private void Save()
        {
            var defaults = new SettingsConfig();

            _baseConfig.LeftFilePath = _baseConfig.LeftFilePath ?? defaults.LeftFilePath;
            _baseConfig.RightFilePath = _baseConfig.RightFilePath ?? defaults.RightFilePath;
            _baseConfig.SelectedLanguage = SelectedLanguage;
            _baseConfig.DefaultSortBy = DefaultSortBy;
            _baseConfig.IsDualPanelMode = IsDualPanelMode;
            _baseConfig.ShowHiddenItems = ShowHiddenItems;
            _baseConfig.RememberLastPath = RememberLastPath;
            _baseConfig.ActivePaneSide = ActivePaneSide;
            _baseConfig.CompareDirectoriesHighlightDiffs = CompareDirectoriesHighlightDiffs;
            _baseConfig.SyncFolderNavigation = SyncFolderNavigation;
            _baseConfig.Hotkeys = Hotkeys.Select(h => h.Clone()).ToList();

            SettingsSaved?.Invoke(_baseConfig);

            if (_ownerWindow != null)
            {
                _ownerWindow.DialogResult = true;
                _ownerWindow.Close();
            }
        }
    }
}