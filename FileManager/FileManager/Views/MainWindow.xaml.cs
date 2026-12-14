using AboutAuthor;
using ColorSelection;
using EventLogPanel;
using FileManager.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace FileManager.Views
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private EventLogPanel.EventLog _eventLogWindow;

        private readonly MainViewModel _viewModel;
        public MainWindow()
        {
            InitializeComponent();

            _viewModel = new MainViewModel();
            _viewModel.PropertyChanged += ViewModel_PropertyChanged;

            DataContext = _viewModel;
            UpdatePanelColumnsLayout(_viewModel.IsDualPanelMode);

            // Загружаем настройки при запуске
            Loaded += (s, e) =>
            {
                _viewModel.LoadSettings();
                UpdatePanelColumnsLayout(_viewModel.IsDualPanelMode);
            };

            // Сохраняем настройки перед закрытием приложения
            Closing += (s, e) => _viewModel.SaveSettings();
        }

        private void ViewModel_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(MainViewModel.IsDualPanelMode))
            {
                UpdatePanelColumnsLayout(_viewModel.IsDualPanelMode);
            }
        }

        private void UpdatePanelColumnsLayout(bool isDualPanelMode)
        {
            if (SplitterColumn == null || RightColumn == null)
                return;

            if (isDualPanelMode)
            {
                SplitterColumn.Width = GridLength.Auto;
                RightColumn.MinWidth = 280;
                RightColumn.Width = new GridLength(1, GridUnitType.Star);
            }
            else
            {
                SplitterColumn.Width = new GridLength(0);
                RightColumn.MinWidth = 0;
                RightColumn.Width = new GridLength(0);
            }
        }

        private void ColorSelectionMenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is MainViewModel mainVm)
            {
                string targetCulture = FileManager.Localization.FileManagerLocalization.Instance.CurrentCulture?.Name
                             ?? System.Globalization.CultureInfo.CurrentUICulture.Name;

                ColorSelection.Localization.Instance.SetCulture(targetCulture);

                // Передаем текущие цвета из MainViewModel в окно выбора
                var colorViewModel = new ColorSelectionViewModel
                {
                    Red = mainVm.Red,
                    Green = mainVm.Green,
                    Blue = mainVm.Blue
                };

                var colorSelectionWindow = new ColorSelectionWindow
                {
                    Owner = this,
                    DataContext = colorViewModel
                };

                if (colorSelectionWindow.ShowDialog() == true)
                {
                    // Если пользователь сохранил, обновляем цвета в MainViewModel
                    mainVm.Red = colorViewModel.Red;
                    mainVm.Green = colorViewModel.Green;
                    mainVm.Blue = colorViewModel.Blue;
                }
            }
        }

        private void EventLogMenuItem_Click(object sender, RoutedEventArgs e)
        {
            // Если окно уже открыто, не создаём второе, а выводим на передний план
            if (_eventLogWindow != null)
            {
                _eventLogWindow.Activate();
                return;
            }

            // Путь пустой, если логирование не удалось настроить при старте
            if (string.IsNullOrEmpty(App.LogDbPath) || !File.Exists(App.LogDbPath))
            {
                MessageBox.Show("Файл журнала ещё не создан.", "Журнал событий",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            _eventLogWindow = new EventLogPanel.EventLog(App.LogDbPath) { Owner = this };
            _eventLogWindow.Closed += (s, args) => _eventLogWindow = null;
            _eventLogWindow.Show();
        }

        private void SettingsMenuItem_Click(object sender, RoutedEventArgs e)
        {
            var settingsWindow = new Settings
            {
                Owner = this
            };

            var config = _viewModel.BuildCurrentConfig();

            var vm = new SettingsViewModel(config, settingsWindow);
            settingsWindow.DataContext = vm;

            if (settingsWindow.ShowDialog() == true)
            {
                // Применяем обновлённые настройки в MainViewModel и сохраняем на диск
                _viewModel.ApplySettings(config);
                _viewModel.SaveSettings();
            }
        }

        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            var vm = DataContext as MainViewModel;
            if (vm == null)
                return;

            if (Keyboard.FocusedElement is TextBox)
                return;

            var focusedPanel = GetPanelWithKeyboardFocus(vm);
            if (focusedPanel != null && focusedPanel.IsEditing)
                return;

            string gestureText;
            if (KeyGestureFormatter.TryFormatKeyDown(e, out gestureText) &&
                !string.IsNullOrEmpty(gestureText) &&
                vm.TryExecuteHotkey(gestureText, focusedPanel))
            {
                e.Handled = true;
            }
        }


        private FilePanelViewModel GetPanelWithKeyboardFocus(MainViewModel vm)
        {
            if (LeftPanel != null && LeftPanel.IsKeyboardFocusWithin)
                return vm.LeftPanel;

            if (vm.IsDualPanelMode && RightPanel != null && RightPanel.IsKeyboardFocusWithin)
                return vm.RightPanel;

            if (!vm.IsDualPanelMode)
                return vm.LeftPanel;

            return string.Equals(vm.ActivePaneSide, "Right", StringComparison.OrdinalIgnoreCase)
                ? vm.RightPanel
                : vm.LeftPanel;
        }

        private void AboutAuthorMenuItem_Click(object sender, RoutedEventArgs e)
        {
            var about = new AboutAuthorPanel { Owner = this };
            about.ShowDialog();
        }

        private void AboutProgramMenuItem_Click(object sender, RoutedEventArgs e)
        {
            string chmPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Help", "Help.chm");
            if (File.Exists(chmPath))
            {
                Process.Start(new ProcessStartInfo(chmPath) { UseShellExecute = true });
            }
            else 
            { 
                MessageBox.Show($"Файл справки не найден: {chmPath}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
        }

        private void ExitMenuItem_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}
