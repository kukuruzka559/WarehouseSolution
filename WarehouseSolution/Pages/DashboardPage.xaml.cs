using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using WarehouseApp.Models;

namespace WarehouseApp.Pages
{
    public partial class DashboardPage : Page
    {
        public DashboardPage()
        {
            InitializeComponent();
            MouseRightButtonDown += (s, e) =>
                MessageBox.Show("Контекстное действие: обновление сводки.", "Меню");
            LoadStats();
        }

        private void LoadStats()
        {
            var s = DataStore.Instance;
            txtProducts.Text = $"Товаров на складе: {s.Products.Count} позиций, " +
                               $"{s.TotalUnitsInStock} единиц";
            txtOrders.Text = $"Заказов оформлено: {s.Orders.Count}";
            txtCells.Text = $"Свободных ячеек: {s.FreeCells} из 100";
            txtRevenue.Text = $"Общая выручка: {s.Orders.Sum(o => o.TotalPrice):N0} Р.";
        }

        private void GoProducts_Click(object sender, RoutedEventArgs e) =>
            NavigationService?.Navigate(new ProductsPage());
        private void GoOrders_Click(object sender, RoutedEventArgs e) =>
            NavigationService?.Navigate(new OrdersPage());
        private void GoDocs_Click(object sender, RoutedEventArgs e) =>
            NavigationService?.Navigate(new DocsPage());
        private void GoCharts_Click(object sender, RoutedEventArgs e) =>
            NavigationService?.Navigate(new AnalyticsPage());

        private void GoProjct2_Click(object sender, RoutedEventArgs e) =>
            NavigationService?.Navigate(new BoxAnimationPage());

        private void GoProjct3_Click(object sender, RoutedEventArgs e) =>
            NavigationService?.Navigate(new ThreeDPage());


        //обработчик моего кастомного события 
        private void MyButton_CustomClick(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Сработало мое пользовательское событие CustomClick!",
                            "Кастомное событие",
                            MessageBoxButton.OK,
                            MessageBoxImage.Information);
        }

        private void ChangeTheme_Click(object sender, RoutedEventArgs e)
        {
            
            var currentBrush = Application.Current.Resources["AppBackgroundBrush"] as SolidColorBrush;

            
            Color newColor = Color.FromRgb(
        (byte)Random.Shared.Next(256),
        (byte)Random.Shared.Next(256),
        (byte)Random.Shared.Next(256)
    );

            Application.Current.Resources["AppBackgroundBrush"] = new SolidColorBrush(newColor);
        }
    }
}