using FileManager.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel;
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
using System.Windows.Threading;

namespace FileManager.Views
{
    /// <summary>
    /// Логика взаимодействия для FilePanelView.xaml
    /// </summary>
    public partial class FilePanelView : UserControl
    {
        private bool _allowBeginEdit;

        public FilePanelView()
        {
            InitializeComponent();
            DataContextChanged += OnDataContextChanged;
        }

        private void DataGridRow_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (e.OriginalSource is DependencyObject dep && FindParent<TextBox>(dep) != null)
                return;

            if (sender is DataGridRow row && row.Item is FileItemViewModel item && DataContext is FilePanelViewModel vm)
            {
                vm.SelectedItem = item;
                if (item.IsDirectory && vm.OpenItemCommand?.CanExecute(null) == true)
                {
                    vm.OpenItemCommand.Execute(null);
                    e.Handled = true;
                }
            }
        }

        private void OnDataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (e.OldValue is INotifyPropertyChanged oldVm)
                oldVm.PropertyChanged -= OnVmPropertyChanged;

            if (e.OldValue is FilePanelViewModel oldPanelVm)
                oldPanelVm.RequestBeginEditItem -= OnRequestBeginEditItem;

            if (e.NewValue is INotifyPropertyChanged newVm)
                newVm.PropertyChanged += OnVmPropertyChanged;

            if (e.NewValue is FilePanelViewModel newPanelVm)
                newPanelVm.RequestBeginEditItem += OnRequestBeginEditItem;

