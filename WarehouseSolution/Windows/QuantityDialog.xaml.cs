using System.Windows;
using WarehouseApp.Models;

namespace WarehouseApp.Windows
{
    public partial class QuantityDialog : Window
    {
        private readonly Product _product;
        public int Result { get; private set; } = 0;

        public QuantityDialog(Product product, int initialQty = 1)
        {
            InitializeComponent();
            _product = product;
            lblProduct.Text = product.Name + $" — {product.Price:N0} р/шт.";
            lblHint.Text = $"Доступно на складе: {product.Quantity} шт.";
            txtQty.Text = initialQty.ToString();
            txtQty.SelectAll();
            txtQty.Focus();
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(txtQty.Text, out int q) || q <= 0)
            {
                MessageBox.Show("Введите целое положительное число.");
                return;
            }
            if (q > _product.Quantity)
            {
                MessageBox.Show($"На складе только {_product.Quantity} шт.");
                return;
            }
            Result = q;
            DialogResult = true;
        }
    }
}