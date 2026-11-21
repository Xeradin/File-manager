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
using System.Windows.Media;
using MVVM.Core;

namespace FileManager.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly SettingsManager _settingsManager = new SettingsManager();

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

            Red = config.BgRed;
            Green = config.BgGreen;
            Blue = config.BgBlue;
        }

        public void SaveSettings()
        {
            SettingsConfig config = new SettingsConfig
            {
                LeftFilePath = LeftPanel.CurrentValidPath,
                RightFilePath = RightPanel.CurrentValidPath,
                IsDualPanelMode = IsDualPanelMode,

                BgRed = Red,
                BgGreen = Green,
                BgBlue = Blue
            };

            _settingsManager.SaveSettings(config);
        }
    }
}