            UpdatePathColumn();
        }

        private void OnVmPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(FilePanelViewModel.IsSearching))
                UpdatePathColumn();
        }

        private void UpdatePathColumn()
        {
            if (DataContext is FilePanelViewModel vm)
                PathColumn.Visibility = vm.IsSearching ? Visibility.Visible : Visibility.Collapsed;
        }

        private void FilesDataGrid_ContextMenuOpening(object sender, ContextMenuEventArgs e)
        {
            if (!(DataContext is FilePanelViewModel vm))
                return;

            var row = FindParent<DataGridRow>(e.OriginalSource as DependencyObject);

            if (row != null)
            {
                row.IsSelected = true;
                vm.SelectedItem = row.Item as FileItemViewModel;
                vm.IsItemContextMenu = true;
            }
            else
            {
                vm.SelectedItem = null;
                vm.IsItemContextMenu = false;
            }
        }

        private void OnRequestBeginEditItem(FileItemViewModel item)
        {
            if (item == null || FilesDataGrid == null)
                return;

            FilesDataGrid.ScrollIntoView(item);

            Dispatcher.BeginInvoke(new Action(() =>
            {
                FilesDataGrid.UpdateLayout();
                if (FilesDataGrid.ItemContainerGenerator.ContainerFromItem(item) is DataGridRow row)
                {
                    FilesDataGrid.SelectedItem = item;
                    FilesDataGrid.CurrentCell = new DataGridCellInfo(item, FilesDataGrid.Columns[0]);
                    row.IsSelected = true;

                    _allowBeginEdit = true;
                    try
                    {
                        FilesDataGrid.BeginEdit();
                    }
                    finally
                    {
                        _allowBeginEdit = false;
                    }
                }
            }), DispatcherPriority.Background);
        }

        private void FilesDataGrid_BeginningEdit(object sender, DataGridBeginningEditEventArgs e)
        {
            if (!_allowBeginEdit || e.Column?.DisplayIndex != 0)
            {
                e.Cancel = true;
            }
        }

        private void RenameTextBox_Loaded(object sender, RoutedEventArgs e)
        {
            if (!(sender is TextBox textBox))
                return;

            textBox.Focus();
            if (textBox.DataContext is FileItemViewModel item && !item.IsDirectory)
            {
                string nameWithoutExt = Path.GetFileNameWithoutExtension(item.Name);
                textBox.Select(0, nameWithoutExt.Length);
            }
            else
            {
                textBox.SelectAll();
            }
        }

        private void RenameTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                FilesDataGrid?.CommitEdit(DataGridEditingUnit.Row, true);
                e.Handled = true;
            }
            else if (e.Key == Key.Escape)
            {
                FilesDataGrid?.CancelEdit(DataGridEditingUnit.Row);
                e.Handled = true;
            }
        }

        private void FilesDataGrid_CellEditEnding(object sender, DataGridCellEditEndingEventArgs e)
        {
            if (e.EditAction != DataGridEditAction.Commit)
                return;

            if (!(e.Row?.Item is FileItemViewModel item))
                return;

            var textBox = e.EditingElement as TextBox ?? FindChild<TextBox>(e.EditingElement);
            if (textBox == null)
                return;

            string newName = textBox.Text?.Trim();
            string oldName = System.IO.Path.GetFileName(item.FullPath);

            if (string.IsNullOrWhiteSpace(newName) || string.Equals(newName, oldName, StringComparison.Ordinal))
                return;

            if (newName.IndexOfAny(System.IO.Path.GetInvalidFileNameChars()) >= 0)
            {
                MessageBox.Show(
                    "Имя содержит недопустимые символы.",
                    "Переименование",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                e.Cancel = true;
                return;
            }

            try
            {
                string directory = System.IO.Path.GetDirectoryName(item.FullPath);
                string newPath = System.IO.Path.Combine(directory, newName);

                if (System.IO.File.Exists(newPath) || System.IO.Directory.Exists(newPath))
                {
                    MessageBox.Show(
                        "Элемент с таким именем уже существует.",
                        "Переименование",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    e.Cancel = true;
                    return;
                }

                if (item.IsDirectory)
                    System.IO.Directory.Move(item.FullPath, newPath);
                else
                    System.IO.File.Move(item.FullPath, newPath);

                if (DataContext is FilePanelViewModel vm)
                {
                    vm.StatusText = $"Переименовано в: {newName}";

                    Dispatcher.BeginInvoke(new Action(() =>
                    {
                        vm.RefreshCommand?.Execute(null);
                        var renamed = vm.CurrentItems?.FirstOrDefault(x =>
                            string.Equals(x.FullPath, newPath, StringComparison.OrdinalIgnoreCase));
                        if (renamed != null)
                            vm.SelectedItem = renamed;
                    }), DispatcherPriority.Background);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка переименования: {ex.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                e.Cancel = true;
            }
        }

        private void FilesDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DataContext is FilePanelViewModel vm)
            {
                var selected = FilesDataGrid.SelectedItems
                    .OfType<FileItemViewModel>()
                    .ToList();
                vm.SetSelectedItems(selected);
            }
        }

        private void FilesDataGrid_PreviewMouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            var dep = e.OriginalSource as DependencyObject;
            while (dep != null && !(dep is DataGridRow))
            {
                dep = VisualTreeHelper.GetParent(dep);
            }

            if (dep is DataGridRow row && row.IsSelected && FilesDataGrid.SelectedItems.Count > 1)
            {
                // Не даём DataGrid сбросить множественное выделение при ПКМ по уже выделенной строке
                e.Handled = true;
                FilesDataGrid.Focus();

                if (FilesDataGrid.ContextMenu != null)
                {
                    FilesDataGrid.ContextMenu.PlacementTarget = FilesDataGrid;
                    FilesDataGrid.ContextMenu.IsOpen = true;
                }
            }
        }


        private static T FindParent<T>(DependencyObject child) where T : DependencyObject
        {
            while (child != null)
            {
                if (child is T parent)
                    return parent;

                child = VisualTreeHelper.GetParent(child);
            }
            return null;
        }

        private static T FindChild<T>(DependencyObject parent) where T : DependencyObject
        {
            if (parent == null) return null;

            int count = VisualTreeHelper.GetChildrenCount(parent);
            for (int i = 0; i < count; i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);
                if (child is T match)
                    return match;

                var result = FindChild<T>(child);
                if (result != null)
                    return result;
            }
            return null;
        }
    }
}