using FileManager.Models;
using FileManager.Properties;
using FileManager.Views;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace FileManager.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly SettingsManager _settingsManager = new SettingsManager();

        private string _backGroundColor = "#FFFFFF";

        public string BackGroundColor
        {
            get => _backGroundColor;
            set 
            {
                if (_backGroundColor != value) 
                {
                    _backGroundColor = value;
                    OnPropertyChanged();
                }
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
                    OnPropertyChanged();
                }
            }
        }

        public bool IsRightPanelVisible => IsDualPanelMode;

        public FilePanelViewModel LeftPanel { get; } = new FilePanelViewModel();
        public FilePanelViewModel RightPanel { get; } = new FilePanelViewModel();

        public ICommand ChangeBackColor { get; }

        public ICommand TogglePanelModeCommand { get; }

        public MainViewModel()
        {
            // Инициализация команд
            TogglePanelModeCommand = new RelayCommand(() => IsDualPanelMode = !IsDualPanelMode);

            // Загружаем настройки при создании ViewModel
            // LoadSettings();
        }

        public void LoadSettings()
        {
            SettingsConfig config = _settingsManager.LoadSettings();

            LeftPanel.Initialize(config.LeftFilePath);

            RightPanel.Initialize(config.RightFilePath);

            IsDualPanelMode = config.IsDualPanelMode;
            BackGroundColor = config.BackGroundColorHex;
        }

        public void SaveSettings()
        {
            SettingsConfig config = new SettingsConfig
            {
                LeftFilePath = LeftPanel.CurrentValidPath,
                RightFilePath = RightPanel.CurrentValidPath,
                IsDualPanelMode = IsDualPanelMode,
                BackGroundColorHex = BackGroundColor
            };

            _settingsManager.SaveSettings(config);
        }
    }
}
