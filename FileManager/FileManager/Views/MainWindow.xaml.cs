using System;
using System.Collections.Generic;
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
using FileManager.ViewModels;
using ColorSelection;

namespace FileManager.Views
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly MainViewModel _viewModel;
        public MainWindow()
        {
            InitializeComponent();

            _viewModel = new MainViewModel();

            DataContext = _viewModel;

            // Загружаем настройки при запуске
            Loaded += (s, e) => _viewModel.LoadSettings();

            // Сохраняем настройки перед закрытием приложения
            Closing += (s, e) => _viewModel.SaveSettings();
        }

        private void ColorSelectionMenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is MainViewModel mainVm)
            {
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

        }
    }
}
