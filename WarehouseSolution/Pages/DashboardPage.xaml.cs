using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WarehouseApp.Pages
{
    public partial class DashboardPage : Page
    {
        public DashboardPage()
        {
            InitializeComponent();
            MouseRightButtonDown += (s, e) =>
                MessageBox.Show("Контекстное действие: обновление данных...", "Меню");
        }

        private void GoProducts_Click(object sender, RoutedEventArgs e) =>
            NavigationService?.Navigate(new ProductsPage());
        private void GoOrders_Click(object sender, RoutedEventArgs e) =>
            NavigationService?.Navigate(new OrdersPage());
        private void GoDocs_Click(object sender, RoutedEventArgs e) =>
            NavigationService?.Navigate(new DocsPage());
        private void GoCharts_Click(object sender, RoutedEventArgs e) =>
            NavigationService?.Navigate(new AnalyticsPage());
    }
}
