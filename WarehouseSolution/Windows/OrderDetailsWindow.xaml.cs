using System.Linq;
using System.Windows;
using WarehouseApp.Models;

namespace WarehouseApp.Windows
{
    public partial class OrderDetailsWindow : Window
    {
        private readonly Order _order;

        public OrderDetailsWindow(Order order)
        {
            InitializeComponent();
            _order = order;

            lblTitle.Text = $"Заказ №{order.Id}";
            lblCustomer.Text = $"Клиент: {order.Customer}\nОформлен: {order.CreatedAt:dd.MM.yyyy HH:mm}";

            // Позиции заказа
            foreach (var item in order.Items)
                lstItems.Items.Add($"{item.Product.Name,-20} × {item.Quantity,3} = {item.LineTotal,10:N0} ₽");
            lstItems.Items.Add("──────────────────────────────────────────");
            lstItems.Items.Add($"{"ИТОГО:",-30}{order.TotalPrice,17:N0} ₽");

            // Статус — заполняем ComboBox
            foreach (var s in OrderStatusHelper.All)
                cmbStatus.Items.Add(s.ToRussian());
            cmbStatus.SelectedIndex = (int)order.Status;
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            if (cmbStatus.SelectedIndex >= 0)
                _order.Status = (OrderStatus)cmbStatus.SelectedIndex;
            DialogResult = true;
        }
    }
}