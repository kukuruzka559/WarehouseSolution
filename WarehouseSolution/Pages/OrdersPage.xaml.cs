using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using WarehouseApp.Models;
using WarehouseApp.Windows;

namespace WarehouseApp.Pages
{
    public partial class OrdersPage : Page
    {
        private readonly DataStore _store = DataStore.Instance;

        public OrdersPage()
        {
            InitializeComponent();
            Loaded += (s, e) => RefreshOrders();
        }

        /// <summary>Перерисовывает все 3 вкладки из DataStore.</summary>
        public void RefreshOrders()
        {
            // ===== 1. Кругом: кнопки-заказы в CircularPanel =====
            circularHost.Children.Clear();
            foreach (var order in _store.Orders)
            {
                var btn = new Button
                {
                    Content = $"№{order.Id}\n{order.Customer}\n{order.TotalPrice:N0} Р.\n[{order.StatusText}]",
                    Padding = new Thickness(10),
                    Tag = order,
                    Background = order.Status switch
                    {
                        OrderStatus.Pending => System.Windows.Media.Brushes.LightPink,
                        OrderStatus.InProgress => System.Windows.Media.Brushes.LightYellow,
                        OrderStatus.Delivered => System.Windows.Media.Brushes.LightGreen,
                        OrderStatus.Cancelled => System.Windows.Media.Brushes.LightGray,
                        _ => System.Windows.Media.Brushes.White
                    }
                };
                btn.Click += Order_Click;
                circularHost.Children.Add(btn);
            }

            // ===== 2. Списком =====
            lstOrders.ItemsSource = null;
            lstOrders.ItemsSource = _store.Orders.ToList();

            // ===== 3. По статусам =====
            lstPending.ItemsSource = _store.Orders.Where(o => o.Status == OrderStatus.Pending).ToList();
            lstInProgress.ItemsSource = _store.Orders.Where(o => o.Status == OrderStatus.InProgress).ToList();
            lstDelivered.ItemsSource = _store.Orders.Where(o => o.Status == OrderStatus.Delivered).ToList();
            lstCancelled.ItemsSource = _store.Orders.Where(o => o.Status == OrderStatus.Cancelled).ToList();
        }

        // ЛКМ на кнопке в CircularPanel
        private void Order_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is Order o)
                OpenOrder(o);
        }

        // Двойной клик на ListBox в списке или в колонках
        private void Order_DoubleClick(object sender, MouseButtonEventArgs e)
        {
            if ((sender as ListBox)?.SelectedItem is Order o)
                OpenOrder(o);
        }

        private void OpenOrder(Order order)
        {
            var dlg = new OrderDetailsWindow(order) { Owner = Window.GetWindow(this) };
            if (dlg.ShowDialog() == true)
                RefreshOrders(); // статус мог поменяться — перерисовываем
        }
    }
}