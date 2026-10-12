using System;
using System.Windows;
using System.Windows.Input;
using WarehouseApp.Pages;
using WarehouseApp.Windows;

namespace WarehouseApp
{
    public partial class MainWindow : Window
    {
        bool _fullScreen = false;
        WindowState _prevState;
        WindowStyle _prevStyle;
        ResizeMode _prevResize;

        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new DashboardPage());
        }

        private void Open_CanExecute(object sender, CanExecuteRoutedEventArgs e) => e.CanExecute = true;
        private void Open_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            var dlg = new Microsoft.Win32.OpenFileDialog
            { Filter = "Документы (*.txt;*.xaml;*.html)|*.txt;*.xaml;*.html|Все файлы (*.*)|*.*" };
            if (dlg.ShowDialog() == true)
                MainFrame.Navigate(new DocsPage(dlg.FileName));
        }

        private void Save_CanExecute(object sender, CanExecuteRoutedEventArgs e) => e.CanExecute = true;

        private void Save_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            MyCommands.ExportCommand.Execute(null, this);
        }

        private void Find_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            new FindReplaceWindow { Owner = this }.Show();
        }

        private void AddProduct_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            if (MainFrame.Content is ProductsPage pp) pp.AddNewProduct();
        }

        private void Export_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            MessageBox.Show("Данные экспортированы в CSV.", "Экспорт",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ShowCharts_Executed(object sender, ExecutedRoutedEventArgs e)
            => MainFrame.Navigate(new AnalyticsPage());

        private void Exit_Click(object sender, RoutedEventArgs e) => Close();
        private void About_Click(object sender, RoutedEventArgs e)
            => new AboutWindow { Owner = this }.ShowDialog();

        private void QuickFind_Click(object sender, RoutedEventArgs e)
        {
            if (MainFrame.Content is DocsPage dp) dp.FindInDocument(txtQuickFind.Text);
        }

        private void FullScreen_Click(object sender, RoutedEventArgs e) => ToggleFullScreen();

        private void ToggleFullScreen()
        {
            if (!_fullScreen)
            {
                _prevState = WindowState;
                _prevStyle = WindowStyle;
                _prevResize = ResizeMode;
                WindowStyle = WindowStyle.None;
                ResizeMode = ResizeMode.NoResize;
                WindowState = WindowState.Maximized;
                Topmost = true;
            }
            else
            {
                WindowStyle = _prevStyle;
                ResizeMode = _prevResize;
                WindowState = _prevState;
                Topmost = false;
            }
            _fullScreen = !_fullScreen;
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape && _fullScreen)
            {
                ToggleFullScreen();
                e.Handled = true;
            }
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            var r = MessageBox.Show("Закрыть приложение?", "Выход",
                MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (r != MessageBoxResult.Yes) e.Cancel = true;
        }
    }
}